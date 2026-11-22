using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using CongQuaExpress.Core;
using CongQuaExpress.Dialogue;
using CongQuaExpress.Interaction;
using CongQuaExpress.NPC;
using CongQuaExpress.Systems;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.TestTools;
using Object = UnityEngine.Object;

namespace CongQuaExpress.Tests.EditMode
{
    /// <summary>
    /// P1-30 Investigate session against the frozen v1.4 <see cref="IInvestigateSession"/> members (SHARED_INTERFACES §12) and the daily
    /// budget rule DL-495 (replaces DL-471 / DL-478: 3 completed investigations per day, clue or not, shared by every NPC), with the real GameState / InputLock, StoryState, camera override stack and NPC mover. The Báo-like spots are a test
    /// fixture (two non-clue spots, one clue spot with an info line and a SetFlag effect); the real data belongs to P1-32.
    /// </summary>
    public sealed class InvestigateSessionTests
    {
        private const string Outfit = "TEST_OUTFIT";
        private const string Tape = "TEST_TAPE";
        private const string Watch = "TEST_WATCH";
        private const float Hold = 0.4f;
        private static readonly NpcId Bao = new NpcId(NpcIds.Bao);
        private static readonly NpcId Other = new NpcId("NPC_OTHER");

        private InputLock _inputLock;
        private GameState _gameState;
        private StoryState _storyState;
        private CameraOverrideStack _camera;
        private NpcMover _mover;
        private InvestigateConfig _config;
        private InvestigateSet _baoSet;
        private InvestigateSession _session;
        private List<string> _events;
        private List<SpotResult> _results;

        [SetUp]
        public void SetUp()
        {
            _inputLock = new InputLock();
            _gameState = new GameState(_inputLock);
            _storyState = new StoryState();
            _camera = new CameraOverrideStack();
            _mover = new NpcMover(() => 2f);
            _mover.Register(Bao, new Vector2(12f, 0f), true);
            _config = CreateConfig(Hold, 3f);
            _baoSet = SpotSetLoader.CreateDefault().Load(SpotSetLoaderTests.BaoFixtureJson.Replace('\'', '"'), "Fixture",
                out IReadOnlyList<DialogueIssue> issues);
            Assert.That(_baoSet, Is.Not.Null, string.Join("\n", issues));
            _events = new List<string>();
            _results = new List<SpotResult>();
            _session = CreateSession(_config);
        }

        [TearDown]
        public void TearDown()
        {
            _session.Dispose();
            Object.DestroyImmediate(_config);
        }

        // ---------- Inactive ----------

        [Test]
        public void Inactive_ExposesNothing_AndEveryCallIsANoOp()
        {
            Assert.That(_session.IsActive, Is.False);
            Assert.That(_session.Npc.IsValid, Is.False);
            Assert.That(_session.SpotIds, Is.Empty);
            Assert.That(_session.GetSpotState(Outfit), Is.EqualTo(SpotState.Unseen));
            Assert.That(_session.CanInvestigate(Outfit), Is.False);
            Assert.That(_session.BeginHold(Outfit), Is.False);
            Assert.That(_session.HeldSpotId, Is.Null);
            Assert.That(_session.HoldProgress, Is.Zero);
            Assert.That(_session.RemainingAttempts, Is.EqualTo(3), "the day's budget is valid while inactive (DL-495)");
            _session.CancelHold();
            _session.Exit();
            _session.Tick(1f);
            Assert.That(_events, Is.Empty);
        }

        // ---------- Start ----------

        [Test]
        public void Start_EntersFocusView_FramesTheNpc_ThenMakesEverySpotAvailable()
        {
            _session.Started += _ =>
            {
                _events.Add($"mode during Started: {_gameState.CurrentMode}, camera {_camera.Count}");
            };

            Assert.That(_session.Start(Bao), Is.True);

            Assert.That(_events, Is.EqualTo(new[]
            {
                "Started NPC_BAO",
                "mode during Started: FocusView, camera 1",
                $"State {Outfit} Available", $"State {Tape} Available", $"State {Watch} Available",
            }));
            Assert.That(_session.IsActive, Is.True);
            Assert.That(_session.Npc, Is.EqualTo(Bao));
            Assert.That(_session.SpotIds, Is.EqualTo(new[] { Outfit, Tape, Watch }));
            Assert.That(_session.RemainingAttempts, Is.EqualTo(3));
            Assert.That(_gameState.CurrentMode, Is.EqualTo(GameMode.FocusView));
            Assert.That(_inputLock.IsLocked, Is.True);
            Assert.That(_camera.Current.Center, Is.EqualTo(new Vector2(12f, 1f)), "NPC position + configured offset");
            Assert.That(_camera.Current.OrthographicSize, Is.EqualTo(1.5f));
            Assert.That(_session.SpotIds.All(_session.CanInvestigate), Is.True);
        }

        [Test]
        public void Start_IsRejected_WhileActive_OrForAnNpcWithoutASet()
        {
            Assert.That(_session.Start(Other), Is.False, "no investigate set");
            Assert.That(_session.IsActive, Is.False);
            Assert.That(_gameState.CurrentMode, Is.EqualTo(GameMode.Gameplay));

            _session.Start(Bao);
            _events.Clear();
            Assert.That(_session.Start(Bao), Is.False, "a session is already active");
            Assert.That(_events, Is.Empty);
            Assert.That(_gameState.ActiveModeCount, Is.EqualTo(1));
            Assert.That(_camera.Count, Is.EqualTo(1));
        }

        [Test]
        public void Start_WithoutAPosition_StillStarts_ButKeepsTheCurrentCameraView()
        {
            _mover.Remove(Bao);
            LogAssert.Expect(LogType.Warning, new Regex("has no position"));

            Assert.That(_session.Start(Bao), Is.True);
            Assert.That(_camera.Count, Is.Zero);
            _session.Exit();
            Assert.That(_gameState.CurrentMode, Is.EqualTo(GameMode.Gameplay));
        }

        // ---------- Hold and completion ----------

        [Test]
        public void HoldingForTheConfiguredTime_CompletesTheSpotOnce_InTheContractOrder()
        {
            _session.Start(Bao);
            _events.Clear();
            _session.SpotCompleted += result =>
            {
                // SpotResult is display data only: state, flags and counter are already updated.
                _events.Add($"at completion: state {_session.GetSpotState(Tape)}, attempts {_session.RemainingAttempts}, " +
                            $"held {_session.HeldSpotId ?? "none"}");
            };

            Assert.That(_session.BeginHold(Tape), Is.True);
            Assert.That(_session.HeldSpotId, Is.EqualTo(Tape));
            _session.Tick(0.2f);
            Assert.That(_session.HoldProgress, Is.EqualTo(0.5f).Within(1e-5f));
            _session.Tick(0.2f);
            _session.Tick(1f);

            Assert.That(_events, Is.EqualTo(new[]
            {
                $"Hold {Tape} 0.00", $"Hold {Tape} 0.50", $"Hold {Tape} 0.00", $"State {Tape} Investigated", "Attempts 2",
                $"Completed {Tape} clue=False consumed=True", "at completion: state Investigated, attempts 2, held none",
            }));
            Assert.That(_results.Count, Is.EqualTo(1));
            Assert.That(_session.HeldSpotId, Is.Null);
            Assert.That(_session.HoldProgress, Is.Zero);
        }

        [Test]
        public void HoldIsNeverCompletedInsideBeginHold_EvenWithAZeroDuration()
        {
            SetConfig(_config, "_spotHoldSeconds", 0f);
            _session.Start(Bao);

            _session.BeginHold(Watch);
            Assert.That(_results, Is.Empty);

            _session.Tick(0f);
            Assert.That(_results.Single().SpotId, Is.EqualTo(Watch));
        }

        [Test]
        public void ReleasingBeforeTheThreshold_CancelsWithoutEffect_AndTheSpotCanBeHeldAgain()
        {
            _session.Start(Bao);
            _session.BeginHold(Watch);
            _session.Tick(0.39f);
            _events.Clear();

            _session.CancelHold();

            Assert.That(_events, Is.EqualTo(new[] { $"Hold {Watch} 0.00" }));
            Assert.That(_results, Is.Empty);
            Assert.That(_storyState.Get(StoryFlags.BaoWatchFound), Is.False, "INT-09: no flag on early release");
            Assert.That(_session.GetSpotState(Watch), Is.EqualTo(SpotState.Available));
            Assert.That(_session.RemainingAttempts, Is.EqualTo(3));
            Assert.That(_session.HeldSpotId, Is.Null);

            _session.Tick(1f);
            Assert.That(_results, Is.Empty, "a cancelled hold does not keep running");

            Assert.That(_session.BeginHold(Watch), Is.True);
            _session.Tick(Hold);
            Assert.That(_results.Single().SpotId, Is.EqualTo(Watch));
        }

        [Test]
        public void CancelledIncorrectSpot_UsesNoAttempt()
        {
            UseBudget(1);
            _session.Start(Bao);
            _session.BeginHold(Outfit);
            _session.Tick(0.3f);
            _session.CancelHold();

            Assert.That(_session.RemainingAttempts, Is.EqualTo(1));
            Assert.That(_session.CanInvestigate(Tape), Is.True);
        }

        [Test]
        public void OnlyOneHoldAtATime()
        {
            _session.Start(Bao);
            _session.BeginHold(Outfit);

            Assert.That(_session.BeginHold(Tape), Is.False);
            Assert.That(_session.BeginHold(Outfit), Is.False, "the held spot cannot be held twice");
            Assert.That(_session.SpotIds.Any(_session.CanInvestigate), Is.False);
            Assert.That(_session.HeldSpotId, Is.EqualTo(Outfit));
        }

        [Test]
        public void UnknownSpot_CannotBeHeld()
        {
            _session.Start(Bao);
            Assert.That(_session.CanInvestigate("TEST_MISSING"), Is.False);
            Assert.That(_session.BeginHold("TEST_MISSING"), Is.False);
            Assert.That(_session.BeginHold(null), Is.False);
            Assert.That(_session.GetSpotState("TEST_MISSING"), Is.EqualTo(SpotState.Unseen));
        }

        [Test]
        public void NegativeOrNaNTime_DoesNotAdvanceTheHold()
        {
            _session.Start(Bao);
            _session.BeginHold(Watch);
            _session.Tick(-1f);
            _session.Tick(float.NaN);
            Assert.That(_session.HoldProgress, Is.Zero);
            Assert.That(_results, Is.Empty);
        }

        // ---------- Results ----------

        [Test]
        public void ClueSpot_RevealsTheClue_SetsItsFlag_AndUsesOneAttempt()
        {
            _session.Start(Bao);
            _events.Clear();

            Complete(Watch);

            SpotResult result = _results.Single();
            Assert.That(result.SpotId, Is.EqualTo(Watch));
            Assert.That(result.IsClue, Is.True);
            Assert.That(result.InfoText, Is.EqualTo("Info line."));
            Assert.That(result.ThoughtText, Is.EqualTo("Thought three"));
            Assert.That(result.ConsumedAttempt, Is.True, "DL-495: a completed clue uses an attempt too");
            Assert.That(_storyState.Get(StoryFlags.BaoWatchFound), Is.True);
            Assert.That(_session.RemainingAttempts, Is.EqualTo(2));
            Assert.That(_events.Count(e => e.StartsWith("Attempts")), Is.EqualTo(1));
        }

        [Test]
        public void IncorrectSpot_IsNeutral_GivesNoClueOrFlag_AndUsesOneAttempt()
        {
            _session.Start(Bao);

            Complete(Outfit);

            SpotResult result = _results.Single();
            Assert.That(result.IsClue, Is.False);
            Assert.That(result.ConsumedAttempt, Is.True);
            Assert.That(result.InfoText, Is.Empty);
            Assert.That(result.ThoughtText, Is.EqualTo("Thought one…"));
            Assert.That(_session.RemainingAttempts, Is.EqualTo(2));
            Assert.That(StoryFlags.CreatePrototype1Catalog().Where(f => !f.IsComposite).Any(f => _storyState.Get(f.Id)), Is.False,
                "an incorrect investigation changes no flag");
        }

        [Test]
        public void InvestigatedSpot_CannotBeInvestigatedAgain_EvenInALaterSession()
        {
            _session.Start(Bao);
            Complete(Outfit);
            Assert.That(_session.CanInvestigate(Outfit), Is.False);
            Assert.That(_session.BeginHold(Outfit), Is.False);

            _session.Exit();
            _session.Start(Bao);

            Assert.That(_session.GetSpotState(Outfit), Is.EqualTo(SpotState.Investigated));
            Assert.That(_session.BeginHold(Outfit), Is.False);
            Assert.That(_results.Count, Is.EqualTo(1));
        }

        [Test]
        public void StatesAndAttempts_PersistForTheRun_AndALaterStartOnlyAnnouncesUnseenSpots()
        {
            _session.Start(Bao);
            Complete(Tape);
            _session.Exit();
            _events.Clear();

            _session.Start(Bao);

            Assert.That(_events, Is.EqualTo(new[] { "Started NPC_BAO" }), "spots are already Available or Investigated");
            Assert.That(_session.RemainingAttempts, Is.EqualTo(2));
            Assert.That(_session.GetSpotState(Tape), Is.EqualTo(SpotState.Investigated));
            Assert.That(_session.GetSpotState(Watch), Is.EqualTo(SpotState.Available));
        }


        // ---------- Daily budget, shared by every NPC (DL-495) ----------

        [Test]
        public void ExactlyThreeCompletedInvestigations_ClueOrNot_ThenEverySpotIsBlocked()
        {
            _session.Dispose();
            _session = CreateSession(_config, OtherSet());
            _session.Start(Bao);
            Complete(Outfit);
            Complete(Watch);
            Assert.That(_results.Last().ConsumedAttempt, Is.True, "the clue uses an attempt too");
            Complete(Tape);
            Assert.That(_session.RemainingAttempts, Is.Zero);
            _session.Exit();

            _session.Start(Other);
            Assert.That(_session.RemainingAttempts, Is.Zero, "another NPC has no budget of its own");
            Assert.That(_session.SpotIds.Any(_session.CanInvestigate), Is.False, "a fourth investigation is not possible today");
            Assert.That(_session.BeginHold(Outfit), Is.False);
            Assert.That(_session.GetSpotState(Outfit), Is.EqualTo(SpotState.Available), "blocked, not locked: the state stays Available");
            Assert.That(_results.Count, Is.EqualTo(3));
        }

        [Test]
        public void AtZero_EvenTheClueIsBlocked()
        {
            UseBudget(1);
            _session.Start(Bao);
            Complete(Outfit);
            Assert.That(_events.Last(e => e.StartsWith("Attempts")), Is.EqualTo("Attempts 0"));

            Assert.That(_session.CanInvestigate(Watch), Is.False);
            Assert.That(_session.BeginHold(Watch), Is.False);
            Assert.That(_storyState.Get(StoryFlags.BaoWatchFound), Is.False);
        }

        [Test]
        public void BudgetOfZero_BlocksEverySpotFromTheStart()
        {
            UseBudget(0);
            _session.Start(Bao);

            Assert.That(_session.RemainingAttempts, Is.Zero);
            Assert.That(_session.SpotIds.Any(_session.CanInvestigate), Is.False);
        }

        [Test]
        public void NegativeBudget_MeansNoLimit_AndNoAttemptIsEverConsumed()
        {
            UseBudget(-1);
            _session.Start(Bao);
            Assert.That(_session.RemainingAttempts, Is.EqualTo(-1));

            Complete(Outfit);
            Complete(Tape);
            Complete(Watch);

            Assert.That(_results.All(r => !r.ConsumedAttempt), Is.True);
            Assert.That(_session.RemainingAttempts, Is.EqualTo(-1));
            Assert.That(_events.Any(e => e.StartsWith("Attempts")), Is.False);
        }

        [Test]
        public void Budget_IsSharedAcrossNpcsAndSessions_ExitAndRestartDoNotReset()
        {
            _session.Dispose();
            _session = CreateSession(_config, OtherSet());
            _session.Start(Bao);
            Complete(Outfit);
            _session.Exit();
            Assert.That(_session.RemainingAttempts, Is.EqualTo(2), "valid while inactive too");

            _session.Start(Other);
            Assert.That(_session.RemainingAttempts, Is.EqualTo(2), "starting another NPC does not reset it");
            Complete(Outfit);
            _session.Exit();

            _session.Start(Bao);
            Assert.That(_session.RemainingAttempts, Is.EqualTo(1), "restarting the first NPC does not reset it");
            Complete(Watch);
            Assert.That(_session.RemainingAttempts, Is.Zero);
            Assert.That(_session.CanInvestigate(Tape), Is.False);
        }

        [Test]
        public void ConfigChangeAfterTheRunStarted_DoesNotChangeTheDaysBudget()
        {
            _session.Start(Bao);
            _session.Exit();
            SetConfig(_config, "_dailyInvestigateBudget", 5f);
            _session.Start(Bao);
            Assert.That(_session.RemainingAttempts, Is.EqualTo(3));
        }

        [Test]
        public void NewDay_RestoresTheBudget_AndAnnouncesIt()
        {
            UseBudget(1);
            _session.Start(Bao);
            Complete(Outfit);
            Assert.That(_session.CanInvestigate(Watch), Is.False);
            _events.Clear();

            _session.Budget.StartNewDay();

            Assert.That(_events, Is.EqualTo(new[] { "Attempts 1" }));
            Assert.That(_session.Budget.Day, Is.EqualTo(2));
            Assert.That(_session.CanInvestigate(Watch), Is.True);
            Assert.That(_session.GetSpotState(Outfit), Is.EqualTo(SpotState.Investigated), "spot states are not a daily budget");
        }

        [Test]
        public void BudgetUsedUpDuringAHold_TheHoldEndsWithoutAnInvestigation()
        {
            UseBudget(1);
            _session.Start(Bao);
            _session.BeginHold(Watch);
            _session.Tick(0.2f);
            Assert.That(_session.Budget.TryConsume(), Is.True, "another owner of the shared budget uses the last attempt");

            _session.Tick(1f);

            Assert.That(_results, Is.Empty);
            Assert.That(_session.HeldSpotId, Is.Null);
            Assert.That(_session.GetSpotState(Watch), Is.EqualTo(SpotState.Available));
            Assert.That(_storyState.Get(StoryFlags.BaoWatchFound), Is.False);
        }

        [Test]
        public void ACompletedSpot_UsesOneAttemptOnly_EvenWithMoreTicks()
        {
            _session.Start(Bao);
            Complete(Outfit);
            _session.Tick(1f);
            _session.Tick(1f);

            Assert.That(_session.RemainingAttempts, Is.EqualTo(2));
            Assert.That(_events.Count(e => e.StartsWith("Attempts")), Is.EqualTo(1));
        }

        // ---------- Exit ----------

        [Test]
        public void Exit_CancelsTheHold_ReleasesModeLockAndCamera_ThenRaisesExited()
        {
            _gameState.ModeChanged += args => _events.Add($"Mode {args.Current}");
            _session.Exited += _ => _events.Add($"at Exited: mode {_gameState.CurrentMode}, locked {_inputLock.IsLocked}, camera {_camera.Count}");
            _session.Start(Bao);
            _session.BeginHold(Watch);
            _session.Tick(0.2f);
            _events.Clear();

            _session.Exit();

            Assert.That(_events, Is.EqualTo(new[]
            {
                $"Hold {Watch} 0.00", "Mode Gameplay", "Exited NPC_BAO", "at Exited: mode Gameplay, locked False, camera 0",
            }));
            Assert.That(_results, Is.Empty);
            Assert.That(_storyState.Get(StoryFlags.BaoWatchFound), Is.False);
            Assert.That(_session.IsActive, Is.False);
            Assert.That(_session.HeldSpotId, Is.Null);
            Assert.That(_gameState.ActiveModeCount, Is.Zero);
        }

        [Test]
        public void Exit_RestoresAModeThatWasActiveBefore()
        {
            GameModeHandle cutscene = _gameState.EnterMode(GameMode.Cutscene, this);
            _session.Start(Bao);
            Assert.That(_gameState.CurrentMode, Is.EqualTo(GameMode.FocusView));

            _session.Exit();

            Assert.That(_gameState.CurrentMode, Is.EqualTo(GameMode.Cutscene));
            Assert.That(cutscene.IsActive, Is.True);
            cutscene.Dispose();
        }

        [Test]
        public void ExitTwice_AndDispose_AreSafe()
        {
            _session.Start(Bao);
            _session.Exit();
            _events.Clear();

            _session.Exit();
            _session.Dispose();

            Assert.That(_events, Is.Empty);
            Assert.That(_gameState.ActiveModeCount, Is.Zero);
        }

        [Test]
        public void Dispose_WhileActive_Exits()
        {
            _session.Start(Bao);
            _session.Dispose();

            Assert.That(_session.IsActive, Is.False);
            Assert.That(_events.Last(), Is.EqualTo("Exited NPC_BAO"));
            Assert.That(_camera.Count, Is.Zero);
        }

        [Test]
        public void HoldTickAfterExit_DoesNothing()
        {
            _session.Start(Bao);
            _session.BeginHold(Watch);
            _session.Exit();
            _session.Tick(10f);
            Assert.That(_results, Is.Empty);
        }

        // ---------- Re-entrancy and isolation ----------

        [Test]
        public void ExitInsideStarted_StopsTheSpotAnnouncements_AndLeavesNothingBehind()
        {
            _session.Started += _ => _session.Exit();

            Assert.That(_session.Start(Bao), Is.True);

            Assert.That(_events, Is.EqualTo(new[] { "Started NPC_BAO", "Exited NPC_BAO" }));
            Assert.That(_gameState.ActiveModeCount, Is.Zero);
            Assert.That(_camera.Count, Is.Zero);
        }

        [Test]
        public void ExitInsideSpotStateChanged_DuringCompletion_SkipsTheRemainingEvents_ButKeepsTheData()
        {
            _session.Start(Bao);
            _session.SpotStateChanged += (spot, state) =>
            {
                if (state == SpotState.Investigated)
                {
                    _session.Exit();
                }
            };

            Complete(Watch);

            Assert.That(_results, Is.Empty, "SpotCompleted is not raised after the session ended");
            Assert.That(_storyState.Get(StoryFlags.BaoWatchFound), Is.True, "the flag was set before the events");
            Assert.That(_session.IsActive, Is.False);
            _session.Start(Bao);
            Assert.That(_session.GetSpotState(Watch), Is.EqualTo(SpotState.Investigated));
        }

        [Test]
        public void HoldStartedInsideSpotCompleted_Works()
        {
            _session.Start(Bao);
            _session.SpotCompleted += result =>
            {
                if (result.SpotId == Watch)
                {
                    _session.BeginHold(Outfit);
                }
            };

            Complete(Watch);

            Assert.That(_session.HeldSpotId, Is.EqualTo(Outfit));
        }

        [Test]
        public void ThrowingSubscriber_IsIsolated()
        {
            _session.SpotCompleted += _ => throw new InvalidOperationException("view failure");
            _session.Start(Bao);
            LogAssert.Expect(LogType.Exception, new Regex("view failure"));

            Complete(Tape);

            Assert.That(_results.Single().SpotId, Is.EqualTo(Tape));
            Assert.That(_session.GetSpotState(Tape), Is.EqualTo(SpotState.Investigated));
        }

        [Test]
        public void TwoSetsForTheSameNpc_AreRejected()
        {
            Assert.Throws<ArgumentException>(() =>
                new InvestigateSession(new[] { _baoSet, _baoSet }, _gameState, _storyState, _camera, _mover, _config));
        }

        [Test]
        public void SessionsForDifferentNpcs_KeepSeparateStates_ButShareTheDailyBudget()
        {
            InvestigateSet other = SpotSetLoader.CreateDefault().Load(
                "{ \"npcId\": \"NPC_OTHER\", \"spots\": [ { \"id\": \"TEST_OUTFIT\", \"region\": { \"width\": 1, \"height\": 1 }, " +
                "\"clue\": \"false\", \"thought\": \"t\" } ] }", "Other", out _);
            _mover.Register(Other, new Vector2(3f, 0f), true);
            _session.Dispose();
            _session = new InvestigateSession(new[] { _baoSet, other }, _gameState, _storyState, _camera, _mover, _config);

            _session.Start(Bao);
            _session.BeginHold(Outfit);
            _session.Tick(Hold);
            _session.Exit();
            _session.Start(Other);

            Assert.That(_session.GetSpotState(Outfit), Is.EqualTo(SpotState.Available), "same spot ID, different set");
            Assert.That(_session.RemainingAttempts, Is.EqualTo(2), "one daily budget for every NPC (DL-495)");
            Assert.That(_camera.Current.Center, Is.EqualTo(new Vector2(3f, 1f)));
        }

        // ---------- Configuration ----------

        [Test]
        public void SharedConfig_HasTheInvestigateValues_WithStatusAndSource()
        {
            var tuning = AssetDatabase.LoadAssetAtPath<TuningConfig>("Assets/_Project/Data/TuningConfig.asset");
            InvestigateConfig config = tuning.Investigate;

            Assert.That(config.SpotHoldSeconds.Value, Is.EqualTo(0.4f).Within(1e-6f));
            Assert.That(config.DailyInvestigateBudget.Value, Is.EqualTo(5f), "DL-503: 5 completed investigations per day");
            Assert.That(config.DailyInvestigateBudget.Status, Is.EqualTo(ConfigValueStatus.Confirmed));
            Assert.That(config.FocusViewSize.Value, Is.GreaterThan(0f));
            Assert.That(config.FocusViewSize.Status, Is.EqualTo(ConfigValueStatus.Proposed));
            Assert.That(config.FocusViewOffsetY.Status, Is.EqualTo(ConfigValueStatus.Proposed));
            Assert.That(new[] { config.DailyInvestigateBudget, config.FocusViewSize, config.FocusViewOffsetY }.All(v => v.Source.Length > 0), Is.True);
        }

        // ---------- Helpers ----------

        /// <summary>A new session whose daily budget is read from the config now (DL-495: the budget is fixed when the run starts).</summary>
        private void UseBudget(int budget)
        {
            _session.Dispose();
            SetConfig(_config, "_dailyInvestigateBudget", budget);
            _session = CreateSession(_config);
        }

        /// <summary>A second NPC with one non-clue spot (same spot ID as Báo's outfit).</summary>
        private InvestigateSet OtherSet()
        {
            _mover.Register(Other, new Vector2(3f, 0f), true);
            return SpotSetLoader.CreateDefault().Load(
                "{ \"npcId\": \"NPC_OTHER\", \"spots\": [ { \"id\": \"TEST_OUTFIT\", \"region\": { \"width\": 1, \"height\": 1 }, " +
                "\"clue\": \"false\", \"thought\": \"t\" } ] }", "Other", out _);
        }

        private InvestigateSession CreateSession(InvestigateConfig config, InvestigateSet extra = null)
        {
            InvestigateSet[] sets = extra != null ? new[] { _baoSet, extra } : new[] { _baoSet };
            var session = new InvestigateSession(sets, _gameState, _storyState, _camera, _mover, config);
            session.Started += npc => _events.Add($"Started {npc}");
            session.SpotStateChanged += (spot, state) => _events.Add($"State {spot} {state}");
            session.HoldProgressChanged += (spot, progress) =>
                _events.Add($"Hold {spot} {progress.ToString("0.00", CultureInfo.InvariantCulture)}");
            session.RemainingAttemptsChanged += value => _events.Add($"Attempts {value}");
            session.SpotCompleted += result =>
            {
                _results.Add(result);
                _events.Add($"Completed {result.SpotId} clue={result.IsClue} consumed={result.ConsumedAttempt}");
            };
            session.Exited += npc => _events.Add($"Exited {npc}");
            return session;
        }

        private void Complete(string spotId)
        {
            Assert.That(_session.BeginHold(spotId), Is.True, $"BeginHold({spotId})");
            _session.Tick(Hold);
        }

        private static InvestigateConfig CreateConfig(float holdSeconds, float budget)
        {
            var config = ScriptableObject.CreateInstance<InvestigateConfig>();
            SetConfig(config, "_spotHoldSeconds", holdSeconds);
            SetConfig(config, "_dailyInvestigateBudget", budget);
            SetConfig(config, "_focusViewSize", 1.5f);
            SetConfig(config, "_focusViewOffsetY", 1f);
            return config;
        }

        private static void SetConfig(InvestigateConfig config, string field, float value)
        {
            var serialized = new SerializedObject(config);
            serialized.FindProperty(field + "._value").floatValue = value;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }
    }
}
