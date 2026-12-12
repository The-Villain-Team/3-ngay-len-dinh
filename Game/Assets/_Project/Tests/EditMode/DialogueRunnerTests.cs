using System;
using System.Collections.Generic;
using System.Linq;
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
    /// P1-25 Dialogue Runner against a stub view (roadmap: build P1-25 against a stub view). Real GameState/InputLock, StoryState,
    /// ConditionEvaluator and MeritLedger; test-only award values and a fake command registry. Placeholder dialogue text only.
    /// </summary>
    public sealed class DialogueRunnerTests
    {
        private static readonly MeritAwardId TestAward = new MeritAwardId("TEST_AWARD");
        private static readonly DialogueContext Context = new DialogueContext(new NpcId("TEST_NPC"), DialogueStartSource.PlayerInteraction);

        private const string LinearJson = @"{ 'dialogueId': 'TEST_LINEAR', 'nodes': [
            { 'id': 'a', 'speaker': 'Người A', 'text': 'Câu 1…', 'next': 'b' },
            { 'id': 'b', 'speaker': 'Người B', 'text': 'Câu 2...', 'next': 'c' },
            { 'id': 'c', 'speaker': 'Người A', 'text': 'Câu 3' } ] }";

        private const string ChoiceJson = @"{ 'dialogueId': 'TEST_CHOICE', 'nodes': [
            { 'id': 'q', 'speaker': 'A', 'text': 'Question', 'choices': [
              { 'text': 'Always', 'next': 'after', 'effects': [
                { 'type': 'SetFlag', 'flag': 'D1_BAO_SEAT_GIVEN', 'value': 'true' },
                { 'type': 'AwardMerit', 'awardId': 'TEST_AWARD' },
                { 'type': 'Command', 'command': 'TEST_CMD', 'args': 'arg' } ] },
              { 'text': 'Only after watch found', 'condition': 'D1_BAO_WATCH_FOUND', 'effects': [
                { 'type': 'SetFlag', 'flag': 'D1_BAO_EXPOSED', 'value': 'true' } ] },
              { 'text': 'Only before watch found', 'condition': '!D1_BAO_WATCH_FOUND', 'effects': [
                { 'type': 'SetFlag', 'flag': 'D1_BAO_SEAT_REFUSED', 'value': 'true' } ] } ] },
            { 'id': 'after', 'speaker': 'A', 'text': 'After' } ] }";

        private const string AllHiddenJson = @"{ 'dialogueId': 'TEST_HIDDEN', 'nodes': [
            { 'id': 'q', 'speaker': 'A', 'text': 'Question', 'choices': [
              { 'text': 'Hidden', 'condition': 'D1_KHANH_CONNECTED' } ] } ] }";

        private const string LeaveJson = @"{ 'dialogueId': 'TEST_LEAVE', 'nodes': [
            { 'id': 'menu', 'speaker': 'A', 'text': 'Menu', 'clickOutsideToLeave': true, 'choices': [
              { 'text': 'Topic', 'next': 'line' } ] },
            { 'id': 'line', 'speaker': 'A', 'text': 'Line', 'next': 'locked' },
            { 'id': 'locked', 'speaker': 'A', 'text': 'Locked', 'choices': [
              { 'text': 'Back', 'next': 'menu' } ] } ] }";

        private InputLock _inputLock;
        private GameState _gameState;
        private StoryState _storyState;
        private MeritLedger _merit;
        private FakeCommandRegistry _commands;
        private StubDialogueView _view;
        private DialogueRunner _runner;
        private List<DialogueEndedArgs> _ended;
        private readonly List<TextAsset> _assets = new List<TextAsset>();

        [SetUp]
        public void SetUp()
        {
            _inputLock = new InputLock();
            _gameState = new GameState(_inputLock);
            _storyState = new StoryState();
            _merit = new MeritLedger(new[] { new MeritAwardDefinition(TestAward, 2) });
            _commands = new FakeCommandRegistry();
            _view = new StubDialogueView();

            var loader = new DialogueLoader(StoryFlags.CreatePrototype1Catalog(), new[] { new MeritAwardDefinition(TestAward, 2) });
            DialogueLibrary library = DialogueLibrary.Build(loader,
                new[] { Asset("Linear", LinearJson), Asset("Choice", ChoiceJson), Asset("Hidden", AllHiddenJson), Asset("Leave", LeaveJson) },
                out IReadOnlyList<DialogueIssue> issues);
            Assert.That(issues.Where(i => i.IsError), Is.Empty, string.Join("\n", issues));

            _runner = new DialogueRunner(library, _gameState, _view, _storyState, new ConditionEvaluator(_storyState), _merit, _commands);
            _ended = new List<DialogueEndedArgs>();
            _runner.DialogueEnded += _ended.Add;
        }

        [TearDown]
        public void TearDown()
        {
            _runner.Dispose();
            foreach (TextAsset asset in _assets)
            {
                UnityEngine.Object.DestroyImmediate(asset);
            }

            _assets.Clear();
        }

        // ---------- Start ----------

        [Test]
        public void Start_ShowsFirstLine_EntersDialogueMode_AndLocksInput()
        {
            Assert.That(_runner.StartDialogue(Linear, Context), Is.EqualTo(DialogueStartResult.Started));

            Assert.That(_runner.IsRunning, Is.True);
            Assert.That(_view.Lines.Single(), Is.EqualTo(("Người A", "Câu 1…")));
            Assert.That(_view.ChoiceCalls, Is.Empty);
            Assert.That(_gameState.CurrentMode, Is.EqualTo(GameMode.Dialogue));
            Assert.That(_inputLock.IsLockedBy(InputLockReason.Dialogue), Is.True);
        }

        [Test]
        public void SecondStart_WhileRunning_IsRejected_AndChangesNothing()
        {
            _runner.StartDialogue(Linear, Context);

            Assert.That(_runner.StartDialogue(Choice, Context), Is.EqualTo(DialogueStartResult.RejectedAlreadyRunning));

            Assert.That(_runner.CurrentDialogueId, Is.EqualTo(Linear));
            Assert.That(_view.Lines.Count, Is.EqualTo(1));
            Assert.That(_gameState.ActiveModeCount, Is.EqualTo(1));
        }

        [Test]
        public void UnknownDialogue_IsRejected_AndModeIsUnchanged()
        {
            LogAssert.Expect(LogType.Warning, new Regex("Unknown dialogue 'TEST_MISSING'"));

            Assert.That(_runner.StartDialogue(new DialogueId("TEST_MISSING"), Context), Is.EqualTo(DialogueStartResult.RejectedUnknownDialogue));

            Assert.That(_runner.IsRunning, Is.False);
            Assert.That(_gameState.CurrentMode, Is.EqualTo(GameMode.Gameplay));
            Assert.That(_inputLock.IsLocked, Is.False);
            Assert.That(_view.Lines, Is.Empty);
        }

        // ---------- Advance ----------

        [Test]
        public void Advance_RunsSeveralNodesInOrder_OnlyOnRequest()
        {
            _runner.StartDialogue(Linear, Context);
            Assert.That(_view.Lines.Count, Is.EqualTo(1), "No auto-advance.");

            _view.RaiseAdvance();
            _view.RaiseAdvance();

            Assert.That(_view.Lines.Select(l => l.Text), Is.EqualTo(new[] { "Câu 1…", "Câu 2...", "Câu 3" }));
            Assert.That(_runner.IsRunning, Is.True);
        }

        [Test]
        public void AdvancingTheLastNode_Ends_RestoresGameplay_AndReleasesTheLock()
        {
            _runner.StartDialogue(Linear, Context);
            _view.RaiseAdvance();
            _view.RaiseAdvance();
            _view.RaiseAdvance();

            Assert.That(_runner.IsRunning, Is.False);
            Assert.That(_view.HideCount, Is.EqualTo(1));
            Assert.That(_gameState.CurrentMode, Is.EqualTo(GameMode.Gameplay));
            Assert.That(_inputLock.IsLocked, Is.False);
            DialogueEndedArgs ended = _ended.Single();
            Assert.That(ended.Dialogue, Is.EqualTo(Linear));
            Assert.That(ended.Context.Npc, Is.EqualTo(new NpcId("TEST_NPC")));
            Assert.That(ended.Reason, Is.EqualTo(DialogueEndReason.Completed));
        }

        [Test]
        public void Advance_IsIgnoredWhileChoicesAreShown()
        {
            _runner.StartDialogue(Choice, Context);

            _view.RaiseAdvance();

            Assert.That(_view.Lines.Count, Is.EqualTo(1));
            Assert.That(_runner.CurrentNode.Id, Is.EqualTo("q"));
        }

        // ---------- Choices ----------

        [Test]
        public void Choices_AreFilteredByCondition()
        {
            _runner.StartDialogue(Choice, Context);

            Assert.That(_view.ChoiceCalls.Single(), Is.EqualTo(new[] { "Always", "Only before watch found" }));
        }

        [Test]
        public void Choices_FollowTheCurrentStoryState()
        {
            _storyState.Set(StoryFlags.BaoWatchFound, true);

            _runner.StartDialogue(Choice, Context);

            Assert.That(_view.ChoiceCalls.Single(), Is.EqualTo(new[] { "Always", "Only after watch found" }));
        }

        [Test]
        public void Choose_RunsOnlyThatChoicesEffects_ThenContinues()
        {
            _runner.StartDialogue(Choice, Context);
            Assert.That(_storyState.Get(StoryFlags.BaoSeatGiven), Is.False, "Effects never run before a choice.");
            Assert.That(_merit.DailyMerit, Is.Zero);
            Assert.That(_commands.Executed, Is.Empty);

            _view.RaiseChoice(0);

            Assert.That(_storyState.Get(StoryFlags.BaoSeatGiven), Is.True);
            Assert.That(_storyState.Get(StoryFlags.BaoSeatRefused), Is.False, "Effects of other choices do not run.");
            Assert.That(_merit.HasAwarded(TestAward), Is.True);
            Assert.That(_commands.Executed, Is.EqualTo(new[] { "TEST_CMD(arg)" }));
            Assert.That(_view.Lines.Last().Text, Is.EqualTo("After"));
            Assert.That(_runner.IsRunning, Is.True);
        }

        [Test]
        public void ChoiceWithoutNext_RunsEffects_AndEnds()
        {
            _runner.StartDialogue(Choice, Context);

            _view.RaiseChoice(1); // "Only before watch found"

            Assert.That(_storyState.Get(StoryFlags.BaoSeatRefused), Is.True);
            Assert.That(_runner.IsRunning, Is.False);
            Assert.That(_ended.Single().Reason, Is.EqualTo(DialogueEndReason.Completed));
            Assert.That(_inputLock.IsLocked, Is.False);
        }

        [TestCase(-1)]
        [TestCase(2)]
        [TestCase(99)]
        public void InvalidChoiceIndex_IsIgnored(int index)
        {
            _runner.StartDialogue(Choice, Context);

            _view.RaiseChoice(index);

            Assert.That(_runner.IsRunning, Is.True);
            Assert.That(_runner.CurrentNode.Id, Is.EqualTo("q"));
            Assert.That(_storyState.Get(StoryFlags.BaoSeatGiven), Is.False);
        }

        [Test]
        public void SecondClickOnTheSameChoiceList_DoesNotRunEffectsTwice()
        {
            _runner.StartDialogue(Choice, Context);

            _view.RaiseChoice(0);
            _view.RaiseChoice(0);

            Assert.That(_commands.Executed.Count, Is.EqualTo(1));
            Assert.That(_merit.Breakdown.Count, Is.EqualTo(1));
        }

        [Test]
        public void AllChoicesHidden_NodeActsAsLastNode()
        {
            LogAssert.Expect(LogType.Warning, new Regex("every choice is hidden"));
            _runner.StartDialogue(new DialogueId("TEST_HIDDEN"), Context);

            Assert.That(_view.ChoiceCalls, Is.Empty);
            _view.RaiseAdvance();

            Assert.That(_runner.IsRunning, Is.False);
            Assert.That(_inputLock.IsLocked, Is.False);
        }

        [Test]
        public void AllChoicesFilteredOut_NoWarning_NodeActsAsLastNode()
        {
            // A cameo whose only choice is Investigate, before the Investigate unlock: the node is just a thought, no warning.
            var warnings = new List<string>();
            void Capture(string message, string stack, LogType type)
            {
                if (type == LogType.Warning)
                {
                    warnings.Add(message);
                }
            }

            _runner.ChoiceFilter = _ => false;
            Application.logMessageReceived += Capture;
            try
            {
                _runner.StartDialogue(Choice, Context);
            }
            finally
            {
                Application.logMessageReceived -= Capture;
            }

            Assert.That(warnings, Is.Empty);
            Assert.That(_view.ChoiceCalls, Is.Empty);
            _view.RaiseAdvance();
            Assert.That(_runner.IsRunning, Is.False);
        }

        [Test]
        public void FailingEffects_AreLogged_AndTheDialogueContinues()
        {
            _commands.Throw = true;
            LogAssert.Expect(LogType.Exception, new Regex("command failure"));

            _runner.StartDialogue(Choice, Context);
            _view.RaiseChoice(0);

            Assert.That(_merit.HasAwarded(TestAward), Is.True, "Effects before and after the failing one still run.");
            Assert.That(_view.Lines.Last().Text, Is.EqualTo("After"));
        }

        [Test]
        public void CommandThatAbortsTheDialogue_StopsTheFlowCleanly()
        {
            _commands.OnExecute = () => _runner.Abort();

            _runner.StartDialogue(Choice, Context);
            _view.RaiseChoice(0);

            Assert.That(_runner.IsRunning, Is.False);
            Assert.That(_ended.Single().Reason, Is.EqualTo(DialogueEndReason.Aborted));
            Assert.That(_view.Lines.Count, Is.EqualTo(1), "The aborted dialogue does not continue to the next node.");
            Assert.That(_inputLock.IsLocked, Is.False);
        }

        // ---------- End / Abort ----------

        [Test]
        public void Abort_EndsWithoutEffects_AndRestoresState()
        {
            _runner.StartDialogue(Choice, Context);

            _runner.Abort();

            Assert.That(_runner.IsRunning, Is.False);
            Assert.That(_storyState.Get(StoryFlags.BaoSeatGiven), Is.False);
            Assert.That(_ended.Single().Reason, Is.EqualTo(DialogueEndReason.Aborted));
            Assert.That(_gameState.CurrentMode, Is.EqualTo(GameMode.Gameplay));
            Assert.That(_inputLock.IsLocked, Is.False);
        }

        [Test]
        public void Abort_WhenIdle_DoesNothing()
        {
            _runner.Abort();

            Assert.That(_ended, Is.Empty);
            Assert.That(_view.HideCount, Is.Zero);
        }

        [Test]
        public void ViewEventsAfterTheEnd_AreIgnored()
        {
            _runner.StartDialogue(Linear, Context);
            _runner.Abort();

            _view.RaiseAdvance();
            _view.RaiseChoice(0);

            Assert.That(_view.Lines.Count, Is.EqualTo(1));
            Assert.That(_ended.Count, Is.EqualTo(1));
        }

        [Test]
        public void Ending_RestoresThePreviousMode_NotGameplay()
        {
            GameModeHandle focus = _gameState.EnterMode(GameMode.FocusView, this);

            _runner.StartDialogue(Linear, Context);
            Assert.That(_gameState.CurrentMode, Is.EqualTo(GameMode.Dialogue));
            _runner.Abort();

            Assert.That(_gameState.CurrentMode, Is.EqualTo(GameMode.FocusView));
            Assert.That(_inputLock.IsLockedBy(InputLockReason.Dialogue), Is.False);
            Assert.That(_inputLock.IsLockedBy(InputLockReason.FocusView), Is.True);
            focus.Dispose();
        }

        [Test]
        public void Ending_KeepsOtherLocks_SuchAsStandingUp()
        {
            InputLockHandle standing = _inputLock.Acquire(InputLockReason.StandingUp, this);

            _runner.StartDialogue(Linear, Context);
            _runner.Abort();

            Assert.That(_inputLock.IsLockedBy(InputLockReason.StandingUp), Is.True);
            standing.Dispose();
            Assert.That(_inputLock.IsLocked, Is.False);
        }

        [Test]
        public void ANewDialogue_CanStartAfterTheFirstEnded()
        {
            _runner.StartDialogue(Linear, Context);
            _runner.Abort();

            Assert.That(_runner.StartDialogue(Choice, Context), Is.EqualTo(DialogueStartResult.Started));
            Assert.That(_gameState.ActiveModeCount, Is.EqualTo(1));
        }

        [Test]
        public void ViewThatThrowsOnHide_StillReleasesTheMode()
        {
            _runner.StartDialogue(Linear, Context);
            _view.ThrowOnHide = true;

            Assert.Throws<InvalidOperationException>(() => _runner.Abort());

            Assert.That(_runner.IsRunning, Is.False);
            Assert.That(_gameState.CurrentMode, Is.EqualTo(GameMode.Gameplay));
            Assert.That(_inputLock.IsLocked, Is.False);
        }

        [Test]
        public void Dispose_AbortsAndDetachesFromTheView()
        {
            _runner.StartDialogue(Linear, Context);

            _runner.Dispose();
            _view.RaiseAdvance();

            Assert.That(_runner.IsRunning, Is.False);
            Assert.That(_inputLock.IsLocked, Is.False);
            Assert.That(_view.Lines.Count, Is.EqualTo(1));
        }

        // ---------- Leave by a click outside (DL-506) ----------

        [Test]
        public void RequestLeave_EndsCompleted_OnlyWhileTheNodeAllowsIt()
        {
            var leaveId = new DialogueId("TEST_LEAVE");
            _runner.StartDialogue(leaveId, Context);
            _view.RaiseLeave();

            Assert.That(_runner.IsRunning, Is.False, "the menu node allows leaving");
            Assert.That(_ended.Single().Reason, Is.EqualTo(DialogueEndReason.Completed), "same as the old leave choice");
            Assert.That(_gameState.CurrentMode, Is.EqualTo(GameMode.Gameplay));

            _runner.StartDialogue(leaveId, Context);
            _view.RaiseChoice(0);
            Assert.That(_runner.RequestLeave(), Is.False, "a plain line is not a menu");
            _view.RaiseAdvance();
            Assert.That(_runner.RequestLeave(), Is.False, "this menu has no clickOutsideToLeave");
            Assert.That(_runner.IsRunning, Is.True);
            _view.RaiseChoice(0);
            Assert.That(_runner.RequestLeave(), Is.True);
            Assert.That(_runner.IsRunning, Is.False);

            Assert.That(_runner.RequestLeave(), Is.False, "nothing to leave when idle");
        }

        // ---------- Helpers ----------

        private static DialogueId Linear => new DialogueId("TEST_LINEAR");

        private static DialogueId Choice => new DialogueId("TEST_CHOICE");

        private TextAsset Asset(string name, string singleQuotedJson)
        {
            var asset = new TextAsset(singleQuotedJson.Replace('\'', '"')) { name = name };
            _assets.Add(asset);
            return asset;
        }

        private sealed class StubDialogueView : IDialogueView, IDialogueLeaveSource
        {
            public event Action AdvanceRequested;

            public event Action LeaveRequested;

            public event Action<int> ChoiceSelected;

            public List<(string Speaker, string Text)> Lines { get; } = new List<(string, string)>();

            public List<string[]> ChoiceCalls { get; } = new List<string[]>();

            public int HideCount { get; private set; }

            public bool ThrowOnHide { get; set; }

            public void ShowLine(string speaker, string text) => Lines.Add((speaker, text));

            public void ShowChoices(IReadOnlyList<string> choiceTexts) => ChoiceCalls.Add(choiceTexts.ToArray());

            public void Hide()
            {
                HideCount++;
                if (ThrowOnHide)
                {
                    throw new InvalidOperationException("view failure");
                }
            }

            public void RaiseAdvance() => AdvanceRequested?.Invoke();

            public void RaiseChoice(int index) => ChoiceSelected?.Invoke(index);

            public void RaiseLeave() => LeaveRequested?.Invoke();
        }

        private sealed class FakeCommandRegistry : ICommandRegistry
        {
            public List<string> Executed { get; } = new List<string>();

            public bool Throw { get; set; }

            public Action OnExecute { get; set; }

            public bool Register(CommandId command, Action<string> handler) => true;

            public bool Unregister(CommandId command, Action<string> handler) => true;

            public CommandResult Execute(CommandId command, string argument)
            {
                if (Throw)
                {
                    throw new InvalidOperationException("command failure");
                }

                Executed.Add($"{command}({argument})");
                OnExecute?.Invoke();
                return CommandResult.Executed;
            }
        }
    }
}
