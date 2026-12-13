using System;
using System.Collections.Generic;
using System.Linq;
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
using Object = UnityEngine.Object;

namespace CongQuaExpress.Tests.EditMode
{
    /// <summary>
    /// The integrated slice (DL-488 – DL-492) end to end with the real systems and the real data: TrainJourney, EventDirector + command
    /// queue, DialogueRunner, StoryState, MeritLedger (shared config), SeatRegistry, NpcMover, InvestigateSession, Báo / Quân / girl flows
    /// and the seat-change confirmation. Test doubles: the player (stand-up, sit), the thought view and the yes/no prompt.
    /// </summary>
    public sealed class JourneySliceTests
    {
        // DL-505: car 1 is full (seat requests need it), so the free seats the player can move to are in car 2.
        private static readonly SeatId FarSeat = new SeatId("T2-04");
        private static readonly SeatId SpareSeat = new SeatId("T2-05");
        private static readonly SeatId PlayerSeat = new SeatId("T1-04");
        private static readonly SeatId GirlSeat = new SeatId("T1-03");
        private static readonly SeatId StandSeat = new SeatId("T1-09");
        private static readonly NpcId Bao = new NpcId(NpcIds.Bao);
        private static readonly NpcId Quan = new NpcId(NpcIds.Quan);
        private static readonly NpcId Girl = new NpcId(NpcIds.PinkHairGirl);
        private static readonly NpcId Worker = new NpcId(NpcIds.Worker);
        private const float StandX = 21.25f - 0.9f;
        private const float GirlStandX = StandX + EventConfig.DefaultGirlStandOffsetX;

        private readonly List<Object> _created = new List<Object>();
        private TuningConfig _tuning;
        private EventConfig _events;
        private InputLock _inputLock;
        private GameState _gameState;
        private StoryState _story;
        private MeritLedger _merit;
        private EventDirector _director;
        private TrainJourney _journey;
        private DialogueRunner _runner;
        private RecordingView _view;
        private SeatRegistry _seats;
        private FakePlayer _player;
        private NpcMover _mover;
        private InvestigateSession _investigate;
        private FakeThought _thought;
        private FakePrompt _prompt;
        private BaoEventFlow _bao;
        private QuanEventFlow _quan;
        private WorkerEventFlow _worker;
        private GirlSeatChangeFlow _girl;
        private SeatChangeConfirmation _seatChange;

        [SetUp]
        public void SetUp()
        {
            _tuning = AssetDatabase.LoadAssetAtPath<TuningConfig>("Assets/_Project/Data/TuningConfig.asset");
            _events = ScriptableObject.CreateInstance<EventConfig>();
            _created.Add(_events);
            var serialized = new SerializedObject(_events);
            Set(serialized, "_baoStopOffsetX", 2.85f);
            Set(serialized, "_standUpTimeoutSeconds", 5f);
            Set(serialized, "_arrivalTimeoutSeconds", 10f);
            Set(serialized, "_baoRefuseStationCost", 0f); // DL-581: a refusal no longer moves the train at once
            Set(serialized, "_baoExposeStationCost", 0f);
            Set(serialized, "_seatChangeStationCost", 1f);
            Set(serialized, "_quanRefuseStationCost", 0f);
            Set(serialized, "_girlSeatChangeStationCost", 1f);
            Set(serialized, "_quanStopOffsetX", 1.85f);
            Set(serialized, "_quanStandOffsetX", -0.9f);
            serialized.FindProperty("_quanStandSeat").stringValue = StandSeat.Value;
            serialized.ApplyModifiedPropertiesWithoutUndo();

            _inputLock = new InputLock();
            _gameState = new GameState(_inputLock);
            _story = new StoryState();
            _merit = new MeritLedger(_tuning.Merit);
            _director = new EventDirector(new ConditionEvaluator(_story));
            _journey = new TrainJourney();
            _journey.StationArrived += _director.NotifyStationArrived;
            _journey.RegisterSpendCommand(_director.Commands);

            string[] dialogues = { "D1_BAO_INTRO", "D1_BAO_REQUEST", "D1_QUAN_INTRO", "D1_QUAN_REQUEST", "D1_PINK_HAIR_GIRL", "D1_GIRL_CONFRONT", "D1_GIRL_CONFRONT_END", "D1_GIRL_CALL_QUAN", "D1_QUAN_SEATED", "D1_KHANH", "D1_KHANH_GIRLFRIEND", "D1_CHUONG", "D1_WORKER_INTRO", "D1_WORKER_REQUEST" };
            DialogueLibrary library = DialogueLibrary.Build(DialogueLoader.CreateDefault(_tuning.Merit),
                dialogues.Select(name => AssetDatabase.LoadAssetAtPath<TextAsset>($"Assets/_Project/Data/Dialogue/{name}.json")).ToArray(),
                out IReadOnlyList<DialogueIssue> issues);
            Assert.That(issues.Where(i => i.IsError), Is.Empty, string.Join("\n", issues));
            _view = new RecordingView();
            _runner = new DialogueRunner(library, _gameState, _view, _story, new ConditionEvaluator(_story), _merit, _director.Commands);
            _director.BindDialogueRunner(_runner);

            _seats = new SeatRegistry(new[]
            {
                new KeyValuePair<SeatId, Vector2>(FarSeat, new Vector2(2.5f, 0f)),
                new KeyValuePair<SeatId, Vector2>(PlayerSeat, new Vector2(10.75f, 0f)),
                new KeyValuePair<SeatId, Vector2>(GirlSeat, new Vector2(9.75f, 0f)),
                new KeyValuePair<SeatId, Vector2>(StandSeat, new Vector2(21.25f, 0f)),
                new KeyValuePair<SeatId, Vector2>(SpareSeat, new Vector2(3.5f, 0f)),
            });
            _seats.PlaceInitial(GirlSeat, SeatOccupant.ForNpc(Girl), false);
            _seats.PlaceInitial(StandSeat, SeatOccupant.ForNpc(new NpcId("BG_T1_09")), false);
            _seats.PlaceInitial(PlayerSeat, SeatOccupant.Player, false);
            _player = new FakePlayer(_seats) { CurrentSeat = PlayerSeat };

            _mover = new NpcMover(() => 2f);
            _mover.Register(Bao, Vector2.zero, false);
            _mover.Register(Quan, Vector2.zero, false);
            _mover.Register(Girl, new Vector2(9.75f, 0f), true);
            _mover.Register(Worker, Vector2.zero, false);

            SpotSetLoader loader = SpotSetLoader.CreateDefault();
            InvestigateSet[] sets = new[] { "BAO", "QUAN", "PINK_HAIR_GIRL", "WORKER", "CHUONG", "KHANH", "KHANH_GIRLFRIEND" }
                .Select(name => loader.Load(AssetDatabase.LoadAssetAtPath<TextAsset>($"Assets/_Project/Data/Investigate/{name}.json").text, name, out _))
                .ToArray();
            Assert.That(sets, Has.All.Not.Null);
            _investigate = new InvestigateSession(sets, _gameState, _story, new CameraOverrideStack(), _mover, _tuning.Investigate);
            _thought = new FakeThought();
            _prompt = new FakePrompt();

            _bao = new BaoEventFlow(_director, _runner, _story, _merit, _seats, _player, _mover, _investigate, _thought, _gameState, _events,
                _ => 6.5f, _ => 32f, 0f, _journey);
            _quan = new QuanEventFlow(_director, _runner, _story, _merit, _seats, _player, _mover, _investigate, _gameState, _events, _journey,
                PlayerSeat, _ => 6.5f, 0f);
            _worker = new WorkerEventFlow(_director, _runner, _story, _merit, _seats, _player, _mover, _investigate, _gameState, _events, _journey,
                _ => 6.5f, _ => 32f, 0f);
            _girl = new GirlSeatChangeFlow(_director, _runner, _seats, _mover, _investigate, _thought, _gameState, _events, _journey, 0f);
            _seatChange = new SeatChangeConfirmation(_story, _gameState, _seats, _journey, _player.Sit, _prompt, _events);
        }

        [TearDown]
        public void TearDown()
        {
            _seatChange.Dispose();
            _girl.Dispose();
            _worker.Dispose();
            _quan.Dispose();
            _bao.Dispose();
            _investigate.Dispose();
            _runner.Dispose();
            _director.Dispose();
            foreach (Object created in _created)
            {
                Object.DestroyImmediate(created);
            }

            _created.Clear();
        }

        // ---------- Báo × station time ----------

        [Test]
        public void BaoRefusal_NoJump_QuanComesWithTheNextStation()
        {
            ReachBaoChoices();
            Choose("Không, tôi cũng mệt mà.");
            Advance();
            Tick();
            Assert.That(_bao.Step, Is.EqualTo(BaoEventStep.Leaving));
            Assert.That(_journey.CurrentStationIndex, Is.EqualTo(1), "no time while the outcome is still running");

            Walk();
            Assert.That(_bao.State, Is.EqualTo(EventRunState.Done));
            Assert.That(_journey.CurrentStationIndex, Is.EqualTo(1), "DL-581: the refusal no longer moves the train at once");
            Assert.That(_journey.StationsSpent, Is.Zero);

            _director.NotifyStationArrived(1); // a late duplicate report changes nothing
            Tick();
            Tick();
            Assert.That(_quan.State, Is.EqualTo(EventRunState.NotRun), "DL-581: Quân waits for the next station");

            // The station clock (time on the train) reaches station 2: Quân starts there; the player refused Báo and still sits on the
            // original seat next to the girl.
            NextClockStation();
            Assert.That(_journey.CurrentStationIndex, Is.EqualTo(2));
            Walk();
            Assert.That(_quan.State, Is.EqualTo(EventRunState.Running));
            Assert.That(_quan.IsCameo, Is.False);
            Assert.That(_quan.Step, Is.EqualTo(QuanEventStep.Intro));
            Assert.That(_mover.TryGetPosition(Quan, out Vector2 stop) && Mathf.Abs(stop.x - 12.6f) < 0.01f, Is.True, "right of the player; the girl sits on the left (DL-498)");
            Tick();
            Assert.That(_runner.CurrentDialogueId, Is.EqualTo(QuanEventFlow.IntroDialogue));
            Assert.That(_view.Lines.Last(), Is.EqualTo(("Quân", "Này đồng bạn học ơi, tôi có thể nhờ bạn một chuyện không?")));
        }

        [Test]
        public void BaoGiveSeat_NoStationAdvance_PlayerKeepsPlaying()
        {
            GiveBaoTheSeat();

            Assert.That(_story.Get(StoryFlags.BaoSeatGiven), Is.True);
            Assert.That(_merit.DailyMerit, Is.EqualTo(1));
            Assert.That(_journey.CurrentStationIndex, Is.EqualTo(1), "giving the seat costs no time");
            Assert.That(_journey.StationsSpent, Is.Zero);
            Assert.That(_gameState.CurrentMode, Is.EqualTo(GameMode.Gameplay));
            Assert.That(_quan.State, Is.EqualTo(EventRunState.NotRun), "Quân waits for the next station");
        }

        [Test]
        public void BaoExpose_ChargesItsConfiguredCostOnce_InvestigateItselfIsFree()
        {
            var serialized = new SerializedObject(_events); // DL-581: 0 in the project; the configured-cost path is still tested
            Set(serialized, "_baoExposeStationCost", 1f);
            serialized.ApplyModifiedPropertiesWithoutUndo();
            ReachBaoChoices();
            Choose("Investigate");
            Tick();
            Assert.That(_investigate.BeginHold("BAO_OUTFIT"), Is.True);
            _investigate.Tick(1f);
            Assert.That(_investigate.BeginHold("BAO_WATCH"), Is.True);
            _investigate.Tick(1f);
            _investigate.Exit();
            Tick();
            Assert.That(_journey.CurrentStationIndex, Is.EqualTo(1), "Investigate and its spots cost no time");

            Choose("Anh chỉ mới chạy 300m thôi mà...");
            Advance();
            Advance();
            Advance();
            Tick();
            Walk();

            Assert.That(_story.Get(StoryFlags.BaoExposed), Is.True);
            Assert.That(_journey.CurrentStationIndex, Is.EqualTo(2));
            Assert.That(_journey.StationsSpent, Is.EqualTo(1));
            Tick();
            Assert.That(_quan.WaitsForStation, Is.True, "DL-581: the outcome's own station does not bring Quân; the next one does");
        }

        [Test]
        public void BaoAbortedRequest_AfterTheRefusalChoice_CostsNoTime()
        {
            ReachBaoChoices();
            Choose("Không, tôi cũng mệt mà.");
            _runner.Abort();
            Tick();
            Walk();

            Assert.That(_bao.Outcome, Does.StartWith("aborted"));
            Assert.That(_journey.CurrentStationIndex, Is.EqualTo(1));
            Assert.That(_journey.StationsSpent, Is.Zero);
        }

        [Test]
        public void BaoStandUpTimeout_CostsNoTime()
        {
            ReachBaoChoices();
            Choose("Được thôi...");
            Advance();
            Tick();
            Tick(6f);

            Assert.That(_bao.Outcome, Does.StartWith("aborted"));
            Assert.That(_seats.GetState(PlayerSeat), Is.EqualTo(SeatState.OccupiedByPlayer));
            Assert.That(_journey.StationsSpent, Is.Zero);
        }

        // ---------- Seat-change confirmation ----------

        [Test]
        public void BeforeGivingASeat_SittingAlsoAsks_AndCostsOneStation()
        {
            // DL-572 (replaces DL-492's "only after giving a seat"): every sit after standing up asks and costs a station.
            Assert.That(_seatChange.Intercept(SpareSeat), Is.True);
            Assert.That(_prompt.IsShowing, Is.True);
            Assert.That(_prompt.ConfirmLabel, Is.EqualTo("Ngồi xuống (-1 ga)"));

            _seats.Release(PlayerSeat, SeatOccupant.Player); // standing, as a seat click requires
            _player.CurrentSeat = null;
            int before = _journey.CurrentStationIndex;
            _prompt.Confirm();
            Assert.That(_seats.GetState(SpareSeat), Is.EqualTo(SeatState.OccupiedByPlayer));
            Assert.That(_journey.CurrentStationIndex, Is.EqualTo(before + 1), "the next station at once");
        }

        [Test]
        public void AfterGivingBaoTheSeat_SittingElsewhere_AsksFirst_CancelChangesNothing()
        {
            GiveBaoTheSeat();

            Assert.That(_seatChange.Intercept(SpareSeat), Is.True);
            Assert.That(_prompt.IsShowing, Is.True);
            Assert.That(_prompt.Title, Is.EqualTo("Bạn có muốn ngồi ghế này không?"));
            Assert.That(_prompt.Body, Is.EqualTo("Việc này sẽ khiến chuyến tàu tiến thêm 1 ga."));
            Assert.That(_prompt.ConfirmLabel, Is.EqualTo("Ngồi xuống (-1 ga)"));
            Assert.That(_prompt.CancelLabel, Is.EqualTo("Không"));
            Assert.That(_gameState.CurrentMode, Is.EqualTo(GameMode.Dialogue), "gameplay input is locked while asking");
            Assert.That(_seats.GetState(SpareSeat), Is.EqualTo(SeatState.Free), "nothing happens before the answer");
            Assert.That(_seatChange.Intercept(FarSeat), Is.True, "a second request while open is swallowed");

            _prompt.Cancel();

            Assert.That(_prompt.IsShowing, Is.False);
            Assert.That(_gameState.CurrentMode, Is.EqualTo(GameMode.Gameplay));
            Assert.That(_seats.GetState(SpareSeat), Is.EqualTo(SeatState.Free));
            Assert.That(_player.CurrentSeat.HasValue, Is.False);
            Assert.That(_journey.CurrentStationIndex, Is.EqualTo(1));
        }

        [Test]
        public void SeatConfirmation_SitsAndChargesExactlyOneStation_ThenQuanIsACameo()
        {
            GiveBaoTheSeat();
            _seatChange.Intercept(FarSeat);

            _prompt.Confirm();
            _seatChange.Confirm(); // a second answer does nothing

            Assert.That(_seats.GetState(FarSeat), Is.EqualTo(SeatState.OccupiedByPlayer));
            Assert.That(_player.CurrentSeat, Is.EqualTo(FarSeat));
            Assert.That(_journey.CurrentStationIndex, Is.EqualTo(2));
            Assert.That(_journey.StationsSpent, Is.EqualTo(1));
            Assert.That(_gameState.CurrentMode, Is.EqualTo(GameMode.Gameplay));

            NextClockStation(); // DL-580
            Tick();
            Assert.That(_quan.IsCameo, Is.True, "GDD §6.4: Báo got the seat → Quân becomes a cameo");
            Assert.That(_quan.Outcome, Is.EqualTo("cameo"));
            Assert.That(_mover.TryGetPosition(Quan, out Vector2 at), Is.True);
            Assert.That(at.x, Is.EqualTo(StandX).Within(0.01f));
            Assert.That(_runner.IsRunning, Is.False);
            Assert.That(_journey.StationsSpent, Is.EqualTo(1), "a cameo costs no time");
        }

        [Test]
        public void SeatConfirmation_SeatTakenMeanwhile_NoTime()
        {
            GiveBaoTheSeat();
            _seatChange.Intercept(FarSeat);
            _seats.PlaceInitial(FarSeat, SeatOccupant.ForNpc(new NpcId("NPC_OTHER")), false);

            _prompt.Confirm();

            Assert.That(_seatChange.LastResult, Is.EqualTo(SeatRequestResult.RejectedOccupied));
            Assert.That(_player.CurrentSeat.HasValue, Is.False);
            Assert.That(_journey.CurrentStationIndex, Is.EqualTo(1));
            Assert.That(_gameState.CurrentMode, Is.EqualTo(GameMode.Gameplay));
        }

        [Test]
        public void SeatConfirmation_OccupiedSeat_IsNotAsked()
        {
            GiveBaoTheSeat();
            Assert.That(_seatChange.Intercept(GirlSeat), Is.False, "the Seat System rejects it as usual; no prompt for a seat that is not free");
        }

        [Test]
        public void AskAlways_AtTheFinalStation_PlainPrompt_NoTime()
        {
            _seatChange.AskAlways = true; // DL-565
            _journey.AdvanceTo(_journey.FinalStationIndex, "test"); // DL-572: elsewhere every sit costs a station
            Assert.That(_seatChange.Intercept(SpareSeat), Is.True);
            Assert.That(_prompt.Title, Is.EqualTo("Bạn có muốn ngồi ghế này không?"));
            Assert.That(_prompt.Body, Is.Empty);
            Assert.That(_prompt.ConfirmLabel, Is.EqualTo("Ngồi xuống"));

            _seats.Release(PlayerSeat, SeatOccupant.Player); // standing, as a seat click requires
            _player.CurrentSeat = null;
            _prompt.Confirm();
            Assert.That(_seats.GetState(SpareSeat), Is.EqualTo(SeatState.OccupiedByPlayer));
            Assert.That(_journey.StationsSpent, Is.Zero, "a plain sit costs nothing");
        }

        [Test]
        public void Approach_ChargesTheMomentThePlayerConfirms()
        {
            System.Action<SeatRequestResult> arrived = null;
            SeatId? walkedTo = null;
            using var seatChange = new SeatChangeConfirmation(_story, _gameState, _seats, _journey, _player.Sit, _prompt, _events,
                (seat, done) => { walkedTo = seat; arrived = done; return true; }) { AskAlways = true };
            GiveBaoTheSeat();
            _seatChange.Dispose(); // only the approaching confirmation answers

            Assert.That(seatChange.Intercept(FarSeat), Is.True);
            _prompt.Confirm();
            Assert.That(walkedTo, Is.EqualTo(FarSeat), "confirming walks to the seat");
            Assert.That(_journey.StationsSpent, Is.EqualTo(1), "DL-580: the station passes at once, not after the walk");
            Assert.That(_gameState.CurrentMode, Is.EqualTo(GameMode.Gameplay), "free to walk");

            arrived(_player.Sit(FarSeat));
            Assert.That(_player.CurrentSeat, Is.EqualTo(FarSeat));
            Assert.That(_journey.StationsSpent, Is.EqualTo(1), "charged once per confirmation");
        }

        // ---------- Quân ----------

        [Test]
        public void QuanTakesTheFreeSeatBesideTheGirl_WhenThePlayerStoodUpBeforeHisCheck()
        {
            StandUpBeforeQuan();

            Assert.That(_journey.CurrentStationIndex, Is.EqualTo(2));
            Assert.That(_quan.IsCameo, Is.False, "user 2026-12-12: the free seat beside the girl is taken instead");
            Assert.That(_quan.Outcome, Is.EqualTo("seated beside the girl"));
            Assert.That(_quan.IsSeatedBesideGirl, Is.True);
            Assert.That(_seats.GetOccupant(PlayerSeat), Is.EqualTo(SeatOccupant.ForNpc(Quan)));
            Assert.That(_story.Get(StoryFlags.QuanSatBesideGirl), Is.True);
            Assert.That(_story.Get(StoryFlags.QuanSeatGiven), Is.False, "nothing was given: the warning stays possible");
            Assert.That(_merit.DailyMerit, Is.Zero);
            Assert.That(_journey.StationsSpent, Is.Zero, "no time");
            Assert.That(_gameState.CurrentMode, Is.EqualTo(GameMode.Gameplay));
        }

        [Test]
        public void QuanSeatedBesideTheGirl_PhotosNameHim_SheCallsHimOut_AndTheStationPassesDuringTheConfrontation()
        {
            KeepTheWorkerAway();
            StandUpBeforeQuan();

            StartGirlDialogue();
            Choose("Investigate");
            Tick();
            Assert.That(Investigate("GIRL_HAIR_CLIP").ThoughtText, Is.EqualTo("Một chiếc kẹp tóc màu hồng, trông dễ thương ghê."));
            _investigate.Exit();
            Tick();
            if (_runner.IsRunning)
            {
                Leave();
            }

            Assert.That(_runner.StartDialogue(QuanEventFlow.SeatedDialogue, new DialogueContext(Quan, DialogueStartSource.PlayerInteraction)),
                Is.EqualTo(DialogueStartResult.Started));
            Assert.That(_view.Choices.Last(), Is.EqualTo(new[] { "Investigate" }));
            Choose("Investigate");
            Tick();
            SpotResult pocket = Investigate("QUAN_SHIRT_POCKET");
            Assert.That(pocket.ThoughtText, Is.EqualTo(
                "Khoan... cô gái trong ảnh chính là cô gái đang ngồi cạnh anh ta! Chắc mình nên tìm cớ nói chuyện riêng với cô ấy."));
            _investigate.Exit();
            Tick();
            if (_runner.IsRunning)
            {
                Leave();
            }

            WarnTheGirl();
            Assert.That(_runner.IsRunning, Is.False);
            Assert.That(_story.Get(StoryFlags.GirlWarned), Is.True, "user 2026-12-12: exposing works without the seat request");
            Tick();
            Tick();
            Assert.That(_girl.Step, Is.EqualTo(GirlSeatChangeStep.CallingQuan));
            Assert.That(_runner.CurrentDialogueId, Is.EqualTo(GirlSeatChangeFlow.CallDialogue));
            Advance();
            Advance();
            Assert.That(_girl.Step, Is.EqualTo(GirlSeatChangeStep.Walking));
            Assert.That(_seats.GetState(PlayerSeat), Is.EqualTo(SeatState.Free), "Quân leaves the seat");
            Assert.That(_seats.GetState(GirlSeat), Is.EqualTo(SeatState.Free), "and so does she");
            Walk();
            Tick();
            Assert.That(_girl.Step, Is.EqualTo(GirlSeatChangeStep.AwaitingPlayer));
            Assert.That(_mover.TryGetPosition(Quan, out Vector2 quanAt) && Mathf.Abs(quanAt.x - (10.75f + 1.85f)) < 0.01f, Is.True,
                "Quân stands at his stop point beside the seat");

            Assert.That(_girl.TryListen(Girl), Is.True);
            Assert.That(_runner.CurrentDialogueId, Is.EqualTo(GirlSeatChangeFlow.ConfrontDialogue));
            Advance();
            Advance();
            Assert.That(_journey.CurrentStationIndex, Is.EqualTo(2), "no station before the photos are handed over");
            Advance();
            Assert.That(_runner.CurrentDialogueId, Is.EqualTo(GirlSeatChangeFlow.ConfrontEndDialogue), "the scene goes on");
            Assert.That(_journey.CurrentStationIndex, Is.EqualTo(3), "user 2026-12-12: the station passes while the player listens");
            Assert.That(_seats.GetState(PlayerSeat), Is.EqualTo(SeatState.OccupiedByNpc), "the free seats fill up at that station");
            Assert.That(_seats.GetState(GirlSeat), Is.EqualTo(SeatState.OccupiedByNpc));
            for (int i = 0; i < 5; i++)
            {
                Advance();
            }

            Assert.That(_runner.IsRunning, Is.False);
            Assert.That(_thought.Shown.Last(), Is.EqualTo("Vãi nho, như vậy mà cũng được nữa sao."));
            Assert.That(_girl.Outcome, Is.EqualTo("seat changed"));
            Assert.That(_journey.CurrentStationIndex, Is.EqualTo(3), "one station in total");
        }

        private void StandUpBeforeQuan()
        {
            ReachBaoChoices();
            Choose("Không, tôi cũng mệt mà.");
            Advance();
            Tick();
            _player.FinishStandUp(); // the player gets up while Báo walks away
            Walk();
            NextClockStation(); // DL-580: the pause counts while standing too
            Tick();
            Walk();
            Tick();
        }

        [Test]
        public void QuanWhy_ReturnsToTheTwoChoices()
        {
            ReachQuanChoices();
            Assert.That(_view.Choices.Last(), Is.EqualTo(new[] { "Được, nhường bạn.", "Không", "Tại sao?", "Investigate" }));

            Choose("Tại sao?");
            Advance();

            Assert.That(_view.Lines.Last().Speaker, Is.EqualTo("Quân"));
            Assert.That(_view.Choices.Last(), Is.EqualTo(new[] { "Được, nhường bạn.", "Không", "Investigate" }), "Investigate stays after the reason (DL-499)");
        }

        [Test]
        public void QuanWhy_ThenInvestigate_OpensHisSpots_AndReturnsToTheRequest()
        {
            ReachQuanChoices();
            Choose("Tại sao?");
            Advance();
            Choose("Investigate");
            Tick();
            Assert.That(_quan.Step, Is.EqualTo(QuanEventStep.Investigating));
            Assert.That(_investigate.IsActive, Is.True);
            _investigate.Exit();
            Tick();

            Assert.That(_runner.CurrentDialogueId, Is.EqualTo(QuanEventFlow.RequestDialogue));
            Assert.That(_journey.CurrentStationIndex, Is.EqualTo(2), "no time");
        }

        [Test]
        public void Girl_NeverMind_EndsTheDialogue_NothingChanges()
        {
            int station = _journey.CurrentStationIndex;
            StartGirlDialogue();
            Leave();
            Tick();

            Assert.That(_runner.IsRunning, Is.False);
            Assert.That(_investigate.IsActive, Is.False);
            Assert.That(_gameState.ActiveModeCount, Is.Zero, "back to gameplay");
            Assert.That(_journey.CurrentStationIndex, Is.EqualTo(station), "no time");
            Assert.That(_story.Get(StoryFlags.GirlWarned), Is.False);
            Assert.That(_merit.DailyMerit, Is.Zero);
        }

        [Test]
        public void QuanInvestigate_FindsTheGallery_NoTime_BackToTheChoices()
        {
            ReachQuanChoices();
            Choose("Investigate");
            Tick();
            Assert.That(_quan.Step, Is.EqualTo(QuanEventStep.Investigating));
            Assert.That(_investigate.BeginHold("QUAN_SHIRT_POCKET"), Is.True);
            _investigate.Tick(1f);
            _investigate.Exit();
            Tick();

            Assert.That(_story.Get(StoryFlags.QuanGalleryFound), Is.True);
            Assert.That(_story.Get(StoryFlags.QuanIdentityConfirmed), Is.False, "seeing the photos is not the identity (GDD §10.3)");
            Assert.That(_runner.CurrentDialogueId, Is.EqualTo(QuanEventFlow.RequestDialogue));
            Assert.That(_journey.CurrentStationIndex, Is.EqualTo(2));
            Assert.That(_bao.Step, Is.EqualTo(BaoEventStep.Done), "Báo's event is untouched by another NPC's Investigate");
        }

        [Test]
        public void QuanRefusal_HeStepsAside_NoStationJump()
        {
            ReachQuanChoices();
            Choose("Không");
            Assert.That(_view.Lines.Last().Text, Is.EqualTo("Đồng bạn học à, xin lỗi nhé, nhưng chân tôi cũng mỏi lắm."));
            Advance();
            Advance();
            Tick();
            Assert.That(_quan.Step, Is.EqualTo(QuanEventStep.SteppingAside));
            Assert.That(_journey.CurrentStationIndex, Is.EqualTo(2));

            Walk();

            Assert.That(_quan.Outcome, Is.EqualTo("refused"));
            Assert.That(_journey.CurrentStationIndex, Is.EqualTo(2), "DL-581: the refusal no longer moves the train at once");
            Assert.That(_seats.GetState(PlayerSeat), Is.EqualTo(SeatState.OccupiedByPlayer));
            Assert.That(_mover.TryGetPosition(Quan, out Vector2 at) && Mathf.Abs(at.x - StandX) < 0.01f, Is.True, "he stays in the car");
            Assert.That(_merit.DailyMerit, Is.Zero);
        }

        [Test]
        public void QuanGiveSeat_FlagsAndMinusTwoOnlyAfterTheTransfer_NoTime_LateWarningStillPossible()
        {
            ReachQuanChoices();
            Choose("Được, nhường bạn.");
            Tick();
            Assert.That(_quan.Step, Is.EqualTo(QuanEventStep.Transfer));
            Assert.That(_story.Get(StoryFlags.QuanSeatGiven), Is.False);
            Assert.That(_merit.DailyMerit, Is.Zero);

            _player.FinishStandUp();
            Walk();

            Assert.That(_seats.GetOccupant(PlayerSeat), Is.EqualTo(SeatOccupant.ForNpc(Quan)), "Quân sits next to the girl");
            Assert.That(_story.Get(StoryFlags.QuanSeatGiven), Is.True);
            Assert.That(_story.Get(StoryFlags.QuanInterventionBlocked), Is.True);
            Assert.That(_merit.DailyMerit, Is.EqualTo(-2));
            Assert.That(_journey.CurrentStationIndex, Is.EqualTo(2), "giving the seat costs no time");
            Assert.That(_gameState.CurrentMode, Is.EqualTo(GameMode.Gameplay));

            _story.Set(StoryFlags.QuanGalleryFound, true);
            _story.Set(StoryFlags.QuanIdentityConfirmed, true);
            StartGirlDialogue();
            // User 2026-12-13 (replaces the D1_QUAN_INTERVENTION lock): the warning stays possible, with the usual +3.
            Assert.That(_view.Choices.Last().Contains("Bạn có bạn trai chưa?"), Is.True, "late warning after giving him the seat");
            Assert.That(_seatChange.RequiresConfirmation, Is.True, "a seat was given away");
            KeepTheWorkerAway();
            Choose("Bạn có bạn trai chưa?");
            for (int i = 0; i < 8; i++)
            {
                Advance();
            }

            Assert.That(_story.Get(StoryFlags.GirlWarned), Is.True);
            Assert.That(_merit.DailyMerit, Is.EqualTo(1), "-2 for the seat, +3 for the warning");
            Tick();
            Tick();
            Assert.That(_girl.Step, Is.EqualTo(GirlSeatChangeStep.CallingQuan), "like when Quân sat beside her by himself");
            Assert.That(_runner.CurrentDialogueId, Is.EqualTo(GirlSeatChangeFlow.CallDialogue));
            Advance();
            Advance();
            Assert.That(_girl.Step, Is.EqualTo(GirlSeatChangeStep.Walking));
            Assert.That(_seats.GetState(PlayerSeat), Is.EqualTo(SeatState.Free), "Quân leaves the seat he was given");
            Walk();
            Tick();
            Assert.That(_girl.Step, Is.EqualTo(GirlSeatChangeStep.AwaitingPlayer));
        }

        [Test]
        public void Quan_WaitsForTheDoorsToOpen_BeforeHeWalksIn()
        {
            // User 2026-12-13: he walked in while the doors were still shut.
            bool doorsOpen = false;
            _quan.DoorsReady = () => doorsOpen;
            RefuseBao();
            Tick();
            Walk();
            NextClockStation();
            Walk();
            Tick();
            Tick();
            Assert.That(_quan.State, Is.Not.EqualTo(EventRunState.Running), "the doors are still shut");
            Assert.That(_mover.TryGetPosition(Quan, out _), Is.False, "not in the train yet");

            doorsOpen = true;
            Tick();
            Assert.That(_quan.State, Is.EqualTo(EventRunState.Running));
            Assert.That(_mover.TryGetPosition(Quan, out Vector2 at) && Mathf.Abs(at.x - 6.5f) < 0.01f, Is.True, "he enters at the door");
        }

        [Test]
        public void QuanAbortedIntro_Recovers_NoTime()
        {
            RefuseBao();
            Tick();
            Walk();
            NextClockStation();
            Walk();
            Tick();
            _runner.Abort();

            Assert.That(_quan.Outcome, Does.StartWith("aborted"));
            Assert.That(_mover.IsPresent(Quan), Is.False);
            Assert.That(_gameState.ActiveModeCount, Is.Zero);
            Assert.That(_journey.CurrentStationIndex, Is.EqualTo(2));
        }

        // ---------- The girl: identity, warning, seat change ----------

        [Test]
        public void Girl_FullChain_WarningMovesHerNextToQuan_ConfrontationThenOneStation()
        {
            KeepTheWorkerAway();
            RefuseQuanAfterFindingTheGallery();
            Assert.That(_journey.CurrentStationIndex, Is.EqualTo(2));

            StartGirlDialogue();
            Assert.That(_view.Choices.Last(), Is.EqualTo(new[] { "Chào bạn...", "Investigate" }));
            Choose("Investigate");
            Tick();
            Assert.That(_investigate.IsActive, Is.True);
            Assert.That(_investigate.BeginHold("GIRL_HAIR_CLIP"), Is.True);
            _investigate.Tick(1f);
            _investigate.Exit();
            Tick();
            Assert.That(_story.Get(StoryFlags.QuanIdentityConfirmed), Is.True);

            StartGirlDialogue();
            Assert.That(_view.Choices.Last(), Is.EqualTo(new[] { "Chào bạn...", "Investigate", "Bạn có bạn trai chưa?" }));
            Assert.That(_view.Lines.Last().Text, Is.EqualTo("(Một cô gái xinh xắn, trông khá có gu đấy chứ.)"), "the \"bạn gái tương lai\" thought only after the warning");
            Choose("Bạn có bạn trai chưa?");
            for (int i = 0; i < 8; i++)
            {
                Advance();
            }

            Assert.That(_runner.IsRunning, Is.False);
            Assert.That(_story.Get(StoryFlags.GirlWarned), Is.True);
            Assert.That(_merit.DailyMerit, Is.EqualTo(3));
            Assert.That(_journey.CurrentStationIndex, Is.EqualTo(2), "no time until the seat change has completed");

            Tick();
            Tick();
            Assert.That(_girl.Step, Is.EqualTo(GirlSeatChangeStep.Walking));
            Assert.That(_seats.GetState(GirlSeat), Is.EqualTo(SeatState.Free), "her old seat is released");
            Walk();

            Assert.That(_seats.TryGetSeatOf(SeatOccupant.ForNpc(Girl), out _), Is.False, "DL-505: she stands beside Quân, no seat");
            Assert.That(_mover.TryGetPosition(Girl, out Vector2 girlAt) && Mathf.Abs(girlAt.x - GirlStandX) < 0.01f, Is.True);
            Tick();
            Assert.That(_girl.Step, Is.EqualTo(GirlSeatChangeStep.AwaitingPlayer), "DL-502: the scene waits for the player's click");
            Assert.That(_runner.IsRunning, Is.False);
            Assert.That(_thought.Shown.Last(), Is.EqualTo(GirlSeatChangeFlow.ListenThought));
            Assert.That(_girl.TryListen(new NpcId(NpcIds.Khanh)), Is.False, "only the girl or Quân");
            Assert.That(_girl.TryListen(QuanEventFlow.Quan), Is.True);
            Assert.That(_runner.CurrentDialogueId, Is.EqualTo(GirlSeatChangeFlow.ConfrontDialogue));
            for (int i = 0; i < 8; i++)
            {
                Advance();
            }

            Assert.That(_thought.Shown.Last(), Is.EqualTo("Vãi nho, như vậy mà cũng được nữa sao."));
            Assert.That(_girl.Outcome, Is.EqualTo("seat changed"));
            Assert.That(_journey.CurrentStationIndex, Is.EqualTo(3), "exactly one station once the event completed");
            Assert.That(_merit.DailyMerit, Is.EqualTo(3), "watching the scene adds no Merit (GDD §11.2)");
            Assert.That(_seats.GetState(GirlSeat), Is.EqualTo(SeatState.OccupiedByNpc), "DL-502: the carriage fills up at the station change");
            Assert.That(_seats.GetOccupant(GirlSeat), Is.EqualTo(SeatOccupant.ForNpc(new NpcId(GirlSeatChangeFlow.CrowdPrefix + GirlSeat.Value))));

            // The player is seated, so the worker's request follows (kept away above so the girl's chain runs first); refuse it.
            // DL-581: he waits for the next station after the exposure (its own station does not count).
            _worker.StartAllowed = null;
            Tick();
            Assert.That(_worker.State, Is.EqualTo(EventRunState.NotRun), "DL-581: no request at the exposure's own station");
            NextClockStation();
            Tick();
            Assert.That(_worker.Step, Is.EqualTo(WorkerEventStep.Approaching));
            Walk();
            Tick();
            Advance();
            Tick();
            Choose("Không");
            Advance();
            Advance();
            Advance();
            Tick();
            Walk();
            Tick();
            Assert.That(_worker.Outcome, Is.EqualTo("refused"));
            Assert.That(_gameState.ActiveModeCount, Is.Zero);

            StartGirlDialogue();
            Assert.That(_view.Choices.Last(), Is.EqualTo(new[] { "Chào bạn...", "Investigate" }), "the warning is given once; Investigate always stays (DL-498)");
            Assert.That(_view.Lines.Last().Text, Is.EqualTo("(\"Bạn gái tương lai\" của anh chàng stalker đây mà.)"), "after the warning");
        }

        [Test]
        public void Girl_AbortedConfrontation_NoTime_SeatStateStaysConsistent()
        {
            KeepTheWorkerAway();
            RefuseQuanAfterFindingTheGallery();
            _story.Set(StoryFlags.QuanIdentityConfirmed, true);
            StartGirlDialogue();
            Choose("Bạn có bạn trai chưa?");
            for (int i = 0; i < 8; i++)
            {
                Advance();
            }

            Tick();
            Tick();
            Walk();
            Tick();
            Assert.That(_girl.TryListen(Girl), Is.True);
            Assert.That(_runner.CurrentDialogueId, Is.EqualTo(GirlSeatChangeFlow.ConfrontDialogue));
            _runner.Abort();

            Assert.That(_girl.Outcome, Is.EqualTo("failed: confrontation aborted"));
            Assert.That(_journey.CurrentStationIndex, Is.EqualTo(2));
            Assert.That(_seats.GetState(GirlSeat), Is.EqualTo(SeatState.Free));
            Assert.That(_seats.TryGetSeatOf(SeatOccupant.ForNpc(Girl), out _), Is.False, "she stands, holding no seat");
            Assert.That(_gameState.ActiveModeCount, Is.Zero);
        }

        [Test]
        public void Girl_AbortedWarningDialogue_NothingMoves()
        {
            RefuseQuanAfterFindingTheGallery();
            _story.Set(StoryFlags.QuanIdentityConfirmed, true);
            StartGirlDialogue();
            Choose("Bạn có bạn trai chưa?");
            _runner.Abort();
            Tick();
            Tick();

            Assert.That(_girl.State, Is.EqualTo(EventRunState.NotRun));
            Assert.That(_seats.GetOccupant(GirlSeat), Is.EqualTo(SeatOccupant.ForNpc(Girl)));
            Assert.That(_journey.CurrentStationIndex, Is.EqualTo(2));
        }

        // ---------- Feedback round (DL-494 – DL-497) ----------

        [Test]
        public void Girl_StandsBesideQuan_InAFullCar_HerOldSeatIsFree_AndSheHoldsNoSeat()
        {
            KeepTheWorkerAway();
            RefuseQuanAfterFindingTheGallery();
            _story.Set(StoryFlags.QuanIdentityConfirmed, true);
            Assert.That(_seats.GetState(StandSeat), Is.EqualTo(SeatState.OccupiedByNpc), "T1-09 is taken: DL-505 needs no free seat");
            WarnTheGirl();
            Tick();
            Tick();
            Walk();

            Assert.That(_girl.OldSeat, Is.EqualTo(GirlSeat));
            Assert.That(_girl.StandX, Is.EqualTo(GirlStandX).Within(0.01f));
            Assert.That(_mover.TryGetPosition(Girl, out Vector2 at) && Mathf.Abs(at.x - GirlStandX) < 0.01f, Is.True);
            Assert.That(_seats.GetState(GirlSeat), Is.EqualTo(SeatState.Free));
            Assert.That(_seats.TryGetSeatOf(SeatOccupant.ForNpc(Girl), out _), Is.False);
            Assert.That(_seats.GetOccupant(StandSeat), Is.EqualTo(SeatOccupant.ForNpc(new NpcId("BG_T1_09"))), "nobody is moved");
            Assert.That(_girl.Step, Is.EqualTo(GirlSeatChangeStep.AwaitingPlayer));
        }

        [Test]
        public void Girl_AndQuan_WalkToTheTalkSpot_AwayFromHerSeat()
        {
            // User 2026-12-13: they talk at a spot clear of other NPCs, away from her seat, facing each other.
            KeepTheWorkerAway();
            RefuseQuanAfterFindingTheGallery();
            _story.Set(StoryFlags.QuanIdentityConfirmed, true);
            SeatId asked = default;
            _girl.TalkSpotX = seat => { asked = seat; return 5f; };
            WarnTheGirl();
            Tick();
            Tick();
            Assert.That(_girl.Step, Is.EqualTo(GirlSeatChangeStep.Walking));
            Assert.That(_girl.IsPairTalking, Is.False, "not while walking");
            Walk();
            Tick();

            float half = EventConfig.DefaultGirlStandOffsetX * GirlSeatChangeFlow.TalkSpotGapScale * 0.5f;
            Assert.That(asked, Is.EqualTo(GirlSeat));
            Assert.That(_girl.Step, Is.EqualTo(GirlSeatChangeStep.AwaitingPlayer));
            Assert.That(_girl.IsPairTalking, Is.True);
            Assert.That(_girl.QuanStandX, Is.EqualTo(5f - half).Within(0.01f));
            Assert.That(_mover.TryGetPosition(Quan, out Vector2 quanAt) && Mathf.Abs(quanAt.x - (5f - half)) < 0.01f, Is.True, "Quân walked there");
            Assert.That(_mover.TryGetPosition(Girl, out Vector2 girlAt) && Mathf.Abs(girlAt.x - (5f + half)) < 0.01f, Is.True, "and so did she");
            Assert.That(_girl.TryListen(Girl), Is.True);
            Assert.That(_girl.IsPairTalking, Is.True, "they keep facing each other while talking");
        }

        [Test]
        public void QuanRefusal_HeWaitsAtTheTalkSpot_AndDoesNotWalkAgainForTheTalk()
        {
            // User 2026-12-13: refused, Quân walks to one open spot (where Nhi later talks to him) and stays there.
            KeepTheWorkerAway();
            float quanX = GirlSeatChangeFlow.QuanXAtTalkSpot(5f, _events);
            _quan.TalkStandX = () => quanX;
            _girl.TalkSpotX = _ => 5f;
            RefuseQuanAfterFindingTheGallery();
            Assert.That(_mover.TryGetPosition(Quan, out Vector2 waiting) && Mathf.Abs(waiting.x - quanX) < 0.01f, Is.True,
                "he waits at the talk spot, not at the stand seat");

            _story.Set(StoryFlags.QuanIdentityConfirmed, true);
            WarnTheGirl();
            Tick();
            Tick();
            Assert.That(_girl.Step, Is.EqualTo(GirlSeatChangeStep.Walking));
            Assert.That(_mover.IsMoving(Quan), Is.False, "Quân is already at the talk spot");
            Walk();
            Tick();

            Assert.That(_girl.Step, Is.EqualTo(GirlSeatChangeStep.AwaitingPlayer));
            Assert.That(_girl.QuanStandX, Is.EqualTo(quanX).Within(0.01f));
            Assert.That(_mover.TryGetPosition(Quan, out Vector2 quanAt) && Mathf.Abs(quanAt.x - quanX) < 0.01f, Is.True);
            float girlX = quanX + EventConfig.DefaultGirlStandOffsetX * GirlSeatChangeFlow.TalkSpotGapScale;
            Assert.That(_mover.TryGetPosition(Girl, out Vector2 girlAt) && Mathf.Abs(girlAt.x - girlX) < 0.01f, Is.True, "she joins him");
        }

        [Test]
        public void Worker_NeverCutsIn_BetweenWarningTheGirlAndTheConfrontation()
        {
            // DL-570 bug: when the warning dialogue ended, the worker started in the same director step, before Nhi's seat change.
            KeepTheWorkerAway();
            RefuseQuanAfterFindingTheGallery();
            _story.Set(StoryFlags.QuanIdentityConfirmed, true);
            WarnTheGirl();
            _worker.StartAllowed = null; // the worker could come now (player seated, a station left)

            for (int i = 0; i < 5; i++)
            {
                Tick();
            }

            Assert.That(_worker.State, Is.EqualTo(EventRunState.NotRun), "the worker waits while Quân is being exposed");
            Assert.That(_girl.Step, Is.EqualTo(GirlSeatChangeStep.Walking));
            Walk();
            Tick();
            Assert.That(_girl.Step, Is.EqualTo(GirlSeatChangeStep.AwaitingPlayer));
            Tick();
            Assert.That(_worker.State, Is.EqualTo(EventRunState.NotRun), "nor while the scene waits for the player's click");
        }

        [Test]
        public void Girl_NotSeated_FailsBeforeAnythingChanges_NoConfrontation_NoTime()
        {
            KeepTheWorkerAway();
            RefuseQuanAfterFindingTheGallery();
            _story.Set(StoryFlags.QuanIdentityConfirmed, true);
            WarnTheGirl();
            _seats.Release(GirlSeat, SeatOccupant.ForNpc(Girl));
            Tick();
            Tick();

            Assert.That(_girl.Outcome, Does.StartWith("failed: the girl is not seated"));
            Assert.That(_runner.IsRunning, Is.False, "no confrontation");
            Assert.That(_journey.CurrentStationIndex, Is.EqualTo(2), "a failed event costs no time");
            Assert.That(_gameState.ActiveModeCount, Is.Zero);
        }

        [Test]
        public void Girl_Confrontation_SuspiciousBeat_ThenAPause_ThenTheReveal()
        {
            KeepTheWorkerAway();
            RefuseQuanAfterFindingTheGallery();
            _story.Set(StoryFlags.QuanIdentityConfirmed, true);
            WarnTheGirl();
            Tick();
            Tick();
            Walk();
            Tick();
            Assert.That(_girl.TryListen(GirlSeatChangeFlow.Girl), Is.True, "DL-502: the player clicks to listen");
            Advance();
            Advance();
            Advance(); // "Đừng nói nhiều, mau đưa cho mình xem thử." → the shock line

            Assert.That(_view.Lines.Last(), Is.EqualTo(("Nhi", "Trời, bạn chụp mình nhiều như vậy à...")));
            Assert.That(_view.Lines.Last().Text, Does.Not.Contain("đẹp"), "the positive reaction is not given away in the shock line");
            Advance();
            Assert.That(_view.Lines.Last(), Is.EqualTo(("Quân", "...")), "a separate beat: the pause before the reveal");
            Advance();
            Assert.That(_view.Lines.Last(), Is.EqualTo(("Nhi", "Thật ra... cũng đẹp đấy.")));
            Advance();
            Assert.That(_view.Lines.Last().Text, Is.EqualTo("Sau này cứ đường đường chính chính mà chụp hình cho mình nhé."));
        }

        [Test]
        public void Quan_ThreeSpots_StudentIdAndWatchAreNeutral_ThePocketHoldsThePhotos()
        {
            ReachQuanChoices();
            Choose("Investigate");
            Tick();
            Assert.That(_investigate.SpotIds, Is.EqualTo(new[] { "QUAN_STUDENT_ID", "QUAN_PINK_WATCH", "QUAN_SHIRT_POCKET" }));

            SpotResult card = Investigate("QUAN_STUDENT_ID");
            Assert.That(card.IsClue, Is.False);
            Assert.That(card.ThoughtText, Is.EqualTo("Ảnh trên thẻ trông chẳng giống anh ta lắm... chắc là chụp từ hồi năm nhất thôi."));
            SpotResult watch = Investigate("QUAN_PINK_WATCH");
            Assert.That(watch.IsClue, Is.False);
            Assert.That(watch.ThoughtText, Is.EqualTo("Một cái đồng hồ màu hồng."));
            Assert.That(_story.Get(StoryFlags.QuanGalleryFound), Is.False, "neither is a clue");

            SpotResult pocket = Investigate("QUAN_SHIRT_POCKET");
            Assert.That(pocket.IsClue, Is.True);
            Assert.That(pocket.InfoText, Does.Contain("kẹp tóc màu hồng"));
            Assert.That(pocket.ThoughtText, Is.EqualTo("Hmmm, đây là bạn gái của anh ta sao, có lẽ mình không nên hỏi thì hơn."),
                "the girl's clip not seen yet: no recognition");
            Assert.That(_story.Get(StoryFlags.QuanGalleryFound), Is.True);
            Assert.That(_investigate.RemainingAttempts, Is.EqualTo(2), "three completed investigations use 3 of the day's 5 (DL-503)");
        }

        [Test]
        public void Girl_InvestigateIsAvailableFromTheStart_BeforeQuansPhotos()
        {
            Assert.That(_story.Get(StoryFlags.QuanGalleryFound), Is.False);
            StartGirlDialogue();
            Assert.That(_view.Choices.Last(), Is.EqualTo(new[] { "Chào bạn...", "Investigate" }), "every character always offers Investigate (DL-498)");
            Choose("Investigate");
            Tick();
            Assert.That(_investigate.IsActive, Is.True);
            Assert.That(_investigate.SpotIds, Is.EqualTo(new[] { "GIRL_NECKLACE", "GIRL_PINK_WATCH", "GIRL_HAIR_CLIP" }));
            _investigate.Exit();
            Tick();
        }

        [Test]
        public void Girl_ThreeSpots_NecklaceAndWatchAreNeutral_TheClipConfirmsHerIdentity()
        {
            RefuseQuanAfterFindingTheGallery(); // 1 used: Quân's pocket
            StartGirlDialogue();
            Choose("Investigate");
            Tick();
            Assert.That(_investigate.SpotIds, Is.EqualTo(new[] { "GIRL_NECKLACE", "GIRL_PINK_WATCH", "GIRL_HAIR_CLIP" }));

            Assert.That(Investigate("GIRL_NECKLACE").ThoughtText, Is.EqualTo("Chiếc vòng cổ này tinh xảo thật đấy."));
            Assert.That(_investigate.RemainingAttempts, Is.EqualTo(3), "DL-503: 5 per day");
            SpotResult clip = Investigate("GIRL_HAIR_CLIP");
            Assert.That(clip.IsClue, Is.True);
            Assert.That(clip.ThoughtText, Is.EqualTo("Khoan... chiếc kẹp tóc màu hồng này giống hệt chi tiết trong mấy tấm ảnh mình vừa xem."),
                "after Quân's photos the clip is recognised");
            Assert.That(_story.Get(StoryFlags.QuanIdentityConfirmed), Is.True);
            Assert.That(_investigate.RemainingAttempts, Is.EqualTo(2));
            Assert.That(Investigate("GIRL_PINK_WATCH").IsClue, Is.False, "the watch is still affordable and neutral");
            Assert.That(_investigate.RemainingAttempts, Is.EqualTo(1));
            _investigate.Exit();
            Tick();

            StartGirlDialogue();
            Assert.That(_view.Choices.Last(), Is.EqualTo(new[] { "Chào bạn...", "Investigate", "Bạn có bạn trai chưa?" }), "the warning unlocks as before");
        }

        [Test]
        public void GirlFirst_TheClipIsOnlyDescribed_ThenQuansPhotosAreRecognisedAsHer()
        {
            StartGirlDialogue();
            Choose("Investigate");
            Tick();
            SpotResult clip = Investigate("GIRL_HAIR_CLIP");
            Assert.That(clip.IsClue, Is.True);
            Assert.That(clip.ThoughtText, Is.EqualTo("Một chiếc kẹp tóc màu hồng, trông dễ thương ghê."),
                "user 2026-12-12: before Quân's photos the clip is only described");
            Assert.That(_story.Get(StoryFlags.QuanIdentityConfirmed), Is.True, "the identity flag is still set");
            _investigate.Exit();
            Tick();
            if (_runner.IsRunning)
            {
                Leave();
            }

            ReachQuanChoices();
            Choose("Investigate");
            Tick();
            SpotResult pocket = Investigate("QUAN_SHIRT_POCKET");
            Assert.That(pocket.IsClue, Is.True);
            Assert.That(pocket.InfoText, Does.Contain("kẹp tóc màu hồng"));
            Assert.That(pocket.ThoughtText, Is.EqualTo(
                "Khoan... cô gái trong ảnh chính là cô gái đang ngồi cạnh mình! Chắc mình nên tìm cớ nói chuyện riêng với cô ấy."),
                "the player still sits beside her");
            Assert.That(_story.Get(StoryFlags.QuanGalleryFound), Is.True);
        }

        [Test]
        public void DailyBudget_SharedByQuanAndTheGirl_StationsDoNotResetIt_ANewDayDoes()
        {
            RefuseQuanAfterFindingTheGallery(); // 1 used
            Assert.That(_journey.CurrentStationIndex, Is.EqualTo(2));
            StartGirlDialogue();
            Choose("Investigate");
            Tick();
            Investigate("GIRL_NECKLACE");
            Assert.That(Investigate("GIRL_PINK_WATCH").ThoughtText, Is.EqualTo("Một cái đồng hồ màu hồng."));
            Assert.That(_investigate.RemainingAttempts, Is.EqualTo(2), "3 of the day's 5 used (DL-503)");
            Assert.That(_investigate.Budget.TryConsume() && _investigate.Budget.TryConsume(), Is.True, "test: two more spots elsewhere");
            Assert.That(_investigate.CanInvestigate("GIRL_HAIR_CLIP"), Is.False, "the clue is blocked too once the day's 5 are used");
            _investigate.Exit();
            Tick();

            _journey.Spend(2, "test: two more stations");
            Assert.That(_investigate.RemainingAttempts, Is.Zero, "advancing stations does not reset the budget");

            _investigate.Budget.StartNewDay();
            Assert.That(_investigate.RemainingAttempts, Is.EqualTo(5));
            StartGirlDialogue();
            Choose("Investigate");
            Tick();
            Assert.That(Investigate("GIRL_HAIR_CLIP").IsClue, Is.True);
            Assert.That(_story.Get(StoryFlags.QuanIdentityConfirmed), Is.True);
        }

        [Test]
        public void Openings_FirstMeetingIsAThought_LaterStartsReflectWhatThePlayerKnows()
        {
            StartGirlDialogue();
            Assert.That(_view.Lines.Last().Text, Is.EqualTo("(Một cô gái xinh xắn, trông khá có gu đấy chứ.)"), "DL-503: first impression");
            Assert.That(_view.Choices.Last(), Is.EqualTo(new[] { "Chào bạn...", "Investigate" }), "same choices as usual");
            Leave();

            StartGirlDialogue();
            Assert.That(_view.Lines.Last().Text, Is.EqualTo("(Một cô gái xinh xắn, trông khá có gu đấy chứ.)"),
                "later starts reuse the thought; her \"Hửm? Cậu gọi mình hả?\" line was removed (user, 2026-11-22)");
            Leave();

            _story.Set(StoryFlags.QuanGalleryFound, true);
            StartGirlDialogue();
            Assert.That(_view.Lines.Last().Text, Does.Not.Contain("anh chàng stalker"), "the gallery alone is not enough");
            Leave();

            _story.Set(StoryFlags.GirlWarned, true);
            StartGirlDialogue();
            Assert.That(_view.Lines.Last().Text, Does.Contain("anh chàng stalker"), "only after Quân is exposed (the warning)");
        }

        // ---------- Khánh ----------

        [Test]
        public void Khanh_AskingAboutTheOccasion_CostsOneStation_DuringTheDialogue_Once()
        {
            _player.FinishStandUp(); // standing: Báo (station 1) waits, so the mode check below is about Khánh's dialogue only
            StartKhanh();
            Choose("Không được đem hoa lên tàu.");
            Advance();
            Choose("Có dịp gì quan trọng sao?");
            Assert.That(_journey.CurrentStationIndex, Is.EqualTo(1), "DL-580: the station passes at the choice, during the talk");
            Assert.That(_runner.IsRunning, Is.True, "the conversation goes on");
            Assert.That(_view.Lines.Last().Speaker, Is.EqualTo("Khánh"));

            Advance(); // the proposal line, then Khánh's menu (DL-501)
            Choose("Chúc may mắn");
            Advance();
            Advance();
            Assert.That(_runner.IsRunning, Is.False);
            Tick();
            Assert.That(_journey.CurrentStationIndex, Is.EqualTo(1));
            Assert.That(_gameState.CurrentMode, Is.EqualTo(GameMode.Gameplay), "the player is not left in a dialogue or locked state");
            Assert.That(_inputLock.IsLocked, Is.False);

            StartKhanh();
            Choose("Không được đem hoa lên tàu.");
            Advance();
            Choose("Có dịp gì quan trọng sao?");
            Advance();
            Choose("Chúc may mắn");
            Advance();
            Advance();
            Tick();
            Assert.That(_journey.CurrentStationIndex, Is.EqualTo(1), "the same question is charged once");
        }

        [Test]
        public void Khanh_OtherChoices_CostNoTime_AndAnAbortedDialogueKeepsTheChoiceCost()
        {
            StartKhanh();
            Choose("Sao anh lại đem hoa lên tàu vậy");
            Advance();
            Advance();
            Choose("Thời gian...");
            Advance();
            Advance();
            Advance();
            Choose("Chúc may mắn");
            Advance();
            Advance();
            Tick();
            Assert.That(_journey.CurrentStationIndex, Is.Zero);
            Assert.That(_story.Get(StoryFlags.KhanhProposalInfo), Is.True, "existing flags unchanged");

            StartKhanh();
            Choose("Không được đem hoa lên tàu.");
            Advance();
            Choose("Có dịp gì quan trọng sao?");
            _runner.Abort();
            Tick();
            Assert.That(_journey.CurrentStationIndex, Is.EqualTo(1), "DL-580: charged at the choice, before the abort");
        }

        // ---------- Anh công nhân (DL-501) ----------

        [Test]
        public void Worker_WoundAndBandage_ReturnToTheRequest_ThenRefusal_LeavesWithMinusOne_AndOneStation()
        {
            RefuseQuanAfterFindingTheGallery();
            Tick();
            _journey.AdvanceTo(_journey.CurrentStationIndex + 1, "test: next station (DL-503)");
            NextClockStation(); // DL-573
            Tick();
            Walk();
            Tick();
            Advance(); // his greeting
            Tick();
            Assert.That(_view.Choices.Last(), Is.EqualTo(new[] { "Được", "Không", "Vết thương", "Investigate" }));

            Choose("Vết thương");
            Advance();
            Advance();
            Assert.That(_view.Choices.Last(), Is.EqualTo(new[] { "Được", "Không", "Vết thương", "Investigate" }), "back to the request");

            Choose("Investigate");
            Tick();
            Assert.That(_investigate.IsActive, Is.True);
            _investigate.BeginHold("WORKER_BANDAGE");
            _investigate.Tick(1f);
            _investigate.Exit();
            Tick();
            Assert.That(_view.Choices.Last(), Is.EqualTo(new[] { "Được", "Không", "Vết thương", "Băng gạc...", "Investigate" }));

            int station = _journey.CurrentStationIndex;
            Choose("Không");
            Advance();
            Advance();
            Advance();
            Tick();
            Walk();
            Tick();
            Assert.That(_worker.Outcome, Is.EqualTo("refused"));
            Assert.That(_story.Get(StoryFlags.WorkerRefused), Is.True);
            Assert.That(_merit.DailyMerit, Is.EqualTo(-1));
            Assert.That(_journey.CurrentStationIndex, Is.EqualTo(station), "DL-581: the refusal no longer moves the train at once");
            Assert.That(_gameState.CurrentMode, Is.EqualTo(GameMode.Gameplay));
        }

        [Test]
        public void Worker_ComesOnlyWhileThePlayerIsSeated()
        {
            RefuseQuanAfterFindingTheGallery();
            _player.FinishStandUp();
            Tick();
            Assert.That(_worker.State, Is.EqualTo(EventRunState.NotRun), "standing player: he does not appear (no cameo)");
            Assert.That(_mover.TryGetPosition(Worker, out _), Is.False, "not present");

            NextClockStation();
            Assert.That(_worker.State, Is.EqualTo(EventRunState.NotRun), "the pause is over, but a standing player never sees him");
            Assert.That(_worker.WaitsForStation, Is.False, "DL-581: the new station came while the player stood");

            Assert.That(_player.Sit(PlayerSeat), Is.EqualTo(SeatRequestResult.Accepted));
            Tick();
            Assert.That(_worker.Step, Is.EqualTo(WorkerEventStep.Approaching), "he comes once the player sits again");
        }

        [Test]
        public void Worker_ComesWithTheNextStationAfterQuan_WhileSeated()
        {
            RefuseQuanAfterFindingTheGallery();
            int station = _journey.CurrentStationIndex;
            Tick();
            Tick();
            Assert.That(_worker.State, Is.EqualTo(EventRunState.NotRun), "DL-573: not right after refusing Quân");
            NextClockStation();
            Tick();
            Assert.That(_worker.Step, Is.EqualTo(WorkerEventStep.Approaching), "DL-581: Báo → Quân → worker, each with a new station");
            Assert.That(_journey.CurrentStationIndex, Is.EqualTo(station + 1), "DL-581: he comes with the next station");
        }

        [Test]
        public void Bao_DoesNotStart_WhileThePlayersCarHasAFreeSeat()
        {
            _seats.Release(StandSeat, SeatOccupant.ForNpc(new NpcId("BG_T1_09")));
            _director.NotifyStationArrived(1);
            Tick();
            Tick();
            Assert.That(_bao.State, Is.EqualTo(EventRunState.NotRun), "DL-505");
        }

        [Test]
        public void Quan_IsACameo_WhenTheCarHasAFreeSeatAtHisCheck()
        {
            ReachBaoChoices();
            Choose("Không, tôi cũng mệt mà.");
            Advance();
            Tick();
            _seats.Release(StandSeat, SeatOccupant.ForNpc(new NpcId("BG_T1_09")));
            Walk();
            NextClockStation();
            Tick();

            Assert.That(_quan.IsCameo, Is.True, "DL-505: with a free seat beside him he does not ask for the player's");
            Assert.That(_runner.IsRunning, Is.False);
        }

        [Test]
        public void Worker_AlsoComesWhenThePlayersCarHasAFreeSeat()
        {
            RefuseQuanAfterFindingTheGallery();
            _seats.Release(StandSeat, SeatOccupant.ForNpc(new NpcId("BG_T1_09")));
            NextClockStation();
            Tick();
            Assert.That(_worker.Step, Is.EqualTo(WorkerEventStep.Approaching), "DL-526: the full-car rule no longer applies to him");
        }

        [Test]
        public void Worker_NeverComesAtTheFinalStation()
        {
            RefuseQuanAfterFindingTheGallery();
            _player.FinishStandUp(); // DL-526: a seated player would get him at once; stand until the final station
            Tick();
            _journey.AdvanceTo(_journey.FinalStationIndex, "test");
            Assert.That(_player.Sit(PlayerSeat), Is.EqualTo(SeatRequestResult.Accepted));
            Tick();
            Tick();
            Assert.That(_worker.State, Is.EqualTo(EventRunState.NotRun));
        }

        // ---------- Helpers ----------

        private void ReachBaoChoices()
        {
            _journey.AdvanceTo(1, "test departure");
            Tick();
            Walk();
            Tick();
            Advance();
            Advance();
            Tick();
            Assert.That(_runner.CurrentDialogueId, Is.EqualTo(BaoEventFlow.RequestDialogue));
        }

        private void GiveBaoTheSeat()
        {
            ReachBaoChoices();
            Choose("Được thôi...");
            Advance();
            Tick();
            _player.FinishStandUp();
            Walk();
            Assert.That(_bao.Outcome, Is.EqualTo("seat given"));
        }

        private void RefuseBao()
        {
            ReachBaoChoices();
            Choose("Không, tôi cũng mệt mà.");
            Advance();
            Tick();
            Walk();
            Assert.That(_journey.CurrentStationIndex, Is.EqualTo(1), "DL-581: no jump at once");
        }

        private void ReachQuanChoices()
        {
            RefuseBao();
            Tick();
            Walk();
            NextClockStation(); // DL-580: the pause after Báo's event
            Walk();
            Tick();
            for (int i = 0; i < 4; i++)
            {
                Advance();
            }

            Tick();
            Assert.That(_runner.CurrentDialogueId, Is.EqualTo(QuanEventFlow.RequestDialogue));
            Assert.That(_view.Lines.Last(), Is.EqualTo(("NVC", "Ờm được rồi để tôi suy nghĩ đã.")));
        }

        private void RefuseQuanAfterFindingTheGallery()
        {
            ReachQuanChoices();
            Choose("Investigate");
            Tick();
            _investigate.BeginHold("QUAN_SHIRT_POCKET");
            _investigate.Tick(1f);
            _investigate.Exit();
            Tick();
            Choose("Không");
            Advance();
            Advance();
            Tick();
            Walk();
            Assert.That(_quan.Outcome, Is.EqualTo("refused"));
        }

        /// <summary>DL-526: the worker now comes right after Quân while the player is seated; tests about the girl alone keep him out.</summary>
        private void KeepTheWorkerAway() => _worker.StartAllowed = () => false;

        /// <summary>DL-581: the station clock moves the train on (the next requester comes with a new station after the previous one).</summary>
        private void NextClockStation()
        {
            Tick();
            _journey.AdvanceTo(_journey.CurrentStationIndex + 1, "test: station clock (DL-581)");
            Tick();
        }

        private void WarnTheGirl()
        {
            StartGirlDialogue();
            Choose("Bạn có bạn trai chưa?");
            for (int i = 0; i < 8; i++)
            {
                Advance();
            }
        }

        /// <summary>Holds a spot of the open Investigate session until it completes; returns its result.</summary>
        private SpotResult Investigate(string spotId)
        {
            var results = new List<SpotResult>();
            _investigate.SpotCompleted += results.Add;
            Assert.That(_investigate.BeginHold(spotId), Is.True, spotId);
            _investigate.Tick(1f);
            _investigate.SpotCompleted -= results.Add;
            Assert.That(results.Count, Is.EqualTo(1), spotId);
            return results[0];
        }

        private void StartGirlDialogue()
        {
            Assert.That(_runner.StartDialogue(new DialogueId("D1_PINK_HAIR_GIRL"), new DialogueContext(Girl, DialogueStartSource.PlayerInteraction)),
                Is.EqualTo(DialogueStartResult.Started));
        }

        private void StartKhanh()
        {
            Assert.That(_runner.StartDialogue(new DialogueId("D1_KHANH"), new DialogueContext(new NpcId(NpcIds.Khanh), DialogueStartSource.PlayerInteraction)),
                Is.EqualTo(DialogueStartResult.Started));
        }

        private void Tick(float deltaTime = 0.016f)
        {
            _director.Tick();
            _bao.Tick(deltaTime);
            _quan.Tick(deltaTime);
            _girl.Tick(deltaTime);
            _worker.Tick(deltaTime);
        }

        private void Walk()
        {
            for (int i = 0; i < 600 && (_mover.IsMoving(Bao) || _mover.IsMoving(Quan) || _mover.IsMoving(Girl) || _mover.IsMoving(Worker)); i++)
            {
                _mover.Tick(0.1f);
            }

            _mover.Tick(0.1f);
        }

        private void Advance() => _view.RaiseAdvance();

        /// <summary>A click outside the choices (DL-506, replaces the "Mà thôi." choice).</summary>
        private void Leave() => Assert.That(_runner.RequestLeave(), Is.True, "the menu allows leaving by a click outside");

        private void Choose(string text)
        {
            string[] choices = _view.Choices.Last();
            int index = Array.IndexOf(choices, text);
            Assert.That(index, Is.GreaterThanOrEqualTo(0), $"'{text}' in [{string.Join(" | ", choices)}]");
            _view.RaiseChoice(index);
        }

        private static void Set(SerializedObject serialized, string field, float value) =>
            serialized.FindProperty(field + "._value").floatValue = value;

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

            public void FinishStandUp()
            {
                _seats.Release(CurrentSeat.Value, SeatOccupant.Player);
                CurrentSeat = null;
            }

            /// <summary>What PlayerController.TrySit does for a standing player.</summary>
            public SeatRequestResult Sit(SeatId seat)
            {
                SeatRequestResult result = _seats.TryOccupy(seat, SeatOccupant.Player);
                if (result == SeatRequestResult.Accepted)
                {
                    CurrentSeat = seat;
                }

                return result;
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

            public void Hide()
            {
                IsShowing = false;
                Closed?.Invoke();
            }
        }

        private sealed class FakePrompt : IConfirmPromptView
        {
            private Action _onConfirm;
            private Action _onCancel;

            public bool IsShowing { get; private set; }

            public string Title { get; private set; }

            public string Body { get; private set; }

            public string ConfirmLabel { get; private set; }

            public string CancelLabel { get; private set; }

            public void Show(string title, string body, string confirmLabel, string cancelLabel, Action onConfirm, Action onCancel)
            {
                Title = title;
                Body = body;
                ConfirmLabel = confirmLabel;
                CancelLabel = cancelLabel;
                _onConfirm = onConfirm;
                _onCancel = onCancel;
                IsShowing = true;
            }

            public void Hide()
            {
                IsShowing = false;
                _onConfirm = null;
                _onCancel = null;
            }

            public void Confirm() => Answer(_onConfirm);

            public void Cancel() => Answer(_onCancel);

            private void Answer(Action callback)
            {
                if (!IsShowing)
                {
                    return;
                }

                Hide();
                callback?.Invoke();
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
