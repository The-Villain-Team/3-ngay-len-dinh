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
    /// Day 2, Cô Hạnh's spilled things (DAY2_PLAN §3.2, DL-609, user 2026-12-13): a moment after she stands out of view the things
    /// spill (sound + two thoughts); the catch game (her things vs. litter that must not be caught, hearts, jolts), every try costs a
    /// station, +1 once on a win, retry / leave it to her.
    /// </summary>
    public sealed class HanhSpillTests
    {
        private StoryState _story;
        private GameState _gameState;
        private EventDirector _director;
        private TrainJourney _journey;
        private DialogueRunner _runner;
        private MeritLedger _merit;
        private RecordingView _view;
        private FakeCatchView _game;
        private FakeStage _stage;
        private HanhSpillFlow _flow;
        private bool _standing;

        [SetUp]
        public void SetUp()
        {
            var tuning = AssetDatabase.LoadAssetAtPath<TuningConfig>("Assets/_Project/Data/TuningConfig.asset");
            _standing = false; // NUnit reuses the fixture instance between tests
            _story = new StoryState();
            _gameState = new GameState(new InputLock());
            _director = new EventDirector(new ConditionEvaluator(_story));
            _journey = new TrainJourney();
            _journey.StationArrived += _director.NotifyStationArrived;
            _journey.RegisterSpendCommand(_director.Commands);
            TextAsset[] assets = new[] { "D2_HANH_SPILL", "D2_HANH_SPILL_HEARD", "D2_HANH_SPILL_SEEN" }
                .Select(n => AssetDatabase.LoadAssetAtPath<TextAsset>($"Assets/_Project/Data/Dialogue/{n}.json")).ToArray();
            Assert.That(assets, Has.None.Null);
            DialogueLibrary library = DialogueLibrary.Build(DialogueLoader.CreateDefault(tuning.Merit), assets,
                out IReadOnlyList<DialogueIssue> issues);
            Assert.That(issues, Is.Empty, string.Join("\n", issues));
            _merit = new MeritLedger(tuning.Merit);
            _view = new RecordingView();
            _runner = new DialogueRunner(library, _gameState, _view, _story, new ConditionEvaluator(_story), _merit, _director.Commands);
            _director.BindDialogueRunner(_runner);
            _game = new FakeCatchView();
            _stage = new FakeStage();
            _flow = new HanhSpillFlow(_director, _runner, _story, _merit, _gameState, _game, _stage, _journey, () => _standing,
                () => _gameState.CurrentMode == GameMode.Gameplay, () => 7);
        }

        [TearDown]
        public void TearDown()
        {
            _flow.Dispose();
            _runner.Dispose();
            _director.Dispose();
        }

        // ---------- Flow ----------

        [Test]
        public void Refused_AMomentAfterSheStands_TheThingsSpill_AndThePlayerOnlyHearsIt()
        {
            _story.Set(StoryFlags.HanhRefused, true);
            Tick(5f);
            Assert.That(_flow.Spilled, Is.False, "not while she is still walking away");

            _standing = true;
            Tick(2f);
            Assert.That(_flow.Spilled, Is.False, "a short moment after she stops");
            Tick(1.5f);
            Assert.That(_flow.Spilled, Is.True);
            Assert.That(_stage.Shown, Is.True);
            Assert.That(_stage.Sounds, Is.EqualTo(1));
            Assert.That(_view.Lines.Last(), Is.EqualTo(("NVC (nghĩ)", "Bên kia có tiếng động gì vậy nhỉ?")));
            Advance();
            Assert.That(_view.Lines.Last(), Is.EqualTo(("NVC (nghĩ)", "Thôi kệ, khi nào rảnh mình qua xem thử.")));
            Advance();
            Assert.That(_runner.IsRunning, Is.False);
            Assert.That(_journey.CurrentStationIndex, Is.EqualTo(0), "no station passes for the spill");
        }

        [Test]
        public void InView_ThePlayerSeesItAtOnce_NoHearingLines()
        {
            _stage.NextNotice = HanhSpillNotice.Seen;
            _story.Set(StoryFlags.HanhRefused, true);
            _standing = true;
            Tick(3.5f);
            Assert.That(_flow.Notice, Is.EqualTo(HanhSpillNotice.Seen));
            Assert.That(_view.Lines.Select(l => l.Text), Has.None.EqualTo("Bên kia có tiếng động gì vậy nhỉ?"));
            Assert.That(_view.Lines.Last(), Is.EqualTo(("NVC (nghĩ)", "Ơ, tàu giật một cái, đồ của cô ấy rơi tung tóe hết rồi kìa.")));
        }

        [Test]
        public void TooFar_NoSoundNoThought_ButSheCanStillBeFound()
        {
            _stage.NextNotice = HanhSpillNotice.None;
            _story.Set(StoryFlags.HanhRefused, true);
            _standing = true;
            Tick(3.5f);
            Assert.That(_flow.Spilled, Is.True);
            Assert.That(_stage.Sounds, Is.EqualTo(0));
            Assert.That(_stage.Shown, Is.True, "the mess is there when the player walks over");
            Assert.That(_view.Lines, Is.Empty);
            Tick(5f);
            Assert.That(_view.Lines, Is.Empty, "nothing queued for later either");

            Assert.That(_flow.TryHandleClick(HanhSpillFlow.Hanh), Is.True);
            Assert.That(_view.Choices.Last(), Is.EqualTo(new[] { "Để cháu giúp cô", "Thôi, cô tự dọn nhé" }));
        }

        [Test]
        public void TheSpillWaitsForFreePlay()
        {
            _story.Set(StoryFlags.HanhRefused, true);
            _standing = true;
            using (_gameState.EnterMode(GameMode.Cutscene, this))
            {
                Tick(5f);
                Assert.That(_flow.Spilled, Is.False);
            }

            Tick(3.5f);
            Assert.That(_flow.Spilled, Is.True);
        }

        [Test]
        public void NotRefused_NothingSpills()
        {
            _standing = true;
            Tick(5f);
            Assert.That(_flow.Spilled, Is.False);
            Assert.That(_flow.TryHandleClick(HanhSpillFlow.Hanh), Is.False);
        }

        [Test]
        public void Help_CostsAStation_LoseThenRetry_WinGivesOneMeritOnce_AndHidesTheMess()
        {
            SpillThenClickHer();
            Assert.That(_view.Lines.Last(), Is.EqualTo(("Cô Hạnh", "Ối cháu ơi... tàu giật một cái, đồ trong túi cô rơi tứ tung hết rồi.")));
            Assert.That(_view.Choices.Last(), Is.EqualTo(new[] { "Để cháu giúp cô", "Thôi, cô tự dọn nhé" }));
            int station = _journey.CurrentStationIndex;
            Choose("Để cháu giúp cô");
            Assert.That(_journey.CurrentStationIndex, Is.EqualTo(station + 1), "every try costs a station");
            Assert.That(_runner.IsRunning, Is.False, "user 2026-12-13: no extra line, straight into the game");
            _director.Tick();
            Assert.That(_game.Game, Is.Not.Null, "the game starts after the dialogue");
            Assert.That(_gameState.CurrentMode, Is.EqualTo(GameMode.Cutscene));

            _game.Finish(false);
            Assert.That(_story.Get(StoryFlags.HanhCleanLost), Is.True);
            Assert.That(_gameState.CurrentMode, Is.Not.EqualTo(GameMode.Cutscene), "the game screen is closed");
            Assert.That(_view.Choices.Last(), Is.EqualTo(new[] { "Để cháu thử lại", "Vậy cô tự dọn nhé" }));

            Choose("Để cháu thử lại");
            Assert.That(_journey.CurrentStationIndex, Is.EqualTo(station + 2));
            _director.Tick();
            _game.Finish(true);
            Assert.That(_story.Get(StoryFlags.HanhCleaned), Is.True);
            Assert.That(_merit.DailyMerit, Is.EqualTo(1));
            Assert.That(_stage.Shown, Is.False);
            Assert.That(_view.Lines.Last(), Is.EqualTo(("Cô Hạnh", "Gọn gàng hết rồi! Cảm ơn cháu nhiều nha.")));
            Advance();
            Advance();
            Assert.That(_runner.IsRunning, Is.False);

            Assert.That(_flow.StartForDebug(), Is.True);
            _game.Finish(true);
            Assert.That(_merit.DailyMerit, Is.EqualTo(1), "+1 only once");
        }

        [Test]
        public void LeaveItToHer_NoExtraLoss_AndTheMessIsGoneAfterTheNextStation()
        {
            SpillThenClickHer();
            Choose("Thôi, cô tự dọn nhé");
            Advance();
            Advance();
            Assert.That(_runner.IsRunning, Is.False);
            Assert.That(_story.Get(StoryFlags.HanhSpillSkipped), Is.True);
            Assert.That(_merit.DailyMerit, Is.EqualTo(0), "no extra loss");
            Assert.That(_stage.Shown, Is.True);

            _journey.AdvanceTo(_journey.CurrentStationIndex + 1, "test");
            _journey.AdvanceTo(_journey.CurrentStationIndex + 1, "test");
            Assert.That(_stage.Shown, Is.False);

            Assert.That(_flow.TryHandleClick(HanhSpillFlow.Hanh), Is.True);
            Assert.That(_view.Lines.Last().Text, Is.EqualTo("(Cô ấy vẫn đang cặm cụi nhặt đồ một mình.)"));
        }

        [Test]
        public void ClickBeforeTheSpill_ShowsHerStandingLine()
        {
            _story.Set(StoryFlags.HanhRefused, true);
            _standing = true;
            Assert.That(_flow.TryHandleClick(HanhSpillFlow.Hanh), Is.True);
            Assert.That(_view.Lines.Last(), Is.EqualTo(("Cô Hạnh", "Cô đứng được mà, cháu cứ ngồi đi.")));
        }

        // ---------- Game ----------

        [Test]
        public void HerThings_CaughtInTheBag_Count_MissedOnesDoNot()
        {
            var game = new HanhCatchGame(1, spawning: false);
            game.Drop(HanhCatchKind.RiceBox, 4f, 3f, 5f);
            game.Drop(HanhCatchKind.Fruit, 12f, 3f, 5f);
            for (int i = 0; i < 40; i++)
            {
                game.Tick(0.05f, 4f);
            }

            Assert.That(game.Caught, Is.EqualTo(1));
            Assert.That(game.Missed, Is.EqualTo(1));
            Assert.That(game.Hearts, Is.EqualTo(HanhCatchGame.StartHearts), "missing her things costs no heart");
        }

        [Test]
        public void Litter_CostsAHeart_AndThreeLoseAtOnce()
        {
            var game = new HanhCatchGame(1, spawning: false);
            foreach (HanhCatchKind kind in new[] { HanhCatchKind.BananaPeel, HanhCatchKind.Rat, HanhCatchKind.Slipper })
            {
                game.Drop(kind, 8f, 2f, 5f);
                for (int i = 0; i < 10 && !game.IsOver; i++)
                {
                    game.Tick(0.05f, 8f);
                }
            }

            Assert.That(game.LitterCaught, Is.EqualTo(3));
            Assert.That(game.RatsCaught, Is.EqualTo(1), "the mouse counts as a bad catch too");
            Assert.That(game.Lost, Is.True);
            Assert.That(game.Elapsed, Is.LessThan(HanhCatchGame.Duration));
        }

        [Test]
        public void FullGame_FollowingOnlyHerThings_Wins_StandingStill_Loses()
        {
            var smart = new HanhCatchGame(5);
            int herTotal = 0;
            smart.ItemCaught += _ => { };
            for (int i = 0; i < 2000 && !smart.IsOver; i++)
            {
                // Aim under the lowest item of hers still above the bag, shifted inside the catch window away from bad things about to land.
                HanhCatchItem target = smart.Falling.Where(f => f.IsHers && f.Position.y >= HanhCatchGame.BagY)
                    .OrderBy(f => f.Position.y).FirstOrDefault();
                float x = target != null ? target.Position.x : smart.BagX;
                if (target != null)
                {
                    float reach = HanhCatchGame.BagHalfWidth + HanhCatchGame.ItemRadius * 0.5f - 0.05f;
                    float bestX = x;
                    float bestClear = float.MinValue;
                    for (float offset = -reach; offset <= reach; offset += 0.05f)
                    {
                        float candidate = target.Position.x + offset;
                        float clear = smart.Falling.Where(f => !f.IsHers && f.Position.y >= HanhCatchGame.BagY && f.Position.y < HanhCatchGame.BagY + 1.5f)
                            .Select(f => Mathf.Abs(f.Position.x - candidate)).DefaultIfEmpty(99f).Min();
                        if (clear > bestClear)
                        {
                            bestClear = clear;
                            bestX = candidate;
                        }
                    }

                    x = bestX;
                }

                smart.Tick(0.02f, x);
            }

            herTotal = smart.Caught + smart.Missed;
            Assert.That(smart.Won, Is.True, $"caught {smart.Caught}, litter {smart.LitterCaught}");
            Assert.That(herTotal, Is.EqualTo(HanhCatchGame.HerItemCount), "every item of hers fell");

            var idle = new HanhCatchGame(5);
            for (int i = 0; i < 2000 && !idle.IsOver; i++)
            {
                idle.Tick(0.02f, 0f);
            }

            Assert.That(idle.Lost, Is.True);
        }

        [Test]
        public void Jolts_AreFrequent_Unannounced_AndPushFallingThingsSideways()
        {
            var game = new HanhCatchGame(1, spawning: false);
            Assert.That(game.JoltSchedule.Count, Is.GreaterThanOrEqualTo(7), "user 2026-12-13: many jolts in 20 s");
            Assert.That(game.JoltSchedule[0], Is.LessThanOrEqualTo(HanhCatchGame.JoltGapMax));

            while (game.Elapsed < game.JoltSchedule[0] - 0.1f)
            {
                game.Tick(0.05f, 8f);
            }

            HanhCatchItem item = game.Drop(HanhCatchKind.Fruit, 8f, 8f, 0.5f);
            int jolts = 0;
            game.Jolted += () => jolts++;
            for (int i = 0; i < 8; i++)
            {
                game.Tick(0.05f, 15f);
            }

            Assert.That(jolts, Is.EqualTo(1));
            Assert.That(item.Position.x, Is.Not.EqualTo(8f).Within(0.3f));
        }

        [Test]
        public void Mouse_DashesSidewaysWithoutWarning()
        {
            var game = new HanhCatchGame(2, spawning: false);
            HanhCatchItem rat = game.Drop(HanhCatchKind.Rat, 8f, 50f, 0.1f); // high and slow: it stays in the air
            bool dashed = false;
            for (int i = 0; i < 100 && !dashed; i++)
            {
                game.Tick(0.02f, 0f);
                dashed |= rat.Dashing;
            }

            Assert.That(dashed, Is.True, "a dash comes within 2 s");
        }

        [Test]
        public void GiveUp_Loses()
        {
            var game = new HanhCatchGame(1);
            game.GiveUp();
            Assert.That(game.Lost, Is.True);
        }

        // ---------- Helpers ----------

        private void SpillThenClickHer()
        {
            _story.Set(StoryFlags.HanhRefused, true);
            _standing = true;
            Tick(3.5f);
            Advance();
            Advance();
            Assert.That(_runner.IsRunning, Is.False);
            Assert.That(_flow.TryHandleClick(HanhSpillFlow.Hanh), Is.True);
        }

        private void Tick(float seconds)
        {
            for (float t = 0f; t < seconds; t += 0.1f)
            {
                _director.Tick();
                _flow.Tick(0.1f);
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

        private sealed class FakeStage : IHanhSpillStage
        {
            public bool Shown { get; private set; }

            public int Sounds { get; private set; }

            public HanhSpillNotice NextNotice { get; set; } = HanhSpillNotice.Heard;

            public HanhSpillNotice Notice() => NextNotice;

            public void ShowSpill() => Shown = true;

            public void HideSpill() => Shown = false;

            public void PlaySpillSound() => Sounds++;
        }

        private sealed class FakeCatchView : IHanhCatchView
        {
            private Action<bool> _finished;

            public HanhCatchGame Game { get; private set; }

            public void Play(HanhCatchGame game, Action<bool> finished)
            {
                Game = game;
                _finished = finished;
            }

            public void Stop()
            {
                Game = null;
                _finished = null;
            }

            public void Finish(bool won)
            {
                Action<bool> finished = _finished;
                Stop();
                finished(won);
            }
        }

        private sealed class RecordingView : IDialogueView
        {
            public event Action AdvanceRequested;

            public event Action<int> ChoiceSelected;

            public List<(string Speaker, string Text)> Lines { get; } = new List<(string, string)>();

            public List<string[]> Choices { get; } = new List<string[]>();

            public void ShowLine(string speaker, string text) => Lines.Add((speaker, text));

            public void ShowChoices(IReadOnlyList<string> choiceTexts) => Choices.Add(choiceTexts.ToArray());

            public void Hide()
            {
            }

            public void RaiseAdvance() => AdvanceRequested?.Invoke();

            public void RaiseChoice(int index) => ChoiceSelected?.Invoke(index);
        }
    }
}
