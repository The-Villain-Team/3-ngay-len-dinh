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
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace CongQuaExpress.Tests.EditMode
{
    /// <summary>
    /// Day 2 story (DL-517): day order and the secret day 4, the carry-over between days, the day roster, the four seat requests in
    /// order (real dialogue data, director, runner, seats, mover), Khang's exposing choice and Anh Hưng's clock puzzle.
    /// </summary>
    public sealed class Day2StoryTests
    {
        private static readonly SeatId PlayerSeat = new SeatId("T1-04");
        private static readonly SeatId NeighbourSeat = new SeatId("T1-05");
        private static readonly SeatId OtherCarSeat = new SeatId("T2-04");

        private static readonly string[] Day2Dialogues =
        {
            "D2_HANH_INTRO", "D2_HANH_REQUEST", "D2_CO_HANH", "D2_NGUYEN_INTRO", "D2_NGUYEN_REQUEST", "D2_NGUYEN",
            "D2_CHU_BAY_INTRO", "D2_CHU_BAY_REQUEST", "D2_CHU_BAY", "D2_LAN_INTRO", "D2_LAN_REQUEST", "D2_CO_LAN",
            "D2_KHANG", "D2_MILK_TEA_GIRL", "D2_CHU_TRAN", "D2_ANH_HUNG", "D2_ANH_HUNG_WIN", "D2_ANH_HUNG_GIVEUP",
        };

        private readonly List<Object> _created = new List<Object>();
        private TuningConfig _tuning;
        private EventConfig _events;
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
        private List<Day2SeatRequestFlow> _flows;
        private int _day = 2;

        [SetUp]
        public void SetUp()
        {
            DayCarryOver.Clear();
            _tuning = AssetDatabase.LoadAssetAtPath<TuningConfig>("Assets/_Project/Data/TuningConfig.asset");
            _events = ScriptableObject.CreateInstance<EventConfig>();
            _created.Add(_events);
            var serialized = new SerializedObject(_events);
            Set(serialized, "_baoStopOffsetX", 2.85f);
            Set(serialized, "_standUpTimeoutSeconds", 5f);
            Set(serialized, "_arrivalTimeoutSeconds", 10f);
            Set(serialized, "_baoRefuseStationCost", 1f);
            serialized.ApplyModifiedPropertiesWithoutUndo();

            _gameState = new GameState(new InputLock());
            _story = new StoryState();
            _merit = new MeritLedger(_tuning.Merit);
            _director = new EventDirector(new ConditionEvaluator(_story));
            _journey = new TrainJourney();
            _journey.StationArrived += _director.NotifyStationArrived;
            _director.RegisterDeferredCommand(new CommandId(CommandIds.SpendStations), argument => _journey.SpendCommand(argument), false);

            DialogueLibrary library = BuildLibrary(out IReadOnlyList<DialogueIssue> issues);
            Assert.That(issues.Where(i => i.IsError), Is.Empty, string.Join("\n", issues));
            _view = new RecordingView();
            _runner = new DialogueRunner(library, _gameState, _view, _story, new ConditionEvaluator(_story), _merit, _director.Commands);
            _director.BindDialogueRunner(_runner);

            _seats = new SeatRegistry(new[]
            {
                new KeyValuePair<SeatId, Vector2>(PlayerSeat, new Vector2(10.75f, 0f)),
                new KeyValuePair<SeatId, Vector2>(NeighbourSeat, new Vector2(11.75f, 0f)),
                new KeyValuePair<SeatId, Vector2>(OtherCarSeat, new Vector2(40f, 0f)),
            });
            _seats.PlaceInitial(NeighbourSeat, SeatOccupant.ForNpc(new NpcId("BG_T1_05")), false);
            _seats.PlaceInitial(PlayerSeat, SeatOccupant.Player, false);
            _player = new FakePlayer(_seats) { CurrentSeat = PlayerSeat };

            _mover = new NpcMover(() => 2f);
            foreach (string npc in DayRoster.Day2Requesters)
            {
                _mover.Register(new NpcId(npc), Vector2.zero, false);
            }

            _investigate = new InvestigateSession(new InvestigateSet[0], _gameState, _story, new CameraOverrideStack(), _mover, _tuning.Investigate);
            _flows = SeatRequestSpec.Day2().Select(spec => new Day2SeatRequestFlow(spec, _director, _runner, _story, _merit, _seats, _player,
                _mover, _investigate, _gameState, _events, _journey, _ => 6.5f, _ => 32f, 0f) { StartAllowed = () => _day == 2 }).ToList();
        }

        [TearDown]
        public void TearDown()
        {
            foreach (Day2SeatRequestFlow flow in _flows)
            {
                flow.Dispose();
            }

            _runner.Dispose();
            _director.Dispose();
            foreach (Object created in _created)
            {
                Object.DestroyImmediate(created);
            }

            _created.Clear();
            DayCarryOver.Clear();
        }

        // ---------- Days ----------

        [Test]
        public void Days_OneToThree_InOrder_AndDayFour_OnlyWithBothConditions()
        {
            Assert.That(DayRules.NextDay(1, _story), Is.EqualTo(2));
            Assert.That(DayRules.NextDay(2, _story), Is.EqualTo(3));
            Assert.That(DayRules.NextDay(3, _story), Is.EqualTo(3), "no day 4 without the conditions");

            _story.Set(StoryFlags.ChuTranTalked, true);
            Assert.That(DayRules.NextDay(3, _story), Is.EqualTo(3), "Chú Trần alone is not enough");
            _story.Set(StoryFlags.ChuTranTalked, false);
            _story.Set(StoryFlags.AnhDuongNotebookPicked, true);
            Assert.That(DayRules.NextDay(3, _story), Is.EqualTo(3), "the notebook alone is not enough");

            _story.Set(StoryFlags.ChuTranTalked, true);
            Assert.That(DayRules.NextDay(3, _story), Is.EqualTo(4));
            Assert.That(DayRules.NextDay(4, _story), Is.EqualTo(4));
            Assert.That(StorySystemsHost.LastDay, Is.EqualTo(4));
        }

        [Test]
        public void CarryOver_StoresOnce_AndThePendingDayDefaultsToOne()
        {
            Assert.That(DayCarryOver.PendingDay, Is.EqualTo(1));
            Assert.That(DayCarryOver.Take(), Is.Null);

            DayCarryOver.Store(2, new[] { "D1_CHUONG_LC_KNOWLEDGE" }, 7, 2);
            Assert.That(DayCarryOver.PendingDay, Is.EqualTo(2), "the seat system reads it before the story host takes it");

            DayCarryOver.Snapshot snapshot = DayCarryOver.Take();
            Assert.That(snapshot.Day, Is.EqualTo(2));
            Assert.That(snapshot.SetFlags, Is.EqualTo(new[] { "D1_CHUONG_LC_KNOWLEDGE" }));
            Assert.That((snapshot.MeritEarned, snapshot.MeritLost), Is.EqualTo((7, 2)));
            Assert.That(DayCarryOver.HasPending, Is.False);
        }

        [Test]
        public void MeritTotals_CarryIntoAFreshLedgerOnly()
        {
            var ledger = new MeritLedger(_tuning.Merit);
            Assert.That(ledger.RestoreTotals(5, 2), Is.True);
            Assert.That(ledger.DailyMerit, Is.EqualTo(3));
            Assert.That(ledger.RestoreTotals(1, 0), Is.False, "only once, into an empty ledger");
            Assert.That(ledger.Award(MeritAwards.HanhSeatGiven), Is.EqualTo(MeritAwardResult.Awarded));
            Assert.That(ledger.DailyMerit, Is.EqualTo(5));
        }

        [Test]
        public void Roster_AnhDuongEveryDay_ChuTranOnDayTwo_RequestersNeverAtTheStart()
        {
            for (int day = 1; day <= 4; day++)
            {
                Assert.That(DayRoster.IsVisibleAtStart(day, NpcIds.AnhDuong), Is.True, $"day {day}");
            }

            Assert.That(DayRoster.IsVisibleAtStart(2, NpcIds.ChuTran), Is.True);
            Assert.That(DayRoster.IsVisibleAtStart(2, NpcIds.Khang), Is.True);
            Assert.That(DayRoster.IsVisibleAtStart(1, NpcIds.ChuTran), Is.False);
            Assert.That(DayRoster.IsVisibleAtStart(2, NpcIds.Chuong), Is.False, "day 1 NPCs are not on day 2");
            foreach (string requester in DayRoster.Day2Requesters)
            {
                Assert.That(DayRoster.Managed(requester), Is.True);
                Assert.That(Enumerable.Range(1, 4).Any(day => DayRoster.IsVisibleAtStart(day, requester)), Is.False, requester);
            }

            Assert.That(DayRoster.Managed("TEST_NPC_T1"), Is.False, "test markers are left alone");
        }

        // ---------- Seat requests ----------

        [Test]
        public void CoHanh_OpensTheDay_GiveSeat_FlagAndMerit_ThenNoMoreRequestsWhileStanding()
        {
            ArriveAtFirstStation();
            Assert.That(_flows[0].Step, Is.EqualTo(WorkerEventStep.Approaching));
            ReachChoices();
            Assert.That(_view.Choices.Last(), Is.EqualTo(new[] { "Được", "Không", "Túi đồ?" }));

            Choose("Túi đồ?");
            Advance();
            Advance();
            Assert.That(_view.Choices.Last(), Is.EqualTo(new[] { "Được", "Không", "Túi đồ?" }), "the topic returns to the request");

            Choose("Được");
            Advance();
            Advance();
            Tick();
            Assert.That(_story.Get(StoryFlags.HanhSeatGiven), Is.False, "only after the transfer");
            _player.FinishStandUp();
            Tick();
            Walk();
            Tick();

            Assert.That(_seats.GetOccupant(PlayerSeat), Is.EqualTo(SeatOccupant.ForNpc(new NpcId(NpcIds.CoHanh))));
            Assert.That(_story.Get(StoryFlags.HanhSeatGiven), Is.True);
            Assert.That(_merit.DailyMerit, Is.EqualTo(2));
            Assert.That(_flows[0].State, Is.EqualTo(EventRunState.Done));

            _journey.AdvanceTo(_journey.CurrentStationIndex + 2, "test");
            Tick();
            Tick();
            Assert.That(_flows[1].State, Is.EqualTo(EventRunState.NotRun), "the player has no seat: Nguyên does not come");
        }

        [Test]
        public void Refusals_ChainTheRequests_AtLaterStations_ChuBayHelp_ThenCoLan()
        {
            // Cô Hạnh: refused (−1, one station).
            ArriveAtFirstStation();
            ReachChoices();
            Choose("Không");
            Advance();
            Advance();
            FinishLeaving();
            Assert.That(_flows[0].Outcome, Is.EqualTo("refused"));
            Assert.That(_story.Get(StoryFlags.HanhRefused), Is.True);
            Assert.That(_merit.DailyMerit, Is.EqualTo(-1));
            int afterHanh = _journey.CurrentStationIndex;
            Assert.That(afterHanh, Is.EqualTo(2), "the refusal costs one station");
            Tick();
            Assert.That(_flows[1].State, Is.EqualTo(EventRunState.NotRun), "never at the station where the previous request ended");

            // Nguyên: refused, no Merit change.
            NextStation();
            ReachChoices();
            Assert.That(_view.Choices.Last(), Is.EqualTo(new[] { "Được", "Không", "Quyên góp gì?" }));
            Choose("Không");
            Advance();
            Advance();
            FinishLeaving();
            Assert.That(_story.Get(StoryFlags.NguyenRefused), Is.True);
            Assert.That(_merit.DailyMerit, Is.EqualTo(-1));

            // Chú Bảy: declines the seat, the player helps with the water jug.
            NextStation();
            ReachChoices();
            Choose("Mời chú ngồi");
            Advance();
            Advance();
            Assert.That(_seats.TryGetPlayerSeat(out _), Is.True, "he never takes the seat");
            int beforeHelp = _journey.CurrentStationIndex;
            Choose("Để con xách giúp chú");
            Advance();
            Advance();
            FinishLeaving();
            Assert.That(_flows[2].Outcome, Is.EqualTo("left"));
            Assert.That(_story.Get(StoryFlags.ChuBayHelped), Is.True);
            Assert.That(_merit.DailyMerit, Is.EqualTo(1));
            Assert.That(_journey.CurrentStationIndex, Is.EqualTo(beforeHelp + 1), "helping takes one station");

            // Cô Lan comes last.
            NextStation();
            ReachChoices();
            Assert.That(_view.Choices.Last(), Is.EqualTo(new[] { "Được", "Không", "Trái cây?" }));
        }

        [Test]
        public void SeatRequests_StartOnlyOnDayTwo()
        {
            _day = 1;
            _director.NotifyStationArrived(1);
            Tick();
            Tick();
            Assert.That(_flows[0].State, Is.EqualTo(EventRunState.NotRun));
        }

        // ---------- Khang, Chú Trần, data ----------

        [Test]
        public void Khang_FirstStart_IsTheArgumentWithHoaMai_ThenTheNewMenu()
        {
            _player.FinishStandUp();
            StartKhang();
            Assert.That(_view.Lines.Select(l => l.Speaker), Is.EqualTo(new[] { "Khang", "Hoa Mai", "Khang", "NVC (nghĩ)", "NVC (nghĩ)" }));
            Assert.That(_runner.IsRunning, Is.False, "the argument ends on the second thought");

            StartKhang();
            Assert.That(_view.Choices.Last(), Is.EqualTo(new[] { "Hỏi chuyện...", "Cản đường...", "Thôi, em không xen vào." }));
        }

        [Test]
        public void Khang_BlockTheWay_AnswersThenOffersTheTwoChoices()
        {
            _player.FinishStandUp();
            StartKhang(); // the argument
            StartKhang();
            Choose("Cản đường...");
            Advance();
            Assert.That(_view.Lines.Last(), Is.EqualTo(("Khang", "À, ừm...")));
            Assert.That(_view.Choices.Last(), Is.EqualTo(new[] { "Hỏi chuyện...", "Thôi, em không xen vào." }));
        }

        [Test]
        public void Khang_ExposingChoice_OnlyAfterTheMilkTeaTalk_AndWithChuongsLcKnowledge()
        {
            _player.FinishStandUp();
            StartKhang(); // the argument
            StartKhang();
            Assert.That(_view.Choices.Last(), Has.None.Contains("LC"));
            AskAboutTheMilkTea();
            Assert.That(_view.Choices.Last(), Is.EqualTo(new[] { "Thôi, em không xen vào." }));
            _runner.Abort();

            _story.Set(StoryFlags.ChuongLcKnowledge, true);
            StartKhang();
            Assert.That(_view.Choices.Last(), Has.None.Contains("LC"), "not in the first menu");
            AskAboutTheMilkTea();
            Choose("Mã nhân viên ở đây phải là LC chứ?");
            Advance();
            Advance();
            Advance();
            Advance();
            Assert.That(_story.Get(StoryFlags.KhangExposed), Is.True);
            Assert.That(_merit.DailyMerit, Is.EqualTo(2));
        }

        [Test]
        public void HoaMai_Click_OnlyShowsThatSheIsCrying_UntilKhangIsExposed()
        {
            _player.FinishStandUp();
            _runner.StartDialogue(new DialogueId("D2_MILK_TEA_GIRL"), new DialogueContext(KhangScamFlow.HoaMai, DialogueStartSource.PlayerInteraction));
            Assert.That(_view.Lines.Last().Speaker, Is.EqualTo("NVC (nghĩ)"));
            Assert.That(_view.Choices, Is.Empty);
            Advance();
            Assert.That(_runner.IsRunning, Is.False);

            _story.Set(StoryFlags.KhangExposed, true);
            _runner.StartDialogue(new DialogueId("D2_MILK_TEA_GIRL"), new DialogueContext(KhangScamFlow.HoaMai, DialogueStartSource.PlayerInteraction));
            Assert.That(_view.Lines.Last().Speaker, Is.EqualTo("Hoa Mai"));
        }

        [Test]
        public void KhangScene_StartsOnceWhenThePlayerWalksIntoRange_AndOnlyWhenAllowed()
        {
            _player.FinishStandUp();
            _mover.Register(KhangScamFlow.Khang, new Vector2(60f, 0f), true);
            _mover.Register(KhangScamFlow.HoaMai, new Vector2(61f, 0f), true);
            Vector2 player = new Vector2(50f, 0f);
            bool allowed = false;
            var flow = new KhangScamFlow(_director, _mover, _ => null, _runner, () => allowed, () => player, 2.5f);
            try
            {
                flow.Tick();
                Assert.That(_runner.IsRunning, Is.False, "too far away");

                player = new Vector2(63f, 0f);
                flow.Tick();
                Assert.That(_runner.IsRunning, Is.False, "not allowed (another day, Investigate, a lock)");

                allowed = true;
                flow.Tick();
                Assert.That(_runner.IsRunning, Is.True, "within range of Hoa Mai");
                Assert.That(flow.IntroDone, Is.False);
                Assert.That(_view.Lines.Last(), Is.EqualTo(("Khang",
                    "Này cô, sao cô cứ khóc quài vậy, tôi đã nói chỉ cần nộp phạt là tôi sẽ không làm khó cô nữa mà.")));
                for (int i = 0; i < 5; i++)
                {
                    Advance();
                }

                Assert.That(_runner.IsRunning, Is.False);
                Assert.That(flow.IntroDone, Is.True);
                int lines = _view.Lines.Count;
                flow.Tick();
                Assert.That(_runner.IsRunning, Is.False, "the scene plays once");
                Assert.That(_view.Lines.Count, Is.EqualTo(lines));
            }
            finally
            {
                flow.Dispose();
            }
        }

        [Test]
        public void ChuTran_FirstTopic_SetsTheDayFourCondition()
        {
            _player.FinishStandUp();
            _runner.StartDialogue(new DialogueId("D2_CHU_TRAN"), new DialogueContext(new NpcId(NpcIds.ChuTran), DialogueStartSource.PlayerInteraction));
            Advance(); // first-look thought
            Assert.That(_view.Choices.Last(), Has.None.EqualTo("Sao chú chưa dám gặp?"));
            Choose("Chú lên Sài Gòn làm gì vậy?");
            Assert.That(_story.Get(StoryFlags.ChuTranTalked), Is.True);
            Advance();
            Advance();
            Advance();
            Assert.That(_view.Choices.Last(), Has.Some.EqualTo("Sao chú chưa dám gặp?"));
        }

        [Test]
        public void EveryDay2Dialogue_LoadsWithoutIssues()
        {
            BuildLibrary(out IReadOnlyList<DialogueIssue> issues);
            Assert.That(issues, Is.Empty, string.Join("\n", issues));
        }

        // ---------- Clock puzzle ----------

        [Test]
        public void Clock_HandsAreLinked_MinuteDragMovesTheHourHand_HourDragMovesTheMinuteHand12Times()
        {
            var puzzle = new ClockPuzzle(3 * 60, 0f);
            puzzle.TurnMinuteHand(360f);
            Assert.That(puzzle.Minutes, Is.EqualTo(60f).Within(0.001f));
            Assert.That(puzzle.HourHandAngle, Is.EqualTo(30f).Within(0.001f), "one minute-hand turn = one hour");

            puzzle.TurnHourHand(30f);
            Assert.That(puzzle.Minutes, Is.EqualTo(120f).Within(0.001f));
            Assert.That(puzzle.MinuteHandAngle, Is.EqualTo(0f).Within(0.001f), "the minute hand made a full turn (12× the hour hand)");

            puzzle.TurnHourHand(-90f);
            Assert.That(puzzle.Minutes, Is.EqualTo(720f - 60f).Within(0.001f), "wraps around 12 o'clock");
        }

        [Test]
        public void Clock_SolvedOnlyWhenReleasedNearTheTarget()
        {
            var puzzle = new ClockPuzzle(3 * 60 + 45, 3 * 60 + 30);
            Assert.That(puzzle.Release(), Is.False);
            puzzle.TurnMinuteHand(14f / 60f * 360f);
            Assert.That(puzzle.Release(), Is.True, "1 minute off is within the 2-minute tolerance");
            puzzle.TurnMinuteHand(180f);
            Assert.That(puzzle.Minutes, Is.EqualTo(3 * 60 + 44f).Within(0.001f), "a solved clock no longer moves");
            Assert.That(ClockPuzzle.Format(0f), Is.EqualTo("12:00"));
            Assert.That(ClockPuzzle.Format(3 * 60 + 5), Is.EqualTo("3:05"));
        }

        [Test]
        public void Clock_RandomPuzzle_AsksAKnownTime_AndStartsAway()
        {
            for (int seed = 0; seed < 50; seed++)
            {
                ClockPuzzle puzzle = ClockPuzzle.Random(seed);
                Assert.That(ClockPuzzle.RequestTimes, Has.Member(puzzle.TargetMinutes));
                Assert.That(puzzle.DistanceToTarget(), Is.GreaterThan(puzzle.ToleranceMinutes));
            }
        }

        // ---------- Helpers ----------

        private DialogueLibrary BuildLibrary(out IReadOnlyList<DialogueIssue> issues)
        {
            TextAsset[] assets = Day2Dialogues.Select(name => AssetDatabase.LoadAssetAtPath<TextAsset>($"Assets/_Project/Data/Dialogue/{name}.json"))
                .ToArray();
            Assert.That(assets, Has.None.Null);
            return DialogueLibrary.Build(DialogueLoader.CreateDefault(_tuning.Merit), assets, out issues);
        }

        private void ArriveAtFirstStation()
        {
            _journey.AdvanceTo(1, "test: departure");
            Tick();
            Tick();
        }

        private void NextStation()
        {
            _journey.AdvanceTo(_journey.CurrentStationIndex + 1, "test: next station");
            Tick();
            Tick();
        }

        /// <summary>Walk in, then the two intro lines (first-look thought and the request line).</summary>
        private void ReachChoices()
        {
            Walk();
            Tick();
            Advance();
            Advance();
            Tick();
        }

        private void FinishLeaving()
        {
            Tick();
            Walk();
            Tick();
        }

        private void Tick()
        {
            _director.Tick();
            foreach (Day2SeatRequestFlow flow in _flows)
            {
                flow.Tick(0.016f);
            }
        }

        private void Walk()
        {
            for (int i = 0; i < 600 && DayRoster.Day2Requesters.Any(npc => _mover.IsMoving(new NpcId(npc))); i++)
            {
                _mover.Tick(0.1f);
            }

            _mover.Tick(0.1f);
        }

        private void Advance() => _view.RaiseAdvance();

        /// <summary>Starts Khang's click dialogue; the first start in a run is the argument, played to its end here.</summary>
        private void StartKhang()
        {
            bool first = _view.Lines.All(l => l.Text != "Chắc mình nên hỏi thử ai đó xem.");
            Assert.That(_runner.StartDialogue(KhangScamFlow.Dialogue, new DialogueContext(KhangScamFlow.Khang, DialogueStartSource.PlayerInteraction)),
                Is.EqualTo(DialogueStartResult.Started));
            if (first)
            {
                for (int i = 0; i < 5; i++)
                {
                    Advance();
                }
            }
        }

        private void AskAboutTheMilkTea()
        {
            Choose("Hỏi chuyện...");
            Advance();
            Advance();
            Advance();
            Choose("Đồ ăn?");
            Advance();
            Advance();
            Advance();
            Advance();
            Assert.That(_view.Lines.Last().Speaker, Is.EqualTo("NVC (nghĩ)"));
        }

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

            public void RequestStandUp()
            {
            }

            public void FinishStandUp()
            {
                _seats.Release(CurrentSeat.Value, SeatOccupant.Player);
                CurrentSeat = null;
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
