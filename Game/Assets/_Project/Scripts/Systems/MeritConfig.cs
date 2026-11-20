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

        public IReadOnlyList<MeritAwardDefinition> Awards => _awards;
    }
}
