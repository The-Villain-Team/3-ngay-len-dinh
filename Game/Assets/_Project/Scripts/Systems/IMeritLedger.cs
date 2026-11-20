using System;
using System.Collections.Generic;
using CongQuaExpress.Core;

namespace CongQuaExpress.Systems
{
    /// <summary>
    /// Merit ledger (P1-27). Daily Merit = Earned − Lost (CONFIRMED). Values come from configuration (BASELINE, DL-213, DL-303).
    /// Investigate never awards Merit; the threshold of 7 belongs to Day End (P1-41), not here.
    /// <para>v1.1 (PROPOSED, pending approval): <see cref="TotalEarned"/>, <see cref="TotalLost"/>, <see cref="Breakdown"/> and
    /// <see cref="HasAwarded"/> added for P1-27 ("API AwardOnce/Total/Breakdown hoặc tương đương") and Day End (P1-41).</para>
    /// </summary>
    public interface IMeritLedger
    {
        /// <summary>Sum of the positive award values recorded so far.</summary>
        int TotalEarned { get; }

        /// <summary>Sum of the absolute values of the negative award values recorded so far (0 or more).</summary>
        int TotalLost { get; }

        /// <summary><see cref="TotalEarned"/> − <see cref="TotalLost"/>.</summary>
        int DailyMerit { get; }

        /// <summary>Recorded awards in the order they were recorded, one entry per award ID.</summary>
        IReadOnlyList<MeritEntry> Breakdown { get; }

        /// <summary>Raised with the new Daily Merit when it changes.</summary>
        event Action<int> DailyMeritChanged;

        bool HasAwarded(MeritAwardId award);

        /// <summary>
        /// Award-once (P1-27 "AwardOnce"): records the configured value of this award ID the first time; later calls return
        /// <see cref="MeritAwardResult.AlreadyAwarded"/> and change nothing.
        /// </summary>
        MeritAwardResult Award(MeritAwardId award);
    }
}
