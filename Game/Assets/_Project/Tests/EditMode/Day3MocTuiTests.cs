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
            Assert.That(_rig.View.Lines.Last().Text, Is.EqualTo("Bạn ơi, tôi đang bị thương, có thể nhường ghế không."));
            Assert.That(_rig.Choices, Is.EqualTo(new[] { "Hỏi thăm", "Investigate" }));

            _rig.Choose("Hỏi thăm");
            Assert.That(_rig.View.Lines.Last().Text, Is.EqualTo("Ngã ra đường, nên tay phải bị trầy nặng."));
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
        public void Huy_BandageQuestion_ExposesHim_BackToGiveOrRefuse_MeritOnce()
        {
            _rig.Story.Set(StoryFlags.HuyBandageMismatch, true);
            _rig.Story.Set(StoryFlags.HuyTattoo, true);
            _rig.HuyAsksAndExplains();
            _rig.Choose("Băng gạc...");
            Assert.That(_rig.View.Lines.Last().Text, Is.EqualTo("Ừm, tôi đau quá nên nhớ nhầm"));
            Assert.That(_rig.Choices, Is.EqualTo(new[] { "Nhường ghế", "Từ chối", "Investigate" }), "the arrows lead back to give / refuse");
            Assert.That(_rig.Story.Get(StoryFlags.HuyExposed), Is.True);
            Assert.That(_rig.HuyMerit, Is.EqualTo(_rig.Value(MeritAwards.HuyExposed)));

            _rig.Choose("Từ chối");
            Assert.That(_rig.View.Lines.Last().Text, Is.EqualTo("..."));
            _rig.AdvanceToEnd();
            _rig.FinishLeaving();
            Assert.That(_rig.HuyFlow.Outcome, Is.EqualTo("refused"));
            Assert.That(_rig.Mover.IsPresent(Day3TestRig.Huy), Is.False, "he walked off");
            Assert.That(_rig.HuyMerit, Is.EqualTo(_rig.Value(MeritAwards.HuyExposed)));
        }

        [Test]
        public void Huy_TattooQuestion_IsPrejudice_MinusOne_HeLeaves()
        {
            _rig.Story.Set(StoryFlags.HuyTattoo, true);
            _rig.HuyAsksAndExplains();
            _rig.Choose("Hình xăm...");
            _rig.AdvanceToEnd();
            Assert.That(_rig.View.Lines.Last(), Is.EqualTo(("Mọi người xung quanh", "Ban đầu nhìn thấy cũng sáng sủa, đẹp trai ai dè...")));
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
            Assert.That(_rig.View.Lines.Last(), Is.EqualTo(("NVC (nghĩ)", "Không cảm ơn gì luôn à")));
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
            Assert.That(_rig.Mover.IsPresent(Day3TestRig.Huy), Is.False, "he is gone");
            Assert.That(_rig.Runner.IsRunning, Is.False, "the flow does not reopen the request after he left");
        }

        // ---------- Thiên Bảo, Thiên Ân ----------

        [Test]
        public void Bao_BeforeTalkingToAn_OnlyTheThoughtAndInvestigate()
        {
            _rig.Story.Set(StoryFlags.BaoWallet, true);
            _rig.Start("D3_THIEN_BAO", Day3TestRig.Bao);
            Assert.That(_rig.View.Lines.Last(), Is.EqualTo(("NVC (nghĩ)", "Người gì mà ăn mặc kín mít thế")));
            Assert.That(_rig.Choices, Is.EqualTo(new[] { "Investigate" }), "seeing the wallet is not knowing whose it is");
        }

        [Test]
        public void An_Talk_TellsAboutTheWallet_TheTopicIsUsedOnce()
        {
            _rig.Start("D3_THIEN_AN");
            Assert.That(_rig.Choices, Is.EqualTo(new[] { "Hỏi chuyện" }));
            _rig.Choose("Hỏi chuyện");
            Assert.That(_rig.View.Lines.Last().Text, Is.EqualTo("Nó là một cái ví màu đen có hình con mèo"));
            Assert.That(_rig.Choices, Is.EqualTo(new[] { "Chúc may mắn", "Khi nào" }));
            _rig.Choose("Khi nào");
            _rig.AdvanceToEnd();
            Assert.That(_rig.Story.Get(StoryFlags.WalletIsAn), Is.True);

            _rig.Start("D3_THIEN_AN");
            Assert.That(_rig.View.Lines.Last().Text, Is.EqualTo("Một anh chàng hiền lành đang buồn"));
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
            Assert.That(_rig.View.Lines.Last().Text, Is.EqualTo("Đúng là cái đồ thấy ghét mà..."));
            Assert.That(_rig.Choices, Is.EqualTo(new[] { "Investigate" }));
            _rig.Runner.RequestLeave();

            _rig.Story.Set(StoryFlags.BaoWallet, true);
            _rig.Start("D3_THIEN_BAO", Day3TestRig.Bao);
            Assert.That(_rig.Choices, Is.EqualTo(new[] { "Cái ví đó !?", "Investigate" }), "the used question is gone");
        }

        [Test]
        public void Confrontation_TanTestifies_ChuongArrests_WalletRecovered_HuyStaysWhenNotExposed()
        {
            _rig.Story.Set(StoryFlags.WalletIsAn, true);
            _rig.Story.Set(StoryFlags.BaoWallet, true);
            _rig.Mover.Place(Day3TestRig.Huy, new Vector2(5f, 0f));
            _rig.Start("D3_THIEN_BAO", Day3TestRig.Bao);
            _rig.Choose("Cái ví đó !?");
            _rig.AdvanceToEnd();
            List<string> speakers = _rig.View.Lines.Select(l => l.Speaker).ToList();
            Assert.That(speakers, Does.Contain("Tân"));
            Assert.That(_rig.View.Lines.Last(), Is.EqualTo(("Thiên Bảo", "...")), "Chú Chương speaks once he is there");
            Assert.That(_rig.Merit.DailyMerit, Is.EqualTo(_rig.Value(MeritAwards.ThievesAccused)));
            Assert.That(_rig.Mover.IsPresent(Day3TestRig.Tan), Is.True, "Tân sits beside Thiên Bảo");

            // Bảo runs toward the nearest connector; Chú Chương comes from beyond it and blocks him (user 2026-12-05).
            _rig.Tick();
            Assert.That(_rig.Mover.IsMoving(Day3TestRig.Bao), Is.True, "Bảo runs");
            Assert.That(_rig.Mover.IsPresent(Day3TestRig.Chuong), Is.True);
            Assert.That(_rig.Mover.TryGetPosition(Day3TestRig.Chuong, out Vector2 chuongStart), Is.True);
            Assert.That(chuongStart.x, Is.EqualTo(Day3TestRig.ConnectorX + Day3ThiefFlow.ChuongStartBeyondConnector).Within(0.01f),
                "he comes from the next car, in front of Bảo");
            Assert.That(_rig.GameState.CurrentMode, Is.EqualTo(GameMode.Cutscene));
            Assert.That(_rig.Runner.IsRunning, Is.False, "he talks only once he blocked the way");
            _rig.Walk();
            Assert.That(_rig.Mover.TryGetPosition(Day3TestRig.Bao, out Vector2 bao), Is.True);
            Assert.That(_rig.Mover.TryGetPosition(Day3TestRig.Chuong, out Vector2 chuong), Is.True);
            Assert.That(bao.x, Is.GreaterThan(Day3TestRig.BaoX + 1f), "Bảo ran toward the connector");
            Assert.That(chuong.x - bao.x, Is.EqualTo(Day3ThiefFlow.BlockGapX).Within(0.05f), "Chú Chương stands in his way");
            Assert.That(_rig.Runner.IsRunning, Is.True);
            _rig.AdvanceToChoices();
            Assert.That(_rig.View.Lines.Skip(_rig.View.Lines.Count - 3), Is.EqualTo(new[]
            {
                ("Chú Chương", "Đứng yên, đã ăn cắp còn đòi chạy trốn hả."), ("Chú Chương", "Trả lại đồ đã lấy và đi theo tôi"),
                ("NVC", "Cảm ơn chú"),
            }), "never met him on day 1");
            _rig.AdvanceToEnd();
            Assert.That(_rig.Thief.Done, Is.True);
            Assert.That(_rig.Story.Get(StoryFlags.WalletRecovered), Is.True);

            // He leads Bảo away; Tân stays (user 2026-12-05).
            Assert.That(_rig.Mover.IsMoving(Day3TestRig.Chuong) && _rig.Mover.IsMoving(Day3TestRig.Bao), Is.True);
            Assert.That(_rig.Mover.IsMoving(Day3TestRig.Tan), Is.False);
            _rig.Walk();
            Assert.That(_rig.Mover.IsPresent(Day3TestRig.Chuong), Is.False);
            Assert.That(_rig.Mover.IsPresent(Day3TestRig.Bao), Is.False);
            Assert.That(_rig.Mover.IsPresent(Day3TestRig.Tan), Is.True, "Tân is not taken away");
            Assert.That(_rig.Thief.IsRunning, Is.False);
            Assert.That(_rig.GameState.CurrentMode, Is.EqualTo(GameMode.Gameplay));
            Assert.That(_rig.Mover.IsPresent(Day3TestRig.Huy), Is.True, "not exposed: Chú Chương does not take him");
        }

        [Test]
        public void Confrontation_KnownChuong_SaysLc07_AndTakesTheExposedHuyFromHisSeat()
        {
            _rig.Story.Set(StoryFlags.HuyBandageMismatch, true);
            _rig.HuyAsksAndExplains();
            _rig.Choose("Băng gạc...");
            _rig.Choose("Nhường ghế");
            _rig.AdvanceToEnd();
            _rig.FinishTransfer();
            Assert.That(_rig.Seats.GetOccupant(Day3TestRig.PlayerSeat), Is.EqualTo(SeatOccupant.ForNpc(Day3TestRig.Huy)));

            _rig.Story.Set(StoryFlags.ChuongLcKnowledge, true);
            _rig.Story.Set(StoryFlags.WalletIsAn, true);
            _rig.Story.Set(StoryFlags.BaoWallet, true);
            _rig.Start("D3_THIEN_BAO", Day3TestRig.Bao);
            _rig.Choose("Cái ví đó !?");
            _rig.AdvanceToEnd();
            _rig.ChuongArrives();
            Assert.That(_rig.View.Lines.Last(), Is.EqualTo(("NVC", "Chú LC-07!!")));
            Assert.That(_rig.View.Lines[_rig.View.Lines.Count - 2], Is.EqualTo(("Chú Chương", "Trả lại đồ đã lấy và đi theo tôi")));
            _rig.AdvanceToEnd();
            Assert.That(_rig.Mover.IsPresent(Day3TestRig.Huy), Is.False);
            Assert.That(_rig.Seats.GetState(Day3TestRig.PlayerSeat), Is.EqualTo(SeatState.Free), "his seat is freed");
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
            Assert.That(_rig.View.Lines.Last(), Is.EqualTo(("NVC", "Hmmm ok")));
            Assert.That(_rig.Story.Get(StoryFlags.AnHelped), Is.True);
            Assert.That(_rig.Merit.DailyMerit, Is.EqualTo(_rig.Value(MeritAwards.AnHelped)));

            _rig.Start("D3_THIEN_AN");
            Assert.That(_rig.View.Lines.Last(), Is.EqualTo(("Thiên Ân", "Mình cảm ơn.")));
            Assert.That(_rig.Choices, Is.Empty, "the wallet cannot be returned twice");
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
