using CongQuaExpress.Systems;
using UnityEngine;

namespace CongQuaExpress.Train
{
    /// <summary>
    /// Visual only (user 2026-12-10, DL-560; amounts PROPOSED): the metro sways the camera for the whole game. While the train runs
    /// there is a very small constant vibration and, every 6 – 12 s, one short jolt (a rail joint). Both scale with
    /// <see cref="OutsideViewScroller.SpeedFactor"/>, so the view is still at a station. It only sets
    /// <see cref="CameraRig.ShakeOffset"/>; the follow / override logic and gameplay never see it. Scaled time: a paused game is still.
    /// Added at run time by <see cref="StorySystemsHost"/> next to the <see cref="CameraRig"/>.
    /// </summary>
    [RequireComponent(typeof(CameraRig))]
    public sealed class TrainCameraShake : MonoBehaviour
    {
        // World units (the view is 6.9 units high = 1080 px, so 1 unit is about 156 px at 1080p).
        public const float VibrationY = 0.006f;
        public const float VibrationX = 0.003f;
        public const float JoltY = 0.05f;
        public const float JoltX = 0.015f;
        public const float JoltMinGap = 6f;
        public const float JoltMaxGap = 12f;
        private const float JoltSeconds = 0.6f;

        private CameraRig _rig;
        private OutsideViewScroller _scroller;
        private float _searchCooldown;
        private float _time;
        private float _nextJolt;
        private float _joltAge = JoltSeconds;
        private float _joltStrength;

        private void Awake()
        {
            _rig = GetComponent<CameraRig>();
            _nextJolt = Random.Range(JoltMinGap * 0.5f, JoltMaxGap * 0.5f);
        }

        private void OnDisable()
        {
            if (_rig != null)
            {
                _rig.ShakeOffset = Vector2.zero;
            }
        }

        /// <summary>Starts a jolt now (debug; also used by the timer below).</summary>
        public void Jolt(float strength = 1f)
        {
            _joltAge = 0f;
            _joltStrength = strength;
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
            float speed = _scroller == null ? 1f : _scroller.SpeedFactor;
            _time += dt;
            _joltAge += dt;
            _nextJolt -= dt * speed;
            if (_nextJolt <= 0f)
            {
                _nextJolt = Random.Range(JoltMinGap, JoltMaxGap);
                Jolt(Random.Range(0.6f, 1f));
            }

            _rig.ShakeOffset = Offset(_time, speed, _joltAge, _joltStrength);
        }

        /// <summary>The camera offset at <paramref name="time"/>: vibration scaled by speed plus a fading jolt.</summary>
        public static Vector2 Offset(float time, float speed, float joltAge, float joltStrength)
        {
            speed = Mathf.Clamp01(speed);
            float x = VibrationX * (Mathf.PerlinNoise(time * 6f, 0.3f) * 2f - 1f);
            float y = VibrationY * (Mathf.PerlinNoise(0.7f, time * 13f) * 2f - 1f);
            var offset = new Vector2(x, y) * speed;
            if (joltAge >= 0f && joltAge < JoltSeconds)
            {
                // A quick drop and a few smaller bounces, fading out.
                float fadeOut = Mathf.Exp(-joltAge / 0.15f);
                float bounce = Mathf.Sin(2f * Mathf.PI * 8f * joltAge);
                offset += new Vector2(JoltX * Mathf.Sin(2f * Mathf.PI * 5f * joltAge), -JoltY * bounce) * (fadeOut * joltStrength * speed);
            }

            return offset;
        }
    }
}
