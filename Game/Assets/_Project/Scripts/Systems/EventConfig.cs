using CongQuaExpress.Core;
using UnityEngine;

namespace CongQuaExpress.Systems
{
    /// <summary>
    /// Event section of the shared tuning configuration (P1-04 / P1-28, DL-443, DL-484). Holds the delay of the temporary
    /// station-arrival stub (DL-474) until the train journey (P1-40) provides real station timing (GD-06 stays open). The Báo safety
    /// timeouts are added here by P1-33.
    /// </summary>
    [CreateAssetMenu(fileName = "EventConfig", menuName = "Cong Qua Express/Config/Event Config")]
    public sealed class EventConfig : ScriptableObject
    {
        [Tooltip("Seconds after scene start until the temporary stub reports arrival at the station after Bến Thành (DL-474). " +
                 "Not a station timing: GD-06 is open.")]
        [SerializeField] private TunedFloat _stationStubDelaySeconds;

        public TunedFloat StationStubDelaySeconds => _stationStubDelaySeconds;
    }
}
