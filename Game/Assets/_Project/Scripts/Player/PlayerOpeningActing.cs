using CongQuaExpress.Systems;
using UnityEngine;

namespace CongQuaExpress.Player
{
    /// <summary>
    /// Visual only: while the opening system scene plays and the protagonist is seated, shows the acting sprites chosen by
    /// <see cref="OpeningActing"/> on the <c>Body</c> renderer (after <see cref="PlayerController"/> wrote the normal seated sprite).
    /// Listens to <see cref="StorySystemsHost.OpeningStepStarted"/> / <see cref="StorySystemsHost.OpeningEnded"/>. Changes no state.
    /// </summary>
    [DefaultExecutionOrder(100)]
    [RequireComponent(typeof(PlayerController))]
    public sealed class PlayerOpeningActing : MonoBehaviour
    {
        [SerializeField] private SpriteRenderer _body;
        [SerializeField] private Sprite _surprised;
        [SerializeField] private Sprite _lookLeft;
        [SerializeField] private Sprite _lookRight;

        private readonly OpeningActing _acting = new OpeningActing();
        private PlayerController _player;
        private StorySystemsHost _host;

        public OpeningActingPose Pose => _acting.Pose;

        private void Awake()
        {
            _player = GetComponent<PlayerController>();
            if (_body == null)
            {
                Transform body = transform.Find("Body");
                _body = body != null ? body.GetComponent<SpriteRenderer>() : null;
            }
        }

        private void OnEnable()
        {
            _host = FindAnyObjectByType<StorySystemsHost>();
            if (_host != null)
            {
                _host.OpeningStepStarted += OnStep;
                _host.OpeningEnded += _acting.End;
            }
        }

        private void OnDisable()
        {
            if (_host != null)
            {
                _host.OpeningStepStarted -= OnStep;
                _host.OpeningEnded -= _acting.End;
                _host = null;
            }

            _acting.End();
        }

        private void OnStep(OpeningSystemStep step) => _acting.OnStep(step.Kind);

        private void LateUpdate()
        {
            if (!_acting.IsActive)
            {
                return;
            }

            _acting.Tick(Time.unscaledDeltaTime); // the system window runs on unscaled time too
            if (_body == null || _player == null || _player.Pose != PlayerPose.Sitting)
            {
                return;
            }

            Sprite art = _acting.Pose switch
            {
                OpeningActingPose.Surprised => _surprised,
                OpeningActingPose.LookLeft => _lookLeft,
                OpeningActingPose.LookRight => _lookRight,
                _ => null,
            };
            if (art != null)
            {
                _body.sprite = art;
            }
        }
    }
}
