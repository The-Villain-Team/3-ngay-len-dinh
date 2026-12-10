using System;
using UnityEngine;

namespace CongQuaExpress.NPC
{
    /// <summary>
    /// Visual only: a small idle loop that swaps a renderer between a few drawn frames, each held for a random time in
    /// [<c>_minHold</c>, <c>_maxHold</c>] so passengers next to each other never move in step (phone scrolling, typing, ...).
    /// With a <see cref="NpcSeatPose"/> gate it runs only while that NPC is seated (its seated sprite should be frame 0);
    /// otherwise always. Raises <see cref="FrameChanged"/> for synced effects (<see cref="ScreenGlow"/>). Changes no state.
    /// </summary>
    [DefaultExecutionOrder(100)]
    public sealed class SpriteFrameLoop : MonoBehaviour
    {
        [SerializeField] private SpriteRenderer _target;
        [SerializeField] private Sprite[] _frames = new Sprite[0];
        [Tooltip("Shortest time one frame stays on screen (s).")]
        [SerializeField] private float _minHold = 0.6f;
        [Tooltip("Longest time one frame stays on screen (s).")]
        [SerializeField] private float _maxHold = 1.6f;
        [Tooltip("Optional: loop only while this NPC is seated.")]
        [SerializeField] private NpcSeatPose _gate;

        private int _frame;
        private float _left;
        private bool _running;

        /// <summary>Raised with the new frame index each time the shown frame changes (also when the loop starts).</summary>
        public event Action<int> FrameChanged;

        public int Frame => _frame;

        public bool IsRunning => _running;

        /// <summary>Pure rule (tests): the next frame index, wrapping around.</summary>
        public static int NextFrame(int frame, int count) => count <= 0 ? 0 : (frame + 1) % count;

        /// <summary>Pure rule (tests): a hold time from a 0..1 roll, clamped so min ≤ max and both ≥ 0.05 s.</summary>
        public static float HoldFor(float roll, float minHold, float maxHold)
        {
            float lo = Mathf.Max(0.05f, Mathf.Min(minHold, maxHold));
            float hi = Mathf.Max(lo, Mathf.Max(minHold, maxHold));
            return Mathf.Lerp(lo, hi, Mathf.Clamp01(roll));
        }

        private void Awake()
        {
            if (_target == null)
            {
                _target = GetComponent<SpriteRenderer>();
            }
        }

        private void OnDisable()
        {
            _running = false;
        }

        private void LateUpdate()
        {
            bool run = _target != null && _frames != null && _frames.Length > 0 && (_gate == null || _gate.IsSitting);
            if (!run)
            {
                _running = false;
                return;
            }

            if (!_running)
            {
                _running = true;
                _frame = 0;
                _left = HoldFor(UnityEngine.Random.value, _minHold, _maxHold);
                Show();
                return;
            }

            _left -= Time.deltaTime;
            if (_left <= 0f)
            {
                _frame = NextFrame(_frame, _frames.Length);
                _left = HoldFor(UnityEngine.Random.value, _minHold, _maxHold);
                Show();
            }
            else if (_frames[_frame] != null && _target.sprite != _frames[_frame])
            {
                _target.sprite = _frames[_frame]; // someone else rewrote the sprite this frame
            }
        }

        private void Show()
        {
            if (_frames[_frame] != null)
            {
                _target.sprite = _frames[_frame];
            }

            FrameChanged?.Invoke(_frame);
        }
    }
}
