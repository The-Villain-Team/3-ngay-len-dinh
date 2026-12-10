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

        [Tooltip("Merit needed at the end of a day for the reward result (DL-116: 7, never lowered).")]
        [SerializeField, Min(0)] private int _rewardThreshold = 7;

        public IReadOnlyList<MeritAwardDefinition> Awards => _awards;

        /// <summary>Merit a day needs for the "reward" result of the end-of-day summary (CONFIRMED 7, DL-116).</summary>
        public int RewardThreshold => _rewardThreshold;
    }
}
