using System.Collections.Generic;

namespace CongQuaExpress.NPC
{
    /// <summary>
    /// Which named NPCs are on the train at the start of each day (DL-517; replaces the per-parent <c>DayVisibility</c> of DL-510, which
    /// switched GameObjects behind the NPC mover's back). The story host applies it through the mover at the start of the day: a
    /// <see cref="Managed"/> NPC is present only when <see cref="VisibleAtStart"/> lists it for that day. Event NPCs (the seat requesters)
    /// are managed but never visible at the start; their events place them. NPCs not listed here (test markers) are left alone.
    /// <para>User facts: Ánh Dương appears every day (cameo on days 1 – 3, main character of the secret day 4); Chú Trần is on day 2
    /// in another car than Ánh Dương. Day 1 / day 3 lists = what the scene showed before (no change).</para>
    /// </summary>
    public static class DayRoster
    {
        private static readonly string[] Day1Visible =
        {
            NpcIds.PinkHairGirl, NpcIds.Chuong, NpcIds.Tan, NpcIds.Khanh, NpcIds.KhanhGirlfriend, NpcIds.PhotoGirl, NpcIds.AnhDuong,
        };

        private static readonly string[] Day2Visible =
        {
            NpcIds.Khang, NpcIds.MilkTeaGirl, NpcIds.ChuTran, NpcIds.AnhHung, NpcIds.AnhDuong, NpcIds.Thu,
        };

        private static readonly string[] Day3Visible =
        {
            NpcIds.Chuong, NpcIds.GiaHuy, NpcIds.ThienBao, NpcIds.D3Tan, NpcIds.D3HuyGuest, NpcIds.ThienAn, NpcIds.AnhDung, NpcIds.GamerKid, NpcIds.AnhDuong,
            NpcIds.CatGranny, NpcIds.Cat, // user 2026-12-14: the cat chase
        };

        /// <summary>Day 3 seat requesters: Bé Bi and Chị Xuân arrive first, then Gia Huy.</summary>
        public static readonly string[] Day3Requesters = { NpcIds.GiaHuy, NpcIds.ChiXuan, NpcIds.BeBi };

        private static readonly string[] Day4Visible = { NpcIds.AnhDuong };

        /// <summary>Day 2 seat requesters, in the order they come: Cô Hạnh, Nguyên, Cô Lan (Chú Bảy removed, DL-603).</summary>
        public static readonly string[] Day2Requesters = { NpcIds.CoHanh, NpcIds.Nguyen, NpcIds.CoLan };

        private static readonly string[] EventOnly = { NpcIds.Bao, NpcIds.Quan, NpcIds.Worker };

        private static readonly HashSet<string> ManagedSet = BuildManaged();

        /// <summary>The NPCs present when the given day starts (empty for an unknown day).</summary>
        public static IReadOnlyList<string> VisibleAtStart(int day)
        {
            switch (day)
            {
                case 1: return Day1Visible;
                case 2: return Day2Visible;
                case 3: return Day3Visible;
                case 4: return Day4Visible;
                default: return new string[0];
            }
        }

        /// <summary>True for every NPC whose presence the roster decides.</summary>
        public static bool Managed(string npcId) => npcId != null && ManagedSet.Contains(npcId);

        public static bool IsVisibleAtStart(int day, string npcId)
        {
            foreach (string id in VisibleAtStart(day))
            {
                if (id == npcId)
                {
                    return true;
                }
            }

            return false;
        }

        private static HashSet<string> BuildManaged()
        {
            var set = new HashSet<string>();
            foreach (string[] list in new[] { Day1Visible, Day2Visible, Day3Visible, Day4Visible, Day2Requesters, Day3Requesters, EventOnly })
            {
                set.UnionWith(list);
            }

            return set;
        }
    }
}
