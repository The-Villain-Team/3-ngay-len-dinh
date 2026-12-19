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
            "D2_LAN_INTRO", "D2_LAN_REQUEST", "D2_CO_LAN",
            "D2_KHANG", "D2_MILK_TEA_GIRL", "D2_CHU_TRAN", "D2_ANH_HUNG", "D2_ANH_HUNG_WIN", "D2_ANH_HUNG_GIVEUP",
            "D2_THU", "D2_THU_WIN", "D2_THU_PAUSE", "D2_THU_RESUME", "D2_THU_OUT_OF_LIVES",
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
            Set(serialized, "_baoRefuseStationCost", 0f); // DL-581: a refusal no longer moves the train at once
            serialized.ApplyModifiedPropertiesWithoutUndo();

            _gameState = new GameState(new InputLock());
            _story = new StoryState();
            _merit = new MeritLedger(_tuning.Merit);
            _director = new EventDirector(new ConditionEvaluator(_story));
            _journey = new TrainJourney();
            _journey.StationArrived += _director.NotifyStationArrived;
            _journey.RegisterSpendCommand(_director.Commands);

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
            Assert.That(DayRules.SecretDayUnlocked(_story), Is.True);
            Assert.That(DayRules.NextDay(3, _story), Is.EqualTo(3), "DL-623 (option A): day 4 is not built, day 3 ends the journey");
            bool playable = DayRules.SecretDayPlayable;
            try
            {
                DayRules.SecretDayPlayable = true; // once day 4 is built
                Assert.That(DayRules.NextDay(3, _story), Is.EqualTo(4));
                Assert.That(DayRules.NextDay(4, _story), Is.EqualTo(4));
            }
            finally
            {
                DayRules.SecretDayPlayable = playable;
            }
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
            _story.Set(StoryFlags.HanhBagFound, true); // "Túi đồ?" needs the bag Investigate spot (DL-526)
            ArriveAtFirstStation();
            Assert.That(_flows[0].Step, Is.EqualTo(WorkerEventStep.Approaching));
            ReachChoices();
            Assert.That(_view.Choices.Last(), Is.EqualTo(new[] { "Được", "Không", "Túi đồ?", "Investigate" }));

            Choose("Túi đồ?");
            Advance();
            Advance();
            Assert.That(_view.Lines.Last(), Is.EqualTo(("Cô Hạnh", "Cô sợ rơi đồ nên muốn ngồi cho dễ cầm đó cháu.")), "user 2026-12-13: a new line, not the ask again");
            Assert.That(_view.Choices.Last(), Is.EqualTo(new[] { "Được", "Không", "Investigate" }));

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
        public void Refusals_ChainTheRequests_AtLaterStations_HanhNguyenThenCoLan()
        {
            // Cô Hạnh: refused (−1; DL-581: no station jump at once).
            ArriveAtFirstStation();
            ReachChoices();
            Choose("Không");
            Advance();
            Advance();
            Tick(); // HANH_LEAVE runs: she walks away
            Assert.That(_flows[0].Step, Is.EqualTo(WorkerEventStep.Leaving));
            Assert.That(_flows[0].BlocksClickOn(_flows[0].Spec.Npc), Is.True,
                "a click on her while she leaves does not open her click dialogue (user 2026-12-05)");
            Assert.That(_flows[1].BlocksClickOn(_flows[0].Spec.Npc), Is.False);
            FinishLeaving();
            Assert.That(_flows[0].Outcome, Is.EqualTo("refused"));
            Assert.That(_flows[0].BlocksClickOn(_flows[0].Spec.Npc), Is.False, "done");
            Assert.That(_flows[0].StandsAfterRefusal, Is.True, "DAY2_PLAN §3.2: she stays standing in the car");
            Assert.That(_mover.TryGetPosition(_flows[0].Spec.Npc, out Vector2 standing), Is.True);
            Assert.That(standing.x, Is.EqualTo(32f - SeatRequestSpec.HanhStandInsideX).Within(0.01f), "inside the car, near the connector");
            Assert.That(_story.Get(StoryFlags.HanhRefused), Is.True);
            Assert.That(_merit.DailyMerit, Is.EqualTo(-1));
            int afterHanh = _journey.CurrentStationIndex;
            Assert.That(afterHanh, Is.EqualTo(1), "DL-581: the refusal no longer moves the train at once");
            Tick();
            Assert.That(_flows[1].State, Is.EqualTo(EventRunState.NotRun), "never at the station where the previous request ended");

            // Nguyên: refused, no Merit change.
            NextStation();
            ReachChoices();
            Assert.That(_view.Choices.Last(), Is.EqualTo(new[] { "Được", "Không", "Quyên góp gì?", "Investigate" }));
            Choose("Không");
            Advance();
            Assert.That(_view.Lines.Last().Text, Is.EqualTo("Bộ em không có lòng tốt à."));
            Advance();
            Assert.That(_view.Lines.Last().Text, Is.EqualTo("Hừ."));
            Advance();
            FinishLeaving();
            Assert.That(_story.Get(StoryFlags.NguyenRefused), Is.True);
            Assert.That(_merit.DailyMerit, Is.EqualTo(-1));

            // Cô Lan comes last, right after Nguyên (Chú Bảy removed, DL-603).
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
            Assert.That(_view.Choices.Last(), Is.EqualTo(new[] { "Hỏi chuyện...", "Cản đường...", "Thôi, em không xen vào.", "Investigate" }));
        }

        [Test]
        public void Khang_AfterTheMilkTeaStory_LocksUntilTheRulesSignIsRead()
        {
            // User 2026-12-13: he first tells the milk-tea story; only then the argument waits for the rules sign.
            _player.FinishStandUp();
            Assert.That(_runner.StartDialogue(KhangScamFlow.Dialogue, new DialogueContext(KhangScamFlow.Khang, DialogueStartSource.PlayerInteraction)),
                Is.EqualTo(DialogueStartResult.Started));
            for (int i = 0; i < 5; i++)
            {
                Advance(); // the argument
            }

            Assert.That(_runner.StartDialogue(KhangScamFlow.Dialogue, new DialogueContext(KhangScamFlow.Khang, DialogueStartSource.PlayerInteraction)),
                Is.EqualTo(DialogueStartResult.Started));
            Assert.That(_view.Choices.Last(), Has.Some.EqualTo("Hỏi chuyện..."), "the story is open before the rules are read");
            AskAboutTheMilkTea();
            Assert.That(_view.Choices.Last(), Is.EqualTo(new[] { "Để em xem nội quy đã...", "Thôi, em không xen vào.", "Investigate" }));
            _runner.Abort();

            Assert.That(_runner.StartDialogue(KhangScamFlow.Dialogue, new DialogueContext(KhangScamFlow.Khang, DialogueStartSource.PlayerInteraction)),
                Is.EqualTo(DialogueStartResult.Started));
            Assert.That(_view.Lines.Last(), Is.EqualTo(("NVC (nghĩ)", "Mình nên đọc nội quy trước.")));
            _runner.Abort();

            _story.Set(StoryFlags.MetroRulesRead, true);
            StartKhang();
            Assert.That(_view.Choices.Last(), Has.Some.EqualTo("Em thấy chưa đúng lắm..."));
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
            Assert.That(_view.Choices.Last(), Is.EqualTo(new[] { "Hỏi chuyện...", "Thôi, em không xen vào.", "Investigate" }));
        }

        [Test]
        public void Khang_Argument_OpensOnlyAfterTheMilkTeaTalk_AndTheRightAnswerIsNotAlwaysFirst()
        {
            _player.FinishStandUp();
            StartKhang(); // the argument
            StartKhang();
            Assert.That(_view.Choices.Last(), Has.None.EqualTo("Em thấy chưa đúng lắm..."), "nothing to argue about yet");
            AskAboutTheMilkTea();
            Assert.That(_view.Choices.Last(), Is.EqualTo(new[] { "Em thấy chưa đúng lắm...", "Thôi, em không xen vào.", "Investigate" }));
            _runner.Abort();

            StartKhang();
            Assert.That(_view.Choices.Last(), Has.Some.EqualTo("Em thấy chưa đúng lắm..."), "once heard, the argument is also in his menu");
            StartArgument();
            Assert.That(_view.Lines.Last(), Is.EqualTo(("Khang", "Sai cái gì? Luật là không được đem đồ ăn lên tàu.")));
            Assert.That(_view.Choices.Last(),
                Is.EqualTo(new[] { "Trà sữa là đồ uống mà...", "Nội quy chỉ cấm ăn uống thôi mà...", "Anh tha cho cô ấy đi..." }));
        }

        [TestCase("Trà sữa là đồ uống mà...", "Cậu đang cãi cùn đấy à? Tôi không nói với cậu nữa.")]
        [TestCase("Anh tha cho cô ấy đi...", "Luật là luật. Cậu đừng xen vào nữa.")]
        public void Khang_WrongFirstAnswer_EndsTheArgument_LocksHimForTheDay_AndHoaMaiPays(string answer, string khangLine)
        {
            _player.FinishStandUp();
            StartKhang();
            StartKhang();
            AskAboutTheMilkTea();
            StartArgument();
            Choose(answer);
            Advance();
            Assert.That(_view.Lines.Last(), Is.EqualTo(("Khang", khangLine)));
            Advance();
            Assert.That(_view.Lines.Last().Speaker, Is.EqualTo("Hoa Mai"));
            Advance();
            Assert.That(_runner.IsRunning, Is.False);
            Assert.That(_story.Get(StoryFlags.KhangArgueLost), Is.True);
            Assert.That(_merit.DailyMerit, Is.EqualTo(0));

            StartKhang();
            Assert.That(_view.Lines.Last(), Is.EqualTo(("Khang", "Lại là cậu à? Tôi không rảnh nói chuyện với cậu.")));
            Advance();
            Assert.That(_runner.IsRunning, Is.False, "no menu, no second try today");

            StartHoaMai();
            Assert.That(_view.Lines.Last(), Is.EqualTo(("NVC (nghĩ)", "(Cô ấy đã nộp phạt, mắt vẫn còn đỏ hoe.)")));
        }

        [Test]
        public void Khang_TooMuchMoney_IsArguingForNothing_AndLosesToo()
        {
            _player.FinishStandUp();
            StartKhang();
            StartKhang();
            AskAboutTheMilkTea();
            StartArgument();
            WinFirstRound();
            Assert.That(_view.Choices.Last(),
                Is.EqualTo(new[] { "Phạt vậy nhiều tiền quá...", "Để em trả giúp cô ấy...", "Phạt thì phải có biên lai chứ..." }));
            Choose("Phạt vậy nhiều tiền quá...");
            Advance();
            Assert.That(_view.Lines.Last(), Is.EqualTo(("Khang", "Nhiều hay ít là chuyện của tôi, cậu đừng cãi cùn nữa.")));
            Advance();
            Advance();
            Assert.That(_story.Get(StoryFlags.KhangArgueLost), Is.True);
            Assert.That(_merit.DailyMerit, Is.EqualTo(0));
        }

        [Test]
        public void Khang_PayingForHer_Loses_HeTakesTheMoneyAndLeaves()
        {
            _player.FinishStandUp();
            StartKhang();
            StartKhang();
            AskAboutTheMilkTea();
            StartArgument();
            WinFirstRound();
            Choose("Để em trả giúp cô ấy...");
            Advance();
            Advance();
            Advance();
            Assert.That(_runner.IsRunning, Is.False);
            Assert.That(_story.Get(StoryFlags.KhangArgueLost), Is.True);
            Assert.That(_story.Get(StoryFlags.KhangPaidByPlayer), Is.True);
            Assert.That(_merit.DailyMerit, Is.EqualTo(0));
            StartHoaMai();
            Assert.That(_view.Lines.Last(), Is.EqualTo(("Hoa Mai", "Cảm ơn anh đã trả giúp em... Mà sao anh ta đi vội thế nhỉ?")));
        }

        [Test]
        public void Khang_TwoRightAnswers_WithoutTheLcClue_HeBacksOff_PlusOne()
        {
            _story.Set(StoryFlags.KhangBadgeFound, true); // the badge alone is not the LC clue
            _player.FinishStandUp();
            StartKhang();
            StartKhang();
            AskAboutTheMilkTea();
            StartArgument();
            WinFirstRound();
            Choose("Phạt thì phải có biên lai chứ...");
            Advance();
            Advance();
            Assert.That(_view.Lines.Last(), Is.EqualTo(("Khang", "Hừ... thôi được rồi, lần này tôi bỏ qua. Cô cất ly trà sữa đi.")));
            Advance();
            Advance();
            Assert.That(_runner.IsRunning, Is.False);
            Assert.That(_story.Get(StoryFlags.KhangBackedOff), Is.True);
            Assert.That(_story.Get(StoryFlags.KhangExposed), Is.False, "he stays on the train");
            Assert.That(_merit.DailyMerit, Is.EqualTo(1));

            StartHoaMai();
            Assert.That(_view.Lines.Last().Speaker, Is.EqualTo("Hoa Mai"), "she thanks the player");
            _runner.Abort();
            StartKhang();
            Assert.That(_view.Lines.Last(), Is.EqualTo(("NVC (nghĩ)", "(Anh ta tránh ánh mắt mình.)")));
        }

        [Test]
        public void Khang_ThreeRightAnswers_WithTheBadgeAndChuongsLcKnowledge_ExposeHim_PlusTwo()
        {
            _story.Set(StoryFlags.KhangBadgeFound, true);
            _story.Set(StoryFlags.ChuongLcKnowledge, true);
            _player.FinishStandUp();
            StartKhang();
            StartKhang();
            AskAboutTheMilkTea();
            StartArgument();
            WinFirstRound();
            Choose("Phạt thì phải có biên lai chứ...");
            Advance();
            Advance();
            Assert.That(_view.Lines.Last(), Is.EqualTo(("Khang", "Cậu là ai mà hỏi lắm thế? Tôi là nhân viên ở đây!")));
            Assert.That(_view.Choices.Last(), Is.EqualTo(new[] { "Mã nhân viên ở đây là LC mà...", "Dạ, em xin lỗi anh..." }));
            Choose("Mã nhân viên ở đây là LC mà...");
            for (int i = 0; i < 4; i++)
            {
                Advance();
            }

            Assert.That(_runner.IsRunning, Is.False);
            Assert.That(_story.Get(StoryFlags.KhangExposed), Is.True);
            Assert.That(_story.Get(StoryFlags.KhangBackedOff), Is.False);
            Assert.That(_merit.DailyMerit, Is.EqualTo(2));
        }

        [Test]
        public void Khang_SorryInTheLastRound_StillLoses()
        {
            _story.Set(StoryFlags.KhangBadgeFound, true);
            _story.Set(StoryFlags.ChuongLcKnowledge, true);
            _player.FinishStandUp();
            StartKhang();
            StartKhang();
            AskAboutTheMilkTea();
            StartArgument();
            WinFirstRound();
            Choose("Phạt thì phải có biên lai chứ...");
            Advance();
            Advance();
            Choose("Dạ, em xin lỗi anh...");
            Advance();
            Assert.That(_view.Lines.Last(), Is.EqualTo(("Khang", "Biết điều vậy là tốt.")));
            Advance();
            Advance();
            Assert.That(_story.Get(StoryFlags.KhangArgueLost), Is.True);
            Assert.That(_story.Get(StoryFlags.KhangExposed), Is.False);
            Assert.That(_merit.DailyMerit, Is.EqualTo(0));
        }

        [Test]
        public void AfterInvestigate_TheTalkGoesOnFromTheChoicesWhereItWasPicked_NotFromTheStart()
        {
            _player.FinishStandUp();
            StartKhang();
            StartKhang();
            AskAboutTheMilkTea();
            (string, string) line = _view.Lines.Last();
            Choose("Investigate"); // no Investigate in this fixture: the command only logs
            Assert.That(_runner.IsRunning, Is.False);

            StartKhang(); // the re-open after Investigate
            Assert.That(_view.Lines.Last(), Is.EqualTo(line));
            Assert.That(_view.Choices.Last(), Is.EqualTo(new[] { "Em thấy chưa đúng lắm...", "Thôi, em không xen vào.", "Investigate" }));
            _runner.Abort();

            StartKhang();
            Assert.That(_view.Choices.Last(), Has.Some.EqualTo("Hỏi chuyện..."), "used once: a later click opens the menu as usual");
            _runner.Abort();

            Choose_InvestigateThenStartAnother();
        }

        private void Choose_InvestigateThenStartAnother()
        {
            StartKhang();
            Choose("Investigate");
            StartHoaMai();
            _runner.Abort();
            StartKhang();
            Assert.That(_view.Choices.Last(), Has.Some.EqualTo("Hỏi chuyện..."), "another dialogue in between forgets the resume point");
        }

        [TestCase("Trà sữa là đồ uống mà...")]
        [TestCase("Nội quy chỉ cấm ăn uống thôi mà...")]
        public void Khang_AfterTheArgument_WalksAway_AndHoaMaiSitsOnTheFreeSeat(string firstAnswer)
        {
            _player.FinishStandUp();
            _mover.Register(KhangScamFlow.Khang, new Vector2(44f, 0f), true);
            _mover.Register(KhangScamFlow.HoaMai, new Vector2(45f, 0f), true);
            var flow = new KhangScamFlow(_director, _mover, _ => 60f, null, seats: _seats);
            try
            {
                StartKhang();
                StartKhang();
                AskAboutTheMilkTea();
                StartArgument();
                Choose(firstAnswer);
                if (firstAnswer.StartsWith("Nội quy"))
                {
                    Advance();
                    Advance();
                    Choose("Phạt thì phải có biên lai chứ..."); // no LC clue: he backs off
                }

                for (int i = 0; i < 6 && _runner.IsRunning; i++)
                {
                    Advance();
                }

                Assert.That(_runner.IsRunning, Is.False);
                _director.Tick();
                Assert.That(flow.HoaMaiSeat, Is.EqualTo(OtherCarSeat));
                Assert.That(_seats.GetOccupant(OtherCarSeat), Is.EqualTo(SeatOccupant.ForNpc(KhangScamFlow.HoaMai)));
                for (int i = 0; i < 200 && (_mover.IsMoving(KhangScamFlow.Khang) || _mover.IsMoving(KhangScamFlow.HoaMai)); i++)
                {
                    _mover.Tick(0.1f);
                }

                Assert.That(flow.HasFled, Is.True, "he leaves whatever the outcome");
                Assert.That(_mover.TryGetPosition(KhangScamFlow.HoaMai, out Vector2 at), Is.True);
                Assert.That(at.x, Is.EqualTo(40f).Within(0.05f), "she walked to the seat");
                Assert.That(NpcSeatPose.ShouldSit(_seats, KhangScamFlow.HoaMai, at.x), Is.True);
            }
            finally
            {
                flow.Dispose();
            }
        }

        [Test]
        public void AnhHung_EveryTryCostsOneStation_AndAfterTheFirstHeOffersARetry()
        {
            _player.FinishStandUp();
            int start = _journey.CurrentStationIndex;
            StartHung();
            Choose("Anh đang làm gì vậy");
            Advance();
            Advance();
            Choose("Đồng ý");
            Assert.That(_journey.CurrentStationIndex, Is.EqualTo(start + 1), "the first try costs 1 station, like Quỳnh Anh's photos");
            Assert.That(_story.Get(StoryFlags.HungClockTried), Is.True);
            _runner.Abort();

            StartHung();
            Assert.That(_view.Lines.Last(), Is.EqualTo(("Anh Hưng", "Sao rồi em, muốn thử lại cái đồng hồ không?")));
            Assert.That(_view.Choices.Last(), Is.EqualTo(new[] { "Để em thử lại", "Thôi ạ" }));
            Choose("Để em thử lại");
            Assert.That(_journey.CurrentStationIndex, Is.EqualTo(start + 2), "a retry costs 1 station too");
            _runner.Abort();

            _story.Set(StoryFlags.HungClockFixed, true);
            StartHung();
            Assert.That(_view.Lines.Last().Text, Does.Contain("Cái đồng hồ đeo vừa không em?"));
        }

        private void StartHung() =>
            Assert.That(_runner.StartDialogue(new DialogueId("D2_ANH_HUNG"), new DialogueContext(ClockMinigameFlow.Hung, DialogueStartSource.PlayerInteraction)),
                Is.EqualTo(DialogueStartResult.Started));

        // ---------- Nguyên (DAY2_PLAN §3.3) ----------

        private const string NguyenExposureChoice = "Anh thu 500 triệu, sao bên nhóm chỉ nhận 500 nghìn?";

        [TestCase(false)]
        [TestCase(true)]
        public void Nguyen_PapersNeedComparisonBeforeTheExposureChoice(bool papersFound)
        {
            _story.Set(StoryFlags.NguyenPapersFound, papersFound);
            ReachNguyen();
            Assert.That(_view.Choices.Last(), Is.EqualTo(new[] { "Được", "Không", "Quyên góp gì?", "Investigate" }));
            Choose("Quyên góp gì?");
            Advance();
            Assert.That(_view.Lines.Last().Text, Does.Contain("anh cũng gửi lên cho tụi nhỏ hết"));
            Assert.That(_view.Choices.Last(), Does.Contain("Rồi, anh ngồi đi."));
            Assert.That(_view.Choices.Last(), Does.Contain("Không, em cũng mệt."));
            Assert.That(_view.Choices.Last(), Has.None.EqualTo("Quyên góp gì?"));
            Assert.That(_view.Choices.Last(), Has.None.EqualTo(NguyenExposureChoice));
        }

        [Test]
        public void Nguyen_CanExplainBothTheWatchAndLabelWithoutLosingMeritOrLeaving()
        {
            _story.Set(StoryFlags.NguyenWatchFound, true);
            _story.Set(StoryFlags.NguyenLabelFound, true);
            ReachNguyen();
            int meritBefore = _merit.DailyMerit;

            Choose("Đồng hồ này của anh à?");
            Advance();
            Assert.That(_view.Lines.Last().Text, Is.EqualTo("Anh mang đồng hồ gì thì có liên quan gì em?"));
            Advance();
            Choose("Sao tem trên hộp lại dán đè lên tên quỹ khác?");
            Advance();
            Assert.That(_view.Lines.Last().Text, Does.Contain("cho anh dùng lại"));
            Advance();
            Tick();

            Assert.That(_story.Get(StoryFlags.NguyenExposed), Is.False);
            Assert.That(_merit.DailyMerit, Is.EqualTo(meritBefore));
            Assert.That(_runner.IsRunning, Is.True);
            Assert.That(_view.Choices.Last(), Has.None.EqualTo(NguyenExposureChoice));
        }

        [Test]
        public void Nguyen_ComparingUnlocksTheChoice_AndFinishingItExposesHimForTwoMerit()
        {
            _story.Set(StoryFlags.NguyenPapersFound, true);
            _story.Set(StoryFlags.NguyenPapersCompared, true);
            ReachNguyen();
            int meritBefore = _merit.DailyMerit;

            Choose(NguyenExposureChoice);
            Assert.That(_view.Lines.Last(), Is.EqualTo(("NVC", NguyenExposureChoice)));
            Tick();
            Assert.That(_merit.DailyMerit, Is.EqualTo(meritBefore));
            Advance();
            Assert.That(_view.Lines.Last().Text, Does.Contain("Phần còn lại anh giữ tiền công."));
            Advance();
            Assert.That(_view.Lines.Last().Text, Is.EqualTo("ANH LẤY TIỀN CÔNG NỬA TỈ Á???"));
            Advance();
            Advance();
            Assert.That(_view.Lines.Last(), Is.EqualTo(("NVC (nghĩ)", "Chạy nhanh thật. Chiều về mình phải báo cho mấy anh công an thôi.")));
            Advance();
            Assert.That(_runner.IsRunning, Is.False);

            int station = _journey.CurrentStationIndex;
            FinishLeaving();
            Assert.That(_story.Get(StoryFlags.NguyenExposed), Is.True);
            Assert.That(_merit.DailyMerit, Is.EqualTo(meritBefore + 2));
            Assert.That(_flows[1].Outcome, Is.EqualTo("exposed"));
            Assert.That(_flows[1].State, Is.EqualTo(EventRunState.Done));
            Assert.That(_journey.CurrentStationIndex, Is.EqualTo(station));

            NextStation();
            ReachChoices();
            Assert.That(_flows[2].Step, Is.EqualTo(WorkerEventStep.Request), "Cô Lan still follows Nguyên");
        }

        [Test]
        public void Nguyen_GivenTheSeat_CostsOneMerit_AndHeCollectsFromTheRow()
        {
            ReachNguyen();
            int meritBefore = _merit.DailyMerit;
            Choose("Được");
            Advance();
            Advance();
            Tick();
            _player.FinishStandUp();
            Tick();
            Walk();
            Tick();
            Assert.That(_story.Get(StoryFlags.NguyenSeatGiven), Is.True);
            Assert.That(_merit.DailyMerit, Is.EqualTo(meritBefore - 1));
            Assert.That(_view.Lines.Last().Speaker, Is.EqualTo("Nguyên"), "seated, he turns to the row at once");
            Assert.That(_view.Lines.Last().Text, Does.Contain("con gửi hết cho nhóm"));
            Advance();
            Assert.That(_view.Lines.Last().Speaker, Is.EqualTo("NVC (nghĩ)"));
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
        public void ThuShipper_ResumesLives_Retries_AndAwardsOnceAfterWinningDialogue()
        {
            var map = new RecordingShipperMap();
            using (var flow = new ThuShipperFlow(_director, _runner, _story, _merit, _gameState, map))
            {
                Assert.That(flow.TryHandleClick(ThuShipperFlow.Thu), Is.True);
                Assert.That(_runner.CurrentNode.Id, Is.EqualTo("intro_1"));
                Advance();
                Advance();
                Choose("Đi tiếp.");
                flow.TryHandleClick(ThuShipperFlow.Thu);
                Assert.That(_runner.CurrentNode.Id, Is.EqualTo("ask_1"));
                Advance();
                Assert.That(_runner.CurrentNode.Id, Is.EqualTo("ask_2"));
                Assert.That(_runner.CurrentNode.Speaker, Is.EqualTo("Thư"));
                Assert.That(_runner.CurrentNode.Text, Does.Contain("anh shipper"));
                for (int i = 0; i < 4; i++) Advance();
                Choose("Thôi, mình đi trước nha.");
                Advance();
                flow.TryHandleClick(ThuShipperFlow.Thu);
                Assert.That(_runner.CurrentNode.Id, Is.EqualTo("ask_4"));
                Choose("Được");
                Tick();

                ShipperMapSession first = map.Session;
                Assert.That(first.Lives, Is.EqualTo(3));
                first.Select("C4");
                first.Select("C2");
                Assert.That(first.Lives, Is.EqualTo(3));
                first.Confirm();
                Assert.That(first.Feedback, Does.Contain("Trúc lẫn Cau"));
                map.Finish();
                Advance();
                flow.TryHandleClick(ThuShipperFlow.Thu);
                Assert.That(_runner.CurrentNode.Id, Is.EqualTo("resume_map"));
                Advance();
                Assert.That(map.Session, Is.SameAs(first));
                Assert.That(first.Lives, Is.EqualTo(2));

                first.Select("C5");
                first.Confirm();
                Assert.That(first.Lives, Is.EqualTo(1));
                first.Select("C6");
                first.Confirm();
                Assert.That(first.Lives, Is.Zero);
                map.Finish();
                Choose("Thôi, để sau nha.");
                flow.TryHandleClick(ThuShipperFlow.Thu);
                Assert.That(_runner.CurrentNode.Id, Is.EqualTo("out_of_lives"));
                Choose("Thử lại");
                Tick();

                Assert.That(map.Session, Is.Not.SameAs(first));
                Assert.That(map.Session.Lives, Is.EqualTo(3));
                map.Session.Select("C4");
                map.Session.Confirm();
                map.Finish();
                Assert.That(_runner.CurrentDialogueId, Is.EqualTo(ThuShipperFlow.Win));
                Assert.That(_merit.DailyMerit, Is.Zero);
                for (int i = 0; i < 7; i++) Advance();
                Assert.That(_runner.CurrentNode.Id, Is.EqualTo("win_8"));
                Advance();
                Assert.That(_runner.CurrentNode.Id, Is.EqualTo("win_thanks"));
                Advance();
                Assert.That(_runner.CurrentNode.Id, Is.EqualTo("win_intro"));
                Advance();
                Assert.That(_runner.CurrentNode.Id, Is.EqualTo("win_9"));
                Assert.That(_merit.DailyMerit, Is.Zero);
                Advance();
                Assert.That(_runner.CurrentNode.Id, Is.EqualTo("win_tease_reply"));
                Assert.That(_merit.DailyMerit, Is.Zero);
                Advance();
                Assert.That(_merit.DailyMerit, Is.EqualTo(1));
                Assert.That(_story.Get(StoryFlags.ThuShipperCompleted), Is.True);
                flow.TryHandleClick(ThuShipperFlow.Thu);
                Assert.That(_runner.CurrentNode.Id, Is.EqualTo("after"));
                Choose("Vậy lát xuống ga nhớ về thẳng nha.");
                Advance();
                Assert.That(_merit.DailyMerit, Is.EqualTo(1));
            }
        }

        private sealed class RecordingShipperMap : IShipperMapView
        {
            public ShipperMapSession Session { get; private set; }
            private Action _finish;

            public void Show(ShipperMapSession session, Action finish)
            {
                Session = session;
                _finish = finish;
            }

            public void Hide() => _finish = null;

            public void Finish() => _finish();
        }

        [Test]
        public void ChuTran_Notebook_DaughterTopic_SetsTheDayFourCondition()
        {
            _player.FinishStandUp();
            StartChuTran();
            Assert.That(_view.Lines.Last(), Is.EqualTo(("NVC (nghĩ)", "Một chú lớn tuổi đang cặm cụi viết gì đó.")));
            Advance(); // first-look thought
            Assert.That(_view.Choices.Last(), Is.EqualTo(new[] { "Dạ thôi", "Hỏi thăm" }));
            Choose("Hỏi thăm");
            Advance();
            Advance();
            Assert.That(_runner.CurrentNode.Image, Is.EqualTo(DialogueImageView.ChuTranNotebook), "the notebook picture (DL-526)");
            Advance();
            Assert.That(_runner.CurrentNode.Image, Is.Null);
            Advance();

            Assert.That(_view.Choices.Last(), Is.EqualTo(new[] { "Con gái chú?", "Ánh Dương?" }));
            Choose("Ánh Dương?");
            Assert.That(_view.Lines.Last(), Is.EqualTo(("NVC", "Tên của bạn là Ánh Dương hả chú?")));
            Advance();
            Advance();
            Advance();
            Assert.That(_view.Choices.Last(), Is.EqualTo(new[] { "Con gái chú?" }), "back to the daughter question");
            Assert.That(_story.Get(StoryFlags.ChuTranTalked), Is.False);
            Choose("Con gái chú?");
            Assert.That(_story.Get(StoryFlags.ChuTranTalked), Is.True);
            Advance();
            Assert.That(_view.Choices.Last(), Is.EqualTo(new[] { "Dạ thôi", "Hỏi chuyện" }));
            Choose("Hỏi chuyện");
            for (int i = 0; i < 5; i++)
            {
                Advance();
            }

            Assert.That(_view.Lines.Last(), Is.EqualTo(("Chú Trần", "Ùm chú cảm ơn con. Chú sẽ tìm cách gặp lại nó.")));
            Advance();
            Assert.That(_runner.IsRunning, Is.False);
        }

        [Test]
        public void ChuTran_DaThoi_EndsWithTheCompliment()
        {
            _player.FinishStandUp();
            StartChuTran();
            Advance();
            Choose("Dạ thôi");
            Assert.That(_view.Lines.Last(), Is.EqualTo(("NVC", "Con thấy chữ chú đẹp lắm ạ. Chú cố lên nha.")));
            Advance();
            Assert.That(_runner.IsRunning, Is.False);
            Assert.That(_story.Get(StoryFlags.ChuTranTalked), Is.False);
        }

        [Test]
        public void AnhHung_OpeningThought_AskThenAgree_StartsTheClockGame()
        {
            _player.FinishStandUp();
            Assert.That(_runner.StartDialogue(new DialogueId("D2_ANH_HUNG"), new DialogueContext(ClockMinigameFlow.Hung, DialogueStartSource.PlayerInteraction)),
                Is.EqualTo(DialogueStartResult.Started));
            Assert.That(_view.Lines.Last(), Is.EqualTo(("NVC (nghĩ)", "Một anh thợ đồng hồ thì phải.")), "user 2026-12-13 (replaces 2026-11-30)");
            Assert.That(_view.Choices.Last(), Is.EqualTo(new[] { "Anh đang làm gì vậy" }));
            Choose("Anh đang làm gì vậy");
            Assert.That(_view.Lines.Last(), Is.EqualTo(("NVC", "Anh ơi, anh đang làm gì vậy?")));
            Advance();
            Advance();
            Assert.That(_view.Choices.Last(), Is.EqualTo(new[] { "Đồng ý", "Từ chối" }));
            Choose("Từ chối");
            Assert.That(_view.Lines.Last(), Is.EqualTo(("NVC", "Dạ thôi.")));
            Advance();
            Assert.That(_runner.IsRunning, Is.False);
        }

        [Test]
        public void Day2SpotData_KhangBadge_And_HanhBag_SetTheirClueFlags()
        {
            TextAsset[] assets = new[] { "KHANG", "CO_HANH" }.Select(f => AssetDatabase.LoadAssetAtPath<TextAsset>($"Assets/_Project/Data/Investigate/{f}.json")).ToArray();
            Assert.That(assets, Has.None.Null);
            IReadOnlyList<InvestigateSet> sets = SpotSetLoader.CreateDefault().LoadAll(assets, out IReadOnlyList<DialogueIssue> issues);
            Assert.That(issues, Is.Empty, string.Join("\n", issues));
            Assert.That(sets.Count, Is.EqualTo(2));
            Assert.That(assets[0].text, Does.Contain("Bụng ông này bự thật.").And.Contain("D2_KHANG_BADGE_FOUND"));
            Assert.That(assets[1].text, Does.Contain("D2_HANH_BAG_FOUND").And.Contain("Mấy món đồ nhìn có vẻ khả nghi."));
            // User 2026-12-13: the real Investigate close-up video replaces the code-drawn bag picture (DL-526 image dropped).
            Assert.That(sets[1].Spots.Single(s => s.Id == "HANH_BAG").Image, Is.Null.Or.Empty, "the close-up video is the bag picture now");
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
            Tick(); // DL-581: a station reached from here on counts for the next requester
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

        private void Tick(float deltaTime = 0.016f)
        {
            _director.Tick();
            foreach (Day2SeatRequestFlow flow in _flows)
            {
                flow.Tick(deltaTime);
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

                _story.Set(StoryFlags.MetroRulesRead, true); // user 2026-12-13: he talks again only after the rules sign was read
            }
        }

        [Test]
        public void HoaMai_WhenTrainIsFull_WaitsAndWalksToTheFirstAvailableSeatInAnotherCar()
        {
            _mover.Register(KhangScamFlow.HoaMai, new Vector2(45f, 0f), true);
            _seats.PlaceInitial(OtherCarSeat, SeatOccupant.ForNpc(new NpcId("BG_T2_04")), false);
            using (var flow = new KhangScamFlow(_director, _mover, _ => null, seats: _seats))
            {
                Assert.That(flow.SeatsHoaMai(), Is.False);
                _player.FinishStandUp();
                flow.Tick();
                Assert.That(flow.HoaMaiSeat, Is.EqualTo(PlayerSeat));
                Assert.That(NpcSeatPose.ShouldSit(_seats, KhangScamFlow.HoaMai, 45f), Is.False);
                Assert.That(_mover.IsMoving(KhangScamFlow.HoaMai), Is.True);
            }
        }

        private void StartHoaMai() =>
            Assert.That(_runner.StartDialogue(new DialogueId("D2_MILK_TEA_GIRL"), new DialogueContext(KhangScamFlow.HoaMai, DialogueStartSource.PlayerInteraction)),
                Is.EqualTo(DialogueStartResult.Started));

        /// <summary>From the menu after the milk tea talk (or Khang's menu): "Em thấy chưa đúng lắm..." up to round 1's choices.</summary>
        private void StartArgument()
        {
            Choose("Em thấy chưa đúng lắm...");
            Advance();
        }

        /// <summary>Round 1 answered right, up to round 2's choices.</summary>
        private void WinFirstRound()
        {
            Choose("Nội quy chỉ cấm ăn uống thôi mà...");
            Advance();
            Advance();
            Assert.That(_view.Lines.Last().Text, Does.Contain("500 nghìn"));
        }

        /// <summary>Cô Hạnh refused, then Nguyên walks in at the next station; ends on his request choices.</summary>
        private void ReachNguyen()
        {
            ArriveAtFirstStation();
            ReachChoices();
            Choose("Không");
            Advance();
            Advance();
            Tick();
            FinishLeaving();
            NextStation();
            ReachChoices();
            Assert.That(_flows[1].Step, Is.EqualTo(WorkerEventStep.Request));
        }

        private void StartChuTran() =>
            Assert.That(_runner.StartDialogue(new DialogueId("D2_CHU_TRAN"), new DialogueContext(new NpcId(NpcIds.ChuTran), DialogueStartSource.PlayerInteraction)),
                Is.EqualTo(DialogueStartResult.Started));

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
            Advance(); // user 2026-12-13: the choices hang on a spoken line, not on the thought
            Assert.That(_view.Lines.Last(), Is.EqualTo(("Khang", "Sao, cậu còn muốn nói gì?")));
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
