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
        public const string PhotoGirl = "NPC_PHOTO_GIRL"; // PROPOSED (DL-507): the long-haired girl who asks for a photo

        public static NpcId Of(string value) => new NpcId(value);
    }
}
