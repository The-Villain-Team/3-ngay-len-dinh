using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace CongQuaExpress.NPC
{
    /// <summary>
    /// Visual only: the soft light of a phone / laptop screen on a passenger's face (mission "intro gameplay", user 2026-12-10).
    /// Each frame change of the linked <see cref="SpriteFrameLoop"/> picks a new target brightness (the screen content changes);
    /// the light then eases toward it, so it brightens and dims smoothly and never flashes. While the loop is not running
    /// (e.g. the NPC stands up) the light fades out. Values PROPOSED.
    /// </summary>
    [RequireComponent(typeof(Light2D))]
    public sealed class ScreenGlow : MonoBehaviour
    {
        [SerializeField] private SpriteFrameLoop _loop;
        [Tooltip("Dimmest screen (light intensity).")]
        [SerializeField] private float _low = 0.35f;
        [Tooltip("Brightest screen (light intensity).")]
        [SerializeField] private float _high = 0.75f;
        [Tooltip("Seconds to ease most of the way to a new brightness (larger = softer).")]
        [SerializeField] private float _easeSeconds = 0.35f;

        private Light2D _light;
        private float _goal;

        /// <summary>Pure rule (tests): one easing step toward the goal, frame-rate independent, never overshooting.</summary>
        public static float Ease(float current, float goal, float deltaTime, float easeSeconds)
        {
            if (easeSeconds <= 0f)
            {
                return goal;
            }

            float k = 1f - Mathf.Exp(-3f * Mathf.Max(0f, deltaTime) / easeSeconds);
            return Mathf.Lerp(current, goal, k);
        }

        private void Awake()
        {
            _light = GetComponent<Light2D>();
            _light.intensity = 0f;
        }

        private void OnEnable()
        {
            if (_loop != null)
            {
                _loop.FrameChanged += OnFrame;
            }
        }

        private void OnDisable()
        {
            if (_loop != null)
            {
                _loop.FrameChanged -= OnFrame;
            }
        }

        private void OnFrame(int frame) => _goal = Random.Range(_low, _high);

        private void Update()
        {
            float goal = _loop != null && _loop.IsRunning ? _goal : 0f;
            _light.intensity = Ease(_light.intensity, goal, Time.deltaTime, _easeSeconds);
        }
    }
}
