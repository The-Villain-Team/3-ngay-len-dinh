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

        /// <summary>Quân branch A, give the seat (GDD §6.4 / §11.2 "Trừ 2 Công đức"). Baseline value −2. ID PROPOSED (DL-489).</summary>
        public static readonly MeritAwardId QuanSeatGiven = new MeritAwardId("D1_MERIT_QUAN_SEAT_GIVEN");

        /// <summary>Warning the girl (GDD §8.3 / §11.2 "Cộng 3 Công đức"). Baseline value +3. ID PROPOSED (DL-489).</summary>
        public static readonly MeritAwardId GirlWarned = new MeritAwardId("D1_MERIT_GIRL_WARNED");

        /// <summary>Anh công nhân, give the seat (GDD §8.4 / §11.2 "Cộng 2 Công đức"). Baseline value +2. ID PROPOSED (DL-501).</summary>
        public static readonly MeritAwardId WorkerSeatGiven = new MeritAwardId("D1_MERIT_WORKER_SEAT_GIVEN");

        /// <summary>Anh công nhân, refuse (GDD §8.4 / §11.2 "Trừ 1 Công đức"). Baseline value −1. ID PROPOSED (DL-501).</summary>
        public static readonly MeritAwardId WorkerRefused = new MeritAwardId("D1_MERIT_WORKER_REFUSED");
    }
}
