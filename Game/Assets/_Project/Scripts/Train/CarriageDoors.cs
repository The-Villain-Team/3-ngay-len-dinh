using UnityEngine;

namespace CongQuaExpress.Train
{
    /// <summary>
    /// Visual only: slides the door leaves of one carriage (<c>Carriage/TrainArt/Doors/Door_n/LeafL</c>, <c>LeafR</c>) open while the
    /// train stands at a station and shut again before it leaves. It follows the <see cref="OutsideViewScroller"/> stop: the doors
    /// wait until the train has fully stopped (<see cref="OutsideViewScroller.Phase.Stopped"/>) plus <see cref="_openDelay"/>, and are
    /// closed <see cref="_closedBeforeDeparture"/> seconds before the scroller starts accelerating. Never changes gameplay state.
    /// <para>Setup (user 2026-12-12, PROPOSED): each door has an <c>Opening</c> SpriteMask the size of the doorway. The leaves (and their
    /// glass) are <c>VisibleInsideMask</c>, so they vanish into the wall as they slide; the painted <c>Frame</c> and the carriage
    /// <c>Wall_Lower</c> / <c>Wall_Upper</c> are <c>VisibleOutsideMask</c>, so the open doorway shows the outside view (station
    /// platform + <c>PlatformBase</c>). A new sprite with <c>VisibleInsideMask</c> anywhere in a scene would also show only in doorways.</para>
    /// </summary>
    public sealed class CarriageDoors : MonoBehaviour
    {
        [Tooltip("Left leaves (slide to the left when opening).")]
        [SerializeField] private Transform[] _leftLeaves = new Transform[0];
        [Tooltip("Right leaves (slide to the right when opening).")]
        [SerializeField] private Transform[] _rightLeaves = new Transform[0];
        [Tooltip("World units each leaf slides (about one leaf width, so it disappears into the wall).")]
        [SerializeField] private float _slide = 1.45f;
        [Tooltip("Seconds after the train has fully stopped before the doors start to open.")]
        [Min(0f)] [SerializeField] private float _openDelay = 0.6f;
        [Tooltip("Seconds to open.")]
        [Min(0.05f)] [SerializeField] private float _openSeconds = 1.1f;
        [Tooltip("Seconds to close.")]
        [Min(0.05f)] [SerializeField] private float _closeSeconds = 1.1f;
        [Tooltip("The doors are fully shut this many seconds before the train starts moving again.")]
        [Min(0f)] [SerializeField] private float _closedBeforeDeparture = 0.8f;

        private float[] _leftClosedX;
        private float[] _rightClosedX;
        private OutsideViewScroller _scroller;
        private float _searchCooldown;
        private float _stoppedFor;
        private float _open;

        /// <summary>0 = shut, 1 = fully open (before easing).</summary>
        public float Openness => _open;

        /// <summary>
        /// Whether the doors should be (or become) open: only while stopped, after <paramref name="openDelay"/> seconds standing,
        /// and while there is still time to close them before the departure.
        /// </summary>
        public static bool WantsOpen(OutsideViewScroller.Phase phase, float stoppedFor, float secondsToDeparture,
            float openDelay, float closeSeconds, float closedBeforeDeparture) =>
            phase == OutsideViewScroller.Phase.Stopped
            && stoppedFor >= openDelay
            && secondsToDeparture > closeSeconds + closedBeforeDeparture;

        private void Awake()
        {
            _leftClosedX = ClosedX(_leftLeaves);
            _rightClosedX = ClosedX(_rightLeaves);
        }

        private void OnDisable()
        {
            _open = 0f;
            _stoppedFor = 0f;
            Apply(0f);
        }

        private void Update()
        {
            if (_scroller == null)
            {
                _searchCooldown -= Time.unscaledDeltaTime;
                if (_searchCooldown > 0f) return;
                _searchCooldown = 1f;
                _scroller = FindAnyObjectByType<OutsideViewScroller>();
                if (_scroller == null) return;
            }

            float dt = Time.deltaTime;
            OutsideViewScroller.Phase phase = _scroller.CurrentPhase;
            _stoppedFor = phase == OutsideViewScroller.Phase.Stopped ? _stoppedFor + dt : 0f;
            bool open = WantsOpen(phase, _stoppedFor, _scroller.PhaseSecondsLeft, _openDelay, _closeSeconds, _closedBeforeDeparture);
            _open = Mathf.MoveTowards(_open, open ? 1f : 0f, dt / (open ? _openSeconds : _closeSeconds));
            Apply(Smooth(_open));
        }

        private void Apply(float eased)
        {
            Slide(_leftLeaves, _leftClosedX, -_slide * eased);
            Slide(_rightLeaves, _rightClosedX, _slide * eased);
        }

        private static void Slide(Transform[] leaves, float[] closedX, float dx)
        {
            if (leaves == null || closedX == null) return;
            for (int i = 0; i < leaves.Length && i < closedX.Length; i++)
            {
                if (leaves[i] == null) continue;
                Vector3 p = leaves[i].localPosition;
                leaves[i].localPosition = new Vector3(closedX[i] + dx, p.y, p.z);
            }
        }

        private static float[] ClosedX(Transform[] leaves)
        {
            var x = new float[leaves == null ? 0 : leaves.Length];
            for (int i = 0; i < x.Length; i++) x[i] = leaves[i] == null ? 0f : leaves[i].localPosition.x;
            return x;
        }

        private static float Smooth(float t)
        {
            t = Mathf.Clamp01(t);
            return t * t * (3f - 2f * t);
        }
    }
}
