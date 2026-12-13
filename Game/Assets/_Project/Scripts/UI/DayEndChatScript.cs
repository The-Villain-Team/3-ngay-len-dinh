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
    }

    /// <summary>Which picture a <see cref="DayEndMessageKind.Photo"/> bubble shows.</summary>
    public enum DayEndPhoto
    {
        None,
        Selfie,
        Couple,
    }

    /// <summary>Whose avatar the chat header shows.</summary>
    public enum DayEndContact
    {
        System,
        QuynhAnh,
        Crush,
    }

    public sealed class DayEndMessage
    {
        public DayEndMessageKind Kind;
        public bool Outgoing;
        public string Text = string.Empty;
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

                default:
                    return null;
            }
        }

        /// <summary>Line on the black screen before the phone (user 2026-12-13: a slower day end; wording PROPOSED).</summary>
        public const string IntroLine = "Tối hôm đó, về đến nhà...";

        /// <summary>The player's thought under his reaction picture after the outcome chat (user 2026-12-13; wording PROPOSED). Null: no reaction.</summary>
        public static string ReactionThought(DayEndOutcome outcome)
        {
            switch (outcome)
            {
                case DayEndOutcome.CrushTaken:
                    return "...Thôi. Độc thân vui vẻ vậy.";
                case DayEndOutcome.CrushYes:
                    return "Yesss!! Cuối tuần đi cà phê với crush!";
                case DayEndOutcome.QuynhAnh:
                    return "Thợ chụp đại tài... là mình đó hả? Hehe.";
                default:
                    return null;
            }
        }

        /// <summary>The system mascot's teasing line after the reaction strip (user 2026-12-13, DL-614; wording PROPOSED). Null: no mascot.</summary>
        public static string MascotLine(DayEndOutcome outcome)
        {
            switch (outcome)
            {
                case DayEndOutcome.CrushTaken:
                    return "Ký chủ à... mai tích đức nhiều vào nhé~";
                case DayEndOutcome.CrushYes:
                    return "Thấy chưa! Đủ công đức là tình duyên tới liền!";
                case DayEndOutcome.QuynhAnh:
                    return "Chụp ảnh giúp người cũng là tích đức đó, Ký chủ!";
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
