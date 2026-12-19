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
    /// Day 3 kid with the phone game (user 2026-11-30, DL-527): the walk-past bump scene, the two choices, the game's rules (3 lives,
    /// 20 s with 5 / 10 / 5 s phases, cut fireballs with a swing, dodge rocks) and the win / lose dialogues and retry.
    /// </summary>
    public sealed class Day3GamerKidTests
    {
        private static readonly string[] Dialogues = { "D3_GAMER_KID", "D3_GAMER_KID_WIN", "D3_GAMER_KID_LOSE" };

        private StoryState _story;
        private GameState _gameState;
        private EventDirector _director;
        private DialogueRunner _runner;
        private RecordingView _view;
        private FakePhoneView _phone;
        private NpcMover _mover;
        private GamerKidFlow _flow;
        private Vector2 _player;

        [SetUp]
        public void SetUp()
        {
            var tuning = AssetDatabase.LoadAssetAtPath<TuningConfig>("Assets/_Project/Data/TuningConfig.asset");
            _story = new StoryState();
            _gameState = new GameState(new InputLock());
            _director = new EventDirector(new ConditionEvaluator(_story));
            TextAsset[] assets = Dialogues.Select(n => AssetDatabase.LoadAssetAtPath<TextAsset>($"Assets/_Project/Data/Dialogue/{n}.json")).ToArray();
            Assert.That(assets, Has.None.Null);
            DialogueLibrary library = DialogueLibrary.Build(DialogueLoader.CreateDefault(tuning.Merit), assets, out IReadOnlyList<DialogueIssue> issues);
            Assert.That(issues, Is.Empty, string.Join("\n", issues));
            _view = new RecordingView();
            _runner = new DialogueRunner(library, _gameState, _view, _story, new ConditionEvaluator(_story), new MeritLedger(tuning.Merit),
                _director.Commands);
            _director.BindDialogueRunner(_runner);
            _phone = new FakePhoneView();
            _mover = new NpcMover(() => 2f);
            _mover.Register(GamerKidFlow.Kid, new Vector2(50f, 0f), true);
            _player = new Vector2(40f, 0f);
            _flow = new GamerKidFlow(_director, _runner, _story, _gameState, _phone, _mover, () => _gameState.CurrentMode == GameMode.Gameplay,
                () => _player, 1.2f, () => 1);
        }

        [TearDown]
        public void TearDown()
        {
            _flow.Dispose();
            _runner.Dispose();
            _director.Dispose();
        }

        // ---------- Story ----------

        [Test]
        public void Kid_IsOnDay3Only()
        {
            Assert.That(DayRoster.IsVisibleAtStart(3, NpcIds.GamerKid), Is.True);
            Assert.That(new[] { 1, 2, 4 }.Any(day => DayRoster.IsVisibleAtStart(day, NpcIds.GamerKid)), Is.False);
        }

        [Test]
        public void WalkingPast_PlaysTheBumpOnce_AndTheKidIsClickableOnlyAfterIt()
        {
            _flow.Tick();
            Assert.That(_runner.IsRunning, Is.False, "too far away");
            Assert.That(_flow.IntroDone, Is.False);

            _player = new Vector2(49f, 0f);
            _flow.Tick();
            Assert.That(_runner.IsRunning, Is.True);
            Assert.That(_view.Lines.Last(), Is.EqualTo(("Cậu nhóc", "Á! Anh đụng trúng em rồi kìa!")));
            Advance();
            Advance();
            Assert.That(_view.Choices.Last(), Is.EqualTo(new[] { "Xin lỗi em nha.", "Đâu, để anh chơi cho." }));
            Choose("Xin lỗi em nha.");
            Advance();
            Advance();
            Assert.That(_view.Lines.Last().Text, Is.EqualTo("(Cậu nhóc vẫn dán mắt vào điện thoại, mặt còn hậm hực.)"),
                "user 2026-12-07: after \"chơi lại từ đầu\" the talk goes on to his menu, no break");
            Assert.That(_view.Choices.Last(), Is.EqualTo(new[] { "Đâu, để anh chơi cho.", "Thôi, không phiền em nữa." }));
            Choose("Thôi, không phiền em nữa.");
            Assert.That(_view.Lines.Last().Text, Is.EqualTo("Ừa."));
            Advance();
            Assert.That(_runner.IsRunning, Is.False);
            Assert.That(_flow.IntroDone, Is.True);
            _director.Tick();
            Assert.That(_phone.Game, Is.Null, "sorry = no game");

            int lines = _view.Lines.Count;
            _flow.Tick();
            Assert.That(_view.Lines.Count, Is.EqualTo(lines), "the bump plays once");

            ClickKid();
            Assert.That(_view.Choices.Last(), Is.EqualTo(new[] { "Đâu, để anh chơi cho.", "Thôi, không phiền em nữa." }), "can still offer to play");
        }

        [Test]
        public void PlayForHim_ThenWin_SetsTheFlag_AndHeThanksAndPromisesHisSister()
        {
            BumpAndOfferToPlay();
            Assert.That(_view.Lines.Any(l => l.Text == "Đâu, để anh chơi cho. Hồi nhỏ anh hay được gọi là thợ chơi game đại tài đấy."), Is.True);
            Advance();
            _director.Tick();
            Assert.That(_phone.Game, Is.Null, "the game waits for the end of the dialogue");
            Advance();
            _director.Tick();
            Assert.That(_phone.Game, Is.Not.Null);
            Assert.That(_gameState.CurrentMode, Is.EqualTo(GameMode.Cutscene));

            _phone.Finish(true);
            Assert.That(_story.Get(StoryFlags.GamerKidWon), Is.True);
            Assert.That(_view.Lines.Last().Text, Does.Contain("thợ chơi game đại tài"));
            Advance();
            Assert.That(_view.Lines.Last().Text, Does.Contain("Hai mươi năm"));
            Advance();
            Assert.That(_view.Lines.Last().Text, Does.Contain("tờ vé số"), "DL-623: he gives the lottery ticket");
            Advance();
            Assert.That(_view.Lines.Last().Text, Does.Contain("có trúng được không"));
            Advance();
            Assert.That(_runner.IsRunning, Is.False);

            ClickKid();
            Assert.That(_view.Lines.Last().Text, Does.Contain("vé số"));
        }

        [Test]
        public void Lose_HeCallsThePlayerGa_AndAClickOffersARetry()
        {
            BumpAndOfferToPlay();
            Advance();
            Advance();
            _director.Tick();
            _phone.Finish(false);
            Assert.That(_story.Get(StoryFlags.GamerKidLost), Is.True);
            Assert.That(_story.Get(StoryFlags.GamerKidWon), Is.False);
            Assert.That(_view.Lines.Last().Text, Does.Contain("gà"));
            Advance();
            Advance();
            Assert.That(_runner.IsRunning, Is.False);

            ClickKid();
            Assert.That(_view.Choices.Last(), Is.EqualTo(new[] { "Cho anh phục thù!", "Thôi..." }));
            Choose("Cho anh phục thù!");
            Advance();
            Advance();
            _director.Tick();
            Assert.That(_phone.Game, Is.Not.Null, "second try");
        }

        // ---------- Game rules ----------

        [Test]
        public void Game_Phases_Are5sEasy_10sHard_5sHell()
        {
            Assert.That(PhoneSwordGame.PhaseAt(0f), Is.EqualTo(PhoneGamePhase.Easy));
            Assert.That(PhoneSwordGame.PhaseAt(4.9f), Is.EqualTo(PhoneGamePhase.Easy));
            Assert.That(PhoneSwordGame.PhaseAt(5f), Is.EqualTo(PhoneGamePhase.Hard));
            Assert.That(PhoneSwordGame.PhaseAt(14.9f), Is.EqualTo(PhoneGamePhase.Hard));
            Assert.That(PhoneSwordGame.PhaseAt(15f), Is.EqualTo(PhoneGamePhase.Hell));
            Assert.That(PhoneSwordGame.Duration, Is.EqualTo(20f));
        }

        [Test]
        public void Game_SurvivingTwentySeconds_Wins()
        {
            var game = new PhoneSwordGame(3, spawning: false);
            for (int i = 0; i < 19 * 30; i++)
            {
                game.Tick(1f / 30f, 0f, new Vector2(8f, 5f));
            }

            Assert.That(game.IsOver, Is.False, "still playing at 19 s");
            game.Tick(1.1f, 0f, new Vector2(8f, 5f));
            Assert.That(game.Won, Is.True);
            Assert.That(game.Lives, Is.EqualTo(3));
        }

        [Test]
        public void Game_ThreeHits_Lose_WithAShortInvulnerabilityBetweenHits()
        {
            var game = new PhoneSwordGame(3, spawning: false);
            Vector2 aimAway = new Vector2(game.HeroX - 5f, 1.7f); // sword points left, rocks fall on the body
            game.Spawn(PhoneGameObjectKind.Rock, game.HeroBody + Vector2.up * 2f, Vector2.down * 10f);
            game.Spawn(PhoneGameObjectKind.Rock, game.HeroBody + Vector2.up * 2.5f, Vector2.down * 10f);
            game.Tick(0.4f, 0f, aimAway);
            Assert.That(game.Lives, Is.EqualTo(2), "the second rock lands inside the invulnerability");

            for (int hit = 0; hit < 2; hit++)
            {
                game.Tick(PhoneSwordGame.InvulnerableSeconds, 0f, aimAway);
                game.Spawn(PhoneGameObjectKind.Rock, game.HeroBody + Vector2.up * 2f, Vector2.down * 10f);
                game.Tick(0.4f, 0f, aimAway);
            }

            Assert.That(game.Lives, Is.EqualTo(0));
            Assert.That(game.Lost && game.IsOver, Is.True);
            Assert.That(game.Won, Is.False);
        }

        [Test]
        public void Game_SwingCutsAFireball_AStillSwordDoesNot()
        {
            var still = new PhoneSwordGame(3, spawning: false);
            Vector2 up = still.SwordPivot + Vector2.up * 5f;
            still.Tick(0.1f, 0f, up);
            PhoneGameObject ball = still.Spawn(PhoneGameObjectKind.Skill, still.SwordPivot + Vector2.up * 3.5f, Vector2.down * 4f);
            still.Tick(0.4f, 0f, up);
            Assert.That(still.Cuts, Is.EqualTo(0), "a sword held still does not cut");

            var swing = new PhoneSwordGame(3, spawning: false);
            swing.Tick(0.1f, 0f, swing.SwordPivot + new Vector2(-5f, 0.2f));
            swing.Spawn(PhoneGameObjectKind.Skill, swing.SwordPivot + new Vector2(0f, 2f), Vector2.zero);
            swing.Tick(0.15f, 0f, swing.SwordPivot + new Vector2(5f, 0.2f)); // sweep over the top
            Assert.That(swing.Cuts, Is.EqualTo(1));
            Assert.That(swing.Objects, Is.Empty);
            Assert.That(swing.Lives, Is.EqualTo(3));
        }

        [Test]
        public void Game_SwordPassesThroughRocks_DodgingWorks()
        {
            var game = new PhoneSwordGame(3, spawning: false);
            game.Tick(0.1f, 0f, game.SwordPivot + new Vector2(-5f, 0.2f));
            game.Spawn(PhoneGameObjectKind.Rock, game.SwordPivot + new Vector2(0f, 2f), Vector2.zero);
            game.Tick(0.15f, 0f, game.SwordPivot + new Vector2(5f, 0.2f));
            Assert.That(game.Cuts, Is.EqualTo(0), "rocks cannot be cut");

            var dodge = new PhoneSwordGame(3, spawning: false);
            dodge.Spawn(PhoneGameObjectKind.Rock, new Vector2(dodge.HeroX, 6f), Vector2.down * 6f);
            for (int i = 0; i < 60; i++)
            {
                dodge.Tick(1f / 60f, 1f, new Vector2(15f, 5f)); // run right (D)
            }

            Assert.That(dodge.Lives, Is.EqualTo(3), "moved out from under the rock");
        }

        [Test]
        public void Game_GetsHarderEachPhase()
        {
            PhoneGamePhase[] phases = { PhoneGamePhase.Easy, PhoneGamePhase.Hard, PhoneGamePhase.Hell };
            for (int i = 1; i < phases.Length; i++)
            {
                Assert.That(PhoneSwordGame.SkillInterval(phases[i]), Is.LessThan(PhoneSwordGame.SkillInterval(phases[i - 1])));
                Assert.That(PhoneSwordGame.RockInterval(phases[i]), Is.LessThan(PhoneSwordGame.RockInterval(phases[i - 1])));
                Assert.That(PhoneSwordGame.SkillSpeed(phases[i]), Is.GreaterThan(PhoneSwordGame.SkillSpeed(phases[i - 1])));
                Assert.That(PhoneSwordGame.RockSpeed(phases[i]), Is.GreaterThan(PhoneSwordGame.RockSpeed(phases[i - 1])));
            }
        }

        [Test]
        public void Game_SpawnsOnItsOwn_FireballsFromTheMonster_RocksFromTheTop()
        {
            var game = new PhoneSwordGame(11);
            var kinds = new HashSet<PhoneGameObjectKind>();
            for (int i = 0; i < 150 && !game.IsOver; i++)
            {
                game.Tick(1f / 60f, 0f, new Vector2(0f, 9f));
                foreach (PhoneGameObject current in game.Objects)
                {
                    kinds.Add(current.Kind);
                    Assert.That(current.Position.y, Is.GreaterThan(PhoneSwordGame.HeroBodyY));
                }
            }

            Assert.That(kinds, Is.EquivalentTo(new[] { PhoneGameObjectKind.Skill, PhoneGameObjectKind.Rock }), "both kinds within 2.5 s");
        }

        // ---------- Helpers ----------

        private void BumpAndOfferToPlay()
        {
            _player = new Vector2(50.5f, 0f);
            _flow.Tick();
            Advance();
            Advance();
            Choose("Đâu, để anh chơi cho.");
        }

        private void ClickKid() =>
            Assert.That(_runner.StartDialogue(GamerKidFlow.Dialogue, new DialogueContext(GamerKidFlow.Kid, DialogueStartSource.PlayerInteraction)),
                Is.EqualTo(DialogueStartResult.Started));

        private void Advance() => _view.RaiseAdvance();

        private void Choose(string text)
        {
            string[] choices = _view.Choices.Last();
            int index = Array.IndexOf(choices, text);
            Assert.That(index, Is.GreaterThanOrEqualTo(0), $"'{text}' in [{string.Join(" | ", choices)}]");
            _view.RaiseChoice(index);
        }

        private sealed class FakePhoneView : IPhoneGameView
        {
            private Action<bool> _finished;

            public PhoneSwordGame Game { get; private set; }

            public void Play(PhoneSwordGame game, Action<bool> finished)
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
