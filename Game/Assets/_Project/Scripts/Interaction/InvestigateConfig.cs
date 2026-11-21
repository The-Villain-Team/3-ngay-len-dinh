using CongQuaExpress.Core;
using UnityEngine;
using UnityEngine.Serialization;

namespace CongQuaExpress.Interaction
{
    /// <summary>
    /// Investigate section of the shared tuning configuration (P1-04, P1-30): spot hold duration, the daily Investigate budget (DL-495, replaces the DL-478 per-NPC budget) and the
    /// Focus View camera framing (DL-484). Read by <see cref="InvestigateSession"/>. Placement in <c>Interaction/</c> per DL-477.
    /// </summary>
    [CreateAssetMenu(fileName = "InvestigateConfig", menuName = "Cong Qua Express/Config/Investigate Config")]
    public sealed class InvestigateConfig : ScriptableObject
    {
        [Tooltip("How long a Spot must be held to investigate it, seconds (GDD §10.1, handoff P1-04 / P1-30).")]
        [SerializeField] private TunedFloat _spotHoldSeconds;

        [Tooltip("Completed spot investigations allowed per in-game day, shared by all NPCs and sessions; clue or not, each uses one " +
                 "(DL-495). Rounded to a whole number; negative = no limit.")]
        [FormerlySerializedAs("_incorrectAttemptBudget")]
        [SerializeField] private TunedFloat _dailyInvestigateBudget;

        [Tooltip("Orthographic size of the Focus View camera override, units (DL-484). 0 or less keeps the current size.")]
        [SerializeField] private TunedFloat _focusViewSize;

        [Tooltip("Vertical offset of the Focus View camera centre above the NPC's position, units (DL-484).")]
        [SerializeField] private TunedFloat _focusViewOffsetY;

        [Tooltip("Investigate window: share of the NPC picture height filled by the NPC (0..1).")]
        [SerializeField] private TunedFloat _stageNpcHeightFraction;

        [Tooltip("Investigate window: horizontal position of the NPC's centre in the NPC picture (0 = left edge, 1 = right edge).")]
        [SerializeField] private TunedFloat _stageNpcScreenX;

        public TunedFloat SpotHoldSeconds => _spotHoldSeconds;

        public TunedFloat DailyInvestigateBudget => _dailyInvestigateBudget;

        public TunedFloat FocusViewSize => _focusViewSize;

        public TunedFloat FocusViewOffsetY => _focusViewOffsetY;

        /// <summary>Share of the NPC picture height (inside the Investigate window, P1-31) that the investigated NPC fills, 0..1.</summary>
        public TunedFloat StageNpcHeightFraction => _stageNpcHeightFraction;

        /// <summary>Horizontal position of the investigated NPC's centre in the NPC picture, 0 = left edge, 1 = right edge.</summary>
        public TunedFloat StageNpcScreenX => _stageNpcScreenX;
    }
}
