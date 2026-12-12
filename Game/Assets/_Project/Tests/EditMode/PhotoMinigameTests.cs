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
    /// DL-507 / DL-514: Quỳnh Anh's photo mini game. Rules of the three shots (<see cref="PhotoFocusModel"/>, <see cref="PhotoTrackModel"/>,
    /// <see cref="PhotoAlignModel"/>, <see cref="PhotoShootSession"/>) and the flow through the real loader, runner and EventDirector: the
    /// click dialogue opens with a thought, the request starts the game after the dialogue ends, the result sets the flags and picks the
    /// matching reply, three sharp shots end with the selfie, and the game can be played again (user 2026-12-11).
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
        private MeritLedger _merit;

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
            _merit = new MeritLedger(tuning.Merit);
            _runner = new DialogueRunner(library, _gameState, _view, _story, new ConditionEvaluator(_story),
                _merit, _director.Commands);
            _director.BindDialogueRunner(_runner);
            _photoView = new FakePhotoView();
            _flow = new PhotoMinigameFlow(_director, _runner, _story, _gameState, _photoView, () => 1, _merit);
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
            Assert.That(_view.Lines[0].Text, Is.EqualTo("(Cô gái nhỏ nhắn cầm máy ảnh hồng.)"));
            Assert.That(_view.Choices.Last(), Is.EqualTo(new[] { "Bạn đang chụp hình à", "Investigate", "Chào bạn..." }));
            Assert.That(_runner.RequestLeave(), Is.True, "a click outside leaves");
        }

        [TestCase(0, "Ơ... tấm nào cũng nhòe hết trơn vậy nè.")]
        [TestCase(1, "Quaoo, có một tấm đẹp quá nè")]
        [TestCase(2, "Trời, hầu như tấm nào cũng đẹp hết luôn")]
        [TestCase(3, "...")]
        public void Request_StartsTheGameAfterTheDialogue_ThenTheReplyMatchesTheSharpShots(int sharp, string firstReply)
        {
            Start();
            Choose("Bạn đang chụp hình à");
            AdvanceToChoices();
            Assert.That(_view.Lines.Last().Speaker, Is.EqualTo("Quỳnh Anh"));
            Assert.That(_view.Lines.Last().Text, Is.EqualTo("Đúng rùi, mình thích cảnh trên tàu lắm, mà mình tự chụp cứ bị nhòe quài à."));
            Choose(Accept);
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
            Assert.That(_photoView.SelfieShown, Is.EqualTo(sharp == 3), "the selfie only after three sharp shots");
            if (sharp == 3)
            {
                Assert.That(_gameState.CurrentMode, Is.EqualTo(GameMode.Cutscene), "input stays locked while the selfie is open");
                _photoView.CloseSelfie();
                Assert.That(_flow.IsShowingSelfie, Is.False);
            }

            Assert.That(_gameState.CurrentMode, Is.EqualTo(GameMode.Gameplay));
        }

        [Test]
        public void ThreeSharpShots_PlayTheUsersLines_ThenTheSelfie()
        {
            Start();
            Choose("Bạn đang chụp hình à");
            AdvanceToChoices();
            Choose(Accept);
            AdvanceToEnd();
            _director.Tick();
            int linesBefore = _view.Lines.Count;
            _photoView.Finish(3);
            Assert.That(_photoView.SelfieShown, Is.False, "the selfie waits for the end of the dialogue");
            AdvanceToChoices();

            var lines = _view.Lines.Skip(linesBefore).Select(l => l.Speaker + ": " + l.Text).ToList();
            Assert.That(lines, Is.EqualTo(new[]
            {
                "Quỳnh Anh: ...",
                "NVC: Sao vậy bộ bạn không thích hả?",
                "Quỳnh Anh: ...",
                "NVC: Thôi bạn đừng buồn mà, có gì mình chụp lại cho",
                "Quỳnh Anh: QUAOOOO, trời ơi tấm nào cũng đẹp hết luôn, bộ bạn là thợ chụp ảnh hả",
                "NVC: Thì mình đã nói rồi mà",
                "Quỳnh Anh: Bạn chụp với mình một tấm hình nha, để mình đăng locket.",
            }));
            Assert.That(_runner.IsRunning, Is.False);
            Assert.That(_photoView.SelfieShown, Is.True);
            _photoView.CloseSelfie();
        }

        [TestCase(1, "Quaoo, có một tấm đẹp quá nè", "Mình thích tấm này lắm, cảm ơn bạn nhiều nha")]
        [TestCase(2, "Trời, hầu như tấm nào cũng đẹp hết luôn", "Bạn giỏi quá à, mình cảm ơn bạn nhiều nha")]
        public void OneOrTwoSharpShots_PlayTheUsersLines(int sharp, string first, string second)
        {
            Start();
            Choose("Bạn đang chụp hình à");
            AdvanceToChoices();
            Choose(Accept);
            AdvanceToEnd();
            _director.Tick();
            int linesBefore = _view.Lines.Count;
            _photoView.Finish(sharp);
            AdvanceToChoices();
            Assert.That(_view.Lines.Skip(linesBefore).Select(l => l.Text), Is.EqualTo(new[] { first, second }));
            Assert.That(_photoView.SelfieShown, Is.False);
        }

        [Test]
        public void Accepting_ThePlayerSaysTheChoiceLine()
        {
            Start();
            Choose("Bạn đang chụp hình à");
            AdvanceToChoices();
            Assert.That(_view.Choices.Last(), Is.EqualTo(new[] { Accept, "Cố lên nhé", "Investigate" }));
            int linesBefore = _view.Lines.Count;
            Choose(Accept);
            AdvanceToEnd();
            // DL-516: the option reads "Để mình giúp", the spoken line stays the long one.
            Assert.That(_view.Lines.Skip(linesBefore).Select(l => l.Speaker + ": " + l.Text),
                Is.EqualTo(new[] { "NVC: Mình chụp cho, mình hay được khen là thợ chụp đại tài đấy" }));
        }

        [Test]
        public void Session_PlaysFocusThenTrackThenAlign()
        {
            var session = new PhotoShootSession(3);
            Assert.That(session.CurrentKind, Is.EqualTo(PhotoShotKind.Focus));
            Assert.That(session.CanShoot, Is.True);
            session.TakeShot();
            Assert.That(session.CurrentKind, Is.EqualTo(PhotoShotKind.Track));
            Assert.That(session.CanShoot, Is.False, "shot 2 ends by itself");
            Assert.That(session.TakeShot(), Is.False);
            Assert.That(session.ShotsTaken, Is.EqualTo(1));

            bool ended = false;
            for (int i = 0; i < 2000 && !ended; i++)
            {
                ended = session.Advance(0.01f, Vector2.zero, out _);
            }

            Assert.That(ended, Is.True, "shot 2 ends at the latest when the time runs out");
            Assert.That(session.CurrentKind, Is.EqualTo(PhotoShotKind.Align));
            Assert.That(session.CanShoot, Is.True);
            session.TakeShot();
            Assert.That(session.IsFinished, Is.True);
            Assert.That(session.ShotsTaken, Is.EqualTo(3));
            Assert.That(session.TakeShot(), Is.False, "no fourth shot");
        }

        [Test]
        public void Track_FillsWhileTheIconIsInTheFrame_AndIsSharpWhenFull()
        {
            var track = new PhotoTrackModel(5);
            for (int i = 0; i < 2000 && !track.IsDone; i++)
            {
                // A careful player: hold while the icon is above the frame (allowing for the frame's own speed).
                bool hold = track.IconY - track.FrameY - 0.15f * track.FrameVelocity > 0f;
                track.Advance(0.01f, hold);
                Assert.That(track.IconY, Is.InRange(-1f, 1f));
            }

            Assert.That(track.IsDone && track.IsSharp, Is.True);
            Assert.That(track.Time, Is.LessThan(track.TimeLimit));
        }

        [Test]
        public void Track_TimesOutBlurry_WhenTheIconNeverEntersTheFrame()
        {
            // Icon almost still; the frame is sent to the far edge (held up if she is low, released if she is high).
            var track = new PhotoTrackModel(5, timeLimit: 3f, iconSpeed: 0.01f);
            for (int i = 0; i < 2000 && !track.IsDone; i++)
            {
                track.Advance(0.01f, track.IconY < 0f);
            }

            Assert.That(track.IsDone, Is.True);
            Assert.That(track.IsSharp, Is.False, "the bar was not full when the time ran out");
            Assert.That(track.Time, Is.GreaterThanOrEqualTo(track.TimeLimit));
        }

        [Test]
        public void Track_OneButton_HoldRises_ReleaseFalls()
        {
            // DL-515 (user, 2026-11-26): one button to go up; not pressed, the frame falls.
            var track = new PhotoTrackModel(5);
            for (int i = 0; i < 30; i++)
            {
                track.Advance(0.01f, true);
            }

            Assert.That(track.FrameY, Is.GreaterThan(0f), "held: it rises");
            Assert.That(track.FrameVelocity, Is.GreaterThan(0f));
            float top = track.FrameY;
            for (int i = 0; i < 200; i++)
            {
                track.Advance(0.01f, false);
            }

            Assert.That(track.FrameY, Is.LessThan(top), "released: it falls");
            Assert.That(track.FrameVelocity, Is.LessThanOrEqualTo(0f));
            for (int i = 0; i < 300 && !track.IsDone; i++)
            {
                track.Advance(0.01f, false);
            }

            Assert.That(track.FrameY, Is.GreaterThanOrEqualTo(-1f), "it stops at the bottom edge");
        }

        [Test]
        public void DebugReset_ClearsTheResult_SoTheRequestStartsTheGameAgain()
        {
            // DL-515: the dev panel's "Reset chụp ảnh".
            Start();
            Choose("Bạn đang chụp hình à");
            AdvanceToChoices();
            Choose(Accept);
            AdvanceToEnd();
            _director.Tick();
            _photoView.Finish(3);
            AdvanceToEnd();
            Assert.That(_flow.IsShowingSelfie, Is.True);

            _flow.ResetForDebug();
            Assert.That(_flow.IsShowingSelfie, Is.False);
            Assert.That(_gameState.CurrentMode, Is.EqualTo(GameMode.Gameplay));
            Assert.That(_story.Get(StoryFlags.PhotoDone) || _story.Get(StoryFlags.PhotoSharp3), Is.False);

            _photoView.Model = null;
            Start();
            Choose("Bạn đang chụp hình à");
            AdvanceToChoices();
            Choose(Accept);
            AdvanceToEnd();
            _director.Tick();
            Assert.That(_photoView.Model, Is.Not.Null, "the request starts the game again after a reset");
            _photoView.Finish(1);
            AdvanceToEnd();
            Assert.That(_story.Get(StoryFlags.PhotoSharp1), Is.True);

            _flow.ResetForDebug();
            Assert.That(_flow.StartForDebug(), Is.True, "the dev panel can also start it directly");
            Assert.That(_flow.StartForDebug(), Is.False, "not twice at once");
        }

        [Test]
        public void Align_ReticleFollowsTheMouse_WithASmallLag()
        {
            // DL-516: shot 3 is played with the mouse.
            var align = new PhotoAlignModel(9);
            Assert.That(align.IsAligned, Is.False, "the player's circle starts away from the target");

            var aim = new Vector2(0.3f, 0.2f);
            Vector2 start = align.Reticle;
            align.Advance(0.01f, aim);
            Assert.That(Vector2.Distance(align.Reticle, aim), Is.LessThan(Vector2.Distance(start, aim)), "it moves towards the mouse");
            Assert.That(align.Reticle, Is.Not.EqualTo(aim), "not instantly");
            for (int i = 0; i < 100; i++)
            {
                align.Advance(0.01f, aim);
            }

            Assert.That(Vector2.Distance(align.Reticle, aim), Is.LessThan(0.01f), "it catches up");
            align.Advance(0.01f, new Vector2(5f, -5f));
            Assert.That(align.Reticle.x, Is.InRange(-1f, 1f));
            Assert.That(align.Reticle.y, Is.InRange(-1f, 1f));
        }

        [Test]
        public void Align_TargetWanders_InsideTheBox_AndChangesDirection()
        {
            // DL-516: the focus point moves less predictably than a plain sway.
            var align = new PhotoAlignModel(4);
            Vector2 previous = align.Target;
            Vector2 lastStep = Vector2.zero;
            int turns = 0;
            for (int i = 0; i < 1000; i++)
            {
                align.Advance(0.01f, Vector2.zero);
                Assert.That(Mathf.Abs(align.Target.x), Is.LessThanOrEqualTo(0.9f));
                Assert.That(Mathf.Abs(align.Target.y), Is.LessThanOrEqualTo(0.7f));
                if (i % 50 == 49)
                {
                    Vector2 step = align.Target - previous;
                    if (lastStep != Vector2.zero && Vector2.Angle(step, lastStep) > 45f)
                    {
                        turns++;
                    }

                    lastStep = step;
                    previous = align.Target;
                }
            }

            Assert.That(turns, Is.GreaterThanOrEqualTo(3), "it changes direction several times in 10 s");
            var same = new PhotoAlignModel(4);
            for (int i = 0; i < 1000; i++)
            {
                same.Advance(0.01f, Vector2.zero);
            }

            Assert.That(same.Target, Is.EqualTo(align.Target), "same seed, same steps: same path");
        }

        [Test]
        public void Align_SharpWhenTheCentresMatch()
        {
            var align = new PhotoAlignModel(11);
            // A player who keeps the mouse on the target.
            for (int i = 0; i < 5000 && !align.IsAligned; i++)
            {
                align.Advance(0.01f, align.Target);
            }

            Assert.That(align.IsAligned, Is.True, "a careful player can line the circles up");
        }

        [Test]
        public void AfterTheGame_TheRequestIsGone_ButTheGameCanBePlayedAgain()
        {
            // User 2026-12-11: replayable through "Để mình chụp thêm cho"; each game replaces the previous result.
            Start();
            Choose("Bạn đang chụp hình à");
            AdvanceToChoices();
            Choose(Accept);
            AdvanceToEnd();
            _director.Tick();
            _photoView.Finish(2);
            AdvanceToEnd();
            Assert.That(_story.Get(StoryFlags.PhotoSharp2), Is.True);

            Start();
            Assert.That(_view.Lines.Last().Text, Is.EqualTo("(Cô gái nhờ mình chụp ảnh lúc nãy.)"));
            Assert.That(_view.Choices.Last().Contains("Bạn đang chụp hình à"), Is.False, "the first request is not offered again");

            _photoView.Model = null;
            Choose("Để mình chụp thêm cho");
            AdvanceToEnd();
            _director.Tick();
            Assert.That(_photoView.Model, Is.Not.Null, "the game starts again");
            _photoView.Finish(1);
            AdvanceToEnd();
            Assert.That(_story.Get(StoryFlags.PhotoSharp1), Is.True);
            Assert.That(_story.Get(StoryFlags.PhotoSharp2), Is.False, "the previous result is replaced");
        }

        [Test]
        public void Merit_OneSharpShotIsEnough_AndAReplayNeverAddsMore()
        {
            // User 2026-12-12: one good photo earns Merit at once (+1 PROPOSED); the ledger awards it once per run.
            int value = AssetDatabase.LoadAssetAtPath<TuningConfig>("Assets/_Project/Data/TuningConfig.asset")
                .Merit.Awards.Single(a => a.Award == MeritAwards.PhotoSharp).Value;
            Assert.That(value, Is.GreaterThan(0));

            Start();
            Choose("Bạn đang chụp hình à");
            AdvanceToChoices();
            Choose(Accept);
            AdvanceToEnd();
            _director.Tick();
            _photoView.Finish(0);
            Assert.That(_merit.DailyMerit, Is.EqualTo(0), "no sharp shot, no Merit");
            AdvanceToEnd();

            Start();
            _photoView.Model = null;
            Choose("Để mình chụp thêm cho");
            AdvanceToEnd();
            _director.Tick();
            _photoView.Finish(1);
            Assert.That(_merit.DailyMerit, Is.EqualTo(value), "awarded when the game ends, before her reply");
            AdvanceToEnd();

            Start();
            _photoView.Model = null;
            Choose("Để mình chụp thêm cho");
            AdvanceToEnd();
            _director.Tick();
            _photoView.Finish(3);
            AdvanceToEnd();
            _photoView.CloseSelfie();
            Assert.That(_merit.DailyMerit, Is.EqualTo(value), "a replay adds nothing");
        }

        [Test]
        public void Declining_DoesNotStartTheGame()
        {
            Start();
            Choose("Bạn đang chụp hình à");
            AdvanceToChoices();
            int linesBefore = _view.Lines.Count;
            Choose("Cố lên nhé");
            AdvanceToEnd();
            Assert.That(_view.Lines.Skip(linesBefore).Select(l => l.Speaker + ": " + l.Text),
                Is.EqualTo(new[] { "NVC: Vậy à, vậy bạn cố lên nhé ^^", "Quỳnh Anh: ...", "NVC: ...", "Quỳnh Anh: ...Ờm, mình cảm ơn nhé" }));
            _director.Tick();
            Assert.That(_photoView.Model, Is.Null);
            Assert.That(_story.Get(StoryFlags.PhotoDone), Is.False);
        }

        private const string Accept = "Để mình giúp";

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
            private Action _selfieClosed;

            public PhotoShootSession Model { get; set; }

            public bool SelfieShown { get; private set; }

            public void Play(PhotoShootSession session, Action<int> finished)
            {
                Model = session;
                _finished = finished;
            }

            public void ShowSelfie(Action closed)
            {
                SelfieShown = true;
                _selfieClosed = closed;
            }

            public void Stop() => Model = null;

            public void Finish(int sharp) => _finished?.Invoke(sharp);

            public void CloseSelfie()
            {
                Action closed = _selfieClosed;
                _selfieClosed = null;
                closed?.Invoke();
            }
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
