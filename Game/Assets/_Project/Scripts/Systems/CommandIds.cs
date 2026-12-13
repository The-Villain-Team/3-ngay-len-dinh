namespace CongQuaExpress.Systems
{
    /// <summary>
    /// Command ID strings approved for the Báo package (DL-481; SHARED_INTERFACES §12). Kept in one place so dialogue data and handlers
    /// cannot drift. Each of these starts a transition and is run only after <c>DialogueEnded</c> = <c>Completed</c> (DL-473, DL-476).
    /// The handlers themselves belong to P1-33.
    /// </summary>
    public static class CommandIds
    {
        public const string OpenShipperMap = "OPEN_SHIPPER_MAP";

        /// <summary>Branch A: start the seat transfer to Báo. Argument: none.</summary>
        public const string BaoGiveSeat = "BAO_GIVE_SEAT";

        /// <summary>Branch B / Expose: Báo leaves. Argument: none.</summary>
        public const string BaoLeave = "BAO_LEAVE";

        /// <summary>Branch C: open Investigate. Argument: the NPC ID, e.g. <c>NPC_BAO</c>.</summary>
        public const string OpenInvestigate = "OPEN_INVESTIGATE";

        /// <summary>Show a protagonist thought after a choice. Argument: the verbatim thought text from the dialogue data.</summary>
        public const string ShowThought = "SHOW_THOUGHT";

        // ---- Integrated slice (DL-488 – DL-492; PROPOSED IDs, no source defines them) ----

        /// <summary>Charge station time for a completed dialogue choice. Argument: <c>"&lt;count&gt;"</c> or <c>"&lt;count&gt;:&lt;onceKey&gt;"</c> (DL-488).</summary>
        public const string SpendStations = "SPEND_STATIONS";

        /// <summary>Quân branch A: start the seat transfer to Quân (DL-490). Argument: none.</summary>
        public const string QuanGiveSeat = "QUAN_GIVE_SEAT";

        /// <summary>Quân branch B: Quân steps aside to his standing point in the car (DL-490). Argument: none.</summary>
        public const string QuanStepAside = "QUAN_STEP_ASIDE";

        /// <summary>The warned girl changes her seat to sit by Quân, then the confrontation plays (DL-491). Argument: the protagonist's closing thought.</summary>
        public const string GirlConfrontQuan = "GIRL_CONFRONT_QUAN";

        /// <summary>Anh công nhân "Được": start the seat transfer to him (DL-501). Argument: none.</summary>
        public const string WorkerGiveSeat = "WORKER_GIVE_SEAT";

        /// <summary>Anh công nhân "Không": he walks away to the next car (DL-501). Argument: none.</summary>
        public const string WorkerLeave = "WORKER_LEAVE";

        /// <summary>The long-haired girl's photo mini game (DL-507, PROPOSED ID): runs after the dialogue ends. Argument: none.</summary>
        public const string StartPhotoMinigame = "START_PHOTO_MINIGAME";

        /// <summary>Khánh's Ending 1 (GDD §9.1): the proposal scene at the girlfriend runs after his dialogue ends. Argument: none.</summary>
        public const string KhanhPropose = "KHANH_PROPOSE";

        // Day 2 (DL-517, PROPOSED IDs). Seat requesters: "<NPC>_GIVE_SEAT" gives the seat, "<NPC>_LEAVE" sends him/her away. Argument: none.
        public const string HanhGiveSeat = "HANH_GIVE_SEAT";
        public const string HanhLeave = "HANH_LEAVE";
        public const string NguyenGiveSeat = "NGUYEN_GIVE_SEAT";
        public const string NguyenLeave = "NGUYEN_LEAVE";

        /// <summary>Nguyên is exposed (both contradictions said) and gets off; no station cost (user 2026-12-13, DAY2_PLAN §3.3).</summary>
        public const string NguyenExposedLeave = "NGUYEN_EXPOSED_LEAVE";

        public const string LanGiveSeat = "LAN_GIVE_SEAT";
        public const string LanLeave = "LAN_LEAVE";

        /// <summary>Cô Hạnh's spilled things: the catch mini game runs after the dialogue ends (DL-610, PROPOSED ID). Argument: none.</summary>
        public const string StartHanhCatch = "START_HANH_CATCH";

        /// <summary>Day 3, Mướp the cat: arms the red light / green light chase in car 4 (user 2026-12-14, PROPOSED ID). Argument: none.</summary>
        public const string StartCatChase = "START_CAT_CHASE";

        // Day 3 seat requests (DL-528, PROPOSED IDs).
        public const string HuyGiveSeat = "HUY_GIVE_SEAT";
        public const string HuyLeave = "HUY_LEAVE";
        public const string XuanGiveSeat = "XUAN_GIVE_SEAT";
        public const string XuanLeave = "XUAN_LEAVE";

        /// <summary>Day 3 (DL-528): after the wallet confrontation Chú Chương takes Thiên Bảo away (and Gia Huy if he was exposed).</summary>
        public const string ReportWalletTheft = "D3_REPORT_WALLET_THEFT";
        public const string ThiefCaught = "D3_THIEF_CAUGHT";

        /// <summary>Day 3: the player picks up Ánh Dương's sketchbook (DL-623). Argument: none.</summary>
        public const string NotebookPicked = "NOTEBOOK_PICKED";

        /// <summary>Khang is exposed and slips away to the next car (DL-517). Argument: none.</summary>
        public const string KhangFlee = "KHANG_FLEE";

        /// <summary>Anh Hưng's clock mini game (DL-517): runs after the dialogue ends. Argument: none.</summary>
        public const string StartClockMinigame = "START_CLOCK_MINIGAME";

        /// <summary>The kid's phone game on day 3 (DL-527): runs after the dialogue ends. Argument: none.</summary>
        public const string StartPhoneGame = "START_PHONE_GAME";
    }
}
