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

        [Tooltip("Per-day threshold: element 0 = day 1, ... (user 2026-12-13: day 1 = 5). A day without an entry uses the threshold above.")]
        [SerializeField] private int[] _dayRewardThresholds = { 5 };

        public IReadOnlyList<MeritAwardDefinition> Awards => _awards;

        /// <summary>Default Merit a day needs for the "reward" result of the end-of-day summary (CONFIRMED 7, DL-116).</summary>
        public int RewardThreshold => _rewardThreshold;

        /// <summary>The threshold of one day: its entry in the per-day list (day 1 = 5, user 2026-12-13), else <see cref="RewardThreshold"/>.</summary>
        public int RewardThresholdFor(int day) =>
            _dayRewardThresholds != null && day >= 1 && day <= _dayRewardThresholds.Length ? Mathf.Max(0, _dayRewardThresholds[day - 1]) : _rewardThreshold;
    }
}
