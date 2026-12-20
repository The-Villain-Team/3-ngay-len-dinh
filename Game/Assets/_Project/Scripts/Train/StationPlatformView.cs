using TMPro;
using UnityEngine;

namespace CongQuaExpress.Train
{
    /// <summary>
    /// Visual only: the station platform seen through the windows (<c>Prefabs/Train/OutsideView/StationPlatform</c>). It follows the
    /// <see cref="OutsideViewScroller"/> stop: slides in from the right while the train brakes, stands still while it waits, slides out
    /// to the left while it speeds up, and is hidden while cruising. Every sign (<see cref="TMP_Text"/> under the pieces) shows the
    /// station name ("GA AN PHÚ").
    /// <para>Setup: the platform is drawn once, as a few different pieces (e.g. left end, middle, right end) laid side by side in
    /// <see cref="_pieces"/> order, each touching the next; <see cref="_centerPiece"/> stands in the middle of the screen at the stop.
    /// Nothing is repeated (user 2026-12-12). <see cref="Shade"/> tells the carriage lights how much the platform roof covers the train.</para>
    /// </summary>
    public sealed class StationPlatformView : MonoBehaviour
    {
        [Tooltip("Platform pieces from left to right (SpriteRenderer, Simple); each is placed right after the previous one.")]
        [SerializeField] private SpriteRenderer[] _pieces = new SpriteRenderer[0];
        [Tooltip("Index of the piece centred on the screen at the stop (the one with the main name board).")]
        [Min(0)] [SerializeField] private int _centerPiece;
        [SerializeField] private Texture2D _stationDetails;
        private PlatformDressing _dressing;
        [Tooltip("World units the platform travels while the train brakes (and again while it leaves). Must be more than half the screen " +
                 "plus the platform's width to the right of the centre, or its edge shows when it appears.")]
        [SerializeField] private float _travel = 15f;
        [Tooltip("Sign text; {0} = station name.")]
        [SerializeField] private string _signFormat = "GA {0}";
        [SerializeField] private bool _upperCase = true;

        private OutsideViewScroller _scroller;
        private TMP_Text[] _signs;
        private Vector3 _basePosition;
        private string _shownName;
        private float _searchCooldown;
        private bool _visible = true;
        private int? _shownPreview;
        private int _shownDay;

        /// <summary>0 = no platform outside, 1 = the train stands fully under the platform roof.</summary>
        public float Shade { get; private set; }
        public int WeatherDay => _scroller != null ? _scroller.WeatherDay : 1;

        private void Awake()
        {
            _basePosition = transform.localPosition;
            _signs = GetComponentsInChildren<TMP_Text>(true);
            LayOut();
            if (_stationDetails != null && _pieces.Length == 3 && _centerPiece == 1)
                _dressing = new PlatformDressing(_pieces[0], _pieces[1], _pieces[2], _stationDetails);
            SetVisible(false);
        }

        private void OnDestroy() => _dressing?.Dispose();

        /// <summary>Places the pieces edge to edge, the centre piece at x = 0.</summary>
        private void LayOut()
        {
            if (_pieces.Length == 0) return;
            int center = Mathf.Clamp(_centerPiece, 0, _pieces.Length - 1);
            float x = 0f;
            float[] left = new float[_pieces.Length];
            for (int i = 0; i < _pieces.Length; i++)
            {
                left[i] = x;
                x += Width(_pieces[i]);
            }

            float shift = left[center] + Width(_pieces[center]) * 0.5f;
            for (int i = 0; i < _pieces.Length; i++)
            {
                if (_pieces[i] == null) continue;
                Vector3 p = _pieces[i].transform.localPosition;
                _pieces[i].transform.localPosition = new Vector3(left[i] + Width(_pieces[i]) * 0.5f - shift, p.y, p.z);
            }
        }

        private static float Width(SpriteRenderer piece) =>
            piece == null || piece.sprite == null ? 0f : piece.sprite.bounds.size.x * Mathf.Abs(piece.transform.localScale.x);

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

            // Pin only the scenery. The real stop timer, doors and journey continue independently.
            if (_scroller.PreviewLayout is int layout)
            {
                if (_shownPreview != layout || _shownDay != WeatherDay)
                {
                    _dressing?.Arrange(layout, WeatherDay);
                    _shownPreview = layout;
                    _shownDay = WeatherDay;
                }
                UpdateSigns(_scroller.StationName);
                SetVisible(true);
                transform.localPosition = _basePosition;
                Shade = 1f;
                return;
            }

            if (_shownPreview.HasValue)
            {
                _shownPreview = null;
                SetVisible(false);
            }

            float u = _scroller.PhaseProgress;
            float x;
            switch (_scroller.CurrentPhase)
            {
                case OutsideViewScroller.Phase.Braking:
                    // distance share left while slowing with the scroller's smooth curve (speed 1 - smoothstep)
                    x = _travel * (1f - (2f * u - 2f * u * u * u + u * u * u * u));
                    break;
                case OutsideViewScroller.Phase.Stopped:
                    x = 0f;
                    break;
                case OutsideViewScroller.Phase.Accelerating:
                    x = -_travel * (2f * u * u * u - u * u * u * u); // distance share covered while speeding up (speed = smoothstep)
                    break;
                default:
                    Shade = 0f;
                    SetVisible(false);
                    return;
            }

            UpdateSigns(_scroller.StationName);
            // A second arrival can extend a stop. Keep the set still while the doors are open.
            if (!_visible || _shownDay != WeatherDay)
            {
                _dressing?.Arrange(_scroller.StationIndex, WeatherDay);
                _shownDay = WeatherDay;
            }
            SetVisible(true);
            transform.localPosition = _basePosition + new Vector3(x, 0f, 0f);
            float t = Mathf.Clamp01(1f - Mathf.Abs(x) / Mathf.Max(0.01f, _travel));
            Shade = t * t * (3f - 2f * t);
        }

        private void UpdateSigns(string station)
        {
            if (station == _shownName) return;
            _shownName = station;
            string text = string.IsNullOrEmpty(station) ? string.Empty : string.Format(_signFormat, station);
            if (_upperCase) text = text.ToUpperInvariant();
            foreach (TMP_Text sign in _signs)
            {
                if (sign != null) sign.text = text;
            }
        }

        private void SetVisible(bool visible)
        {
            if (_visible == visible) return;
            _visible = visible;
            foreach (SpriteRenderer piece in _pieces)
            {
                if (piece != null) piece.gameObject.SetActive(visible);
            }
        }
    }
}
