using CongQuaExpress.Systems;
using UnityEngine;

namespace CongQuaExpress.Train
{
    /// <summary>
    /// Visual only: drifts the tiled view outside the windows (<c>Prefabs/Train/OutsideView</c>) so the train looks like it is moving,
    /// and brings it to a short stop each time the journey reports a station (<see cref="TrainJourney.StationArrived"/>). It never
    /// changes the journey, time or any gameplay state; without a <see cref="StorySystemsHost"/> in the scene it just drifts.
    /// <para>The renderer must be <c>Tiled</c> and at least one tile wider than the screen: the offset wraps every tile width, which
    /// looks the same as not moving it back.</para>
    /// </summary>
    [RequireComponent(typeof(SpriteRenderer))]
    public sealed class OutsideViewScroller : MonoBehaviour
    {
        [Tooltip("Cruising speed of the far scenery, in world units per second (positive = scenery moves left).")]
        [SerializeField] private float _cruiseSpeed = 0.45f;
        [Tooltip("Seconds to slow down to a stop when a station is reached.")]
        [SerializeField] private float _brakeSeconds = 2.5f;
        [Tooltip("Seconds the scenery stays still at a station.")]
        [SerializeField] private float _dwellSeconds = 3f;
        [Tooltip("Seconds to speed back up after a station.")]
        [SerializeField] private float _accelerateSeconds = 3f;
        [SerializeField] private Shader _weatherShader;

        private Material _daylight;
        private Material _weather;
        public int WeatherDay { get; private set; } = 1;
        internal int? PreviewDay { get; set; }
        internal int? PreviewLayout { get; set; }
        public Material WeatherMaterial => _weather;

        /// <summary>Where the train is in a station stop.</summary>
        public enum Phase { Cruising, Braking, Stopped, Accelerating }

        private SpriteRenderer _renderer;
        private StorySystemsHost _host;
        private TrainJourney _journey;
        private Vector3 _basePosition;
        private float _offset;
        private float _speedFactor = 1f;
        private float _phaseTime;
        private float _searchCooldown;
        private Phase _phase = Phase.Cruising;
        private int _stationIndex = -1;

        /// <summary>Current speed as a share of the cruising speed (0 = stopped).</summary>
        public float SpeedFactor => _speedFactor;

        /// <summary>Current part of the station stop.</summary>
        public Phase CurrentPhase => _phase;

        /// <summary>How far the current phase has run, 0 → 1 (always 1 while cruising).</summary>
        public float PhaseProgress => _phase == Phase.Cruising ? 1f : Mathf.Clamp01(_phaseTime / Mathf.Max(0.01f, PhaseLength));

        /// <summary>Seconds left in the current phase (0 while cruising). While <see cref="Phase.Stopped"/>: seconds until the
        /// train starts moving again (<see cref="CarriageDoors"/> closes before that).</summary>
        public float PhaseSecondsLeft => _phase == Phase.Cruising ? 0f : Mathf.Max(0f, PhaseLength - _phaseTime);

        private float PhaseLength => _phase switch
        {
            Phase.Braking => _brakeSeconds,
            Phase.Stopped => _dwellSeconds,
            Phase.Accelerating => _accelerateSeconds,
            _ => 0f,
        };

        public int StationIndex => _stationIndex;

        /// <summary>Use the journey's station even before the first arrival event.</summary>
        public string StationName => _journey?.CurrentStationName ?? string.Empty;

        /// <summary>
        /// While this returns true the train stays at the current stop (user 2026-12-13: during the opening scene, so Báo can still board
        /// through an open door). On release at least <see cref="SecondsAfterHold"/> of the stop remain, so the doors stay open a while.
        /// Visual only, like the rest of this component. Null = no hold.
        /// </summary>
        public System.Func<bool> HoldAtStation { get; set; }

        /// <summary>Stop time left when a hold ends (doors open for most of it).</summary>
        public const float SecondsAfterHold = 6f;

        /// <summary>Starts the station stop now (also called for every journey arrival).</summary>
        public void ArriveAtStation()
        {
            if (_phase == Phase.Cruising || _phase == Phase.Accelerating)
            {
                _phase = Phase.Braking;
                _phaseTime = 0f;
            }
            else if (_phase == Phase.Stopped)
            {
                _phaseTime = 0f; // a second station reported at once: just stay a little longer
            }
        }

        private void Awake()
        {
            _renderer = GetComponent<SpriteRenderer>();
            _daylight = _renderer.sharedMaterial;
            _basePosition = transform.localPosition;
        }

        private void OnDestroy()
        {
            if (_weather != null) Destroy(_weather);
            if (_journey != null)
            {
                _journey.StationArrived -= OnStationArrived;
            }
        }

        private void Update()
        {
            BindJourney();
            int day = PreviewDay ?? (_host != null ? _host.CurrentDay : 1);
            if (day != WeatherDay) SetWeather(day);
            float dt = Time.deltaTime;
            _phaseTime += dt;
            switch (_phase)
            {
                case Phase.Braking:
                    _speedFactor = 1f - Smooth(_phaseTime / Mathf.Max(0.01f, _brakeSeconds));
                    if (_phaseTime >= _brakeSeconds) Enter(Phase.Stopped);
                    break;
                case Phase.Stopped:
                    _speedFactor = 0f;
                    if (HoldAtStation != null && HoldAtStation())
                    {
                        _phaseTime = Mathf.Min(_phaseTime, Mathf.Max(0f, _dwellSeconds - SecondsAfterHold));
                    }

                    if (_phaseTime >= _dwellSeconds) Enter(Phase.Accelerating);
                    break;
                case Phase.Accelerating:
                    _speedFactor = Smooth(_phaseTime / Mathf.Max(0.01f, _accelerateSeconds));
                    if (_phaseTime >= _accelerateSeconds) Enter(Phase.Cruising);
                    break;
                default:
                    _speedFactor = 1f;
                    break;
            }

            float tile = TileWidth();
            if (tile <= 0f)
            {
                return;
            }

            if (!PreviewLayout.HasValue) _offset -= _cruiseSpeed * _speedFactor * dt;
            float half = tile * 0.5f;
            _offset = Mathf.Repeat(_offset + half, tile) - half;
            transform.localPosition = _basePosition + new Vector3(_offset, 0f, 0f);
        }

        // Keep the original lit material for day one. The same sky pass also draws the Investigate tiles.
        private void SetWeather(int day)
        {
            WeatherDay = day;
            if (_weather != null) Destroy(_weather);
            _weather = null;
            if (day >= 2 && day <= DayRules.SecretDay && _weatherShader != null && _weatherShader.isSupported)
            {
                _weather = new Material(_weatherShader);
                _weather.SetFloat("_Day", day);
            }
            _renderer.sharedMaterial = _weather != null ? _weather : _daylight;
        }

        private void Enter(Phase phase)
        {
            _phase = phase;
            _phaseTime = 0f;
        }

        private void BindJourney()
        {
            if (_journey != null)
            {
                return;
            }

            if (_host == null)
            {
                // the host builds its journey in Start; look for it at most once a second (scenes without one just drift)
                _searchCooldown -= Time.unscaledDeltaTime;
                if (_searchCooldown > 0f)
                {
                    return;
                }

                _searchCooldown = 1f;
                _host = FindAnyObjectByType<StorySystemsHost>();
            }

            if (_host != null && _host.Journey != null)
            {
                _journey = _host.Journey;
                _journey.StationArrived += OnStationArrived;
            }
        }

        private void OnStationArrived(int index)
        {
            _stationIndex = index;
            ArriveAtStation();
        }

        private float TileWidth()
        {
            Sprite sprite = _renderer.sprite;
            return sprite == null ? 0f : sprite.bounds.size.x * Mathf.Abs(transform.localScale.x);
        }

        private static float Smooth(float t)
        {
            t = Mathf.Clamp01(t);
            return t * t * (3f - 2f * t);
        }
    }
}
