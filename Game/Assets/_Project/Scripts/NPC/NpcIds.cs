using CongQuaExpress.Core;

namespace CongQuaExpress.NPC
{
    /// <summary>
    /// NPC ID strings for the Prototype 1 characters that systems refer to (P1-10 defines the marker IDs; SHARED_INTERFACES:
    /// NPC ID strings are chosen by their owning tasks). The strings are PROVISIONAL (DL-466). Characters outside Prototype 1 (DL-102)
    /// have no ID here except Chương, who appears as a static P1-10 marker only.
    /// </summary>
    public static class NpcIds
    {
        public const string PinkHairGirl = "NPC_PINK_HAIR_GIRL";
        public const string Chuong = "NPC_CHUONG";
        public const string Bao = "NPC_BAO";
        public const string Tan = "NPC_TAN";
        public const string Khanh = "NPC_KHANH";
        public const string KhanhGirlfriend = "NPC_KHANH_GIRLFRIEND";
        public const string Quan = "NPC_QUAN"; // PROPOSED (integrated slice, DL-489)
        public const string Worker = "NPC_WORKER"; // PROPOSED (DL-501)
        public const string AnhDuong = "NPC_ANH_DUONG"; // PROPOSED (DL-501), cameo only
        public const string PhotoGirl = "NPC_PHOTO_GIRL"; // PROPOSED (DL-507, DL-514): Quỳnh Anh, the girl who lets the player take her photo

        // Day 2 characters (user list 2026-11-25). The strings are PROPOSED; placeholder click dialogue only.
        public const string Nguyen = "NPC_NGUYEN";
        public const string Khang = "NPC_KHANG";
        public const string CoHanh = "NPC_CO_HANH";
        public const string CoLan = "NPC_CO_LAN";
        public const string ChuTran = "NPC_CHU_TRAN";
        public const string Thu = "NPC_THU";
        public const string AnhHung = "NPC_ANH_HUNG";

        /// <summary>The Day 2 NPCs, in the user's list order (Chú Bảy removed, DL-603).</summary>
        public static readonly string[] Day2 = { Nguyen, Khang, CoHanh, CoLan, ChuTran, AnhHung, Thu };

        /// <summary>Day 2: the passenger Khang tries to fine for carrying a sealed milk tea (DL-517, PROPOSED; user: a trivial "offence").</summary>
        public const string MilkTeaGirl = "NPC_D2_MILK_TEA_GIRL";

        // Day 3 characters (user list 2026-11-25). The strings are PROPOSED; placeholder click dialogue only.
        public const string GiaHuy = "NPC_GIA_HUY";
        public const string ThienBao = "NPC_THIEN_BAO";
        public const string ThienAn = "NPC_THIEN_AN";
        public const string ChiXuan = "NPC_CHI_XUAN";
        public const string BeBi = "NPC_BE_BI";
        public const string AnhDung = "NPC_ANH_DUNG";

        /// <summary>Day 3: the kid playing a sword game on his phone (user 2026-11-30, DL-527; ID PROPOSED).</summary>
        public const string GamerKid = "NPC_GAMER_KID";

        /// <summary>
        /// Day 3 greyboxes of Tân (sits beside Thiên Bảo) and Chú Chương (walks in for the arrest and leads the thieves away), user
        /// 2026-12-05. Separate from the day 1 NPCs so Tân's day 1 phone call and click dialogues do not show on day 3. IDs PROPOSED.
        /// </summary>
        public const string D3Tan = "NPC_D3_TAN";
        public const string D3HuyGuest = "NPC_D3_HUY_GUEST";


        /// <summary>Day 3: the old woman in car 3 whose cat Mướp ran off to car 4, and the cat (user 2026-12-14; greybox, IDs PROPOSED).</summary>
        public const string CatGranny = "NPC_D3_CAT_GRANNY";

        public const string Cat = "NPC_D3_CAT";

        /// <summary>The six Day 3 NPCs, in the user's list order.</summary>
        public static readonly string[] Day3 = { GiaHuy, ThienBao, ThienAn, ChiXuan, BeBi, AnhDung };

        public static NpcId Of(string value) => new NpcId(value);
    }
}
