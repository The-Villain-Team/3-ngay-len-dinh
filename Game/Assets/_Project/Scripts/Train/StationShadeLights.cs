using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace CongQuaExpress.Train
{
    /// <summary>
    /// Visual only: dims and slightly cools the carriage's global lights while the train stands under the station roof
    /// (<see cref="StationPlatformView.Shade"/>), and brings them back as it leaves. Sits on <c>Prefabs/Train/LightingRig</c>;
    /// list only lights for the inside of the carriage (not <c>GL_Outside</c>: the platform outside stays in daylight).
    /// The sun patches are dimmed by <see cref="SunlightFlicker"/>.
    /// </summary>
    public sealed class StationShadeLights : MonoBehaviour
    {
        [Tooltip("Inside lights to shade (GL_Interior, GL_Characters, GL_Foreground).")]
        [SerializeField] private Light2D[] _lights = new Light2D[0];
        [Tooltip("Share of the brightness left under the station roof (0.9 = 10% darker).")]
        [Range(0.5f, 1f)] [SerializeField] private float _intensityAtStation = 0.9f;
        [Tooltip("Colour multiplied in under the roof (slightly blue = cooler shade).")]
        [SerializeField] private Color _tintAtStation = new Color(0.95f, 0.97f, 1.02f, 1f);

        private float[] _baseIntensity;
        private Color[] _baseColor;
        private StationPlatformView _platform;
        private float _searchCooldown;

        private void Awake()
        {
            _baseIntensity = new float[_lights.Length];
            _baseColor = new Color[_lights.Length];
            for (int i = 0; i < _lights.Length; i++)
            {
                if (_lights[i] == null) continue;
                _baseIntensity[i] = _lights[i].intensity;
                _baseColor[i] = _lights[i].color;
            }
        }

        private void OnDisable() => Apply(0f);

        private void Update()
        {
            if (_platform == null)
            {
                _searchCooldown -= Time.unscaledDeltaTime;
                if (_searchCooldown > 0f) return;
                _searchCooldown = 1f;
                _platform = FindAnyObjectByType<StationPlatformView>();
                if (_platform == null) return;
            }

            Apply(_platform.Shade, _platform.WeatherDay);
        }

        private void Apply(float shade, int day = 1)
        {
            if (_baseIntensity == null) return;
            Color daylight = day switch
            {
                2 => new Color(0.89f, 0.95f, 1.02f),
                3 => new Color(1.08f, 0.96f, 0.88f),
                4 => new Color(1.03f, 0.96f, 1.06f),
                _ => Color.white
            };
            for (int i = 0; i < _lights.Length; i++)
            {
                if (_lights[i] == null) continue;
                _lights[i].intensity = _baseIntensity[i] * Mathf.Lerp(1f, _intensityAtStation, shade);
                Color tinted = _baseColor[i] * _tintAtStation;
                tinted.a = _baseColor[i].a;
                _lights[i].color = Color.Lerp(_baseColor[i] * daylight, tinted, shade);
            }
        }
    }
}
