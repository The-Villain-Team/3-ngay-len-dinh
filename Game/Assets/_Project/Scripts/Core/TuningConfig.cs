using CongQuaExpress.Interaction;
using CongQuaExpress.NPC;
using CongQuaExpress.Player;
using CongQuaExpress.Systems;
using CongQuaExpress.UI;
using UnityEngine;

namespace CongQuaExpress.Core
{
    /// <summary>
    /// Root of the shared tuning configuration (P1-04, option (b), DL-443): one asset that references one configuration asset per
    /// system. Systems read their section through this root, so every module reads the same source (P1-04 acceptance).
    /// Sections: Merit (P1-27), UI (P1-21), Player, Stamina, Interaction, Camera, Investigate, Timer (train-slice work package), and
    /// Npc (P1-29), Events (P1-28) (Báo package).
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
        [SerializeField] private NpcConfig _npc;
        [SerializeField] private EventConfig _events;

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

        /// <summary>NPC walk speed (P1-29).</summary>
        public NpcConfig Npc => _npc;

        /// <summary>Temporary station-arrival stub delay (P1-28, DL-474); later the Báo safety timeouts (P1-33).</summary>
        public EventConfig Events => _events;
    }
}
