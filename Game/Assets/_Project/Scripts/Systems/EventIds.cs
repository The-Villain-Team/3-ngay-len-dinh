namespace CongQuaExpress.Systems
{
    /// <summary>
    /// Event ID strings registered with the <see cref="EventDirector"/> (P1-28 chooses them; SHARED_INTERFACES "Identifier conventions").
    /// Only Prototype 1 events; the full NPC Event Schedule is out of scope (DL-102).
    /// </summary>
    public static class EventIds
    {
        /// <summary>Báo's first seat request (GDD §8.1 "Event ID: D1-E01"). Trigger: arrival at station index 1 (DL-209).</summary>
        public const string BaoSeatRequest = "D1-E01";

        /// <summary>Station index 1 (the station after the first; An Phú since the 9-station route, DL-534), which triggers Báo (DL-209).</summary>
        public const int BaoTriggerStation = 1;

        /// <summary>Quân's conditional seat request (GDD §6.1 / §8.2 "Event ID: D1-E02"; DL-490).</summary>
        public const string QuanSeatRequest = "D1-E02";

        /// <summary>Station index of Ba Son, the station after Báo's station: Quân "xuất hiện tiếp theo" (GDD §6.3; PROPOSED, DL-490).</summary>
        public const int QuanTriggerStation = 2;

        /// <summary>The girl with the pink hair clip changes her seat after the warning (GDD §8.3 "Event ID: D1-I04"; DL-491).</summary>
        public const string GirlSeatChange = "D1-I04";

        /// <summary>Anh công nhân's dynamic seat request (GDD §6.1 / §8.4 "Event ID: D1-E03"; DL-501).</summary>
        public const string WorkerSeatRequest = "D1-E03";

        // Day 2 seat requests (DL-517, PROPOSED IDs), in order. Cô Hạnh opens the day at the first departure (station index 1, like
        // Báo); each next one boards at a later station than the one where the previous request ended, only while the player sits.
        public const string HanhSeatRequest = "D2-E01";
        public const string NguyenSeatRequest = "D2-E02";
        // "D2-E03" was Chú Bảy's request (removed, DL-600); not reused.
        public const string LanSeatRequest = "D2-E04";

        /// <summary>Day 3 seat requests (DL-528): Gia Huy opens the day, then Chị Xuân with Bé Bi. IDs PROPOSED.</summary>
        public const string GiaHuySeatRequest = "D3-E01";
        public const string XuanSeatRequest = "D3-E02";
    }
}
