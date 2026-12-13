using UnityEngine;

namespace CongQuaExpress.NPC
{
    /// <summary>
    /// Visual only: every [<c>_minInterval</c>, <c>_maxInterval</c>] seconds plays a short fixed sequence of frames on a renderer, then
    /// gives it back to the idle <see cref="SpriteFrameLoop"/> (paused while the burst plays). First user: the day-3 football kid
    /// jumps off his seat and lands with his back to the viewer showing his number 7 (user 2026-12-13, every 8-12 s). Changes no state.
    /// </summary>
    [DefaultExecutionOrder(110)]
    public sealed class SpriteBurst : MonoBehaviour
    {
        [SerializeField] private SpriteRenderer _target;
        [Tooltip("Idle loop paused while the burst plays (restarts from its first frame afterwards).")]
        [SerializeField] private SpriteFrameLoop _idleLoop;
        [Tooltip("Burst frames in order.")]
        [SerializeField] private Sprite[] _frames = new Sprite[0];
        [Tooltip("Seconds each burst frame stays on screen (same order as Frames; missing entries use the last one).")]
        [SerializeField] private float[] _durations = new float[0];
        [Tooltip("Shortest wait between two bursts (s).")]
        [SerializeField] private float _minInterval = 8f;
        [Tooltip("Longest wait between two bursts (s).")]
        [SerializeField] private float _maxInterval = 12f;

        private float _wait;
        private float _clock;
        private bool _playing;

        public bool IsPlaying => _playing;

        /// <summary>Pure rule (tests): a wait from a 0..1 roll, clamped so min ≤ max and both ≥ 0.5 s.</summary>
        public static float WaitFor(float roll, float minInterval, float maxInterval)
        {
            float lo = Mathf.Max(0.5f, Mathf.Min(minInterval, maxInterval));
            float hi = Mathf.Max(lo, Mathf.Max(minInterval, maxInterval));
            return Mathf.Lerp(lo, hi, Mathf.Clamp01(roll));
        }

        /// <summary>Pure rule (tests): seconds frame <paramref name="index"/> is held (last given duration for missing entries, ≥ 0.05 s; 0.2 s without any).</summary>
        public static float DurationOf(int index, float[] durations)
        {
            if (durations == null || durations.Length == 0)
            {
                return 0.2f;
            }

            return Mathf.Max(0.05f, durations[Mathf.Clamp(index, 0, durations.Length - 1)]);
        }

        /// <summary>Pure rule (tests): the burst frame shown <paramref name="seconds"/> after the burst started, or -1 once it is over.</summary>
        public static int FrameAt(float seconds, int frameCount, float[] durations)
        {
            float t = Mathf.Max(0f, seconds);
            for (int i = 0; i < frameCount; i++)
            {
                t -= DurationOf(i, durations);
                if (t < 0f)
                {
                    return i;
                }
            }

            return -1;
        }

        private void Awake()
        {
            if (_target == null)
            {
                _target = GetComponent<SpriteRenderer>();
            }

            if (_idleLoop == null)
            {
                _idleLoop = GetComponent<SpriteFrameLoop>();
            }
        }

        private void OnEnable()
        {
            _wait = WaitFor(Random.value, _minInterval, _maxInterval);
        }

        private void OnDisable()
        {
            if (_playing)
            {
                Stop();
            }
        }

        private void LateUpdate()
        {
            if (_target == null || _frames == null || _frames.Length == 0)
            {
                return;
            }

            if (!_playing)
            {
                _wait -= Time.deltaTime;
                if (_wait > 0f)
                {
                    return;
                }

                _playing = true;
                _clock = 0f;
                if (_idleLoop != null)
                {
                    _idleLoop.enabled = false;
                }
            }
            else
            {
                _clock += Time.deltaTime;
            }

            int frame = FrameAt(_clock, _frames.Length, _durations);
            if (frame < 0)
            {
                Stop();
                return;
            }

            if (_frames[frame] != null)
            {
                _target.sprite = _frames[frame];
            }
        }

        private void Stop()
        {
            _playing = false;
            _wait = WaitFor(Random.value, _minInterval, _maxInterval);
            if (_idleLoop != null)
            {
                _idleLoop.enabled = true; // restarts on its first frame (the seated pose)
            }
        }
    }
}
