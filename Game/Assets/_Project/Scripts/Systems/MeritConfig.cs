using System.Collections.Generic;
using UnityEngine;

namespace CongQuaExpress.Systems
{
    /// <summary>
    /// Merit section of the shared tuning configuration (P1-04 option (b), DL-443): the Prototype 1 award table (P1-27).
    /// Referenced by <see cref="Core.TuningConfig"/>; read by <see cref="MeritLedger"/>. The only place where award values live.
    /// </summary>
    [CreateAssetMenu(fileName = "MeritConfig", menuName = "Cong Qua Express/Config/Merit Config")]
    public sealed class MeritConfig : ScriptableObject
    {
        [SerializeField] private List<MeritAwardDefinition> _awards = new List<MeritAwardDefinition>();

        [Tooltip("Day 3 Merit needed before Thiên Ân befriends the player and mentions the job (DL-509; BASELINE FOR TESTING).")]
        [SerializeField, Min(0)] private int _thienAnReferralThreshold = 3;

        public IReadOnlyList<MeritAwardDefinition> Awards => _awards;

        /// <summary>Merit earned during day 3 that unlocks Thiên Ân's referral (PROPOSED value 3).</summary>
        public int ThienAnReferralThreshold => _thienAnReferralThreshold;
    }
}
