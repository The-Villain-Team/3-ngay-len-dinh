using CongQuaExpress.Core;
using CongQuaExpress.Player;
using CongQuaExpress.UI;
using UnityEngine;

namespace CongQuaExpress.Interaction
{
    /// <summary>
    /// Scene wrapper of the interaction router (P1-20): creates the <see cref="InteractionRouter"/> with the shared range config,
    /// connects Too Far rejections to the toast (P1-21) and seat clicks to the player's sit request (P1-14 / P1-18).
    /// NPC clicks are handled by whoever owns the dialogue runner (<c>NpcDialogueHandler</c>; wired in the test scene).
    /// </summary>
    [DisallowMultipleComponent]
    [DefaultExecutionOrder(-50)]
    public sealed class InteractionRouterHost : MonoBehaviour
    {
        [SerializeField] private GameStateHost _gameStateHost;
        [SerializeField] private PlayerController _player;
        [SerializeField] private TuningConfig _tuning;
        [SerializeField] private ToastView _toast;

        private InteractionRouter _router;
        private TooFarToastRelay _tooFar;
        private SeatClickHandler _seatClicks;

        public InteractionRouter Router
        {
            get
            {
                EnsureCreated();
                return _router;
            }
        }

        /// <summary>The protagonist (mouse-only control target, DL-529).</summary>
        public PlayerController Player => _player;

        public SeatClickHandler SeatClicks
        {
            get
            {
                EnsureCreated();
                return _seatClicks;
            }
        }

        private void Awake()
        {
            EnsureCreated();
        }

        private void OnDestroy()
        {
            _tooFar?.Dispose();
            _seatClicks?.Dispose();
        }

        private void EnsureCreated()
        {
            if (_router != null)
            {
                return;
            }

            InteractionConfig config = _tuning != null ? _tuning.Interaction : null;
            if (config == null)
            {
                Debug.LogError("[InteractionRouterHost] TuningConfig with an Interaction section is not assigned.", this);
            }

            _router = new InteractionRouter(_gameStateHost.InputLock, _player,
                seated => config != null ? config.GetRange(seated) : 0f);
            if (_toast != null)
            {
                _tooFar = new TooFarToastRelay(_router, _toast);
            }
            else
            {
                Debug.LogError("[InteractionRouterHost] ToastView is not assigned; Too Far cannot be shown.", this);
            }

            _seatClicks = new SeatClickHandler(_router, _player.RequestSit);
        }
    }
}
