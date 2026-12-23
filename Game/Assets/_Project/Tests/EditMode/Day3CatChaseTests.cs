using System;
using System.Collections.Generic;
using System.Linq;
using CongQuaExpress.Core;
using CongQuaExpress.Dialogue;
using CongQuaExpress.NPC;
using CongQuaExpress.Systems;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace CongQuaExpress.Tests.EditMode
{
    /// <summary>
    /// Day 3, Mướp the cat (user 2026-12-14): the old woman in car 3 asks for help, the player catches the cat in car 4 by playing red
    /// light / green light (walk while it looks away, freeze while it watches; a seen move = −1 heart and the cat runs farther; 3 hearts),
    /// every try costs a station, giving it back = +1 Merit.
    /// </summary>
    public sealed class Day3CatChaseTests
    {
        private const float Car4Left = 120f;
        private const float CatStart = 135f;
        private const float CatMax = 155f;
        private const float WalkSpeed = 1.5f;

        private StoryState _story;
        private GameState _gameState;
        private EventDirector _director;
        private TrainJourney _journey;
        private DialogueRunner _runner;
        private MeritLedger _merit;
        private RecordingView _view;
        private FakeHud _hud;
        private FakeStage _stage;
        private CatChaseFlow _flow;
        private float _playerX;

        [SetUp]
        public void SetUp()
        {
            var tuning = AssetDatabase.LoadAssetAtPath<TuningConfig>("Assets/_Project/Data/TuningConfig.asset");
            _playerX = 110f;
            _story = new StoryState();
            _gameState = new GameState(new InputLock());
            _director = new EventDirector(new ConditionEvaluator(_story));
            _journey = new TrainJourney();
            _journey.StationArrived += _director.NotifyStationArrived;
            _journey.RegisterSpendCommand(_director.Commands);
            TextAsset[] assets = new[] { "D3_CAT_GRANNY", "D3_CAT_RULES", "D3_CAT_CAUGHT", "D3_CAT_ESCAPED" }
                .Select(n => AssetDatabase.LoadAssetAtPath<TextAsset>($"Assets/_Project/Data/Dialogue/{n}.json")).ToArray();
            Assert.That(assets, Has.None.Null);
            DialogueLibrary library = DialogueLibrary.Build(DialogueLoader.CreateDefault(tuning.Merit), assets,
                out IReadOnlyList<DialogueIssue> issues);
            Assert.That(issues, Is.Empty, string.Join("\n", issues));
            _merit = new MeritLedger(tuning.Merit);
            _view = new RecordingView();
            _runner = new DialogueRunner(library, _gameState, _view, _story, new ConditionEvaluator(_story), _merit, _director.Commands);
            _director.BindDialogueRunner(_runner);
            _hud = new FakeHud();
            _stage = new FakeStage();
            _flow = new CatChaseFlow(_director, _runner, _story, _hud, _stage, () => _playerX,
                () => _gameState.CurrentMode == GameMode.Gameplay, Car4Left, CatStart, CatMax, () => 3);
        }

        [TearDown]
        public void TearDown()
        {
            _flow.Dispose();
            _runner.Dispose();
            _director.Dispose();
        }

        // ---------- Rules (model) ----------

        [Test]
        public void Game_WalkingOnlyOnGreen_ReachesTheCat_AndWins()
        {
            var game = new CatRedLightGame(1, CatStart, CatMax);
            float x = Car4Left + 1f;
            for (int i = 0; i < 2000 && !game.IsOver; i++)
            {
                if (game.Phase == CatLight.Green)
                {
                    x += WalkSpeed * 0.05f;
                }

                game.Tick(0.05f, x);
            }

            Assert.That(game.IsOver && game.Won, Is.True);
            Assert.That(game.Hearts, Is.EqualTo(CatRedLightGame.StartHearts));
            Assert.That(x, Is.GreaterThanOrEqualTo(CatStart - CatRedLightGame.CatchRange));
        }

        [Test]
        public void Game_StoppingWithinTheGrace_IsNotSeen()
        {
            var game = new CatRedLightGame(1, CatStart, CatMax);
            float x = Car4Left;
            RunUntil(game, ref x, CatLight.Red, walk: true);
            game.Tick(0.1f, x += 0.15f); // still finishing the step inside the grace time
            for (int i = 0; i < 10; i++)
            {
                game.Tick(0.1f, x);
            }

            Assert.That(game.Hearts, Is.EqualTo(CatRedLightGame.StartHearts));
        }

        [Test]
        public void Game_MovingOnRed_CostsAHeart_AndTheCatRunsFarther_ThreeTimesLoses()
        {
            var game = new CatRedLightGame(1, CatStart, CatMax);
            int spotted = 0;
            game.Spotted += () => spotted++;
            float x = Car4Left;
            float catBefore = game.CatX;
            RunUntil(game, ref x, CatLight.Red, walk: false);
            MoveDuringRed(game, ref x);
            Assert.That(spotted, Is.EqualTo(1));
            Assert.That(game.Hearts, Is.EqualTo(2));
            Assert.That(game.Phase, Is.EqualTo(CatLight.Fleeing));
            for (int i = 0; i < 20; i++)
            {
                game.Tick(0.05f, x);
            }

            Assert.That(game.CatX, Is.EqualTo(catBefore + CatRedLightGame.FleeDistance).Within(0.01f));
            Assert.That(game.Phase, Is.EqualTo(CatLight.Green));

            for (int round = 0; round < 2; round++)
            {
                RunUntil(game, ref x, CatLight.Red, walk: false);
                MoveDuringRed(game, ref x);
            }

            for (int i = 0; i < 40 && !game.IsOver; i++)
            {
                game.Tick(0.05f, x);
            }

            Assert.That(game.IsOver, Is.True);
            Assert.That(game.Won, Is.False);
            Assert.That(game.Hearts, Is.EqualTo(0));
            Assert.That(game.CatX, Is.LessThanOrEqualTo(CatMax), "the cat never runs out of the car");
        }

        [Test]
        public void Game_TheCatWarnsBeforeItWatches()
        {
            var game = new CatRedLightGame(5, CatStart, CatMax);
            var phases = new List<CatLight>();
            for (int i = 0; i < 400; i++)
            {
                game.Tick(0.05f, Car4Left);
                if (phases.Count == 0 || phases.Last() != game.Phase)
                {
                    phases.Add(game.Phase);
                }
            }

            for (int i = 0; i < phases.Count; i++)
            {
                if (phases[i] == CatLight.Red)
                {
                    Assert.That(phases[i - 1], Is.EqualTo(CatLight.Turning));
                }
            }

            Assert.That(phases, Has.Member(CatLight.Red));
        }

        // ---------- Flow ----------

        [Test]
        public void Roster_TheOldWomanAndTheCat_AreOnTheTrainOnDayThreeOnly()
        {
            Assert.That(DayRoster.IsVisibleAtStart(3, NpcIds.CatGranny), Is.True);
            Assert.That(DayRoster.IsVisibleAtStart(3, NpcIds.Cat), Is.True);
            Assert.That(new[] { 1, 2, 4 }.Any(d => DayRoster.IsVisibleAtStart(d, NpcIds.CatGranny) || DayRoster.IsVisibleAtStart(d, NpcIds.Cat)),
                Is.False);
        }

        [Test]
        public void Accepting_CostsAStation_AndTheGameStartsOnlyInsideCarFour()
        {
            Talk();
            Assert.That(_view.Lines.Last().Speaker, Is.EqualTo("Bà cụ"));
            Advance();
            Assert.That(_view.Choices.Last(), Is.EqualTo(new[] { "Để cháu bắt giúp bà", "Cháu đang bận chút ạ" }));
            Choose("Để cháu bắt giúp bà");
            Advance();
            Advance();
            Assert.That(_runner.IsRunning, Is.False);
            Tick(0.2f);
            Assert.That(_journey.CurrentStationIndex, Is.EqualTo(1), "every try costs a station");
            Assert.That(_flow.IsArmed, Is.True);
            Assert.That(_story.Get(StoryFlags.CatHelpAccepted), Is.True);

            Tick(2f);
            Assert.That(_flow.IsPlaying, Is.False, "still in car 3");
            Talk();
            Assert.That(_view.Lines.Last().Text, Does.StartWith("Mướp ở toa bên kia"));
            Advance();

            EnterCarFour();
            Assert.That(_flow.IsPlaying, Is.True);
            Assert.That(_hud.Shown, Is.True);
            Assert.That(_gameState.CurrentMode, Is.EqualTo(GameMode.Gameplay), "the player walks with the normal controls");
            Tick(0.1f);
            Assert.That(_stage.Framing, Is.True, "the camera keeps the cat in view");
        }

        [Test]
        public void Busy_NoStationNoGame()
        {
            Talk();
            Advance();
            Choose("Cháu đang bận chút ạ");
            Advance();
            Tick(0.5f);
            Assert.That(_journey.CurrentStationIndex, Is.EqualTo(0));
            Assert.That(_flow.IsArmed, Is.False);
        }

        [Test]
        public void Win_TheCatIsCaught_ThenGivingItBack_AwardsMeritOnce()
        {
            Accept();
            EnterCarFour();
            Assert.That(_flow.IsCarryingCat, Is.False);
            PlayToWin();
            Assert.That(_hud.LastResult, Is.True);
            Tick(CatChaseFlow.ResultSeconds + 0.2f);
            Assert.That(_story.Get(StoryFlags.CatCaught), Is.True);
            Assert.That(_flow.IsCarryingCat, Is.True);
            Assert.That(_stage.Hidden, Is.True, "the player carries it");
            Assert.That(_stage.Framing, Is.False, "the camera follows the player again");
            Assert.That(_hud.Shown, Is.False);
            Assert.That(_view.Lines.Last(), Is.EqualTo(("NVC", "Bắt được rồi nhé, Mướp! Về với bà thôi.")));
            Advance();
            Advance();

            int before = _merit.DailyMerit;
            Talk();
            Choose("Trả mèo cho bà");
            Assert.That(_flow.IsCarryingCat, Is.True, "keep Mướp visible until the basket appears");
            Advance();
            Advance();
            Tick(0.2f);
            Assert.That(_merit.DailyMerit - before, Is.EqualTo(1));
            Assert.That(_story.Get(StoryFlags.CatReturned), Is.True);
            Assert.That(_stage.WithGranny, Is.True);
            Assert.That(_flow.IsCarryingCat, Is.False);

            Talk();
            Assert.That(_view.Lines.Last().Text, Does.StartWith("Mướp ngủ ngoan"));
            Assert.That(_view.LastWasChoice, Is.False, "nothing more to give");
        }

        [Test]
        public void LeavingCarFour_TheCatRunsOff_AndARetryCostsAnotherStation()
        {
            Accept();
            EnterCarFour();
            _playerX = Car4Left - 2f;
            Tick(0.1f);
            Assert.That(_hud.LastResult, Is.False);
            Tick(CatChaseFlow.ResultSeconds + 0.2f);
            Assert.That(_story.Get(StoryFlags.CatEscaped), Is.True);
            Assert.That(_flow.IsPlaying, Is.False);
            Assert.That(_view.Lines.Last().Text, Does.StartWith("Nó thấy mình rồi"));
            Advance();
            Advance();

            Talk();
            Assert.That(_view.Choices.Last(), Is.EqualTo(new[] { "Để cháu thử lại", "Thôi, cháu chịu thua" }));
            Choose("Để cháu thử lại");
            Advance();
            Tick(0.2f);
            Assert.That(_journey.CurrentStationIndex, Is.EqualTo(2));
            Assert.That(_story.Get(StoryFlags.CatEscaped), Is.False, "a new try clears the old loss");
            Assert.That(_stage.LastX, Is.EqualTo(CatStart), "the cat is back in its corner");
            EnterCarFour();
            Assert.That(_flow.IsPlaying, Is.True);
        }

        [Test]
        public void ThreeSeenMoves_Lose()
        {
            Accept();
            EnterCarFour();
            for (int i = 0; i < 3; i++)
            {
                WaitFor(CatLight.Red);
                for (int k = 0; k < 6; k++)
                {
                    _playerX += 0.1f;
                    Tick(0.1f);
                }
            }

            Tick(2f);
            Assert.That(_hud.LastResult, Is.False);
            Assert.That(_story.Get(StoryFlags.CatEscaped), Is.True);
            Assert.That(_story.Get(StoryFlags.CatCaught), Is.False);
        }

        [Test]
        public void ADialogueMeanwhile_PausesTheGame()
        {
            Accept();
            EnterCarFour();
            WaitFor(CatLight.Red);
            Talk(); // something else takes the screen
            for (int i = 0; i < 10; i++)
            {
                _playerX += 0.3f; // e.g. a scripted walk
                Tick(0.1f);
            }

            Assert.That(_flow.IsPaused, Is.True);
            Assert.That(_stage.Framing, Is.False, "the dialogue gets the normal camera");
            Assert.That(_flow.Current.Hearts, Is.EqualTo(CatRedLightGame.StartHearts));
            while (_runner.IsRunning)
            {
                if (_view.Choices.Count > 0 && _view.LastWasChoice)
                {
                    Choose(_view.Choices.Last().Last());
                }
                else
                {
                    Advance();
                }
            }

            Tick(0.5f);
            Assert.That(_flow.IsPaused, Is.False);
            Assert.That(_flow.Current.Hearts, Is.EqualTo(CatRedLightGame.StartHearts), "standing still after the pause is fine");
        }

        // ---------- Helpers ----------

        private static void RunUntil(CatRedLightGame game, ref float x, CatLight phase, bool walk)
        {
            for (int i = 0; i < 400 && game.Phase != phase; i++)
            {
                if (walk && game.Phase == CatLight.Green)
                {
                    x += WalkSpeed * 0.05f;
                }

                game.Tick(0.05f, x);
            }

            Assert.That(game.Phase, Is.EqualTo(phase));
        }

        private static void MoveDuringRed(CatRedLightGame game, ref float x)
        {
            for (int i = 0; i < 20 && game.Phase == CatLight.Red; i++)
            {
                x += WalkSpeed * 0.05f;
                game.Tick(0.05f, x);
            }
        }

        private void Accept()
        {
            Talk();
            Advance();
            Choose("Để cháu bắt giúp bà");
            Advance();
            Advance();
            Tick(0.2f);
            Assert.That(_flow.IsArmed, Is.True);
        }

        private void EnterCarFour()
        {
            _playerX = Car4Left + 1f;
            Tick(0.1f);
            Assert.That(_flow.IsBriefing, Is.True, "the rules thought first");
            Assert.That(_view.Lines.Last().Speaker, Is.EqualTo("NVC (nghĩ)"));
            Advance();
            Advance();
            Assert.That(_runner.IsRunning, Is.False);
            Assert.That(_flow.IsPlaying, Is.True);
        }

        private void PlayToWin()
        {
            for (int i = 0; i < 3000 && _flow.IsPlaying && !_flow.Current.IsOver; i++)
            {
                if (_flow.Current.Phase == CatLight.Green)
                {
                    _playerX += WalkSpeed * 0.05f;
                }

                Tick(0.05f, 0.05f);
            }

            Assert.That(_flow.Current.Won, Is.True);
        }

        private void WaitFor(CatLight phase)
        {
            for (int i = 0; i < 200 && _flow.Current.Phase != phase; i++)
            {
                Tick(0.05f, 0.05f);
            }

            Assert.That(_flow.Current.Phase, Is.EqualTo(phase));
            Tick(0.3f); // past the grace
        }

        private void Talk()
        {
            Assert.That(_runner.StartDialogue(CatChaseFlow.GrannyDialogue, new DialogueContext(CatChaseFlow.Granny,
                DialogueStartSource.PlayerInteraction)), Is.EqualTo(DialogueStartResult.Started));
        }

        private void Tick(float seconds, float step = 0.1f)
        {
            for (float t = 0f; t < seconds - 0.0001f; t += step)
            {
                _director.Tick();
                _flow.Tick(step);
            }
        }

        private void Advance() => _view.RaiseAdvance();

        private void Choose(string text)
        {
            string[] choices = _view.Choices.Last();
            int index = Array.IndexOf(choices, text);
            Assert.That(index, Is.GreaterThanOrEqualTo(0), $"'{text}' in [{string.Join(" | ", choices)}]");
            _view.RaiseChoice(index);
        }

        private sealed class FakeHud : ICatChaseView
        {
            public bool Shown { get; private set; }

            public bool? LastResult { get; private set; }

            public void Show(CatRedLightGame game)
            {
                Shown = true;
                LastResult = null;
            }

            public void ShowResult(bool won) => LastResult = won;

            public void Hide() => Shown = false;
        }

        private sealed class FakeStage : ICatChaseStage
        {
            public float LastX { get; private set; }

            public bool Hidden { get; private set; }

            public bool WithGranny { get; private set; }

            public void ShowCat(float x, CatLight phase)
            {
                LastX = x;
                Hidden = false;
            }

            public void HideCat() => Hidden = true;

            public void PlaceCatWithGranny()
            {
                WithGranny = true;
                Hidden = false;
            }

            public bool Framing { get; private set; }

            public void FrameChase(float playerX, float catX) => Framing = true;

            public void ReleaseFrame() => Framing = false;
        }

        private sealed class RecordingView : IDialogueView
        {
            public event Action AdvanceRequested;

            public event Action<int> ChoiceSelected;

            public List<(string Speaker, string Text)> Lines { get; } = new List<(string, string)>();

            public List<string[]> Choices { get; } = new List<string[]>();

            public bool LastWasChoice { get; private set; }

            public void ShowLine(string speaker, string text)
            {
                Lines.Add((speaker, text));
                LastWasChoice = false;
            }

            public void ShowChoices(IReadOnlyList<string> choiceTexts)
            {
                Choices.Add(choiceTexts.ToArray());
                LastWasChoice = true;
            }

            public void Hide()
            {
            }

            public void RaiseAdvance() => AdvanceRequested?.Invoke();

            public void RaiseChoice(int index) => ChoiceSelected?.Invoke(index);
        }
    }
}
