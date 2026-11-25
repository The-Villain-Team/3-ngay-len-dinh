using System;
using System.Collections.Generic;
using System.Linq;
using CongQuaExpress.Core;
using CongQuaExpress.Dialogue;
using CongQuaExpress.Systems;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace CongQuaExpress.Tests.EditMode
{
    /// <summary>
    /// DL-507: the long-haired girl's photo mini game. Focus rules (<see cref="PhotoFocusModel"/>) and the flow through the real loader,
    /// runner and EventDirector: the click dialogue opens with a thought, the request starts the game after the dialogue ends, the result
    /// sets the flags and picks the matching reply, and the game is played once per run.
    /// </summary>
    public sealed class PhotoMinigameTests
    {
        private StoryState _story;
        private GameState _gameState;
        private EventDirector _director;
        private DialogueRunner _runner;
        private RecordingView _view;
        private FakePhotoView _photoView;
        private PhotoMinigameFlow _flow;

        [SetUp]
        public void SetUp()
        {
            var tuning = AssetDatabase.LoadAssetAtPath<TuningConfig>("Assets/_Project/Data/TuningConfig.asset");
            _story = new StoryState();
            _gameState = new GameState(new InputLock());
            _director = new EventDirector(new ConditionEvaluator(_story));
            DialogueLibrary library = DialogueLibrary.Build(DialogueLoader.CreateDefault(tuning.Merit), new[]
            {
                AssetDatabase.LoadAssetAtPath<TextAsset>("Assets/_Project/Data/Dialogue/D1_PHOTO_GIRL.json"),
                AssetDatabase.LoadAssetAtPath<TextAsset>("Assets/_Project/Data/Dialogue/D1_PHOTO_GIRL_RESULT.json"),
            }, out IReadOnlyList<DialogueIssue> issues);
            Assert.That(issues, Is.Empty, string.Join("\n", issues));
            _view = new RecordingView();
            _runner = new DialogueRunner(library, _gameState, _view, _story, new ConditionEvaluator(_story),
                new MeritLedger(tuning.Merit), _director.Commands);
            _director.BindDialogueRunner(_runner);
            _photoView = new FakePhotoView();
            _flow = new PhotoMinigameFlow(_director, _runner, _story, _gameState, _photoView, () => 1);
        }

        [TearDown]
        public void TearDown()
        {
            _flow.Dispose();
            _runner.Dispose();
            _director.Dispose();
        }

        [Test]
        public void Model_BlurStaysInRange_AndIsSometimesSharpAndSometimesNot()
        {
            var model = new PhotoFocusModel(42);
            bool sawSharp = false, sawBlurry = false;
            for (int i = 0; i < 2000; i++)
            {
                model.Advance(0.01f);
                Assert.That(model.Blur, Is.InRange(0f, 1f));
                sawSharp |= model.IsSharp;
                sawBlurry |= model.Blur > 0.5f;
            }

            Assert.That(sawSharp && sawBlurry, Is.True, "the focus keeps changing within 20 s");
        }

        [Test]
        public void Model_CountsSharpShots_AndStopsAfterThree()
        {
            var model = new PhotoFocusModel(7);
            int expected = 0;
            for (int i = 0; i < 3; i++)
            {
                model.Advance(0.37f);
                bool sharp = model.IsSharp;
                Assert.That(model.TakeShot(), Is.EqualTo(sharp));
                expected += sharp ? 1 : 0;
            }

            Assert.That(model.IsFinished, Is.True);
            Assert.That(model.SharpShots, Is.EqualTo(expected));
            Assert.That(model.TakeShot(), Is.False, "no fourth shot");
            Assert.That(model.ShotsTaken, Is.EqualTo(3));
        }

        [Test]
        public void ClickDialogue_OpensWithAThought()
        {
            Start();
            Assert.That(_view.Lines[0].Speaker, Is.EqualTo("NVC (nghĩ)"));
            Assert.That(_view.Choices.Last(), Is.EqualTo(new[] { "Bạn cần mình chụp giúp không?", "Chào bạn..." }));
            Assert.That(_runner.RequestLeave(), Is.True, "a click outside leaves");
        }

        [TestCase(0, "Ơ... tấm nào cũng nhòe hết trơn vậy nè.")]
        [TestCase(1, "Để xem nào... có một tấm nét nè!")]
        [TestCase(2, "Wow, hai tấm nét căng luôn! Cậu chụp khéo ghê.")]
        [TestCase(3, "Trời ơi, cả ba tấm đều đẹp xuất sắc! Cậu làm thợ ảnh được luôn đó.")]
        public void Request_StartsTheGameAfterTheDialogue_ThenTheReplyMatchesTheSharpShots(int sharp, string firstReply)
        {
            Start();
            Choose("Bạn cần mình chụp giúp không?");
            AdvanceToChoices();
            Assert.That(_view.Lines.Last().Speaker, Is.EqualTo("Linh"), "she asks the player first, then the player answers");
            Choose("Được, để mình chụp");
            _director.Tick();
            Assert.That(_photoView.Model, Is.Null, "the game waits for the end of the dialogue");

            AdvanceToEnd();
            _director.Tick();
            Assert.That(_photoView.Model, Is.Not.Null, "the game started");
            Assert.That(_gameState.CurrentMode, Is.EqualTo(GameMode.Cutscene), "gameplay input is locked while shooting");

            int linesBefore = _view.Lines.Count;
            _photoView.Finish(sharp);
            Assert.That(_story.Get(StoryFlags.PhotoDone), Is.True);
            Assert.That(_story.Get(StoryFlags.PhotoSharp1), Is.EqualTo(sharp == 1));
            Assert.That(_story.Get(StoryFlags.PhotoSharp2), Is.EqualTo(sharp == 2));
            Assert.That(_story.Get(StoryFlags.PhotoSharp3), Is.EqualTo(sharp == 3));
            Assert.That(_runner.CurrentDialogueId, Is.EqualTo(PhotoMinigameFlow.ResultDialogue));
            Assert.That(_view.Lines[linesBefore].Text, Is.EqualTo(firstReply));
            AdvanceToEnd();
            Assert.That(_gameState.CurrentMode, Is.EqualTo(GameMode.Gameplay));
        }

        [Test]
        public void AfterTheGame_TheRequestIsGone_AndCannotRunAgain()
        {
            Start();
            Choose("Bạn cần mình chụp giúp không?");
            AdvanceToChoices();
            Choose("Được, để mình chụp");
            AdvanceToEnd();
            _director.Tick();
            _photoView.Finish(2);
            AdvanceToEnd();

            Start();
            Assert.That(_view.Lines.Last().Text, Is.EqualTo("(Cô gái tóc dài nhờ mình chụp ảnh lúc nãy.)"));
            Assert.That(_view.Choices.Last().Contains("Bạn cần mình chụp giúp không?"), Is.False, "played once per run (user)");
            Assert.That(_runner.RequestLeave(), Is.True);

            _photoView.Model = null;
            _director.Commands.Execute(new CommandId(CommandIds.StartPhotoMinigame), null);
            _director.Tick();
            Assert.That(_photoView.Model, Is.Null);
        }

        [Test]
        public void Declining_DoesNotStartTheGame()
        {
            Start();
            Choose("Bạn cần mình chụp giúp không?");
            AdvanceToChoices();
            Choose("Thôi, để lúc khác nhé");
            AdvanceToEnd();
            _director.Tick();
            Assert.That(_photoView.Model, Is.Null);
            Assert.That(_story.Get(StoryFlags.PhotoDone), Is.False);
        }

        private void Start()
        {
            Assert.That(_runner.StartDialogue(PhotoMinigameFlow.RequestDialogue,
                new DialogueContext(PhotoMinigameFlow.Girl, DialogueStartSource.PlayerInteraction)), Is.EqualTo(DialogueStartResult.Started));
        }

        private void Choose(string text)
        {
            string[] choices = _view.Choices.Last();
            int index = Array.IndexOf(choices, text);
            Assert.That(index, Is.GreaterThanOrEqualTo(0), $"'{text}' in [{string.Join(" | ", choices)}]");
            _view.RaiseChoice(index);
        }

        private void AdvanceToChoices()
        {
            for (int i = 0; i < 100 && _runner.IsRunning && !_view.AwaitingChoice; i++)
            {
                _view.RaiseAdvance();
            }
        }

        private void AdvanceToEnd()
        {
            AdvanceToChoices();
            Assert.That(_runner.IsRunning, Is.False, "the dialogue ends without another menu");
        }

        private sealed class FakePhotoView : IPhotoMinigameView
        {
            private Action<int> _finished;

            public PhotoFocusModel Model { get; set; }

            public void Play(PhotoFocusModel model, Action<int> finished)
            {
                Model = model;
                _finished = finished;
            }

            public void Stop() => Model = null;

            public void Finish(int sharp) => _finished?.Invoke(sharp);
        }

        private sealed class RecordingView : IDialogueView
        {
            public event Action AdvanceRequested;

            public event Action<int> ChoiceSelected;

            public List<(string Speaker, string Text)> Lines { get; } = new List<(string, string)>();

            public List<string[]> Choices { get; } = new List<string[]>();

            public bool AwaitingChoice { get; private set; }

            public void ShowLine(string speaker, string text)
            {
                Lines.Add((speaker, text));
                AwaitingChoice = false;
            }

            public void ShowChoices(IReadOnlyList<string> choiceTexts)
            {
                Choices.Add(choiceTexts.ToArray());
                AwaitingChoice = true;
            }

            public void Hide()
            {
            }

            public void RaiseAdvance() => AdvanceRequested?.Invoke();

            public void RaiseChoice(int index) => ChoiceSelected?.Invoke(index);
        }
    }
}
