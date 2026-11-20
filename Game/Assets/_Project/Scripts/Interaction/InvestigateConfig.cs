using CongQuaExpress.Core;
using UnityEngine;

namespace CongQuaExpress.Interaction
{
    /// <summary>
    /// Investigate section of the shared tuning configuration (P1-04). Holds the Spot hold duration for P1-30; the
    /// Investigate logic itself is not built yet. Placement in <c>Interaction/</c> follows the ARCHITECTURE §2.2 placeholder (TA-12).
    /// </summary>
    [CreateAssetMenu(fileName = "InvestigateConfig", menuName = "Cong Qua Express/Config/Investigate Config")]
    public sealed class InvestigateConfig : ScriptableObject
    {
        [Tooltip("How long a Spot must be held to investigate it, seconds (GDD §10.1, handoff P1-04 / P1-30).")]
        [SerializeField] private TunedFloat _spotHoldSeconds;

        public TunedFloat SpotHoldSeconds => _spotHoldSeconds;
    }
}
