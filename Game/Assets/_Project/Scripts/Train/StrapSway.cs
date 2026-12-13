using UnityEngine;

namespace CongQuaExpress.Train
{
    /// <summary>
    /// Visual only (user 2026-12-13, amounts PROPOSED): the hanging hand straps that are children of this transform swing gently
    /// while the train runs, each a little out of step with the others, and lean with inertia when the train slows down or
    /// speeds up (the train travels to +x, so braking swings the loops toward +x). Everything scales with
    /// <see cref="OutsideViewScroller.SpeedFactor"/>, so the straps hang still at a station once the lean has settled.
    /// It only turns each child around the top centre of its sprite (where the strap hangs from the rail), whatever the sprite
    /// pivot. On <c>Straps_Short</c> (the visible straps since the carriage v2 layout) and the hidden long strap rows.
    /// No collider, no gameplay.
    /// </summary>
    public sealed class StrapSway : MonoBehaviour
    {
        [Tooltip("Largest idle swing while cruising, in degrees.")]
        [Range(0f, 10f)] [SerializeField] private float _cruiseDegrees = 1.5f;
        [Tooltip("Roughly how many soft swings per second while cruising.")]
        [Range(0.05f, 2f)] [SerializeField] private float _rate = 0.4f;
        [Tooltip("Lean in degrees for a speed change of 1 (stop to full speed) per second; braking swings toward +x.")]
        [Range(0f, 40f)] [SerializeField] private float _inertiaDegrees = 12f;
        [Tooltip("Largest lean from inertia, in degrees.")]
        [Range(0f, 20f)] [SerializeField] private float _maxLeanDegrees = 7f;
        [Tooltip("Swing frequency of the lean spring, in swings per second.")]
        [Range(0.2f, 3f)] [SerializeField] private float _springHz = 0.8f;
        [Tooltip("Damping of the lean spring (0 = swings forever, 1 = no overshoot).")]
        [Range(0.05f, 1f)] [SerializeField] private float _damping = 0.25f;

        private Transform[] _straps;
        private Vector3[] _basePosition;
        private Quaternion[] _baseRotation;
        private Vector3[] _hang; // top centre of the sprite, in the strap's own (unscaled) space: the point it hangs from
        private float[] _seed;
        private OutsideViewScroller _scroller;
        private float _searchCooldown;
        private float _phase;
        private float _lastSpeed = -1f;
        private float _lean;
        private float _leanVelocity;

        private void Awake()
        {
            int count = transform.childCount;
            _straps = new Transform[count];
            _basePosition = new Vector3[count];
            _baseRotation = new Quaternion[count];
            _hang = new Vector3[count];
            _seed = new float[count];
            for (int i = 0; i < count; i++)
            {
                Transform strap = transform.GetChild(i);
                _straps[i] = strap;
                _basePosition[i] = strap.localPosition;
                _baseRotation[i] = strap.localRotation;
                var sr = strap.GetComponent<SpriteRenderer>();
                if (sr != null && sr.sprite != null)
                {
                    Bounds b = sr.sprite.bounds; // works whatever the sprite pivot is (long straps: top, short straps: bottom)
                    _hang[i] = new Vector3(b.center.x, b.max.y, 0f);
                }

                _seed[i] = i * 2.31f; // each strap drifts out of step with its neighbours
            }
        }

        private void OnDisable()
        {
            for (int i = 0; i < _straps.Length; i++)
            {
                if (_straps[i] != null) Apply(i, 0f);
            }
        }

        private void Update()
        {
            if (_scroller == null)
            {
                _searchCooldown -= Time.unscaledDeltaTime;
                if (_searchCooldown <= 0f)
                {
                    _searchCooldown = 1f;
                    _scroller = FindAnyObjectByType<OutsideViewScroller>();
                }
            }

            float dt = Time.deltaTime;
            if (dt <= 0f)
            {
                return; // paused
            }

            float speed = _scroller == null ? 1f : Mathf.Clamp01(_scroller.SpeedFactor);
            float acceleration = _lastSpeed < 0f ? 0f : (speed - _lastSpeed) / dt;
            _lastSpeed = speed;

            float target = Mathf.Clamp(-acceleration * _inertiaDegrees, -_maxLeanDegrees, _maxLeanDegrees);
            StepSpring(ref _lean, ref _leanVelocity, target, _springHz, _damping, dt);
            _phase += dt * _rate * (0.3f + 0.7f * speed);

            for (int i = 0; i < _straps.Length; i++)
            {
                if (_straps[i] == null) continue;
                Apply(i, Angle(_phase, _seed[i], speed, _cruiseDegrees) + _lean);
            }
        }

        /// <summary>The idle swing of one strap in degrees: smooth noise in [-1, 1] times the amount, scaled by speed.</summary>
        public static float Angle(float phase, float seed, float speed, float cruiseDegrees)
        {
            // PerlinNoise can overshoot [0, 1] slightly, so clamp to keep the swing inside its amount
            float n = Mathf.Clamp((Mathf.PerlinNoise(phase + seed, 0.61f) - 0.5f) * 2f, -1f, 1f);
            return n * cruiseDegrees * Mathf.Clamp01(speed);
        }

        /// <summary>One step of a damped spring that pulls <paramref name="value"/> toward <paramref name="target"/>.</summary>
        public static void StepSpring(ref float value, ref float velocity, float target, float hz, float damping, float dt)
        {
            dt = Mathf.Min(dt, 0.05f); // a frame hitch must not make the spring explode
            float omega = 2f * Mathf.PI * hz;
            float force = omega * omega * (target - value) - 2f * damping * omega * velocity;
            velocity += force * dt;
            value += velocity * dt;
        }

        /// <summary>Turns strap <paramref name="i"/> by <paramref name="degrees"/> around its hanging point, which stays fixed.</summary>
        private void Apply(int i, float degrees)
        {
            Transform t = _straps[i];
            Vector3 hang = Vector3.Scale(t.localScale, _hang[i]);
            Quaternion rotation = _baseRotation[i] * Quaternion.Euler(0f, 0f, degrees);
            t.localRotation = rotation;
            t.localPosition = _basePosition[i] + _baseRotation[i] * hang - rotation * hang;
        }
    }
}
