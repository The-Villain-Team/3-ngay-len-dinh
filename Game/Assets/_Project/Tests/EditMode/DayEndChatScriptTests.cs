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
            Assert.That(DayEndChatScript.OutcomeChat(Summary(7, 3, day: 2)), Is.Null, "no outcome chat on other days yet");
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
    }
}
