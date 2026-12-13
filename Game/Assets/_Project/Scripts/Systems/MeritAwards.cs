using CongQuaExpress.Core;

namespace CongQuaExpress.Systems
{
    /// <summary>
    /// Merit award IDs of Prototype 1 (P1-27). The three awards are CONFIRMED by the source (GDD §11.2, handoff P1-27;
    /// DL-115). The ID <b>strings are PROPOSED</b>: no source defines them (SHARED_INTERFACES §8, ST-06 item 4).
    /// The values are not here: they live in the shared configuration (P1-04, DL-213).
    /// </summary>
    public static class MeritAwards
    {
        /// <summary>Báo branch A, give the seat (P1-33). Baseline value +1 (DL-213).</summary>
        public static readonly MeritAwardId BaoSeatGiven = new MeritAwardId("D1_MERIT_BAO_SEAT_GIVEN");

        /// <summary>Choice "Hãy cầu hôn cô ấy đi" (P1-35/P1-36). Baseline value +3 (DL-213).</summary>
        public static readonly MeritAwardId KhanhEnding1 = new MeritAwardId("D1_MERIT_KHANH_ENDING_1");

        /// <summary>Choice "Thôi, đừng buồn" (P1-35; awarded at the choice, DL-214). Baseline value +1 (DL-213). Edge cases ST-06.</summary>
        public static readonly MeritAwardId KhanhEnding2 = new MeritAwardId("D1_MERIT_KHANH_ENDING_2");

        /// <summary>Quỳnh Anh's photo game with at least one sharp shot (user 2026-12-12). Value +1 PROPOSED; once per run.</summary>
        public static readonly MeritAwardId PhotoSharp = new MeritAwardId("D1_MERIT_PHOTO_SHARP");

        /// <summary>Quân branch A, give the seat (GDD §6.4 / §11.2 "Trừ 2 Công đức"). Baseline value −2. ID PROPOSED (DL-489).</summary>
        public static readonly MeritAwardId QuanSeatGiven = new MeritAwardId("D1_MERIT_QUAN_SEAT_GIVEN");

        /// <summary>Warning the girl (GDD §8.3 / §11.2 "Cộng 3 Công đức"). Baseline value +3. ID PROPOSED (DL-489).</summary>
        public static readonly MeritAwardId GirlWarned = new MeritAwardId("D1_MERIT_GIRL_WARNED");

        /// <summary>Anh công nhân, give the seat (GDD §8.4 / §11.2 "Cộng 2 Công đức"). Baseline value +2. ID PROPOSED (DL-501).</summary>
        public static readonly MeritAwardId WorkerSeatGiven = new MeritAwardId("D1_MERIT_WORKER_SEAT_GIVEN");

        /// <summary>Anh công nhân, refuse (GDD §8.4 / §11.2 "Trừ 1 Công đức"). Baseline value −1. ID PROPOSED (DL-501).</summary>
        public static readonly MeritAwardId WorkerRefused = new MeritAwardId("D1_MERIT_WORKER_REFUSED");

        /// <summary>Day 3: convincing Anh Dũng to join his family (user decision D6, DL-511). Baseline value +2. ID PROPOSED (DL-512).</summary>
        public static readonly MeritAwardId DungConvinced = new MeritAwardId("D3_MERIT_DUNG_CONVINCED");

        /// <summary>Day 3: confronting Thiên Bảo with the wallet ("Cái ví đó !?"). Baseline +2. ID PROPOSED (DL-513, DL-528).</summary>
        public static readonly MeritAwardId ThievesAccused = new MeritAwardId("D3_MERIT_THIEVES_ACCUSED");

        /// <summary>Day 3: returning the wallet to Thiên Ân. Baseline +2 (DL-528; was +1). ID PROPOSED (DL-513).</summary>
        public static readonly MeritAwardId AnHelped = new MeritAwardId("D3_MERIT_AN_HELPED");

        // Day 3 (DL-528). IDs and values PROPOSED (user: apply the proposed values; edit them in MeritConfig.asset).
        /// <summary>Gia Huy: the bandage question exposes his lie. Baseline +1.</summary>
        public static readonly MeritAwardId WalletTheftReported = new MeritAwardId("D3_MERIT_WALLET_THEFT_REPORTED");

        /// <summary>Gia Huy: judging him by his tattoo (draw.io note "Trừ công đức"). Baseline −1.</summary>
        public static readonly MeritAwardId HuyTattooPrejudice = new MeritAwardId("D3_MERIT_HUY_TATTOO_PREJUDICE");

        /// <summary>Chị Xuân and Bé Bi: give the seat. Baseline +2.</summary>
        public static readonly MeritAwardId XuanSeatGiven = new MeritAwardId("D3_MERIT_XUAN_SEAT_GIVEN");

        /// <summary>Chị Xuân and Bé Bi: "Không để tâm". Baseline −1.</summary>
        public static readonly MeritAwardId XuanIgnored = new MeritAwardId("D3_MERIT_XUAN_IGNORED");

        // Day 2 (DL-517). IDs and values PROPOSED (no source gives them; values in MeritConfig.asset).
        /// <summary>Cô Hạnh, give the seat. Baseline +2.</summary>
        public static readonly MeritAwardId HanhSeatGiven = new MeritAwardId("D2_MERIT_HANH_SEAT_GIVEN");

        /// <summary>Cô Hạnh, refuse. Baseline −1.</summary>
        public static readonly MeritAwardId HanhRefused = new MeritAwardId("D2_MERIT_HANH_REFUSED");

        /// <summary>
        /// Nguyên (fake charity collector), give the seat: he uses it to collect money from the whole row. −1 (user 2026-12-13,
        /// DAY2_PLAN §3.3; was +1); refusing him costs nothing.
        /// </summary>
        public static readonly MeritAwardId NguyenSeatGiven = new MeritAwardId("D2_MERIT_NGUYEN_SEAT_GIVEN");


        /// <summary>Cô Lan, give the seat. Baseline +2.</summary>
        public static readonly MeritAwardId LanSeatGiven = new MeritAwardId("D2_MERIT_LAN_SEAT_GIVEN");

        /// <summary>Cô Lan, refuse. Baseline −1.</summary>
        public static readonly MeritAwardId LanRefused = new MeritAwardId("D2_MERIT_LAN_REFUSED");

        /// <summary>Exposing Khang, the fake station employee. Baseline +2.</summary>
        public static readonly MeritAwardId KhangExposed = new MeritAwardId("D2_MERIT_KHANG_EXPOSED");

        /// <summary>Nguyên exposed: both contradictions said (watch + box label). +2 (user 2026-12-13, DAY2_PLAN §3.3).</summary>
        public static readonly MeritAwardId NguyenExposed = new MeritAwardId("D2_MERIT_NGUYEN_EXPOSED");

        /// <summary>
        /// Khang backed off: the player won the first two argument rounds without the LC code, so he lets Hoa Mai go but stays on the
        /// train. +1 (user 2026-12-13, DAY2_PLAN §3.5).
        /// </summary>
        public static readonly MeritAwardId KhangBackedOff = new MeritAwardId("D2_MERIT_KHANG_BACKED_OFF");

        /// <summary>Helped Cô Hạnh with her spilled things (catch game won, once). +1 (DAY2_PLAN §3.2, DL-610, PROPOSED).</summary>
        public static readonly MeritAwardId HanhCleaned = new MeritAwardId("D2_MERIT_HANH_CLEANED");

        public static readonly MeritAwardId ThuShipperHelped = new MeritAwardId("D2_MERIT_THU_SHIPPER_HELPED");

        /// <summary>Day 3: caught Mướp in car 4 and gave it back to the old woman. +1 (user 2026-12-14).</summary>
        public static readonly MeritAwardId CatReturned = new MeritAwardId("D3_MERIT_CAT_RETURNED");
    }
}
