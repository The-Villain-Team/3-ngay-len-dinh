using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace CongQuaExpress.Train
{
    /// <summary>
    /// Visual only: makes the sun patches in the carriage (<c>Carriage/TrainArt/Lighting/SunPatches</c>) wobble softly while the train
    /// is moving, as sunlight does when it passes houses and trees, and hold steady when the train stands at a station.
    /// The amount follows <see cref="OutsideViewScroller.SpeedFactor"/>. It changes light intensity only, never gameplay state.
    /// <para>Kept gentle on purpose (small, slow, smooth) so it never reads as a flashing light.</para>
    /// </summary>
    public sealed class SunlightFlicker : MonoBehaviour
    {
        [Tooltip("Largest brightness change while cruising, as a share of the base intensity (0.12 = plus/minus 12%).")]
        [Range(0f, 0.3f)] [SerializeField] private float _depth = 0.12f;
        [Tooltip("Roughly how many soft swings per second while cruising.")]
        [Range(0.1f, 2f)] [SerializeField] private float _rate = 0.55f;
        [Tooltip("Share of the sunlight left while the train stands under the station roof (0.3 = 30%).")]
        [Range(0f, 1f)] [SerializeField] private float _stationSunLevel = 0.3f;
        [Tooltip("Seconds between searches for the outside-view scroller (the scene may build it late).")]
        [SerializeField] private float _searchInterval = 1f;

        private Light2D[] _lights;
        private float[] _baseIntensity;
        private float[] _seed;
        private OutsideViewScroller _scroller;
        private StationPlatformView _platform;
        private float _sunLevel = 1f;
        private float _searchCooldown;
        private float _phase;

        private void Awake()
        {
            _lights = GetComponentsInChildren<Light2D>(true);
            _baseIntensity = new float[_lights.Length];
            _seed = new float[_lights.Length];
            for (int i = 0; i < _lights.Length; i++)
            {
                _baseIntensity[i] = _lights[i].intensity;
                _seed[i] = i * 3.17f; // each patch drifts out of step with the others
            }
        }

        private void OnDisable()
        {
            _sunLevel = 1f;
            Apply(0f);
        }

        private void Update()
        {
            if (_scroller == null || _platform == null)
            {
                _searchCooldown -= Time.unscaledDeltaTime;
                if (_searchCooldown <= 0f)
                {
                    _searchCooldown = _searchInterval;
                    if (_scroller == null) _scroller = FindAnyObjectByType<OutsideViewScroller>();
                    if (_platform == null) _platform = FindAnyObjectByType<StationPlatformView>();
                }
            }

            // the station roof blocks the sun: fade the patches while the platform slides over the windows
            float sunlight = (_scroller != null ? _scroller.WeatherDay : 1) switch
            {
                2 => 0f,
                3 => 1.12f,
                4 => 0.75f,
                _ => 1f
            };
            _sunLevel = sunlight * Mathf.Lerp(1f, _stationSunLevel, _platform == null ? 0f : _platform.Shade);
            float speed = _scroller == null ? 1f : _scroller.SpeedFactor;
            _phase += Time.deltaTime * _rate * (0.3f + 0.7f * speed); // slower swings when slowing down
            Apply(speed);
        }

        private void Apply(float speed)
        {
            for (int i = 0; i < _lights.Length; i++)
            {
                if (_lights[i] == null) continue;
                // smooth noise in [-1, 1]; the child "OnCharacters" lights follow the same swing as their patch
                float n = (Mathf.PerlinNoise(_phase + _seed[i], 0.37f) - 0.5f) * 2f;
                _lights[i].intensity = _baseIntensity[i] * _sunLevel * (1f + n * _depth * speed);
            }
        }
    }
}
