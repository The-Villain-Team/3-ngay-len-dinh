using CongQuaExpress.Core;
using UnityEngine;

namespace CongQuaExpress.Interaction
{
    /// <summary>
    /// Interaction section of the shared tuning configuration (P1-04, P1-20). Range values BASELINE FOR TESTING (DL-462, resolves
    /// GD-05 / conflict C-12 for testing): standing range = 1.5 × character width (GDD §5.3 / handoff P1-20); seated range ≈ 3.4 u
    /// around the Seat Anchor (Rev B). Both are kept and measured horizontally (no depth, DL-202).
    /// </summary>
    [CreateAssetMenu(fileName = "InteractionConfig", menuName = "Cong Qua Express/Config/Interaction Config")]
    public sealed class InteractionConfig : ScriptableObject
    {
        [Tooltip("Width of the protagonist used by the range rule, units (no source value).")]
        [SerializeField] private TunedFloat _characterWidth;

        [Tooltip("Standing range as a multiple of the character width (GDD §5.3).")]
        [SerializeField] private TunedFloat _standingRangeInWidths;

        [Tooltip("Range while seated, measured from the Seat Anchor, units (Rev B Sheets 3.1 and 4).")]
        [SerializeField] private TunedFloat _seatedRange;

        public TunedFloat CharacterWidth => _characterWidth;

        public TunedFloat StandingRangeInWidths => _standingRangeInWidths;

        public TunedFloat SeatedRange => _seatedRange;

        /// <summary>The range that applies now, in units.</summary>
        public float GetRange(bool seated) =>
            seated ? _seatedRange.Value : _characterWidth.Value * _standingRangeInWidths.Value;
    }
}
