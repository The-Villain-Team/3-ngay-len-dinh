using CongQuaExpress.Interaction;
using CongQuaExpress.Player;
using CongQuaExpress.Systems;
using CongQuaExpress.UI;
using UnityEngine;

namespace CongQuaExpress.Core
{
    /// <summary>
    /// Root of the shared tuning configuration (P1-04, option (b), DL-443): one asset that references one configuration asset per
    /// system. Systems read their section through this root, so every module reads the same source (P1-04 acceptance).
    /// Sections: Merit (P1-27), UI (P1-21), and Player, Stamina, Interaction, Camera, Investigate, Timer (train-slice work package).
    /// Every value carries a <see cref="ConfigValueStatus"/> and a source; the values live only in the assets.
    /// </summary>
    [CreateAssetMenu(fileName = "TuningConfig", menuName = "Cong Qua Express/Config/Tuning Config")]
    public sealed class TuningConfig : ScriptableObject
    {
        [SerializeField] private MeritConfig _merit;
        [SerializeField] private UiConfig _ui;
        [SerializeField] private PlayerConfig _player;
        [SerializeField] private StaminaConfig _stamina;
        [SerializeField] private InteractionConfig _interaction;
        [SerializeField] private CameraConfig _camera;
        [SerializeField] private InvestigateConfig _investigate;
        [SerializeField] private TimerConfig _timer;

        /// <summary>Merit award table (P1-27).</summary>
        public MeritConfig Merit => _merit;

        /// <summary>UI timings (P1-21).</summary>
        public UiConfig Ui => _ui;

        /// <summary>Movement, hold-to-stand, stand-up, sit reach (P1-12 – P1-14).</summary>
        public PlayerConfig Player => _player;

        /// <summary>Stamina values and speed bands (P1-15).</summary>
        public StaminaConfig Stamina => _stamina;

        /// <summary>Interaction range (P1-20; GD-05).</summary>
        public InteractionConfig Interaction => _interaction;

        /// <summary>Camera framing and smoothing (P1-16, P1-17).</summary>
        public CameraConfig Camera => _camera;

        /// <summary>Spot hold duration (consumer P1-30, not built yet).</summary>
        public InvestigateConfig Investigate => _investigate;

        /// <summary>Timer duration (consumer P1-39, not built yet).</summary>
        public TimerConfig Timer => _timer;
    }
}
