using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using CongQuaExpress.Core;
using CongQuaExpress.Dialogue;
using CongQuaExpress.Interaction;
using CongQuaExpress.NPC;
using CongQuaExpress.Player;
using CongQuaExpress.Systems;
using CongQuaExpress.Train;
using CongQuaExpress.UI;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.TestTools;
using Object = UnityEngine.Object;

namespace CongQuaExpress.Tests.EditMode
{
    /// <summary>
    /// P1-33 Báo's event end to end with the real systems and Báo's real data (P1-32): EventDirector + command queue, DialogueRunner, StoryState,
    /// MeritLedger (shared config), SeatRegistry, NpcMover, InvestigateSession. Only the player (stand-up) and the thought view are test
    /// doubles. Covers the trigger and its wait conditions, the approach, the dialogue sequence, every branch (give seat, refuse, Investigate
    /// and Expose), DL-483 (flag and Merit only after an accepted transfer), the step-table failures and the recovery paths.
    /// </summary>
    public sealed class BaoEventFlowTests
    {
        private static readonly SeatId PlayerSeat = new SeatId("T1-04");
        private static readonly SeatId OtherSeat = new SeatId("T1-05");
        private static readonly SeatOccupant Passenger = SeatOccupant.ForNpc(new NpcId("BG_T1_05"));
        private static readonly NpcId Bao = new NpcId(NpcIds.Bao);
        private static readonly SeatOccupant BaoOccupant = SeatOccupant.ForNpc(Bao);
        private const float DoorX = 6.5f;
        private const float ConnectorX = 18f;
        private const float AnchorX = 10.75f;

        private readonly List<Object> _created = new List<Object>();
        private TuningConfig _tuning;
        private EventConfig _events;
        private InputLock _inputLock;
        private GameState _gameState;
        private StoryState _story;
        private MeritLedger _merit;
        private EventDirector _director;
        private DialogueRunner _runner;
        private RecordingView _view;
        private SeatRegistry _seats;
        private FakePlayer _player;
        private NpcMover _mover;
        private InvestigateSession _investigate;
        private FakeThought _thought;
        private BaoEventFlow _flow;

        [SetUp]
        public void SetUp()
        {
            _tuning = AssetDatabase.LoadAssetAtPath<TuningConfig>("Assets/_Project/Data/TuningConfig.asset");
            _events = ScriptableObject.CreateInstance<EventConfig>();
            _created.Add(_events);
            SetEvent("_baoStopOffsetX", 2.85f);
            SetEvent("_standUpTimeoutSeconds", 5f);
            SetEvent("_arrivalTimeoutSeconds", 10f);

            _inputLock = new InputLock();
            _gameState = new GameState(_inputLock);
            _story = new StoryState();
            _merit = new MeritLedger(_tuning.Merit);
            _director = new EventDirector(new ConditionEvaluator(_story));
            var files = new[]
            {
                AssetDatabase.LoadAssetAtPath<TextAsset>("Assets/_Project/Data/Dialogue/D1_BAO_INTRO.json"),
                AssetDatabase.LoadAssetAtPath<TextAsset>("Assets/_Project/Data/Dialogue/D1_BAO_REQUEST.json"),
            };
            DialogueLibrary library = DialogueLibrary.Build(DialogueLoader.CreateDefault(_tuning.Merit), files, out _);
            _view = new RecordingView();
            _runner = new DialogueRunner(library, _gameState, _view, _story, new ConditionEvaluator(_story), _merit, _director.Commands);
            _director.BindDialogueRunner(_runner);

            _seats = new SeatRegistry(new[]
            {
                new KeyValuePair<SeatId, Vector2>(PlayerSeat, new Vector2(AnchorX, 0.6f)),
                new KeyValuePair<SeatId, Vector2>(OtherSeat, new Vector2(12f, 0.6f)),
            });
            _seats.PlaceInitial(PlayerSeat, SeatOccupant.Player, false);
            _seats.PlaceInitial(OtherSeat, Passenger, false); // DL-505: the car is full, so the request makes sense
            _player = new FakePlayer(_seats) { CurrentSeat = PlayerSeat };

            _mover = new NpcMover(() => 2f);
            _mover.Register(Bao, new Vector2(0f, 0f), false);
            InvestigateSet set = SpotSetLoader.CreateDefault().Load(
                AssetDatabase.LoadAssetAtPath<TextAsset>("Assets/_Project/Data/Investigate/BAO.json").text, "BAO", out _);
            _investigate = new InvestigateSession(new[] { set }, _gameState, _story, new CameraOverrideStack(), _mover, _tuning.Investigate);
            _thought = new FakeThought();
            _flow = new BaoEventFlow(_director, _runner, _story, _merit, _seats, _player, _mover, _investigate, _thought, _gameState, _events,
                _ => DoorX, _ => ConnectorX, 0f);
        }

        [TearDown]
        public void TearDown()
        {
            _flow.Dispose();
            _investigate.Dispose();
            _runner.Dispose();
            _director.Dispose();
            foreach (Object created in _created)
            {
                Object.DestroyImmediate(created);
            }

            _created.Clear();
        }

        // ---------- Trigger and approach ----------

        [Test]
        public void StationOne_WhilePlayerStands_Waits_ThenStartsOnceSeated()
        {
            _seats.Release(PlayerSeat, SeatOccupant.Player);
            _player.CurrentSeat = null;

            _director.NotifyStationArrived(1);
            Tick();
            Assert.That(_flow.State, Is.EqualTo(EventRunState.NotRun), "DL-482 (1): waits while the player stands");

            _seats.TryOccupy(PlayerSeat, SeatOccupant.Player);
            _player.CurrentSeat = PlayerSeat;
            Tick();

            Assert.That(_flow.State, Is.EqualTo(EventRunState.Running));
            Assert.That(_flow.Step, Is.EqualTo(BaoEventStep.Approaching));
        }

        [Test]
        public void StartAllowedFalse_BaoDoesNotStart_UntilItIsTrue()
        {
            bool dayOne = false; // Phase B: the host allows the Day 1 events only on day 1
            _flow.StartAllowed = () => dayOne;

            _director.NotifyStationArrived(1);
            Tick();
            Assert.That(_flow.State, Is.EqualTo(EventRunState.NotRun));

            dayOne = true;
            Tick();
            Assert.That(_flow.State, Is.EqualTo(EventRunState.Running));
        }

        [Test]
        public void AFreeSeatInThePlayersCar_BaoWaits_UntilTheCarIsFull()
        {
            _seats.Release(OtherSeat, Passenger);

            _director.NotifyStationArrived(1);
            Tick();
            Assert.That(_flow.State, Is.EqualTo(EventRunState.NotRun), "DL-505: nobody asks for a seat while another one is free");

            _seats.PlaceInitial(OtherSeat, Passenger, false);
            Tick();
            Assert.That(_flow.State, Is.EqualTo(EventRunState.Running));
        }

        [Test]
        public void OtherStations_DoNotTrigger()
        {
            _director.NotifyStationArrived(0);
            _director.NotifyStationArrived(2);
            Tick();
            Assert.That(_flow.State, Is.EqualTo(EventRunState.NotRun));
        }

        [Test]
        public void Approach_EntersAtTheDoor_InCutscene_WalksToTheStopPoint_ThenTheIntroStarts()
        {
            _director.NotifyStationArrived(1);
            Tick();
            Assert.That(_mover.TryGetPosition(Bao, out Vector2 start), Is.True);
            Assert.That(start.x, Is.EqualTo(DoorX), "nearest door of the player's car");
            Assert.That(_gameState.CurrentMode, Is.EqualTo(GameMode.Cutscene), "DL-482 (4)");
            Assert.That(_runner.IsRunning, Is.False);

            WalkUntilArrived();
            _mover.TryGetPosition(Bao, out Vector2 stop);
            Assert.That(stop.x, Is.EqualTo(AnchorX + 2.85f).Within(1e-4f), "seat anchor + configured offset");
            Tick();

            Assert.That(_runner.CurrentDialogueId, Is.EqualTo(BaoEventFlow.IntroDialogue));
            Assert.That(_view.Lines.First().Text, Is.EqualTo("Ê nhóc, cho anh ngồi ghế này được không?"));
            Assert.That(_gameState.CurrentMode, Is.EqualTo(GameMode.Dialogue), "the Cutscene handle was released before the dialogue");
        }

        [Test]
        public void IntroThenRequest_ReachesTheThreeChoices()
        {
            ReachChoices();

            Assert.That(_runner.CurrentDialogueId, Is.EqualTo(BaoEventFlow.RequestDialogue));
            Assert.That(_view.Choices.Last(), Is.EqualTo(new[] { "Được thôi...", "Không, tôi cũng mệt mà.", "Khoảng cách chạy?", "Investigate" }));
            Assert.That(_view.Lines.Select(l => l.Text).Take(2), Is.EqualTo(new[]
            {
                "Ê nhóc, cho anh ngồi ghế này được không?",
                "Anh mới thi chạy Marathon nên giờ mệt vãi!",
            }));
        }

        // ---------- Investigate unlock (user 2026-12-10) ----------

        [Test]
        public void AfterIntro_TheUnlockWindowPlays_ThenTheChoicesOfferInvestigate()
        {
            var window = new FakeSystemView();
            using (var unlock = new InvestigateUnlock(_gameState, window, 5, null, _investigate))
            {
                _runner.ChoiceFilter = unlock.IsChoiceAvailable;
                _flow.AfterIntro = unlock.TryPlay;
                Assert.That(unlock.IsUnlocked, Is.False);

                ReachIntro();
                Advance();
                Tick();
                Assert.That(_flow.Step, Is.EqualTo(BaoEventStep.SkillUnlock));
                Assert.That(unlock.IsPlaying, Is.True, "the system window follows Báo's first line");
                Assert.That(_gameState.CurrentMode, Is.EqualTo(GameMode.Cutscene));
                Assert.That(window.Steps.Where(st => st.Kind == OpeningSystemStepKind.Window).Select(st => st.Text).Last(),
                    Does.Contain("Giới hạn: 5 lượt mỗi ngày.").And.Contain("kính lúp"));
                Assert.That(window.Steps[0].Kind, Is.EqualTo(OpeningSystemStepKind.QuickChime), "a quick chime, no start delay");
                Assert.That(unlock.HintWanted, Is.False, "no hint before the window ends");
                Tick();
                Assert.That(_runner.IsRunning, Is.False, "the request waits for the window");

                window.Finish(false);
                Assert.That(unlock.IsUnlocked, Is.True);
                Tick();
                Assert.That(_runner.CurrentDialogueId, Is.EqualTo(BaoEventFlow.RequestDialogue));
                Assert.That(_view.Choices.Last(), Does.Contain("Investigate"));
                Assert.That(unlock.TryPlay(() => Assert.Fail("no second window")), Is.False, "the window plays once");
                Assert.That(unlock.HintWanted, Is.True, "DL-558: the icon is marked until the first Investigate");

                Choose(_view.Choices.Last().ToList().IndexOf("Investigate"));
                Tick();
                Assert.That(_investigate.IsActive, Is.True);
                Assert.That(unlock.HintWanted, Is.False, "the first Investigate ends the hint");
            }
        }

        [Test]
        public void WhileLocked_InvestigateChoicesAreHidden_OtherChoicesStay()
        {
            var window = new FakeSystemView();
            using (var unlock = new InvestigateUnlock(_gameState, window, 5))
            {
                _runner.ChoiceFilter = unlock.IsChoiceAvailable;
                ReachChoices(); // no AfterIntro hook: the request follows at once, still locked

                Assert.That(_view.Choices.Last(), Is.EqualTo(new[] { "Được thôi...", "Không, tôi cũng mệt mà.", "Khoảng cách chạy?" }));
            }
        }

        [Test]
        public void UnlockedAnyway_NoWindow_AndSkipAlsoUnlocks()
        {
            bool dayTwo = true;
            var window = new FakeSystemView();
            using (var unlock = new InvestigateUnlock(_gameState, window, 5, () => dayTwo))
            {
                Assert.That(unlock.TryPlay(() => { }), Is.False, "day 2+: already unlocked");
                dayTwo = false;
                int calls = 0;
                Assert.That(unlock.TryPlay(() => calls++), Is.True);
                Assert.That(unlock.Skip(), Is.True);
                Assert.That(unlock.IsUnlocked, Is.True);
                Assert.That(calls, Is.EqualTo(1));
                Assert.That(_gameState.CurrentMode, Is.EqualTo(GameMode.Gameplay), "the window releases its Cutscene mode");
            }

            Assert.That(InvestigateUnlock.Script(-1).Any(st => st.Text.Contains("Giới hạn")), Is.False, "no limit line when unlimited");
        }

        // ---------- Investigate guide (DL-559) ----------

        [Test]
        public void Guide_OpensShortlyAfterTheFirstInvestigate_HoldsCutscene_AndPlaysOnce()
        {
            var window = new FakeSystemView();
            using (var guide = new InvestigateGuide(_gameState, window, _investigate))
            {
                Assert.That(_investigate.Start(Bao), Is.True);
                Assert.That(guide.IsPending, Is.True);
                guide.Tick(InvestigateGuide.StartDelaySeconds * 0.5f);
                Assert.That(guide.IsPlaying, Is.False, "waits for the Focus View backdrop");
                guide.Tick(InvestigateGuide.StartDelaySeconds);
                Assert.That(guide.IsPlaying, Is.True);
                Assert.That(_gameState.CurrentMode, Is.EqualTo(GameMode.Cutscene), "over the Focus View");
                Assert.That(window.Steps[0].Kind, Is.EqualTo(OpeningSystemStepKind.QuickChime));
                Assert.That(string.Join(" ", window.Steps.Select(st => st.Text)), Does.Contain("Hãy thử điều tra"));
                Assert.That(window.Steps.Count(st => st.Kind == OpeningSystemStepKind.Window), Is.EqualTo(1),
                    "DL-570: one short page in the mascot's bubble");

                window.Finish(false);
                Assert.That(guide.IsPlaying, Is.False);
                Assert.That(_gameState.CurrentMode, Is.EqualTo(GameMode.FocusView), "back to the Investigate screen");

                _investigate.Exit();
                _investigate.Start(Bao);
                Assert.That(guide.IsPending, Is.False, "plays once per run");
            }
        }

        [Test]
        public void Guide_LeavingBeforeTheDelay_TriesAgainNextTime_AndDisabledNeverStarts()
        {
            var window = new FakeSystemView();
            using (var guide = new InvestigateGuide(_gameState, window, _investigate))
            {
                _investigate.Start(Bao);
                _investigate.Exit();
                guide.Tick(1f);
                Assert.That(guide.IsPlaying, Is.False);
                Assert.That(guide.HasPlayed, Is.False);

                guide.Enabled = false;
                _investigate.Start(Bao);
                Assert.That(guide.IsPending, Is.False);
                _investigate.Exit();

                guide.Enabled = true;
                _investigate.Start(Bao);
                guide.Tick(1f);
                Assert.That(guide.IsPlaying, Is.True, "the next Investigate shows it");
                guide.Skip();
            }

            using (var dayTwo = new InvestigateGuide(_gameState, new FakeSystemView(), _investigate, () => false))
            {
                _investigate.Exit();
                _investigate.Start(Bao);
                Assert.That(dayTwo.IsPending, Is.False, "shouldPlay false (day 2+)");
            }
        }

        // ---------- Branch A: give the seat ----------

        [Test]
        public void GiveSeat_FlagAndMeritOnlyAfterAnAcceptedTransfer_ThenTheThought()
        {
            ReachChoices();
            Choose(0);
            Advance(); // "Được thôi, anh cứ ngồi đi ạ." → end
            Tick();

            Assert.That(_flow.Step, Is.EqualTo(BaoEventStep.Transfer));
            Assert.That(_player.StandUpRequests, Is.EqualTo(1));
            Assert.That(_seats.GetPendingTransfer(PlayerSeat), Is.EqualTo(BaoOccupant));
            Assert.That(_gameState.CurrentMode, Is.EqualTo(GameMode.Cutscene));
            Assert.That(_story.Get(StoryFlags.BaoSeatGiven), Is.False, "DL-483: nothing is written before the transfer succeeds");
            Assert.That(_merit.DailyMerit, Is.Zero);
            Assert.That(_thought.Shown, Is.Empty, "the Branch A thought waits for the transfer");

            _player.FinishStandUp();
            Assert.That(_seats.GetState(PlayerSeat), Is.EqualTo(SeatState.Reserved));
            Assert.That(_flow.Step, Is.EqualTo(BaoEventStep.TransferWalk));
            Assert.That(_story.Get(StoryFlags.BaoSeatGiven), Is.False);
            WalkUntilArrived();

            Assert.That(_seats.GetState(PlayerSeat), Is.EqualTo(SeatState.OccupiedByNpc));
            Assert.That(_seats.GetOccupant(PlayerSeat), Is.EqualTo(BaoOccupant));
            Assert.That(_story.Get(StoryFlags.BaoSeatGiven), Is.True);
            Assert.That(_merit.HasAwarded(MeritAwards.BaoSeatGiven), Is.True);
            Assert.That(_merit.DailyMerit, Is.EqualTo(1));
            Assert.That(_thought.Shown, Is.EqualTo(new[] { "Chắc mình nên đi coi mấy toa khác còn ghế không." }));
            Assert.That(_flow.State, Is.EqualTo(EventRunState.Done));
            Assert.That(_flow.Outcome, Is.EqualTo("seat given"));
            Assert.That(_gameState.ActiveModeCount, Is.Zero);
            Assert.That(_inputLock.IsLocked, Is.False);
        }

        [Test]
        public void GiveSeat_StandUpTimeout_CancelsTheTransfer_PlayerKeepsTheSeat_NoFlagOrMerit()
        {
            ReachChoices();
            Choose(0);
            Advance();
            Tick();
            LogAssert.Expect(LogType.Warning, new Regex("did not stand up in time"));
            LogAssert.Expect(LogType.Warning, new Regex("Recovery: stand-up timeout"));

            Tick(6f);

            Assert.That(_seats.GetState(PlayerSeat), Is.EqualTo(SeatState.OccupiedByPlayer));
            Assert.That(_seats.GetPendingTransfer(PlayerSeat).IsNone, Is.True);
            Assert.That(_story.Get(StoryFlags.BaoSeatGiven), Is.False);
            Assert.That(_merit.DailyMerit, Is.Zero);
            Assert.That(_mover.IsPresent(Bao), Is.False, "Báo is hidden by the recovery");
            Assert.That(_flow.Outcome, Does.StartWith("aborted"));
            Assert.That(_gameState.ActiveModeCount, Is.Zero);
            Assert.That(_thought.Shown, Is.Empty, "the queued thought is dropped");
        }

        [Test]
        public void GiveSeat_RejectedCompletion_ReleasesTheSeat_BaoLeaves_NoFlagOrMerit()
        {
            ReachChoices();
            Choose(0);
            Advance();
            Tick();
            _player.FinishStandUp();
            // Something else frees the reservation before Báo arrives (CompleteTransfer will be rejected).
            _seats.Release(PlayerSeat, BaoOccupant);
            LogAssert.Expect(LogType.Warning, new Regex("CompleteTransfer"));
            WalkUntilArrived();

            Assert.That(_seats.GetState(PlayerSeat), Is.EqualTo(SeatState.Free), "never left Reserved");
            Assert.That(_story.Get(StoryFlags.BaoSeatGiven), Is.False);
            Assert.That(_merit.DailyMerit, Is.Zero);
            // The helper keeps walking while Báo moves, so he has already left through the connector.
            Assert.That(_mover.IsPresent(Bao), Is.False);
            Assert.That(_flow.Outcome, Is.EqualTo("failed: transfer rejected"));
            Assert.That(_flow.State, Is.EqualTo(EventRunState.Done));
        }

        // ---------- Branch B: refuse ----------

        [Test]
        public void Refuse_SetsTheFlag_BaoWalksToTheConnectorAndIsHidden_PlayerKeepsTheSeat()
        {
            ReachChoices();
            Choose(1);
            Assert.That(_view.Lines.Last().Text, Is.EqualTo("À, không sao đâu. Anh hỏi thử thôi."));
            Advance();
            Tick();

            Assert.That(_story.Get(StoryFlags.BaoSeatRefused), Is.True);
            Assert.That(_flow.Step, Is.EqualTo(BaoEventStep.Leaving));
            WalkUntilArrived();

            Assert.That(_mover.IsPresent(Bao), Is.False);
            Assert.That(_flow.Outcome, Is.EqualTo("left"));
            Assert.That(_seats.GetState(PlayerSeat), Is.EqualTo(SeatState.OccupiedByPlayer));
            Assert.That(_merit.DailyMerit, Is.Zero);
        }

        // ---------- Branch C: Investigate, then Expose ----------

        [Test]
        public void Investigate_OpensAfterTheDialogue_ExitReturnsToTheChoices_WatchUnlocksExpose()
        {
            ReachChoices();
            Choose(3);
            Assert.That(_investigate.IsActive, Is.False, "never inside the choice (DL-473)");
            Tick();
            Assert.That(_investigate.IsActive, Is.True);
            Assert.That(_flow.Step, Is.EqualTo(BaoEventStep.Investigating));

            Assert.That(_investigate.BeginHold("BAO_WATCH"), Is.True);
            _investigate.Tick(1f);
            _investigate.Exit();
            Tick();

            Assert.That(_runner.CurrentDialogueId, Is.EqualTo(BaoEventFlow.RequestDialogue), "DL-475: the request starts again");
            Assert.That(_view.Choices.Last().Last(), Is.EqualTo("Anh chỉ mới chạy 300m thôi mà..."));

            Choose(4);
            Advance();
            Advance();
            Advance();
            Tick();
            Assert.That(_story.Get(StoryFlags.BaoExposed), Is.True);
            WalkUntilArrived();
            Assert.That(_flow.Outcome, Is.EqualTo("left"));
            Assert.That(_merit.DailyMerit, Is.Zero, "Expose changes no Merit");
        }

        [Test]
        public void Investigate_WithoutTheClue_TheChoicesStayTheSame_AndTheStoryCanStillEnd()
        {
            ReachChoices();
            Choose(3);
            Tick();
            _investigate.BeginHold("BAO_OUTFIT");
            _investigate.Tick(1f);
            _investigate.Exit();
            Tick();

            Assert.That(_view.Choices.Last(), Is.EqualTo(new[] { "Được thôi...", "Không, tôi cũng mệt mà.", "Khoảng cách chạy?", "Investigate" }));
            Choose(1);
            Advance();
            Tick();
            WalkUntilArrived();
            Assert.That(_flow.State, Is.EqualTo(EventRunState.Done));
        }

        // ---------- Recovery ----------

        [Test]
        public void AbortedIntro_Recovers_BaoHidden_NoModeLeft_EventDone()
        {
            ReachIntro();
            LogAssert.Expect(LogType.Warning, new Regex("Recovery: dialogue 'D1_BAO_INTRO' aborted"));

            _runner.Abort();

            Assert.That(_mover.IsPresent(Bao), Is.False);
            Assert.That(_flow.State, Is.EqualTo(EventRunState.Done));
            Assert.That(_gameState.ActiveModeCount, Is.Zero);
            Assert.That(_inputLock.IsLocked, Is.False);
        }

        [Test]
        public void AbortedRequest_AfterChoosingA_DiscardsTheTransfer()
        {
            ReachChoices();
            Choose(0);
            LogAssert.Expect(LogType.Warning, new Regex("Recovery: dialogue 'D1_BAO_REQUEST' aborted"));

            _runner.Abort();
            Tick();

            Assert.That(_player.StandUpRequests, Is.Zero, "DL-476: the recorded BAO_GIVE_SEAT is discarded");
            Assert.That(_seats.GetPendingTransfer(PlayerSeat).IsNone, Is.True);
            Assert.That(_seats.GetState(PlayerSeat), Is.EqualTo(SeatState.OccupiedByPlayer));
            Assert.That(_story.Get(StoryFlags.BaoSeatGiven), Is.False);
            Assert.That(_flow.State, Is.EqualTo(EventRunState.Done));
        }

        [Test]
        public void TheEventRunsOnce_AStationReportAfterwardsChangesNothing()
        {
            ReachChoices();
            Choose(1);
            Advance();
            Tick();
            WalkUntilArrived();

            _director.NotifyStationArrived(1);
            Tick();

            Assert.That(_flow.State, Is.EqualTo(EventRunState.Done));
            Assert.That(_mover.IsPresent(Bao), Is.False);
            Assert.That(_runner.IsRunning, Is.False);
        }

        [Test]
        public void ApproachTimeout_SnapsToTheStopPoint_AndContinues()
        {
            _director.NotifyStationArrived(1);
            Tick();
            LogAssert.Expect(LogType.Warning, new Regex("Approach timed out"));

            _flow.Tick(11f); // the mover is not ticked: the walk never arrives
            Tick();

            Assert.That(_runner.CurrentDialogueId, Is.EqualTo(BaoEventFlow.IntroDialogue));
        }

        [Test]
        public void AnotherDialogueRunning_TheIntroWaitsForItToEnd()
        {
            _director.NotifyStationArrived(1);
            Tick();
            _mover.Tick(10f);
            // Another dialogue starts at the same moment the intro is due (DL-482 (4)).
            _runner.StartDialogue(BaoEventFlow.RequestDialogue, new DialogueContext(new NpcId("NPC_OTHER"), DialogueStartSource.PlayerInteraction));
            Tick();
            Assert.That(_runner.CurrentDialogueId, Is.EqualTo(BaoEventFlow.RequestDialogue));

            _runner.Abort();
            Tick();
            Assert.That(_runner.CurrentDialogueId, Is.EqualTo(BaoEventFlow.IntroDialogue));
        }

        // ---------- Helpers ----------

        private void Tick(float deltaTime = 0.016f)
        {
            _director.Tick();
            _flow.Tick(deltaTime);
        }

        private void WalkUntilArrived()
        {
            for (int i = 0; i < 400 && _mover.IsMoving(Bao); i++)
            {
                _mover.Tick(0.1f);
            }

            _mover.Tick(0.1f);
        }

        private void ReachIntro()
        {
            _director.NotifyStationArrived(1);
            Tick();
            WalkUntilArrived();
            Tick();
            Assert.That(_runner.CurrentDialogueId, Is.EqualTo(BaoEventFlow.IntroDialogue));
        }

        private void ReachChoices()
        {
            ReachIntro();
            Advance();
            Advance();
            Tick();
            Assert.That(_runner.CurrentDialogueId, Is.EqualTo(BaoEventFlow.RequestDialogue));
        }

        private void Advance() => _view.RaiseAdvance();

        private void Choose(int index) => _view.RaiseChoice(index);

        private void SetEvent(string field, float value)
        {
            var serialized = new SerializedObject(_events);
            serialized.FindProperty(field + "._value").floatValue = value;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        private sealed class FakePlayer : IPlayer
        {
            private readonly SeatRegistry _seats;

            public FakePlayer(SeatRegistry seats)
            {
                _seats = seats;
            }

            public SeatId? CurrentSeat { get; set; }

            public Vector2 InteractionOrigin => Vector2.zero;

            public int StandUpRequests { get; private set; }

            public void RequestStandUp() => StandUpRequests++;

            /// <summary>What the real player does when its stand-up completes: it releases its seat.</summary>
            public void FinishStandUp()
            {
                _seats.Release(CurrentSeat.Value, SeatOccupant.Player);
                CurrentSeat = null;
            }
        }

        private sealed class FakeThought : IThoughtView
        {
            public event Action Closed;

            public List<string> Shown { get; } = new List<string>();

            public bool IsShowing { get; private set; }

            public void ShowThought(string text)
            {
                Shown.Add(text);
                IsShowing = true;
            }

            public void Hide() => IsShowing = false;

            public void Close()
            {
                IsShowing = false;
                Closed?.Invoke();
            }
        }

        private sealed class FakeSystemView : IOpeningSystemView
        {
            private Action<bool> _finished;

            public IReadOnlyList<OpeningSystemStep> Steps { get; private set; } = Array.Empty<OpeningSystemStep>();

            public void Play(IReadOnlyList<OpeningSystemStep> steps, Action<bool> finished)
            {
                Steps = steps;
                _finished = finished;
            }

            public void Stop() { }

            public void Finish(bool skipped) => _finished?.Invoke(skipped);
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
