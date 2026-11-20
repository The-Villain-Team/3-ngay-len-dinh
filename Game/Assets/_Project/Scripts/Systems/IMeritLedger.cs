using System;
using CongQuaExpress.Core;

namespace CongQuaExpress.Systems
{
    /// <summary>
    /// Merit ledger (P1-27). Daily Merit = Earned − Lost (CONFIRMED). Values come from configuration (BASELINE, DL-213, DL-303).
    /// Investigate never awards Merit; the threshold of 7 belongs to Day End (P1-41), not here.
    /// The breakdown needed by Day End is added in P1-27/P1-41 through the change log.
    /// </summary>
    public interface IMeritLedger
    {
        int DailyMerit { get; }

        event Action<int> DailyMeritChanged;

        MeritAwardResult Award(MeritAwardId award);
    }
}
