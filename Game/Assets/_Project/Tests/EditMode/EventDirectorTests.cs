using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using CongQuaExpress.Core;
using CongQuaExpress.Dialogue;
using CongQuaExpress.Systems;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace CongQuaExpress.Tests.EditMode
{
    /// <summary>
    /// P1-28 EventDirector: NotRun → Running → Done once per run, station / manual triggers, waiting start conditions, and the deferred
    /// command queue (DL-473 after DialogueEnded = Completed, DL-476 discard on Aborted, DL-479 once per run).
    /// </summary>
    public sealed class EventDirectorTests
    {
        private const string EventA = "TEST_EVENT_A";
        private static readonly CommandId Give = new CommandId(CommandIds.BaoGiveSeat);
        private static readonly CommandId Open = new CommandId(CommandIds.OpenInvestigate);

        private EventDirector _director;
        private FakeRunner _runner;
        private int _starts;
        private List<string> _ran;
        private List<(string Id, EventRunState From, EventRunState To)> _changes;

        [SetUp]
        public void SetUp()
        {
            _director = new EventDirector();
            _runner = new FakeRunner();
            _director.BindDialogueRunner(_runner);
            _starts = 0;
            _ran = new List<string>();
            _changes = new List<(string, EventRunState, EventRunState)>();
            _director.EventStateChanged += (id, from, to) => _changes.Add((id, from, to));
        }

        [TearDown]
        public void TearDown()
        {
            _director.Dispose();
        }

        [Test]
        public void Register_RejectsDuplicates_AndUnknownEventsAreNotRun()
        {
            Assert.That(_director.Register(new EventDefinition(EventA, () => _starts++, 1)), Is.True);
            LogAssert.Expect(LogType.Error, new Regex("already registered"));
            Assert.That(_director.Register(new EventDefinition(EventA, () => _starts++, 1)), Is.False);
            Assert.That(_director.Register(null), Is.False);
            Assert.That(_director.GetState("NONE"), Is.EqualTo(EventRunState.NotRun));
            Assert.Throws<ArgumentException>(() => new EventDefinition(" ", () => { }));
        }

        [Test]
        public void StationArrival_StartsTheEvent_ThenCompleteMakesItDone()
        {
            _director.Register(new EventDefinition(EventA, () => _starts++, EventIds.BaoTriggerStation));
            _director.NotifyStationArrived(0);
            Assert.That(_starts, Is.Zero, "another station does not trigger it");
            Assert.That(_director.GetState(EventA), Is.EqualTo(EventRunState.NotRun));

            _director.NotifyStationArrived(EventIds.BaoTriggerStation);
            Assert.That(_starts, Is.EqualTo(1));
            Assert.That(_director.GetState(EventA), Is.EqualTo(EventRunState.Running));

            Assert.That(_director.Complete(EventA, "seat given"), Is.True);
            Assert.That(_director.GetState(EventA), Is.EqualTo(EventRunState.Done));
            Assert.That(_changes, Is.EqualTo(new[]
            {
                (EventA, EventRunState.NotRun, EventRunState.Running),
                (EventA, EventRunState.Running, EventRunState.Done),
            }));
            StringAssert.Contains("Done (seat given)", _director.DescribeEvents());
        }

        [Test]
        public void DuplicateTriggers_NeverRunTheEventTwice()
        {
            _director.Register(new EventDefinition(EventA, () => _starts++, 1));
            _director.NotifyStationArrived(1);
            _director.NotifyStationArrived(1);
            Assert.That(_director.Trigger(EventA), Is.False);
            _director.Complete(EventA, "done");
            _director.NotifyStationArrived(1);
            Assert.That(_director.Trigger(EventA), Is.False);
            _director.Tick();
            Assert.That(_starts, Is.EqualTo(1));
            Assert.That(_director.GetState(EventA), Is.EqualTo(EventRunState.Done), "Done never goes back");
        }

        [Test]
        public void Complete_OnlyFromRunning()
        {
            _director.Register(new EventDefinition(EventA, () => _starts++));
            LogAssert.Expect(LogType.Warning, new Regex("ignored: state is NotRun"));
            Assert.That(_director.Complete(EventA, "x"), Is.False);
            _director.Trigger(EventA);
            Assert.That(_director.Complete(EventA, "x"), Is.True);
            LogAssert.Expect(LogType.Warning, new Regex("ignored: state is Done"));
            Assert.That(_director.Complete(EventA, "again"), Is.False);
            LogAssert.Expect(LogType.Warning, new Regex("unknown event"));
            Assert.That(_director.Complete("NONE", "x"), Is.False);
        }

        [Test]
        public void TriggeredEvent_WaitsForItsPrecondition_ThenStartsOnTick()
        {
            bool seated = false;
            _director.Register(new EventDefinition(EventA, () => _starts++, 1, canStart: () => seated));
            _director.NotifyStationArrived(1);
            Assert.That(_director.IsTriggered(EventA), Is.True);
            Assert.That(_director.GetState(EventA), Is.EqualTo(EventRunState.NotRun), "waiting is not a state");
            _director.Tick();
            _director.Tick();
            Assert.That(_starts, Is.Zero);
            StringAssert.Contains("waiting for its conditions", _director.DescribeEvents());

            seated = true;
            _director.Tick();
            Assert.That(_starts, Is.EqualTo(1));
            Assert.That(_director.GetState(EventA), Is.EqualTo(EventRunState.Running));
            _director.Tick();
            Assert.That(_starts, Is.EqualTo(1));
        }

        [Test]
        public void FlagCondition_IsEvaluatedWithTheEvaluator()
        {
            var evaluator = new FakeEvaluator { Result = false };
            var director = new EventDirector(evaluator);
            int starts = 0;
            director.Register(new EventDefinition(EventA, () => starts++, -1, "D1_BAO_WATCH_FOUND"));
            director.Trigger(EventA);
            Assert.That(starts, Is.Zero);
            Assert.That(evaluator.Last, Is.EqualTo("D1_BAO_WATCH_FOUND"));
            evaluator.Result = true;
            director.Tick();
            Assert.That(starts, Is.EqualTo(1));
        }

        [Test]
        public void ConditionWithoutEvaluator_IsRejectedAtRegistration()
        {
            LogAssert.Expect(LogType.Error, new Regex("no condition evaluator"));
            Assert.That(_director.Register(new EventDefinition(EventA, () => _starts++, -1, "D1_BAO_WATCH_FOUND")), Is.False);
            Assert.That(_director.IsRegistered(EventA), Is.False);
        }

        [Test]
        public void ThrowingStart_EndsTheEventAsDone_AndDoesNotRetry()
        {
            _director.Register(new EventDefinition(EventA, () =>
            {
                _starts++;
                throw new InvalidOperationException("start failed");
            }));
            LogAssert.Expect(LogType.Exception, new Regex("start failed"));
            _director.Trigger(EventA);
            _director.Tick();
            Assert.That(_starts, Is.EqualTo(1));
            Assert.That(_director.GetState(EventA), Is.EqualTo(EventRunState.Done));
            StringAssert.Contains("failed to start", _director.DescribeEvents());
        }

        [Test]
        public void Commands_IsTheDirectorsRegistry()
        {
            int direct = 0;
            Assert.That(_director.Commands.Register(new CommandId("DIRECT"), _ => direct++), Is.True);
            Assert.That(_director.Commands.Execute(new CommandId("DIRECT"), ""), Is.EqualTo(CommandResult.Executed));
            Assert.That(direct, Is.EqualTo(1));
        }

        [Test]
        public void DeferredCommand_DuringDialogue_RunsOnlyAfterCompletedAndTick()
        {
            _director.RegisterDeferredCommand(Give, arg => _ran.Add("give:" + arg), true);
            _runner.IsRunning = true;

            Assert.That(_director.Commands.Execute(Give, ""), Is.EqualTo(CommandResult.Executed));
            Assert.That(_ran, Is.Empty, "never synchronously inside the choice");
            _director.Tick();
            Assert.That(_ran, Is.Empty, "still waiting for DialogueEnded");
            Assert.That(_director.PendingRequestCount, Is.EqualTo(1));

            _runner.End(DialogueEndReason.Completed);
            Assert.That(_ran, Is.Empty, "runs on the next tick, not inside DialogueEnded");
            _director.Tick();
            Assert.That(_ran, Is.EqualTo(new[] { "give:" }));
        }

        [Test]
        public void DeferredCommand_DialogueAborted_IsDiscardedNotExecuted()
        {
            _director.RegisterDeferredCommand(Give, arg => _ran.Add("give"), true);
            _runner.IsRunning = true;
            _director.Commands.Execute(Give, "");
            _runner.End(DialogueEndReason.Aborted);
            _director.Tick();
            Assert.That(_ran, Is.Empty);
            Assert.That(_director.PendingRequestCount + _director.ReadyRequestCount, Is.Zero);
        }

        [Test]
        public void DeferredCommand_OutsideADialogue_RunsOnNextTick()
        {
            _director.RegisterDeferredCommand(Open, arg => _ran.Add("open:" + arg), false);
            _director.Commands.Execute(Open, "NPC_BAO");
            Assert.That(_ran, Is.Empty);
            _director.Tick();
            Assert.That(_ran, Is.EqualTo(new[] { "open:NPC_BAO" }));
        }

        [Test]
        public void OncePerRunCommand_RunsAtMostOnce_EvenIfRequestedAgain()
        {
            _director.RegisterDeferredCommand(Give, arg => _ran.Add("give"), true);
            _director.Commands.Execute(Give, "");
            LogAssert.Expect(LogType.Warning, new Regex("at most once per run"));
            _director.Commands.Execute(Give, "");
            _director.Tick();
            LogAssert.Expect(LogType.Warning, new Regex("at most once per run"));
            _director.Commands.Execute(Give, "");
            _director.Tick();
            Assert.That(_ran, Is.EqualTo(new[] { "give" }));
        }

        [Test]
        public void RepeatableCommand_RunsEachTime_ButAnIdenticalQueuedRequestIsNotDuplicated()
        {
            _director.RegisterDeferredCommand(Open, arg => _ran.Add(arg), false);
            _director.Commands.Execute(Open, "NPC_BAO");
            LogAssert.Expect(LogType.Warning, new Regex("already queued"));
            _director.Commands.Execute(Open, "NPC_BAO");
            _director.Tick();
            _director.Commands.Execute(Open, "NPC_BAO");
            _director.Tick();
            Assert.That(_ran, Is.EqualTo(new[] { "NPC_BAO", "NPC_BAO" }));
        }

        [Test]
        public void ReadyRequests_RunInOrder_AndAThrowingHandlerDoesNotStopTheOthers()
        {
            var first = new CommandId("FIRST");
            _director.RegisterDeferredCommand(first, _ => throw new InvalidOperationException("handler failed"), false);
            _director.RegisterDeferredCommand(Open, arg => _ran.Add("open"), false);
            _runner.IsRunning = true;
            _director.Commands.Execute(first, "");
            _director.Commands.Execute(Open, "NPC_BAO");
            _runner.End(DialogueEndReason.Completed);
            LogAssert.Expect(LogType.Exception, new Regex("handler failed"));
            _director.Tick();
            Assert.That(_ran, Is.EqualTo(new[] { "open" }));
        }

        [Test]
        public void ReadyRequests_SurviveANewDialogueStartingBeforeTheTick()
        {
            _director.RegisterDeferredCommand(Give, arg => _ran.Add("give"), true);
            _runner.IsRunning = true;
            _director.Commands.Execute(Give, "");
            _runner.End(DialogueEndReason.Completed);
            _runner.IsRunning = true; // another dialogue started in a DialogueEnded handler
            _runner.End(DialogueEndReason.Aborted);
            _director.Tick();
            Assert.That(_ran, Is.EqualTo(new[] { "give" }), "an abort of a later dialogue does not discard released requests");
        }

        [Test]
        public void DiscardRequests_DropsWaitingAndReadyRequests()
        {
            _director.RegisterDeferredCommand(Give, arg => _ran.Add("give"), true);
            _director.RegisterDeferredCommand(Open, arg => _ran.Add("open"), false);
            _director.Commands.Execute(Open, "NPC_BAO");
            _runner.IsRunning = true;
            _director.Commands.Execute(Give, "");
            _director.DiscardRequests("test recovery");
            _runner.End(DialogueEndReason.Completed);
            _director.Tick();
            Assert.That(_ran, Is.Empty);
        }

        [Test]
        public void HandlerThatDiscardsRequests_StopsTheRemainingReadyRequestsInTheSameTick()
        {
            var recover = new CommandId("TEST_RECOVER");
            _director.RegisterDeferredCommand(recover, _ =>
            {
                _ran.Add("recover");
                _director.DiscardRequests("test recovery inside a handler");
            }, false);
            _director.RegisterDeferredCommand(Open, arg => _ran.Add("open"), false);
            _director.Commands.Execute(recover, "");
            _director.Commands.Execute(Open, "NPC_BAO");
            _director.Tick();
            _director.Tick();
            Assert.That(_ran, Is.EqualTo(new[] { "recover" }), "a discarded request never runs, even one already due this Tick");
            Assert.That(_director.ReadyRequestCount, Is.Zero);
        }

        [Test]
        public void RequestRecordedByAHandler_RunsOnTheNextTick()
        {
            _director.RegisterDeferredCommand(Open, arg => _ran.Add("open " + arg), false);
            _director.RegisterDeferredCommand(Give, _ =>
            {
                _ran.Add("give");
                _director.Commands.Execute(Open, "NPC_BAO");
            }, true);
            _director.Commands.Execute(Give, "");
            _director.Tick();
            Assert.That(_ran, Is.EqualTo(new[] { "give" }));
            _director.Tick();
            Assert.That(_ran, Is.EqualTo(new[] { "give", "open NPC_BAO" }));
        }

        [Test]
        public void RegisterDeferredCommand_RejectsDuplicatesAndInvalid()
        {
            Assert.That(_director.RegisterDeferredCommand(Give, _ => { }, true), Is.True);
            LogAssert.Expect(LogType.Error, new Regex("invalid or duplicate"));
            Assert.That(_director.RegisterDeferredCommand(Give, _ => { }, true), Is.False);
            LogAssert.Expect(LogType.Error, new Regex("invalid or duplicate"));
            Assert.That(_director.RegisterDeferredCommand(default, _ => { }, true), Is.False);
            LogAssert.Expect(LogType.Error, new Regex("already registered"));
            Assert.That(_director.Commands.Register(Give, _ => { }), Is.False, "the deferred handler owns the ID in the registry");
        }

        [Test]
        public void ApprovedCommandAndEventIds()
        {
            Assert.That(new[] { CommandIds.BaoGiveSeat, CommandIds.BaoLeave, CommandIds.OpenInvestigate, CommandIds.ShowThought },
                Is.EqualTo(new[] { "BAO_GIVE_SEAT", "BAO_LEAVE", "OPEN_INVESTIGATE", "SHOW_THOUGHT" }));
            Assert.That(EventIds.BaoSeatRequest, Is.EqualTo("D1-E01"));
            Assert.That(EventIds.BaoTriggerStation, Is.EqualTo(1));
        }

        private sealed class FakeRunner : IDialogueRunner
        {
            public bool IsRunning { get; set; }

            public event Action<DialogueEndedArgs> DialogueEnded;

            public DialogueStartResult StartDialogue(DialogueId dialogue, DialogueContext context) => DialogueStartResult.Started;

            public void Abort() => End(DialogueEndReason.Aborted);

            public void End(DialogueEndReason reason)
            {
                IsRunning = false;
                DialogueEnded?.Invoke(new DialogueEndedArgs(new DialogueId("TEST_DIALOGUE"), default, reason));
            }
        }

        private sealed class FakeEvaluator : IConditionEvaluator
        {
            public bool Result { get; set; }

            public string Last { get; private set; }

            public bool Evaluate(string condition)
            {
                Last = condition;
                return Result;
            }
        }
    }
}
