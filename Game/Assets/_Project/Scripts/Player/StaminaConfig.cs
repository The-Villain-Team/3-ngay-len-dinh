using CongQuaExpress.Core;
using UnityEngine;

namespace CongQuaExpress.Player
{
    /// <summary>
    /// Stamina section of the shared tuning configuration (P1-04, P1-15). GDD §12.1 values (PROPOSED there).
    /// Speed bands: stamina above <see cref="FullSpeedAbove"/> → full speed; above <see cref="ReducedSpeedAbove"/> → reduced;
    /// otherwise low (GDD "31–100 / 11–30 / 0–10", applied to a continuous value: INFERRED boundary handling).
    /// </summary>
    [CreateAssetMenu(fileName = "StaminaConfig", menuName = "Cong Qua Express/Config/Stamina Config")]
    public sealed class StaminaConfig : ScriptableObject
    {
        [SerializeField] private TunedFloat _max;
        [SerializeField] private TunedFloat _start;

        [Tooltip("Points lost per second while moving.")]
        [SerializeField] private TunedFloat _moveDrainPerSecond;

        [Tooltip("Points lost per second while standing still (also while standing up, INFERRED).")]
        [SerializeField] private TunedFloat _idleDrainPerSecond;

        [Tooltip("Points recovered per second while seated.")]
        [SerializeField] private TunedFloat _sitRegenPerSecond;

        [SerializeField] private TunedFloat _fullSpeedAbove;
        [SerializeField] private TunedFloat _reducedSpeedAbove;
        [SerializeField] private TunedFloat _fullSpeedMultiplier;
        [SerializeField] private TunedFloat _reducedSpeedMultiplier;
        [SerializeField] private TunedFloat _lowSpeedMultiplier;

        [Tooltip("Whether stamina also pauses in the Cutscene mode. TBD (TA-14 item 2): the source lists only Dialogue, Focus View and Ending.")]
        [SerializeField] private TunedBool _pauseDuringCutscene;

        public TunedFloat Max => _max;

        public TunedFloat Start => _start;

        public TunedFloat MoveDrainPerSecond => _moveDrainPerSecond;

        public TunedFloat IdleDrainPerSecond => _idleDrainPerSecond;

        public TunedFloat SitRegenPerSecond => _sitRegenPerSecond;

        public TunedFloat FullSpeedAbove => _fullSpeedAbove;

        public TunedFloat ReducedSpeedAbove => _reducedSpeedAbove;

        public TunedFloat FullSpeedMultiplier => _fullSpeedMultiplier;

        public TunedFloat ReducedSpeedMultiplier => _reducedSpeedMultiplier;

        public TunedFloat LowSpeedMultiplier => _lowSpeedMultiplier;

        public TunedBool PauseDuringCutscene => _pauseDuringCutscene;
    }
}
