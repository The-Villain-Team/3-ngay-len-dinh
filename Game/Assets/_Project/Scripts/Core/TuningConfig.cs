using CongQuaExpress.Systems;
using UnityEngine;

namespace CongQuaExpress.Core
{
    /// <summary>
    /// Root of the shared tuning configuration (P1-04, option (b), DL-443): one asset that references one configuration asset per
    /// system. Systems read their section through this root, so every module reads the same source (P1-04 acceptance).
    /// Sections are added only when a task needs them; Prototype 1 currently has the Merit section only (P1-04 remains Partial).
    /// </summary>
    [CreateAssetMenu(fileName = "TuningConfig", menuName = "Cong Qua Express/Config/Tuning Config")]
    public sealed class TuningConfig : ScriptableObject
    {
        [SerializeField] private MeritConfig _merit;

        /// <summary>Merit award table (P1-27).</summary>
        public MeritConfig Merit => _merit;
    }
}
