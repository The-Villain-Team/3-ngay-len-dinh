using System.Collections.Generic;
using CongQuaExpress.Systems;

namespace CongQuaExpress.UI
{
    /// <summary>What one chat line on the day-end phone is.</summary>
    public enum DayEndMessageKind
    {
        /// <summary>Plain text bubble.</summary>
        Text,

        /// <summary>The system's amber title bubble ("[ TỔNG KẾT NGÀY 1 ]").</summary>
        Header,

        /// <summary>The Merit rows with today's total.</summary>
        MeritCard,

        /// <summary>The big "KẾT QUẢ" chip (reward or punishment).</summary>
        Result,

        /// <summary>A photo bubble.</summary>
        Photo,

        /// <summary>A centred date chip ("Hôm nay").</summary>
        DayChip,

        /// <summary>The "…" typing bubble that stays at the end.</summary>
        Typing,

        JournalReward,
        Thought,

        /// <summary>A news article card: source line, headline (<see cref="DayEndMessage.Text"/>), photo, excerpt (<see cref="DayEndMessage.Detail"/>).</summary>
        Article,
    }

    /// <summary>Which picture a <see cref="DayEndMessageKind.Photo"/> bubble shows.</summary>
    public enum DayEndPhoto
    {
        None,
        Selfie,
        Couple,

        /// <summary>Day 2: the "Người tốt việc tốt" certificate (blank paper art, words by code).</summary>
        Certificate,

        /// <summary>Day 2: the news photo of Nguyên being taken away by the police.</summary>
        NewsArrest,
    }

    /// <summary>Which comic strip closes the day (see <see cref="DayEndChatScript.ReactionOf"/>).</summary>
    public enum DayEndReaction
    {
        None,
        CrushTaken,
        CrushYes,
        QuynhAnh,

        /// <summary>Day 2: the high test score.</summary>
        Score,

        /// <summary>Day 2: Thư's "Người tốt việc tốt" certificate.</summary>
        Certificate,

        /// <summary>Day 2: the news of Nguyên's arrest.</summary>
        News,
    }

    /// <summary>Whose avatar the chat header shows.</summary>
    public enum DayEndContact
    {
        System,
        QuynhAnh,
        Crush,
        School,
        News,
    }

    public sealed class DayEndMessage
    {
        public DayEndMessageKind Kind;
        public bool Outgoing;
        public string Text = string.Empty;

        /// <summary>Second text of an <see cref="DayEndMessageKind.Article"/> (the excerpt).</summary>
        public string Detail = string.Empty;
        public bool Seen;
        public DayEndPhoto Photo;
    }

    /// <summary>One chat screen: header + messages (+ the system banner on the outcome chat).</summary>
    public sealed class DayEndChat
    {
        public DayEndContact Contact;
        public string Name = string.Empty;
        public string Status = string.Empty;
        public bool Heart;
        public bool OnlineDot;
        public bool Banner;
        public readonly List<DayEndMessage> Messages = new List<DayEndMessage>();
    }

    /// <summary>
    /// Text of the day-end phone (user 2026-12-12/13: results as chat messages; wording PROPOSED, kept as drafted in the approved
    /// mockups FINAL_B*). Step 1 = the system's Merit summary; step 2 = the day's outcome chat (<see cref="DaySummary.Outcome"/>).
    /// Plain C#, tested in <c>DayEndChatScriptTests</c>.
    /// </summary>
    public static class DayEndChatScript
    {
        public const string SystemName = "Hệ thống Tích Đức";
        public const string SelfieCaption = "thợ chụp đại tài";

        public static DayEndChat SystemChat(DaySummary summary)
        {
            var chat = new DayEndChat { Contact = DayEndContact.System, Name = SystemName, Status = "Ký chủ: bạn" };
            chat.Messages.Add(new DayEndMessage { Kind = DayEndMessageKind.Header, Text = "[ TỔNG KẾT NGÀY " + summary.Day + " ]" });
            chat.Messages.Add(new DayEndMessage { Kind = DayEndMessageKind.MeritCard });
            chat.Messages.Add(Incoming(summary.Eligible ? "Chúc mừng Ký chủ! Đã đủ Công đức." : "Rất tiếc, Ký chủ chưa đủ Công đức."));
            chat.Messages.Add(new DayEndMessage { Kind = DayEndMessageKind.Result, Text = ResultWord(summary) });
            return chat;
        }

        /// <summary>The outcome chat, or null when the day has no concrete outcome yet.</summary>
        public static DayEndChat OutcomeChat(DaySummary summary)
        {
            switch (summary.Outcome)
            {
                case DayEndOutcome.QuynhAnh:
                {
                    var chat = new DayEndChat { Contact = DayEndContact.QuynhAnh, Name = "Quỳnh Anh", Status = "Đang hoạt động", OnlineDot = true, Banner = true };
                    chat.Messages.Add(new DayEndMessage { Kind = DayEndMessageKind.Photo, Photo = DayEndPhoto.Selfie });
                    chat.Messages.Add(Incoming("Mình đăng ảnh lên rồi nè, bạn bè mình ai cũng khen đẹp á"));
                    chat.Messages.Add(Incoming("Cảm ơn cậu nhiều nha ^^"));
                    chat.Messages.Add(Outgoing("Hehe, chuyện nhỏ mà"));
                    chat.Messages.Add(Incoming("Hôm nào rảnh cậu chụp cho mình nữa nha?"));
                    chat.Messages.Add(new DayEndMessage { Kind = DayEndMessageKind.Typing });
                    return chat;
                }

                case DayEndOutcome.CrushYes:
                {
                    var chat = new DayEndChat { Contact = DayEndContact.Crush, Name = "Crush", Heart = true, Status = "Đang hoạt động", OnlineDot = true, Banner = true };
                    chat.Messages.Add(Outgoing("Hi cậu, cuối tuần này cậu rảnh không?", true));
                    chat.Messages.Add(new DayEndMessage { Kind = DayEndMessageKind.DayChip, Text = "Hôm nay" });
                    chat.Messages.Add(Incoming("Xin lỗi nha, mấy hôm nay mình bận quá giờ mới rep"));
                    chat.Messages.Add(Incoming("Cuối tuần mình rảnh nè"));
                    chat.Messages.Add(Incoming("Đi cà phê không? ^^"));
                    chat.Messages.Add(Outgoing("Đi chứ!!"));
                    chat.Messages.Add(new DayEndMessage { Kind = DayEndMessageKind.Typing });
                    return chat;
                }

                case DayEndOutcome.CrushTaken:
                {
                    var chat = new DayEndChat { Contact = DayEndContact.Crush, Name = "Crush", Heart = true, Status = "Hoạt động 1 phút trước", OnlineDot = true, Banner = true };
                    chat.Messages.Add(Outgoing("Hi cậu, cuối tuần này cậu rảnh không?", true));
                    chat.Messages.Add(Incoming("Cuối tuần mình đi chơi với người yêu rồi"));
                    chat.Messages.Add(new DayEndMessage { Kind = DayEndMessageKind.Photo, Photo = DayEndPhoto.Couple });
                    chat.Messages.Add(Incoming("Mà cậu hỏi chi vậy?"));
                    chat.Messages.Add(Outgoing("À... không có gì đâu", true));
                    return chat;
                }

                case DayEndOutcome.HighTestScore:
                    return SchoolChat("Thông báo từ trường", "Kết quả bài kiểm tra",
                        Incoming("Đã có điểm bài kiểm tra. Điểm của bạn là <b>9/10</b>."),
                        new DayEndMessage
                        {
                            Kind = DayEndMessageKind.Thought,
                            Text = "Chín điểm… Cái câu cuối mình sửa ngay trước khi nộp, vậy mà đúng thiệt."
                        });

                default:
                    return null;
            }
        }

        public static DayEndChat ThuBonusChat(DaySummary summary, int step)
        {
            if (summary.Outcome != DayEndOutcome.HighTestScore || !summary.ThuShipperBonus)
            {
                return null;
            }

            switch (step)
            {
                case 3:
                    return SchoolChat("Cô giáo", "Kênh lớp · Tin nhắn riêng",
                        Incoming("Cô chấm xong bài em rồi. Phần giải thích câu cuối rõ lắm. À, chiều nay em có gặp một bạn tên Thư trên metro không?"),
                        Outgoing("Dạ có ạ. Em có giúp bạn ấy tìm chỗ anh giao hàng đứng. Sao cô biết vậy cô?"),
                        Incoming("Vì người đứng ở cổng trường nghe nó bảo quẹo trái tới ba lần là cô. Cô là mẹ Thư. Lúc em nhắc tới tiệm bánh mì, cô nghe giọng quen quen nên mới hỏi thử."));
                case 4:
                    return SchoolChat("Cô giáo", "Kênh lớp · Tin nhắn riêng",
                        Outgoing("Dạ?! Vậy người bảo “tiệm bánh mì có cái tủ kính” là cô hả?"),
                        Incoming("Ừ. Vừa nghe tới tiệm bánh là cô biết phải đi đâu rồi. Em chọn mốc dễ hiểu lắm. Cô cảm ơn em nha."),
                        Incoming("Thư muốn cảm ơn em đàng hoàng. Cô mở nhóm cho hai đứa nói chuyện nhé?"),
                        Outgoing("Dạ, được ạ."));
                case 5:
                    return SchoolChat("Cô giáo, Thư và bạn", "Nhóm · 3 thành viên",
                        Incoming("<b>Cô giáo</b>\nThư ơi, đây là bạn trên tàu lúc chiều. Bạn học lớp cô. Hai đứa gặp nhau rồi mà chắc chưa kịp hỏi tên nhau cho đàng hoàng."),
                        Incoming("<b>Thư</b>\nGiờ tới lượt mình hỏi tên bạn nè. Lúc cúp máy mình nhớ nói tên mình mà quên hỏi tên bạn."),
                        Outgoing("Mình là Nam. Cô mang vừa dép chưa?"));
                case 6:
                    // User 2026-12-13: the teacher (Thư's mother) puts him up for a "Người tốt việc tốt" certificate (replaced the practice set).
                    return SchoolChat("Cô giáo, Thư và bạn", "Nhóm · 3 thành viên",
                        Incoming("<b>Thư</b>\nVừa khít. Còn ổ bánh mì thì mình ăn xong rồi. Mẹ nhớ ít ớt thiệt."),
                        Incoming("<b>Cô giáo</b>\nChuyện chiều nay cô kể với nhà trường rồi. Trường quyết định khen thưởng em danh hiệu “Người tốt việc tốt”. Cô gửi trước bản chụp nè, tuần sau em lên văn phòng nhận bản gốc nha."),
                        new DayEndMessage { Kind = DayEndMessageKind.Photo, Photo = DayEndPhoto.Certificate },
                        new DayEndMessage { Kind = DayEndMessageKind.JournalReward, Text = "Đã lưu vào nhật ký\n" + CertificateItem });
                case 7:
                    return SchoolChat("Cô giáo, Thư và bạn", "Nhóm · 3 thành viên",
                        Incoming("<b>Thư</b>\nBữa nào gặp lại trên tàu mình mời bạn ổ bánh mì. Bạn ăn được ớt không để mình còn dặn?"),
                        Outgoing("Cho mình giống bạn là được."));
                default:
                    return null;
            }
        }

        // ----- Day 2: the certificate (Thư's reward) -----

        public const string CertificateItem = "Giấy khen “Người tốt việc tốt”";
        public const string CertificateSource = "Cô giáo (mẹ Thư) đề bạt sau chuyến metro ngày 2";
        public const string CertificateTitle = "GIẤY KHEN";
        public const string CertificateHonour = "Người tốt việc tốt";
        public const string CertificateRecipient = "Trao tặng bạn Nam";
        public const string CertificateReason = "Đã nhiệt tình giúp đỡ người khác trên chuyến tàu metro.";
        public const string CertificateSigner = "Nhà trường";

        // ----- Day 2: the news of Nguyên's arrest (user 2026-12-13; wording PROPOSED) -----

        public const string NewsSource = "Tin Nhanh Metro";
        public const string NewsHeadline = "Bắt giữ nam thanh niên giả danh quyên góp từ thiện trên tàu metro";

        public const string NewsExcerpt =
            "Chiều nay, một hành khách trẻ phát hiện hộp quyên góp “Quỹ áo ấm cho trẻ em vùng cao” bị dán nhãn đè lên tên một quỹ khác. "
            + "Nam thanh niên ôm hộp vội xuống tàu và bị công an giữ lại ngay tại ga. Người này thừa nhận đã nhiều lần đổi tên quỹ để xin tiền hành khách.";

        /// <summary>Day 2, when Nguyên was exposed: a news notification about his arrest + the player's thought. Null otherwise.</summary>
        public static DayEndChat NewsChat(DaySummary summary)
        {
            if (summary == null || summary.Day != 2 || !summary.NguyenExposed)
            {
                return null;
            }

            var chat = new DayEndChat { Contact = DayEndContact.News, Name = NewsSource, Status = "Tin nổi bật · vừa xong" };
            chat.Messages.Add(new DayEndMessage { Kind = DayEndMessageKind.Article, Text = NewsHeadline, Detail = NewsExcerpt, Photo = DayEndPhoto.NewsArrest });
            chat.Messages.Add(new DayEndMessage
            {
                Kind = DayEndMessageKind.Thought,
                Text = "“Một hành khách trẻ”... là mình đó hả? Vậy là cái hộp đó hết xin được ai nữa rồi."
            });
            return chat;
        }

        /// <summary>
        /// Every chat after the system's summary, in order: the outcome chat (day 1 result / day-2 score), Thư's reward chats, then the
        /// news of Nguyên's arrest. The phone shows step n (n ≥ 2) = item n − 2.
        /// </summary>
        public static List<DayEndChat> FollowUpChats(DaySummary summary)
        {
            var chats = new List<DayEndChat>();
            DayEndChat outcome = OutcomeChat(summary);
            if (outcome != null)
            {
                chats.Add(outcome);
                for (int step = 3; ; step++)
                {
                    DayEndChat thu = ThuBonusChat(summary, step);
                    if (thu == null)
                    {
                        break;
                    }

                    chats.Add(thu);
                }
            }

            DayEndChat news = NewsChat(summary);
            if (news != null)
            {
                chats.Add(news);
            }

            return chats;
        }

        private static DayEndChat SchoolChat(string name, string status, params DayEndMessage[] messages)
        {
            var chat = new DayEndChat { Contact = DayEndContact.School, Name = name, Status = status };
            chat.Messages.AddRange(messages);
            return chat;
        }

        /// <summary>Line on the black screen before the phone (user 2026-12-13: a slower day end; wording PROPOSED).</summary>
        public const string IntroLine = "Tối hôm đó, về đến nhà...";

        /// <summary>
        /// Which comic strip closes the day on the phone. Day 1 = its outcome. Day 2 (user 2026-12-13/14): the certificate when Thư's reward
        /// was given, else the news of Nguyên's arrest, else the high score; only one strip shows (priority PROPOSED: certificate > news > score).
        /// </summary>
        public static DayEndReaction ReactionOf(DaySummary summary)
        {
            if (summary == null)
            {
                return DayEndReaction.None;
            }

            switch (summary.Outcome)
            {
                case DayEndOutcome.CrushTaken:
                    return DayEndReaction.CrushTaken;
                case DayEndOutcome.CrushYes:
                    return DayEndReaction.CrushYes;
                case DayEndOutcome.QuynhAnh:
                    return DayEndReaction.QuynhAnh;
                case DayEndOutcome.HighTestScore:
                    if (summary.ThuShipperBonus)
                    {
                        return DayEndReaction.Certificate;
                    }

                    return summary.NguyenExposed ? DayEndReaction.News : DayEndReaction.Score;
                default:
                    return summary.Day == 2 && summary.NguyenExposed ? DayEndReaction.News : DayEndReaction.None;
            }
        }

        /// <summary>The player's thought under his reaction picture after the last chat (user 2026-12-13; wording PROPOSED). Null: no reaction.</summary>
        public static string ReactionThought(DayEndReaction reaction)
        {
            switch (reaction)
            {
                case DayEndReaction.CrushTaken:
                    return "...Thôi. Độc thân vui vẻ vậy.";
                case DayEndReaction.CrushYes:
                    return "Yesss!! Cuối tuần đi cà phê với crush!";
                case DayEndReaction.QuynhAnh:
                    return "Thợ chụp đại tài... là mình đó hả? Hehe.";
                case DayEndReaction.Score:
                    return "Chín điểm cơ đấy... Hay là mình có khiếu thiệt ta?";
                case DayEndReaction.Certificate:
                    return "Người tốt việc tốt... Treo ở đâu cho đẹp đây ta?";
                case DayEndReaction.News:
                    return "Thám tử Nam xuất hiện... Thôi, ngủ đã, mai còn đi tàu.";
                default:
                    return null;
            }
        }

        /// <summary>The system mascot's teasing line after the reaction strip (user 2026-12-13, DL-614; wording PROPOSED). Null: no mascot.</summary>
        public static string MascotLine(DayEndReaction reaction)
        {
            switch (reaction)
            {
                case DayEndReaction.CrushTaken:
                    return "Ký chủ à... mai tích đức nhiều vào nhé~";
                case DayEndReaction.CrushYes:
                    return "Thấy chưa! Đủ công đức là tình duyên tới liền!";
                case DayEndReaction.QuynhAnh:
                    return "Chụp ảnh giúp người cũng là tích đức đó, Ký chủ!";
                case DayEndReaction.Score:
                    return "Điểm cao cũng nhờ phúc đức đó, Ký chủ. Đừng quên công của Hệ thống nha~";
                case DayEndReaction.Certificate:
                    return "Giúp người, người giúp lại! Luật của Hệ thống Tích Đức mà.";
                case DayEndReaction.News:
                    return "Vạch trần kẻ gian cũng là tích đức nhé! Mai tiếp tục!";
                default:
                    return null;
            }
        }

        /// <summary>"PHẦN THƯỞNG" or "HÌNH PHẠT".</summary>
        public static string ResultWord(DaySummary summary) => summary.Eligible ? "PHẦN THƯỞNG" : "HÌNH PHẠT";

        /// <summary>The banner line on the outcome chat, rich text (colours of the approved mockup).</summary>
        public static string BannerLine(DaySummary summary)
        {
            string colour = summary.Eligible ? "#B06A1E" : "#9C3C5C";
            return (summary.Eligible ? "Đủ" : "Chưa đủ") + " Công đức <b>" + summary.Total + " / " + summary.Threshold + "</b> <b>→</b> <b><color=" + colour + ">"
                   + ResultWord(summary) + "</color></b>";
        }

        private static DayEndMessage Incoming(string text) => new DayEndMessage { Kind = DayEndMessageKind.Text, Text = text };

        private static DayEndMessage Outgoing(string text, bool seen = false) =>
            new DayEndMessage { Kind = DayEndMessageKind.Text, Text = text, Outgoing = true, Seen = seen };
    }
}
