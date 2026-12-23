using System.Linq;
using CongQuaExpress.Systems;
using CongQuaExpress.UI;
using NUnit.Framework;
using UnityEngine;

namespace CongQuaExpress.Tests.EditMode
{
    /// <summary>Day-end phone (user 2026-12-13): the chat text per outcome, and the view building without art.</summary>
    public sealed class DayEndChatScriptTests
    {
        private static DaySummary Summary(int merit, int photos = 0, int day = 1) =>
            new DaySummary(day, new[] { new DaySummaryRow("Nhường ghế cho Báo", merit) }, 7, photos, "Bến xe Suối Tiên");

        [Test]
        public void SystemChat_ListsTheDayAndTheResult()
        {
            DayEndChat ok = DayEndChatScript.SystemChat(Summary(7));
            DayEndChat bad = DayEndChatScript.SystemChat(Summary(3));

            Assert.That(ok.Name, Is.EqualTo("Hệ thống Tích Đức"));
            Assert.That(ok.Messages[0].Text, Is.EqualTo("[ TỔNG KẾT NGÀY 1 ]"));
            Assert.That(ok.Messages.Select(m => m.Kind), Is.EqualTo(new[]
                { DayEndMessageKind.Header, DayEndMessageKind.MeritCard, DayEndMessageKind.Text, DayEndMessageKind.Result }));
            Assert.That(ok.Messages[3].Text, Is.EqualTo("PHẦN THƯỞNG"));
            Assert.That(bad.Messages[3].Text, Is.EqualTo("HÌNH PHẠT"));
            Assert.That(ok.Banner, Is.False);
        }

        [Test]
        public void OutcomeChat_MatchesTheDay1Result()
        {
            DayEndChat quynh = DayEndChatScript.OutcomeChat(Summary(7, 3));
            DayEndChat yes = DayEndChatScript.OutcomeChat(Summary(7));
            DayEndChat taken = DayEndChatScript.OutcomeChat(Summary(3));

            Assert.That(quynh.Contact, Is.EqualTo(DayEndContact.QuynhAnh));
            Assert.That(quynh.Messages[0].Photo, Is.EqualTo(DayEndPhoto.Selfie));
            Assert.That(yes.Contact, Is.EqualTo(DayEndContact.Crush));
            Assert.That(yes.Messages.Any(m => m.Text == "Đi chứ!!" && m.Outgoing), Is.True);
            Assert.That(taken.Messages.Any(m => m.Photo == DayEndPhoto.Couple), Is.True);
            Assert.That(taken.Messages.Last().Text, Is.EqualTo("À... không có gì đâu"));
            Assert.That(new[] { quynh, yes, taken }.All(c => c.Banner), Is.True, "the system banner rides on every outcome chat");
            // Day 3 got its own endings (user 2026-12-14, DayThree_* tests); a day without content still has no outcome chat.
            Assert.That(DayEndChatScript.OutcomeChat(Summary(7, 3, day: 4)), Is.Null);
        }

        [TestCase(6, true, false, false)]
        [TestCase(7, false, true, false)]
        [TestCase(7, true, true, true)]
        [TestCase(8, true, true, true, 8)]
        [TestCase(7, true, false, false, 8)]
        public void DayTwo_ScoreAndThuBonusFollowTheirOwnConditions(int merit, bool helpedThu, bool score, bool bonus, int threshold = 7)
        {
            var summary = new DaySummary(2, new[] { new DaySummaryRow("Ngày 2", merit) }, threshold, thuShipperBonus: helpedThu);

            DayEndChat school = DayEndChatScript.OutcomeChat(summary);
            Assert.That(school != null, Is.EqualTo(score));
            if (school != null)
            {
                Assert.That(school.Messages[0].Text, Is.EqualTo("9/10"));
                Assert.That(school.Messages[1].Text, Is.EqualTo("Ok luôn, vừa đủ đứng top 2 của lớp"));
            }

            DayEndChat teacher = DayEndChatScript.ThuBonusChat(summary, 3);
            DayEndChat update = DayEndChatScript.ThuBonusChat(summary, 4);
            Assert.That(teacher != null, Is.EqualTo(bonus));
            Assert.That(update != null, Is.EqualTo(bonus));
            Assert.That(DayEndChatScript.ThuBonusChat(summary, 5), Is.Null);
            if (bonus)
            {
                Assert.That(teacher.Name, Is.EqualTo("Cô giáo"));
                Assert.That(teacher.Messages.Select(m => m.Outgoing), Is.EqualTo(new[] { false, true, false, true, false, false }));
                Assert.That(teacher.Messages.Last().Text, Does.EndWith("cô châm chước lên thành 10 nhé."));
                Assert.That(update.Messages.Select(m => m.Text), Is.EqualTo(new[]
                    { "9 → 10/10", "Bạn đã đủ điểm <b>nhận học bổng</b>." }));
            }
        }

        [TestCase(7, false)]
        [TestCase(3, false)]
        [TestCase(7, true)]
        [TestCase(3, true)]
        public void DayTwo_NewsOfNguyensArrest_ComesLast_WheneverHeWasExposed(int merit, bool helpedThu)
        {
            var exposed = new DaySummary(2, new[] { new DaySummaryRow("Ngày 2", merit) }, 7, thuShipperBonus: helpedThu, nguyenExposed: true);
            var notExposed = new DaySummary(2, new[] { new DaySummaryRow("Ngày 2", merit) }, 7, thuShipperBonus: helpedThu);

            var chats = DayEndChatScript.FollowUpChats(exposed);
            int expected = (merit >= 7 ? 1 : 0) + (merit >= 7 && helpedThu ? 2 : 0) + 1;
            Assert.That(chats.Count, Is.EqualTo(expected));
            DayEndChat news = chats.Last();
            Assert.That(news.Contact, Is.EqualTo(DayEndContact.News));
            Assert.That(news.Messages, Has.Count.EqualTo(1));
            Assert.That(news.Messages[0].Kind, Is.EqualTo(DayEndMessageKind.Article));
            Assert.That(news.Messages[0].Photo, Is.EqualTo(DayEndPhoto.NewsArrest));
            Assert.That(news.Messages[0].Text, Is.EqualTo(DayEndChatScript.NewsHeadline));

            Assert.That(DayEndChatScript.FollowUpChats(notExposed).Count, Is.EqualTo(expected - 1));
            Assert.That(DayEndChatScript.FollowUpChats(notExposed).Any(c => c.Contact == DayEndContact.News), Is.False);
        }

        [Test]
        public void NewsChat_OnlyOnDayTwo()
        {
            var dayOne = new DaySummary(1, new[] { new DaySummaryRow("Ngày 1", 7) }, 7, nguyenExposed: true);
            Assert.That(DayEndChatScript.NewsChat(dayOne), Is.Null);
        }

        [Test]
        public void DayTwoPhone_NotEnoughMerit_ShowsTheSummaryThenTheNews()
        {
            var parent = new GameObject("DayTwoNewsTest");
            try
            {
                var summary = new DaySummary(2, new[] { new DaySummaryRow("Ngày 2", 2) }, 7, nguyenExposed: true);
                DayEndPhoneView view = DayEndPhoneView.Create(parent.transform, null, null, null);
                view.Show(summary, () => { });
                view.Advance(); // black intro → phone
                view.Advance(); // reveal the summary
                Assert.That(view.Step, Is.EqualTo(1));
                view.Advance(); // → news
                view.Advance(); // finish the switch
                Assert.That(view.Step, Is.EqualTo(2));
                Assert.That(view.VisibleTexts, Has.Member(DayEndChatScript.NewsHeadline));
            }
            finally
            {
                Object.DestroyImmediate(parent);
            }
        }

        [Test]
        public void DayTwoPhone_RecordsTheScoreUpdateWhenTheScholarshipNoticeIsRevealed()
        {
            var parent = new GameObject("DayTwoPhoneTest");
            try
            {
                var summary = new DaySummary(2, new[] { new DaySummaryRow("Ngày 2", 7) }, 7, thuShipperBonus: true);
                DayEndPhoneView view = DayEndPhoneView.Create(parent.transform, null, null, null);
                int received = 0;
                view.ThuScoreUpdateSeen = () => received++;
                view.Show(summary, () => { });
                view.Advance(); // the black "Tối hôm đó..." screen opens the chain → phone
                view.Advance(); // reveal the summary
                view.Advance(); // → the school notification
                view.Advance(); // finish the switch
                view.Advance(); // reveal the score
                Assert.That(view.Step, Is.EqualTo(2));
                Assert.That(view.VisibleTexts.Any(line => line.Contains("9/10")), Is.True);

                for (int step = 3; step <= 4; step++)
                {
                    view.Advance();
                    view.Advance();
                    Assert.That(view.Step, Is.EqualTo(step));
                    Assert.That(received, Is.EqualTo(step == 4 ? 1 : 0));
                }
            }
            finally
            {
                Object.DestroyImmediate(parent);
            }
        }

        private static DaySummary Day3(int merit, bool kid, bool an) =>
            new DaySummary(3, new[] { new DaySummaryRow("Ngày 3", merit) }, 7, gamerKidWon: kid, anHelped: an);

        // User 2026-12-14: day 3 endings.
        [TestCase(3, false, false, new[] { DayEndContact.Bank }, DayEndReaction.WalletLost)]
        [TestCase(3, true, true, new[] { DayEndContact.Bank }, DayEndReaction.WalletLost)]
        [TestCase(7, false, false, new[] { DayEndContact.School }, DayEndReaction.Scholarship)]
        [TestCase(7, true, false, new[] { DayEndContact.School, DayEndContact.Lottery }, DayEndReaction.Lottery)]
        [TestCase(7, false, true, new[] { DayEndContact.School, DayEndContact.ThienAn }, DayEndReaction.Job)]
        [TestCase(7, true, true, new[] { DayEndContact.School, DayEndContact.Lottery, DayEndContact.ThienAn }, DayEndReaction.Job)]
        public void DayThree_ChatsAndStripFollowMeritKidAndAn(int merit, bool kid, bool an, DayEndContact[] contacts, DayEndReaction reaction)
        {
            DaySummary summary = Day3(merit, kid, an);
            Assert.That(DayEndChatScript.FollowUpChats(summary).Select(chat => chat.Contact), Is.EqualTo(contacts));
            Assert.That(DayEndChatScript.ReactionOf(summary), Is.EqualTo(reaction));
            Assert.That(DayEndChatScript.ReactionThought(reaction), Is.Not.Empty);
            Assert.That(DayEndChatScript.MascotLine(reaction), Is.Not.Empty);
        }

        [Test]
        public void DayThree_RewardTexts_NameTheAmounts()
        {
            string Texts(DayEndChat chat) => string.Join("\n", chat.Messages.Select(m => m.Text));
            DaySummary all = Day3(7, true, true);
            Assert.That(Texts(DayEndChatScript.OutcomeChat(all)), Does.Contain("5.000.000đ"));
            Assert.That(Texts(DayEndChatScript.LotteryChat(all)), Does.Contain("10.000.000đ"));
            Assert.That(DayEndChatScript.LotteryChat(all).Messages.Any(m => m.Photo == DayEndPhoto.LotteryTicket), Is.True);
            Assert.That(Texts(DayEndChatScript.JobChat(all)), Does.Contain("2000 đô"));
        }

        [Test]
        public void DayThreePhone_AllRewards_ReachesTheJobChat()
        {
            var parent = new GameObject("DayThreePhoneTest");
            try
            {
                DayEndPhoneView view = DayEndPhoneView.Create(parent.transform, null, null, null);
                view.Show(Day3(7, true, true), () => { });
                view.Advance(); // black intro → phone
                view.Advance(); // reveal the summary
                for (int step = 2; step <= 4; step++)
                {
                    view.Advance(); // → next chat
                    view.Advance(); // finish the switch / reveal
                    Assert.That(view.Step, Is.EqualTo(step));
                }

                Assert.That(view.VisibleTexts.Any(line => line.Contains("2000 đô")), Is.True);
            }
            finally
            {
                Object.DestroyImmediate(parent);
            }
        }

        [Test]
        public void BannerLine_ShowsTotalThresholdAndResult()
        {
            Assert.That(DayEndChatScript.BannerLine(Summary(9)), Does.StartWith("Đủ Công đức <b>9 / 7</b>").And.Contains("PHẦN THƯỞNG"));
            Assert.That(DayEndChatScript.BannerLine(Summary(3)), Does.StartWith("Chưa đủ Công đức <b>3 / 7</b>").And.Contains("HÌNH PHẠT"));
        }

        [Test]
        public void View_WithoutArt_BuildsTheSystemChat()
        {
            var parent = new GameObject("DayEndPhoneTest");
            try
            {
                DayEndPhoneView view = DayEndPhoneView.Create(parent.transform, null, null, null);
                bool closed = false;
                view.Show(Summary(9), () => closed = true);

                Assert.That(view.IsOpen, Is.True);
                Assert.That(view.Step, Is.EqualTo(1));
                Assert.That(view.VisibleTexts, Has.Member("[ TỔNG KẾT NGÀY 1 ]"));
                Assert.That(view.VisibleTexts, Has.Member("Nhường ghế cho Báo"));
                Assert.That(view.VisibleTexts, Has.Member("9 / 7"));
                Assert.That(view.VisibleTexts, Has.Member("Bến xe Suối Tiên"));

                view.Hide();
                Assert.That(view.IsOpen, Is.False);
                Assert.That(closed, Is.False, "Hide is the flow's close: it does not call back");
            }
            finally
            {
                Object.DestroyImmediate(parent);
            }
        }

        [Test]
        public void ReactionThought_EveryReactionHasOne()
        {
            foreach (DayEndReaction reaction in System.Enum.GetValues(typeof(DayEndReaction)))
            {
                if (reaction == DayEndReaction.None)
                {
                    Assert.That(DayEndChatScript.ReactionThought(reaction), Is.Null);
                    Assert.That(DayEndChatScript.MascotLine(reaction), Is.Null);
                }
                else
                {
                    Assert.That(DayEndChatScript.ReactionThought(reaction), Is.Not.Empty, reaction.ToString());
                    Assert.That(DayEndChatScript.MascotLine(reaction), Is.Not.Empty, reaction.ToString());
                }
            }
        }

        [TestCase(1, 3, false, false, DayEndReaction.CrushTaken)]
        [TestCase(1, 7, false, false, DayEndReaction.CrushYes)]
        [TestCase(2, 6, false, false, DayEndReaction.FailedCourse)]
        [TestCase(2, 6, true, false, DayEndReaction.FailedCourse)]
        [TestCase(2, 7, false, false, DayEndReaction.Score)]
        [TestCase(2, 7, false, true, DayEndReaction.News)]
        [TestCase(2, 7, true, false, DayEndReaction.None)]
        [TestCase(2, 7, true, true, DayEndReaction.News)]
        [TestCase(2, 6, false, true, DayEndReaction.FailedCourse)]
        [TestCase(2, 6, true, true, DayEndReaction.FailedCourse)]
        public void ReactionOf_PicksOneStripAfterTheLastChat(int day, int merit, bool thu, bool nguyen, DayEndReaction expected)
        {
            var summary = new DaySummary(day, new[] { new DaySummaryRow("x", merit) }, 7, thuShipperBonus: thu, nguyenExposed: nguyen);

            Assert.That(DayEndChatScript.ReactionOf(summary), Is.EqualTo(expected));
        }

        [Test]
        public void Art_HasPanelsForEveryDay2Reaction()
        {
            Sprite[] none = new Sprite[0];
            var texture = new Texture2D(2, 2);
            try
            {
                Sprite s = Sprite.Create(texture, new Rect(0f, 0f, 2f, 2f), Vector2.one * 0.5f);
                var art = new DayEndPhoneArt { ScorePanels = new[] { s }, CertificatePanels = new[] { s, s }, NewsPanels = new[] { s, s, s } };
                Assert.That(art.Reaction(DayEndReaction.Score).Count, Is.EqualTo(1));
                Assert.That(art.Reaction(DayEndReaction.Certificate).Count, Is.EqualTo(2));
                Assert.That(art.Reaction(DayEndReaction.News).Count, Is.EqualTo(3));
                Assert.That(art.Reaction(DayEndReaction.None).Count, Is.EqualTo(0));
                Assert.That(none.Length, Is.EqualTo(0));
            }
            finally
            {
                Object.DestroyImmediate(texture);
            }
        }

        [Test]
        public void View_AfterTheOutcomeChat_ShowsTheReactionPicture_WhenItsArtExists()
        {
            var parent = new GameObject("DayEndPhoneTest");
            var texture = new Texture2D(6, 4);
            try
            {
                Sprite panel = Sprite.Create(texture, new Rect(0f, 0f, 6f, 4f), Vector2.one * 0.5f);
                var art = new DayEndPhoneArt { CrushTakenPanels = new[] { panel, null, panel, panel, panel } };
                DayEndPhoneView view = DayEndPhoneView.Create(parent.transform, null, art, null);
                view.Show(Summary(3), () => { });

                view.Advance(); // black screen → phone
                view.Advance(); // phone up, system chat shown
                view.Advance(); // → outcome chat
                view.Advance(); // finish the switch
                Assert.That(view.Step, Is.EqualTo(2));
                Assert.That(view.VisibleTexts, Has.Member("À... không có gì đâu"));

                view.Advance(); // phone drops
                view.Advance(); // skip the fade
                Assert.That(view.ShowingReaction, Is.True);
                Assert.That(view.ReactionPanelCount, Is.EqualTo(3), "empty slots skipped, at most 3 panels");
                Assert.That(view.ReactionText, Is.EqualTo(DayEndChatScript.ReactionThought(DayEndReaction.CrushTaken)));
                Assert.That(view.MascotText, Is.Empty, "the mascot speaks only after the strip");

                view.Advance(); // show the whole strip at once
                Assert.That(view.ShowingReaction, Is.True);
                Assert.That(view.MascotText, Is.EqualTo(DayEndChatScript.MascotLine(DayEndReaction.CrushTaken)));

                view.Advance();
                Assert.That(view.ReactionText, Is.EqualTo("Có chức năng tắt thông báo không?"));
                Assert.That(view.MascotText, Is.Empty);
                view.Advance();
                Assert.That(view.MascotText, Is.EqualTo("Không."));
                view.Advance();
                Assert.That(view.ReactionText, Is.EqualTo("..."));
                view.Advance(); // fade to black, then closed
            }
            finally
            {
                Object.DestroyImmediate(parent);
                Object.DestroyImmediate(texture);
            }
        }

        [Test]
        public void GagSounds_AreAudibleInRangeAndUnderThreeSeconds()
        {
            foreach (GagSound sound in System.Enum.GetValues(typeof(GagSound)))
            {
                float[] samples = SystemSounds.Samples(sound);
                Assert.That(samples.Length, Is.GreaterThan(0).And.LessThan(3 * SystemSounds.SampleRate), sound.ToString());
                Assert.That(samples.All(v => v >= -1f && v <= 1f && !float.IsNaN(v)), Is.True, sound.ToString());
                Assert.That(samples.Max(System.Math.Abs), Is.GreaterThan(0.05f), sound.ToString());
            }
        }

        [Test]
        public void JobEnding_ThanksTheMascotBeforeFadingOut()
        {
            var parent = new GameObject("JobEndingTest");
            var texture = new Texture2D(6, 4);
            try
            {
                Sprite panel = Sprite.Create(texture, new Rect(0f, 0f, 6f, 4f), Vector2.one * 0.5f);
                var art = new DayEndPhoneArt { JobPanels = new[] { panel } };
                DayEndPhoneView view = DayEndPhoneView.Create(parent.transform, null, art, null);
                view.Show(Day3(7, true, true), () => { });
                for (int i = 0; i < 30 && !view.ShowingReaction; i++) view.Advance();
                Assert.That(view.ShowingReaction, Is.True);
                view.Advance(); // finish the original reaction
                view.Advance();
                Assert.That(view.ReactionText, Is.EqualTo("Ê Lốp."));
                view.Advance();
                Assert.That(view.MascotText, Is.EqualTo("Ký chủ cần hỗ trợ gì?"));
                view.Advance();
                Assert.That(view.ReactionText, Is.EqualTo("Cảm ơn nha."));
                view.Advance();
                Assert.That(view.MascotText, Is.EqualTo("..."));
                view.Advance();
                Assert.That(view.MascotText, Is.EqualTo("Ghi nhận lời cảm ơn của Ký chủ."));
                view.Advance();
                Assert.That(view.MascotText, Is.EqualTo("Không cộng thêm công đức đâu nhé."));
                view.Advance();
                Assert.That(view.ReactionText, Is.EqualTo("Biết thế không cảm ơn mày."));
                view.Advance();
                Assert.That(view.ShowingReaction, Is.False);
            }
            finally
            {
                Object.DestroyImmediate(parent);
                Object.DestroyImmediate(texture);
            }
        }

        [Test]
        public void View_WithoutReactionArt_SkipsThePicture()
        {
            var parent = new GameObject("DayEndPhoneTest");
            try
            {
                DayEndPhoneView view = DayEndPhoneView.Create(parent.transform, null, null, null);
                view.Show(Summary(7), () => { });
                for (int i = 0; i < 6; i++)
                {
                    view.Advance();
                }

                Assert.That(view.ShowingReaction, Is.False);
            }
            finally
            {
                Object.DestroyImmediate(parent);
            }
        }
    }
}
