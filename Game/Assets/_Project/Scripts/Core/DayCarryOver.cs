using System.Collections.Generic;

namespace CongQuaExpress.Core
{
    /// <summary>
    /// What survives the scene reload between two in-game days (user decision 2026-11-28, option A: every day starts from a fresh
    /// scene; DL-517, PROPOSED). The story host stores the next day, the story flags that are set and the Merit totals just before it
    /// reloads the scene; the new scene's systems read them while they start. Static on purpose: it must outlive the scene. Unity's
    /// Domain Reload on entering Play Mode clears it, so every Play session starts at day 1.
    /// </summary>
    public static class DayCarryOver
    {
        private static Snapshot _pending;

        /// <summary>True between <see cref="Store"/> and <see cref="Take"/>.</summary>
        public static bool HasPending => _pending != null;

        /// <summary>The day the scene that is loading should start with: the stored day, or 1 when nothing is stored.</summary>
        public static int PendingDay => _pending != null ? _pending.Day : 1;

        /// <summary>Remembers the next day and what carries over; replaces anything stored before.</summary>
        /// <param name="yesterdayMerit">The Merit of the day that just ended (DL-623: the day 3 greeting); null = the totals' difference.</param>
        public static void Store(int day, IEnumerable<string> setFlags, int meritEarned, int meritLost, int? yesterdayMerit = null,
            IEnumerable<int> heardRemarks = null)
        {
            _pending = new Snapshot(day, setFlags != null ? new List<string>(setFlags) : new List<string>(), meritEarned, meritLost,
                yesterdayMerit ?? meritEarned - meritLost, heardRemarks);
        }

        /// <summary>Returns the stored snapshot once and clears it; null when nothing is stored.</summary>
        public static Snapshot Take()
        {
            Snapshot snapshot = _pending;
            _pending = null;
            return snapshot;
        }

        /// <summary>Forgets anything stored (tests, a full restart).</summary>
        public static void Clear() => _pending = null;

        public sealed class Snapshot
        {
            public Snapshot(int day, IReadOnlyList<string> setFlags, int meritEarned, int meritLost, int yesterdayMerit,
                IEnumerable<int> heardRemarks = null)
            {
                HeardRemarks = heardRemarks == null ? new List<int>() : new List<int>(heardRemarks);
                YesterdayMerit = yesterdayMerit;
                Day = day;
                SetFlags = setFlags;
                MeritEarned = meritEarned;
                MeritLost = meritLost;
            }

            public IReadOnlyList<int> HeardRemarks { get; }
            public int Day { get; }

            /// <summary>IDs of the stored story flags that were true.</summary>
            public IReadOnlyList<string> SetFlags { get; }

            public int MeritEarned { get; }

            public int MeritLost { get; }

            /// <summary>The Merit of the day that just ended (the totals carry every day since day 1).</summary>
            public int YesterdayMerit { get; }
        }
    }
}
