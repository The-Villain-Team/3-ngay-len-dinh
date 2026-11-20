using CongQuaExpress.Core;
using UnityEngine;

namespace CongQuaExpress.Player
{
    /// <summary>
    /// Player section of the shared tuning configuration (P1-04, DL-443): movement and stand/sit timing (P1-12 – P1-14).
    /// Values, statuses and sources live only in the asset (<c>Data/PlayerConfig.asset</c>); catalogue in ARCHITECTURE §1.9.
    /// </summary>
    [CreateAssetMenu(fileName = "PlayerConfig", menuName = "Cong Qua Express/Config/Player Config")]
    public sealed class PlayerConfig : ScriptableObject
    {
        [Tooltip("Horizontal walking speed at full stamina speed, units per second (1 unit = 1 Rev B grid unit, DL-412).")]
        [SerializeField] private TunedFloat _moveSpeed;

        [Tooltip("How long W / Up arrow must be held while seated before standing up, seconds (DL-203, DL-407).")]
        [SerializeField] private TunedFloat _holdToStandSeconds;

        [Tooltip("Duration of the stand-up (StandingUp lock held), seconds (GDD §4.4).")]
        [SerializeField] private TunedFloat _standUpSeconds;

        [Tooltip("S / Down arrow sits on a free seat whose anchor is at most this far away horizontally, units (GD-10).")]
        [SerializeField] private TunedFloat _sitReach;

        public TunedFloat MoveSpeed => _moveSpeed;

        public TunedFloat HoldToStandSeconds => _holdToStandSeconds;

        public TunedFloat StandUpSeconds => _standUpSeconds;

        public TunedFloat SitReach => _sitReach;
    }
}
