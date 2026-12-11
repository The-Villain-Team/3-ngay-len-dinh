namespace CongQuaExpress.UI
{
    /// <summary>Fixed UI texts. Source texts are copied exactly; labels without a source are marked PROPOSED.</summary>
    public static class UiMessages
    {
        /// <summary>DL-569 "Bỏ qua ngày" button and its confirmation (button name from the user; the other texts PROPOSED).</summary>
        public const string SkipDayButton = "Bỏ qua ngày  ›";
        public const string SkipDayTitle = "Bỏ qua ngày này?";
        public const string SkipDayBody = "Ngày sẽ kết thúc ngay và chuyển sang bảng tổng kết.";
        public const string SkipDayConfirm = "Bỏ qua";
        public const string SkipDayCancel = "Không";

        /// <summary>Too Far toast (CONFIRMED: GDD §5.1, DL-107).</summary>
        public const string TooFar = "Nhân vật đang ở quá xa.";

        /// <summary>First-use Investigate tutorial (CONFIRMED text: GDD §8.1 Option C; shown as a Focus View banner, DL-477).</summary>
        public const string InvestigateTutorial = "Bạn có thể chọn Investigate để quan sát kĩ hơn về nhân vật này.";

        /// <summary>
        /// Focus View daily budget counter, {0} = completed investigations left today (PROPOSED label: no source text; the budget is a
        /// user rule, DL-495).
        /// </summary>
        public const string InvestigateAttemptsFormat = "Lượt điều tra còn lại hôm nay: {0}";

        /// <summary>Focus View counter when the day's budget is used up (PROPOSED label, DL-495).</summary>
        public const string InvestigateAttemptsExhausted = "Đã hết lượt điều tra hôm nay";

        /// <summary>Focus View controls hint (PROPOSED label: no source text; controls from DL-477).</summary>
        public const string InvestigateHint = "Giữ chuột trái vào một điểm để điều tra · Esc hoặc bấm ra ngoài: thoát";

        // Right column of the Investigate screen (DL-579, user 2026-12-11: shorter texts; PROPOSED wording).
        public const string InvestigateAttemptsCaption = "LƯỢT ĐIỀU TRA";
        public const string InvestigateAttemptsNone = "Hết lượt hôm nay";
        public const string InvestigateHintHover = "Rê chuột: tìm chi tiết lạ";
        public const string InvestigateHintHold = "Giữ chuột trái: điều tra";
        public const string InvestigateHintExitKey = "Esc";
        public const string InvestigateHintExit = "Thoát";

        /// <summary>Seat-change confirmation title (CONFIRMED: copy given by the user, DL-492).</summary>
        public const string SeatChangeTitle = "Bạn có muốn ngồi ghế này không?";

        /// <summary>Seat-change confirmation body, {0} = stations (CONFIRMED copy, DL-492; the number comes from the config).</summary>
        public const string SeatChangeBodyFormat = "Việc này sẽ khiến chuyến tàu tiến thêm {0} ga.";

        /// <summary>Seat-change confirm button, {0} = stations (CONFIRMED copy "Ngồi xuống (-1 ga)", DL-492).</summary>
        public const string SeatChangeConfirmFormat = "Ngồi xuống (-{0} ga)";

        /// <summary>Seat-change cancel button (CONFIRMED copy, DL-492).</summary>
        public const string SeatChangeCancel = "Không";

        /// <summary>Confirm label of the plain sit prompt (no time charged, DL-565, PROPOSED wording).</summary>
        public const string SitConfirm = "Ngồi xuống";
    }
}
