using System;
using System.Collections.Generic;
using System.Linq;
using CongQuaExpress.Core;
using CongQuaExpress.Dialogue;
using CongQuaExpress.Systems;
using NUnit.Framework;
using UnityEngine;

namespace CongQuaExpress.Tests.EditMode
{
    /// <summary>
    /// P1-28 EventDirector with the real P1-25 <see cref="DialogueRunner"/> (not a fake runner): a transition command chosen in a dialogue
    /// is only recorded, runs on the Tick after <c>DialogueEnded</c> = <c>Completed</c> (DL-473) and is discarded on <c>Aborted</c>
    /// (DL-476). Placeholder dialogue text only.
    /// </summary>
    public sealed class EventDirectorDialogueRunnerTests
    {
        private static readonly DialogueId Dialogue = new DialogueId("TEST_DIRECTOR");
        private static readonly DialogueContext Context = new DialogueContext(new NpcId("TEST_NPC"), DialogueStartSource.EventDirector);

        private const string Json = @"{ 'dialogueId': 'TEST_DIRECTOR', 'nodes': [
            { 'id': 'q', 'speaker': 'A', 'text': 'Question', 'choices': [
              { 'text': 'Leave', 'next': 'after', 'effects': [ { 'type': 'Command', 'command': 'BAO_LEAVE', 'args': '' } ] } ] },
            { 'id': 'after', 'speaker': 'A', 'text': 'After' } ] }";

        private TextAsset _asset;
        private StubView _view;
        private EventDirector _director;
        private DialogueRunner _runner;
        private List<string> _ran;

        [SetUp]
        public void SetUp()
        {
            _asset = new TextAsset(Json.Replace('\'', '"')) { name = "TestDirector" };
            var awards = new MeritAwardDefinition[0];
            DialogueLibrary library = DialogueLibrary.Build(new DialogueLoader(StoryFlags.CreatePrototype1Catalog(), awards), new[] { _asset },
                out IReadOnlyList<DialogueIssue> issues);
            Assert.That(issues.Where(i => i.IsError), Is.Empty, string.Join("\n", issues));

            var storyState = new StoryState();
            _view = new StubView();
            _director = new EventDirector();
            _runner = new DialogueRunner(library, new GameState(new InputLock()), _view, storyState, new ConditionEvaluator(storyState),
                new MeritLedger(awards), _director.Commands);
            _director.BindDialogueRunner(_runner);
            _ran = new List<string>();
            _director.RegisterDeferredCommand(new CommandId(CommandIds.BaoLeave), _ => _ran.Add("leave"), true);
        }

        [TearDown]
        public void TearDown()
        {
            _runner.Dispose();
            _director.Dispose();
            UnityEngine.Object.DestroyImmediate(_asset);
        }

        [Test]
        public void ChosenCommand_RunsOnlyOnTheTickAfterTheDialogueCompleted()
        {
            Assert.That(_runner.StartDialogue(Dialogue, Context), Is.EqualTo(DialogueStartResult.Started));
            _view.RaiseChoice(0);
            Assert.That(_ran, Is.Empty, "never synchronously inside the choice");
            Assert.That(_director.PendingRequestCount, Is.EqualTo(1));

            _director.Tick();
            Assert.That(_ran, Is.Empty, "still waiting: the dialogue has not ended");

            _view.RaiseAdvance(); // last line → DialogueEnded(Completed)
            Assert.That(_runner.IsRunning, Is.False);
            Assert.That(_ran, Is.Empty, "not inside DialogueEnded either");

            _director.Tick();
            _director.Tick();
            Assert.That(_ran, Is.EqualTo(new[] { "leave" }));
        }

        [Test]
        public void ChosenCommand_IsDiscardedWhenTheDialogueIsAborted()
        {
            _runner.StartDialogue(Dialogue, Context);
            _view.RaiseChoice(0);
            _runner.Abort();

            _director.Tick();
            Assert.That(_ran, Is.Empty);
            Assert.That(_director.PendingRequestCount + _director.ReadyRequestCount, Is.Zero);
        }

        private sealed class StubView : IDialogueView
        {
            public event Action AdvanceRequested;

            public event Action<int> ChoiceSelected;

            public void ShowLine(string speaker, string text)
            {
            }

            public void ShowChoices(IReadOnlyList<string> choiceTexts)
            {
            }

            public void Hide()
            {
            }

            public void RaiseAdvance() => AdvanceRequested?.Invoke();

            public void RaiseChoice(int index) => ChoiceSelected?.Invoke(index);
        }
    }
}
