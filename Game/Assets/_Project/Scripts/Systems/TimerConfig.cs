using CongQuaExpress.Core;
using UnityEngine;

namespace CongQuaExpress.Systems
{
    /// <summary>
    /// Timer section of the shared tuning configuration (P1-04). Duration only: the Timer (P1-39) is not built yet and its
    /// start moment is TBD (GD-09). The duration is configurable and not finalized (DL-210).
    /// </summary>
    [CreateAssetMenu(fileName = "TimerConfig", menuName = "Cong Qua Express/Config/Timer Config")]
    public sealed class TimerConfig : ScriptableObject
    {
        [Tooltip("Day 1 timer duration, seconds. GDD §12.2 first trial 3 min; 5 min is the stated alternative (DL-210).")]
        [SerializeField] private TunedFloat _durationSeconds;

        public TunedFloat DurationSeconds => _durationSeconds;
    }
}
