using CongQuaExpress.Core;
using CongQuaExpress.Train;
using UnityEngine;

namespace CongQuaExpress.Systems
{
    /// <summary>
    /// Gameplay camera (P1-16 follow and bounds, P1-17 override). Small custom script, no Cinemachine (TA-08 recommendation).
    /// <list type="bullet">
    /// <item>Follow: horizontal only (DL-202); the centre x is clamped so the view never leaves the train's inner ends
    /// (<see cref="TrainLayout.MinX"/> … <see cref="TrainLayout.MaxX"/>), using the real aspect ratio. Size, centre height and
    /// smoothing come from <see cref="CameraConfig"/>. The clamp is widened by <see cref="CameraConfig.EndMargin"/> at both
    /// ends so the end-wall art is visible (DL-546).</item>
    /// <item>Override: <see cref="Overrides"/> (<see cref="ICameraOverride"/>). The newest override is shown unclamped; when the
    /// last one is disposed the camera returns to the follow view, so it can never stay on a Focus/Ending view.</item>
    /// </list>
    /// </summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(Camera))]
    public sealed class CameraRig : MonoBehaviour
    {
        [SerializeField] private TuningConfig _tuning;
        [SerializeField] private Transform _target;
        [SerializeField] private TrainLayout _bounds;

        private readonly CameraOverrideStack _overrides = new CameraOverrideStack();
        private Camera _camera;
        private Vector2 _velocity;
        private float _sizeVelocity;
        private Vector2 _center;
        private bool _hasCenter;

        public ICameraOverride Overrides => _overrides;

        public CameraOverrideStack OverrideStack => _overrides;

        /// <summary>
        /// Visual sway added on top of the computed view (train shake, DL-560). Not part of the follow / smoothing state, so it never
        /// drifts the camera; zero when nothing shakes.
        /// </summary>
        public Vector2 ShakeOffset { get; set; }

        /// <summary>The view the camera is moving to this frame (debug / tests).</summary>
        public CameraView DesiredView { get; private set; }

        private CameraConfig Config => _tuning != null ? _tuning.Camera : null;

        /// <summary>Jumps to the desired view without smoothing (scene start, tests).</summary>
        public void SnapToDesired()
        {
            DesiredView = ComputeDesired();
            Apply(DesiredView.Center, DesiredView.OrthographicSize);
            _velocity = Vector2.zero;
            _sizeVelocity = 0f;
        }

        private void Awake()
        {
            _camera = GetComponent<Camera>();
            if (Config == null)
            {
                Debug.LogError("[CameraRig] TuningConfig with a Camera section is not assigned.", this);
            }
        }

        private void Start()
        {
            SnapToDesired();
        }

        private void LateUpdate()
        {
            if (Config == null)
            {
                return;
            }

            DesiredView = ComputeDesired();
            float smooth = Mathf.Max(0f, Config.SmoothTime.Value);
            if (smooth <= 0f)
            {
                Apply(DesiredView.Center, DesiredView.OrthographicSize);
                return;
            }

            Vector2 current = _hasCenter ? _center : (Vector2)transform.position;
            Vector2 center = Vector2.SmoothDamp(current, DesiredView.Center, ref _velocity, smooth, Mathf.Infinity, Time.unscaledDeltaTime);
            float size = Mathf.SmoothDamp(_camera.orthographicSize, DesiredView.OrthographicSize, ref _sizeVelocity, smooth,
                Mathf.Infinity, Time.unscaledDeltaTime);
            if (!_overrides.HasOverride)
            {
                // Smoothing must not show the outside of the train either.
                center.x = ClampX(center.x, size);
            }

            Apply(center, size);
        }

        private CameraView ComputeDesired()
        {
            float baseSize = Config != null ? Config.OrthographicSize.Value : _camera.orthographicSize;
            if (_overrides.HasOverride)
            {
                CameraView view = _overrides.Current;
                return new CameraView(view.Center, view.OrthographicSize > 0f ? view.OrthographicSize : baseSize);
            }

            float targetX = _target != null ? _target.position.x : transform.position.x;
            float centerY = Config != null ? Config.ViewCenterY.Value : transform.position.y;
            return new CameraView(new Vector2(ClampX(targetX, baseSize), centerY), baseSize);
        }

        private float ClampX(float x, float size)
        {
            if (_bounds == null)
            {
                return x;
            }

            float halfWidth = size * (_camera != null ? _camera.aspect : 16f / 9f);
            float margin = Config != null ? Mathf.Max(0f, Config.EndMargin.Value) : 0f;
            return CameraFollowMath.ClampCenterX(x, halfWidth, _bounds.MinX - margin, _bounds.MaxX + margin);
        }

        private void Apply(Vector2 center, float size)
        {
            _center = center;
            _hasCenter = true;
            transform.position = new Vector3(center.x + ShakeOffset.x, center.y + ShakeOffset.y, transform.position.z);
            if (size > 0f)
            {
                _camera.orthographicSize = size;
            }
        }
    }
}
