using System.Collections.Generic;
using System.Linq;
using CongQuaExpress.Core;
using CongQuaExpress.Dialogue;
using CongQuaExpress.Interaction;
using CongQuaExpress.Systems;
using CongQuaExpress.Train;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace CongQuaExpress.Tests.EditMode
{
    /// <summary>
    /// Day 3 pickpockets as in the draw.io design (DL-528, replaces the DL-513 accusation tests): Gia Huy's seat request (bandage
    /// question = exposed, tattoo question = prejudice), Thiên Bảo's wallet, Tân's testimony, Chú Chương's arrest, the wallet back to
    /// Thiên Ân. Used choices disappear; nothing needs the player to expose Gia Huy first.
    /// </summary>
    public sealed class Day3MocTuiTests
    {
        private Day3TestRig _rig;

        [SetUp]
        public void SetUp() => _rig = new Day3TestRig();

        [TearDown]
        public void TearDown() => _rig.Dispose();

        // ---------- Gia Huy ----------

        [Test]
        public void Huy_ComesAfterXuan_OnlyHoiThamFirst_ThenGiveOrRefuse()
        {
            _rig.IgnoreXuanThenNextStation();
            Assert.That(_rig.HuyFlow.Step, Is.EqualTo(WorkerEventStep.Approaching));
            _rig.ReachRequest();
            Assert.That(_rig.View.Lines.Last().Text, Does.Contain("nhường mình ngồi"));
            Assert.That(_rig.Choices, Is.EqualTo(new[] { "Hỏi thăm", "Investigate" }));

            _rig.Choose("Hỏi thăm");
            Assert.That(_rig.View.Lines.Last().Text, Does.Contain("tay phải"));
            Assert.That(_rig.Choices, Is.EqualTo(new[] { "Nhường ghế", "Từ chối", "Investigate" }), "no clue yet: no bandage / tattoo question");
        }

        [Test]
        public void Huy_ClueQuestions_NeedTheirInvestigateSpots()
        {
            _rig.Story.Set(StoryFlags.HuyBandageMismatch, true);
            _rig.Story.Set(StoryFlags.HuyTattoo, true);
            _rig.HuyAsksAndExplains();
            Assert.That(_rig.Choices, Is.EqualTo(new[] { "Nhường ghế", "Từ chối", "Băng gạc...", "Hình xăm...", "Investigate" }));
        }

        [Test]
        public void Huy_BandageQuestion_ExposesHim_WithoutMerit()
        {
            _rig.Story.Set(StoryFlags.HuyBandageMismatch, true);
            _rig.Story.Set(StoryFlags.HuyTattoo, true);
            _rig.HuyAsksAndExplains();
            _rig.Choose("Băng gạc...");
            Assert.That(_rig.View.Lines.Last().Text, Does.Contain("tay trái"));
            Assert.That(_rig.Choices, Is.EqualTo(new[] { "Nhường ghế", "Từ chối", "Investigate" }), "the arrows lead back to give / refuse");
            Assert.That(_rig.Story.Get(StoryFlags.HuyExposed), Is.True);
            Assert.That(_rig.HuyMerit, Is.Zero);

            _rig.Choose("Từ chối");
            Assert.That(_rig.View.Lines.Last().Text, Is.EqualTo("..."));
            _rig.AdvanceToEnd();
            _rig.FinishLeaving();
            Assert.That(_rig.HuyFlow.Outcome, Is.EqualTo("refused"));
            Assert.That(_rig.Mover.IsPresent(Day3TestRig.Huy), Is.True, "he remains on the train");
            Assert.That(_rig.HuyMerit, Is.Zero);
        }

        [Test]
        public void Huy_TattooQuestion_IsPrejudice_MinusOne_HeLeaves()
        {
            _rig.Story.Set(StoryFlags.HuyTattoo, true);
            _rig.HuyAsksAndExplains();
            _rig.Choose("Hình xăm...");
            _rig.AdvanceToEnd();
            Assert.That(_rig.View.Lines.Last(), Is.EqualTo(("Mọi người xung quanh", "Có mỗi hình xăm mà cũng bị nói vậy tội người ta...")));
            _rig.FinishLeaving();
            Assert.That(_rig.HuyFlow.Outcome, Is.EqualTo("refused"));
            Assert.That(_rig.HuyMerit, Is.EqualTo(-1));
            Assert.That(_rig.Story.Get(StoryFlags.HuyExposed), Is.False);
        }

        [Test]
        public void Huy_GiveSeat_SeatsHim_NoMerit_HisLaterClickIsOnlyDots()
        {
            _rig.HuyAsksAndExplains();
            _rig.Choose("Nhường ghế");
            _rig.AdvanceToEnd();
            Assert.That(_rig.View.Lines.Last(), Is.EqualTo(("NVC (nghĩ)", "Ủa, không cảm ơn một tiếng luôn hả?")));
            _rig.FinishTransfer();
            Assert.That(_rig.Seats.GetOccupant(Day3TestRig.PlayerSeat), Is.EqualTo(SeatOccupant.ForNpc(Day3TestRig.Huy)));
            Assert.That(_rig.Story.Get(StoryFlags.HuySeatGiven), Is.True);
            Assert.That(_rig.HuyMerit, Is.EqualTo(0));

            _rig.Start("D3_GIA_HUY", Day3TestRig.Huy); // a single line, so the helper already advanced past it
            Assert.That(_rig.View.Lines.Last(), Is.EqualTo(("Gia Huy", "...")));
            Assert.That(_rig.Runner.IsRunning, Is.False, "no choices: the request is not offered again");
            Assert.That(_rig.HuyFlow.BlocksClickOn(Day3TestRig.Huy), Is.False, "seated: his click shows the '...' line");
        }

        [Test]
        public void Huy_InvestigateThenGiveSeat_TheRequestIsNotAskedAgain()
        {
            _rig.IgnoreXuanThenNextStation();
            _rig.ReachRequest();
            _rig.Choose("Investigate");
            _rig.Tick(); // OPEN_INVESTIGATE runs
            Assert.That(_rig.Investigate.IsActive, Is.True);

            _rig.Investigate.Exit();
            Assert.That(_rig.Runner.IsRunning, Is.False, "the click handler leaves the re-open to the request (no second copy)");
            _rig.Tick();
            Assert.That(_rig.Runner.IsRunning, Is.True, "the request re-opens once");
            _rig.AdvanceToChoices();
            _rig.Choose("Hỏi thăm");
            _rig.Choose("Nhường ghế");
            _rig.AdvanceToEnd();
            int lines = _rig.View.Lines.Count;
            _rig.FinishTransfer();
            for (int i = 0; i < 5; i++)
            {
                _rig.Tick();
            }

            Assert.That(_rig.HuyFlow.Outcome, Is.EqualTo("seat given"));
            Assert.That(_rig.Seats.GetOccupant(Day3TestRig.PlayerSeat), Is.EqualTo(SeatOccupant.ForNpc(Day3TestRig.Huy)));
            Assert.That(_rig.Runner.IsRunning, Is.False, "the request does not come back after the seat was given");
            Assert.That(_rig.View.Lines.Count, Is.EqualTo(lines));
        }

        [TestCase("Hình xăm...")]
        [TestCase("Từ chối")]
        public void Huy_EndingBranch_DoesNotComeBackToTheChoices_HisClickIsBlockedWhileHeLeaves(string choice)
        {
            _rig.Story.Set(StoryFlags.HuyTattoo, true);
            _rig.HuyAsksAndExplains();
            Assert.That(_rig.HuyFlow.BlocksClickOn(Day3TestRig.Huy), Is.False, "during the request the click dialogue is the request");
            _rig.Choose(choice);
            _rig.AdvanceToEnd();
            Assert.That(_rig.HuyFlow.BlocksClickOn(Day3TestRig.Huy), Is.True, "after the ending choice, before he walks");

            _rig.Tick(); // HUY_LEAVE runs: he walks to the connector
            Assert.That(_rig.HuyFlow.Step, Is.EqualTo(WorkerEventStep.Leaving));
            Assert.That(_rig.Runner.IsRunning, Is.False, "the request choices are not shown again");
            Assert.That(_rig.HuyFlow.BlocksClickOn(Day3TestRig.Huy), Is.True, "a click on him while he leaves does nothing");
            Assert.That(_rig.HuyFlow.BlocksClickOn(Day3TestRig.Bao), Is.False);

            _rig.Walk();
            _rig.Tick();
            _rig.Tick();
            Assert.That(_rig.HuyFlow.Outcome, Is.EqualTo("refused"));
            Assert.That(_rig.Mover.IsPresent(Day3TestRig.Huy), Is.True, "he remains on the train");
            Assert.That(_rig.Runner.IsRunning, Is.False, "the flow does not reopen the request after he left");
        }

        // ---------- Thiên Bảo, Thiên Ân ----------

        [TestCase("Đồng ý")]
        [TestCase("Từ chối")]
        [TestCase("Băng gạc...")]
        [TestCase("Hình xăm...")]
        public void Huy_WalkingEncounter_UsesGuestSeatAndSharedOutcome(string choice)
        {
            _rig.HuyFlow.HuyWalkingSeat = () => Day3TestRig.GuestSeat;
            _rig.Seats.Release(Day3TestRig.NeighbourSeat, _rig.Seats.GetOccupant(Day3TestRig.NeighbourSeat));
            _rig.Tick();
            Assert.That(_rig.HuyFlow.State, Is.EqualTo(EventRunState.NotRun));
            Assert.That(_rig.Mover.IsPresent(Day3TestRig.Huy), Is.False);

            _rig.Player.FinishStandUp();
            _rig.Tick();
            _rig.ReachRequest();
            Assert.That(_rig.Choices, Is.EqualTo(new[] { "Đồng ý", "Từ chối", "Hỏi thăm", "Investigate" }));
            Assert.That(_rig.View.Lines.Any(line => line.Speaker == "Chị khách"), Is.True);
            Assert.That(_rig.XuanFlow.State, Is.EqualTo(EventRunState.NotRun));
            if (choice == "Băng gạc..." || choice == "Hình xăm...")
            {
                _rig.Choose("Investigate");
                _rig.Tick();
                Assert.That(_rig.Investigate.IsActive, Is.True);
                _rig.Story.Set(StoryFlags.HuyBandageMismatch, true);
                _rig.Story.Set(StoryFlags.HuyTattoo, true);
                Assert.That(_rig.HuyMerit, Is.Zero);
                _rig.Investigate.Exit();
                _rig.Tick();
                Assert.That(_rig.Choices, Does.Contain(choice));
                Assert.That(_rig.View.Lines.Count(line => line.Speaker == "Chị khách"), Is.EqualTo(1));
                _rig.Choose("Hỏi thăm");
                Assert.That(_rig.Choices, Does.Contain(choice));
            }

            _rig.Choose(choice);
            if (choice == "Băng gạc...")
            {
                Assert.That(_rig.HuyMerit, Is.Zero);
                Assert.That(_rig.Choices, Does.Not.Contain(choice));
                Assert.That(_rig.Story.Get(StoryFlags.HuyExposed), Is.True);
                _rig.Choose("Đồng ý");
            }

            _rig.AdvanceToEnd();
            _rig.FinishLeaving();
            bool gaveSeat = choice == "Đồng ý" || choice == "Băng gạc...";
            Assert.That(_rig.Seats.GetOccupant(Day3TestRig.GuestSeat),
                Is.EqualTo(gaveSeat ? SeatOccupant.ForNpc(Day3TestRig.Huy) : Day3TestRig.Guest));
            Assert.That(_rig.HuyMerit, Is.EqualTo(choice == "Hình xăm..." ? -1 : 0));
            Assert.That(_rig.HuyFlow.State, Is.EqualTo(EventRunState.Done));
            Assert.That(_rig.GameState.CurrentMode, Is.EqualTo(GameMode.Gameplay));
            Assert.That(_rig.GameState.InputLock.IsLocked, Is.False);
            _rig.NextStation();
            Assert.That(_rig.Runner.IsRunning, Is.False);
        }

        [Test]
        public void Huy_SeatedRequestCannotRepeatInTheAisle()
        {
            _rig.HuyAsksAndExplains();
            _rig.Choose("Từ chối");
            _rig.FinishLeaving();
            _rig.Player.FinishStandUp();
            _rig.HuyFlow.HuyWalkingSeat = () => Day3TestRig.GuestSeat;
            _rig.NextStation();
            Assert.That(_rig.Runner.IsRunning, Is.False);
            Assert.That(_rig.Mover.IsPresent(Day3TestRig.Huy), Is.True);
        }

        [Test]
        public void Huy_OpenSeatWhenHisTurnComes_PreservesTheAisleEncounter()
        {
            _rig.XuanArrives();
            _rig.Choose("Không để tâm");
            _rig.FinishLeaving();
            _rig.Seats.Release(Day3TestRig.NeighbourSeat, _rig.Seats.GetOccupant(Day3TestRig.NeighbourSeat));
            _rig.HuyFlow.HuyWalkingSeat = () => Day3TestRig.GuestSeat;
            _rig.NextStation();
            Assert.That(_rig.HuyFlow.State, Is.EqualTo(EventRunState.NotRun));
            Assert.That(_rig.Mover.IsPresent(Day3TestRig.Huy), Is.False);

            _rig.Player.FinishStandUp();
            _rig.Tick();
            _rig.ReachRequest();
            Assert.That(_rig.Runner.CurrentDialogueId.ToString(), Is.EqualTo("D3_GIA_HUY_WALKING"));
            Assert.That(_rig.Choices, Does.Contain("Đồng ý"));
        }

        [Test]
        public void Bao_BeforeTalkingToAn_OnlyTheThoughtAndInvestigate()
        {
            _rig.Story.Set(StoryFlags.BaoWallet, true);
            _rig.Start("D3_THIEN_BAO", Day3TestRig.Bao);
            Assert.That(_rig.View.Lines.Last(), Is.EqualTo(("NVC (nghĩ)", "Anh áo khoác đen đứng ngay cạnh cửa nối toa.")));
            Assert.That(_rig.Choices, Is.EqualTo(new[] { "Investigate" }), "seeing the wallet is not knowing whose it is");
        }

        [Test]
        public void An_Talk_TellsAboutTheWallet_TheTopicIsUsedOnce()
        {
            _rig.Start("D3_THIEN_AN");
            Assert.That(_rig.Choices, Is.EqualTo(new[] { "Hỏi chuyện" }));
            _rig.Choose("Hỏi chuyện");
            Assert.That(_rig.View.Lines.Last().Text, Does.Contain("màu đen, có hình con mèo"));
            Assert.That(_rig.Choices, Is.EqualTo(new[] { "Chúc may mắn", "Khi nào" }));
            _rig.Choose("Khi nào");
            _rig.AdvanceToEnd();
            Assert.That(_rig.Story.Get(StoryFlags.WalletIsAn), Is.True);

            _rig.Start("D3_THIEN_AN");
            Assert.That(_rig.View.Lines.Last().Text, Does.Contain("vẫn chưa tìm ra"));
            Assert.That(_rig.Choices, Is.Empty, "no topic left until the wallet is found");
        }

        [Test]
        public void An_WishLuck_NoWalletOptionsAtBao_EvenWithTheWalletInvestigated()
        {
            _rig.Start("D3_THIEN_AN");
            _rig.Choose("Hỏi chuyện");
            _rig.Choose("Chúc may mắn");
            _rig.AdvanceToEnd();
            Assert.That(_rig.Story.Get(StoryFlags.WalletIsAn), Is.True);
            Assert.That(_rig.Story.Get(StoryFlags.AnLuckWished), Is.True);

            _rig.Start("D3_THIEN_BAO", Day3TestRig.Bao);
            Assert.That(_rig.Choices, Is.EqualTo(new[] { "Investigate" }), "only wished luck: no \"Hỏi về cái ví...\" (user 2026-12-05)");
            _rig.Runner.RequestLeave();

            _rig.Story.Set(StoryFlags.BaoWallet, true);
            _rig.Start("D3_THIEN_BAO", Day3TestRig.Bao);
            Assert.That(_rig.Choices, Is.EqualTo(new[] { "Investigate" }),
                "no help asked for the wallet: no \"Cái ví đó !?\" even after investigating it (user 2026-12-05)");
        }

        [Test]
        public void Bao_WalletQuestion_AfterAn_IsRejected_ThenHidden_ConfrontationNeedsTheWalletSpot()
        {
            _rig.Story.Set(StoryFlags.WalletIsAn, true);
            _rig.Start("D3_THIEN_BAO", Day3TestRig.Bao);
            Assert.That(_rig.Choices, Is.EqualTo(new[] { "Hỏi về cái ví...", "Investigate" }));
            _rig.Choose("Hỏi về cái ví...");
            Assert.That(_rig.View.Lines.Last().Text, Does.Contain("che túi áo"));
            Assert.That(_rig.Choices, Is.EqualTo(new[] { "Investigate" }));
            _rig.Runner.RequestLeave();

            _rig.Story.Set(StoryFlags.BaoWallet, true);
            _rig.Start("D3_THIEN_BAO", Day3TestRig.Bao);
            Assert.That(_rig.Choices, Is.EqualTo(new[] { "Cái ví đó !?", "Investigate" }), "the used question is gone");
        }

        [TestCase(false)]
        [TestCase(true)]
        public void Wallet_ReportChangesResolutionMeritAndWhereTheSuspectsStay(bool report)
        {
            _rig.HuyAsksAndExplains();
            _rig.Choose("Nhường ghế");
            _rig.AdvanceToEnd();
            _rig.FinishTransfer();
            Assert.That(_rig.Seats.GetOccupant(Day3TestRig.PlayerSeat), Is.EqualTo(SeatOccupant.ForNpc(Day3TestRig.Huy)));

            _rig.Story.Set(StoryFlags.WalletIsAn, true);
            _rig.Story.Set(StoryFlags.BaoWallet, true);
            _rig.Story.Set(StoryFlags.ChuongLcKnowledge, true);
            int meritBefore = _rig.Merit.DailyMerit;
            _rig.Mover.TryGetPosition(Day3TestRig.Chuong, out Vector2 chuongStart);
            if (report)
            {
                Assert.That(_rig.Thief.TryHandleClick(Day3TestRig.Chuong), Is.True);
                _rig.AdvanceToChoices();
                _rig.Choose("Báo chú Chương về cái ví");
                _rig.AdvanceToEnd();
                _rig.Tick();
                Assert.That(_rig.Story.Get(StoryFlags.WalletTheftReported), Is.True);
                Assert.That(_rig.Mover.IsMoving(Day3TestRig.Huy), Is.True);
                Assert.That(_rig.Seats.GetState(Day3TestRig.PlayerSeat), Is.EqualTo(SeatState.Free));
            }

            _rig.Start("D3_THIEN_BAO", Day3TestRig.Bao);
            _rig.Choose("Cái ví đó !?");
            _rig.ResolveConfrontation();
            Assert.That(_rig.View.Lines.Count(line => line.Speaker == "Tân"), Is.EqualTo(2));
            Assert.That(_rig.View.Lines.Any(line => line.Text.Contains("Cậu băng tay cũng ở đây rồi")), Is.EqualTo(report));
            Assert.That(_rig.View.Lines.Any(line => line.Text.Contains("giữ chặt cái ví")), Is.EqualTo(!report));
            Assert.That(_rig.View.Lines.Any(line => line.Text.Contains("Chú LC-07")), Is.EqualTo(report));
            _rig.AdvanceToEnd();
            _rig.Walk();
            Assert.That(_rig.Story.Get(StoryFlags.WalletRecovered), Is.True);
            Assert.That(_rig.Seats.GetState(Day3TestRig.PlayerSeat), Is.EqualTo(SeatState.Free));
            Assert.That(_rig.Merit.DailyMerit - meritBefore,
                Is.EqualTo(_rig.Value(MeritAwards.ThievesAccused) + (report ? 1 : 0)));
            Assert.That(_rig.Mover.TryGetPosition(Day3TestRig.Bao, out Vector2 bao), Is.True);
            Assert.That(_rig.Mover.TryGetPosition(Day3TestRig.Huy, out Vector2 huy), Is.True);
            Assert.That(_rig.Mover.TryGetPosition(Day3TestRig.Chuong, out Vector2 chuong), Is.True);
            Assert.That(bao.x, Is.LessThan(Day3TestRig.BaoX));
            Assert.That(huy.x, Is.GreaterThan(bao.x));
            Assert.That(_rig.Mover.IsPresent(Day3TestRig.Tan), Is.True);
            Assert.That(_rig.Thief.IsRunning, Is.False);
            Assert.That(_rig.GameState.CurrentMode, Is.EqualTo(GameMode.Gameplay));
            if (report)
            {
                Assert.That(chuong.x, Is.InRange(bao.x, huy.x));
                _rig.Thief.TryHandleClick(Day3TestRig.Chuong);
                _rig.AdvanceToChoices();
                Assert.That(_rig.View.Lines.Last().Text, Does.Contain("giữ hai người ở đây"));
            }
            else
            {
                Assert.That(chuong, Is.EqualTo(chuongStart));
            }
        }

        [TestCase(false, false)]
        [TestCase(true, false)]
        [TestCase(false, true)]
        public void Wallet_CluesInEitherOrder_WithoutReporting(bool baoFirst, bool huyLeft)
        {
            if (huyLeft)
            {
                _rig.HuyAsksAndExplains();
                _rig.Choose("Từ chối");
                _rig.FinishLeaving();
            }

            _rig.Player.FinishStandUp();
            if (baoFirst) InvestigateBaoWallet();
            _rig.Start("D3_THIEN_AN");
            _rig.Choose("Hỏi chuyện");
            _rig.Choose("Khi nào");
            Assert.That(_rig.View.Lines.Any(line => line.Speaker == "Thiên Ân" && line.Text.Contains("anh băng tay")), Is.True);
            Assert.That(_rig.View.Lines.All(line => line.Speaker != "Tân"), Is.True);
            if (!baoFirst) InvestigateBaoWallet();
            _rig.Start("D3_THIEN_BAO", Day3TestRig.Bao);
            _rig.Choose("Cái ví đó !?");
            _rig.ResolveConfrontation();
            Assert.That(_rig.View.Lines.Count(line => line.Speaker == "Tân"), Is.EqualTo(2));
            Assert.That(_rig.View.Lines.Any(line => line.Text.Contains("giữ chặt cái ví")), Is.True);
            Assert.That(_rig.Mover.IsPresent(Day3TestRig.Huy), Is.EqualTo(huyLeft));
            _rig.Walk();
            _rig.HuyFlow.HuyWalkingSeat = () => Day3TestRig.GuestSeat;
            _rig.Tick();
            Assert.That(_rig.HuyFlow.State, Is.EqualTo(EventRunState.Done));
            Assert.That(_rig.Mover.IsPresent(Day3TestRig.Huy), Is.EqualTo(huyLeft));
            _rig.Start("D3_THIEN_AN");
            _rig.Choose("Trả ví");
            _rig.Start("D3_THIEN_AN");
            Assert.That(_rig.Choices, Does.Not.Contain("Trả ví"));
        }

        private void InvestigateBaoWallet()
        {
            _rig.Start("D3_THIEN_BAO", Day3TestRig.Bao);
            Assert.That(_rig.Choices, Does.Not.Contain("Cái ví đó !?"));
            _rig.Choose("Investigate");
            _rig.Tick();
            Assert.That(_rig.Investigate.IsActive, Is.True);
            // The real Investigate spot can be completed even before hearing Ân's description.
            Assert.That(_rig.Investigate.BeginHold("BAO_WALLET"), Is.True);
            _rig.Investigate.Tick(60f);
            Assert.That(_rig.Story.Get(StoryFlags.BaoWallet), Is.True);
            _rig.Investigate.Exit();
        }

        [Test]
        public void An_ReturnWallet_OnlyAfterTheArrest_MeritOnce_ThenThanks()
        {
            _rig.Story.Set(StoryFlags.WalletIsAn, true);
            _rig.Story.Set(StoryFlags.WalletRecovered, true);
            _rig.Start("D3_THIEN_AN");
            Assert.That(_rig.Choices, Is.EqualTo(new[] { "Trả ví" }));
            _rig.Choose("Trả ví");
            _rig.AdvanceToEnd();
            Assert.That(_rig.View.Lines.Last(), Is.EqualTo(("NVC", "Được chứ. Để mình mở mã QR cho bạn quét.")));
            Assert.That(_rig.Story.Get(StoryFlags.AnHelped), Is.True);
            Assert.That(_rig.Merit.DailyMerit, Is.EqualTo(_rig.Value(MeritAwards.AnHelped)));

            _rig.Start("D3_THIEN_AN");
            Assert.That(_rig.View.Lines.Last(), Is.EqualTo(("Thiên Ân", "Mình cất ví vào ngăn có khóa rồi. Cảm ơn bạn nha!")));
            Assert.That(_rig.Choices, Is.Empty, "the wallet cannot be returned twice");
        }

        [TestCase("Khi nào")]
        [TestCase("Chúc may mắn")]
        public void An_PlayerThinksOfReportingAfterEitherFarewell(string choice)
        {
            _rig.Start("D3_THIEN_AN");
            _rig.Choose("Hỏi chuyện");
            _rig.Choose(choice);
            Assert.That(_rig.View.Lines.Last().Speaker, Is.EqualTo("NVC (nghĩ)"));
            Assert.That(_rig.View.Lines.Last().Text, Does.Contain("tìm nhân viên"));
            Assert.That(_rig.Story.Get(StoryFlags.WalletTheftReported), Is.False);
        }

        [Test]
        public void Huy_DeflectsWithoutPointingToBao()
        {
            _rig.Story.Set(StoryFlags.WalletIsAn, true);
            Assert.That(_rig.Thief.TryHandleClick(Day3TestRig.Huy), Is.True);
            _rig.AdvanceToChoices();
            _rig.Choose("Hỏi Huy về cái ví của Thiên Ân");
            _rig.AdvanceToEnd();
            Assert.That(_rig.View.Lines.Last().Speaker, Is.EqualTo("Gia Huy"));
            foreach (var line in _rig.View.Lines.Where(line => line.Speaker == "Gia Huy"))
            {
                Assert.That(line.Text, Does.Not.Contain("Bảo").And.Not.Contain("áo khoác"));
            }
        }

        // ---------- Data ----------

        [Test]
        public void SpotData_LoadsCluesAndThoughtsWithoutPlaceholderPictures()
        {
            TextAsset[] assets = new[] { "GIA_HUY", "THIEN_BAO" }.Select(f => AssetDatabase.LoadAssetAtPath<TextAsset>($"Assets/_Project/Data/Investigate/{f}.json")).ToArray();
            Assert.That(assets, Has.None.Null);
            IReadOnlyList<InvestigateSet> sets = SpotSetLoader.CreateDefault().LoadAll(assets, out IReadOnlyList<DialogueIssue> issues);
            Assert.That(issues, Is.Empty, string.Join("\n", issues));
            Assert.That(sets.Count, Is.EqualTo(2));
            string all = string.Concat(assets.Select(a => a.text));
            foreach (var spot in sets.SelectMany(set => set.Spots))
            {
                Assert.That(spot.Image, Is.Null.Or.Empty, "Focus View supplies the detail video.");
            }

            foreach (string text in new[] { "D3_HUY_BANDAGE_MISMATCH", "D3_HUY_TATTOO", "D3_BAO_TATTOO", "D3_BAO_WALLET",
                         "Sao anh ta lại quấn băng tay trái", "Cái ví này, không lẽ.." })
            {
                Assert.That(all, Does.Contain(text));
            }
        }
    }
}
