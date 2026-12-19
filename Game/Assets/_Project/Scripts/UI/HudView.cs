using CongQuaExpress.Core;
using CongQuaExpress.Systems;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace CongQuaExpress.UI
{
    /// <summary>
    /// Corner HUD (DL-504; the full HUD is P1-42): a station and Merit board in the top-left corner —
    /// the current station ("GA n / N" + name) and the net Merit earned since the current day began.
    /// Merit changes play <see cref="MeritHeadPopupView"/> above the protagonist's head (built here as child <c>MeritHeadPopups</c>).
    /// Display only, no gameplay logic. Builds its own child objects at start, so the only set-up is this component under a Canvas;
    /// sprites and fonts are optional (empty = plain coloured boxes). Missing references are looked up in the scene (story host,
    /// game state). Stamina was removed (DL-505). The station chip hides when the scene has no journey.
    /// </summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(RectTransform))]
    public sealed class HudView : MonoBehaviour
    {
        private static readonly Color BoardInk = MinigameFrame.Cream;
        private static readonly Color BoardCaption = SystemWindowView.Amber;

        [SerializeField] private StorySystemsHost _storyHost;
        [SerializeField] private GameStateHost _gameStateHost;
        [SerializeField] private TMP_FontAsset _font;

        [Header("Skin (DL-555; all optional)")]
        [Tooltip("9-slice chip background; its transparent shadow margin is _spritePadding on every side.")]
        [SerializeField] private Sprite _chipSprite;
        [Tooltip("Unused since 2026-12-13 (the head popup has no frame); kept for a possible return of the corner popup.")]
        [SerializeField] private Sprite _gainPopupSprite;
        [SerializeField] private Sprite _iconBacking;
        [SerializeField] private Sprite _stationIcon;
        [SerializeField] private Sprite _meritIcon;
        [SerializeField] private float _spritePadding = 18f;

        [Header("Layout (reference 1920 × 1080)")]
        [SerializeField] private Vector2 _cornerOffset = new Vector2(32f, -32f);
        [SerializeField] private float _chipHeight = 80f;
        [SerializeField] private float _stationChipWidth = 348f;
        [SerializeField] private float _meritChipWidth = 218f;

        private IMeritLedger _merit;
        private CanvasGroup _group;
        private TextMeshProUGUI _meritLabel;
        private TextMeshProUGUI _stationCaption;
        private TextMeshProUGUI _stationName;
        private RectTransform _board;
        private MeritHeadPopupView _headPopups;
        private FocusView _focusView;
        private int _shownStation = -1;

        /// <summary>Text of the Merit number (tests, tools).</summary>
        public string MeritText => _meritLabel != null ? _meritLabel.text : string.Empty;

        /// <summary>Text of the station name, empty when hidden (tests, tools).</summary>
        public string StationText => _board != null && _board.gameObject.activeSelf ? _stationName.text : string.Empty;

        /// <summary>The Merit popup above the protagonist's head (tests, tools).</summary>
        public MeritHeadPopupView HeadPopups => _headPopups;

        private void Awake()
        {
            if (_storyHost == null) _storyHost = FindAnyObjectByType<StorySystemsHost>();
            if (_gameStateHost == null) _gameStateHost = FindAnyObjectByType<GameStateHost>();
            if (_font == null) _font = TMP_Settings.defaultFontAsset;
            _focusView = FindAnyObjectByType<FocusView>(FindObjectsInactive.Include);
            Build();
        }

        private void OnDestroy()
        {
            if (_merit != null)
            {
                _merit.DailyMeritChanged -= OnMeritChanged;
                _storyHost.DayChanged -= OnDayChanged;
            }
        }

        private void Update()
        {
            TryBindMerit();
            UpdateStation();
            // The station and Merit board stays hidden during Investigate, including under the mascot's guide.
            bool investigating = _focusView != null && _focusView.IsShowing;
            bool hidden = investigating || IsHiddenMode();
            _group.alpha = hidden ? 0f : 1f;
            _headPopups.Paused = hidden;
        }

        // The story host builds Merit in its Start, so bind on the first frame it exists.
        private void TryBindMerit()
        {
            if (_merit != null || _storyHost == null || _storyHost.Merit == null)
            {
                return;
            }

            _merit = _storyHost.Merit;
            _merit.DailyMeritChanged += OnMeritChanged;
            _storyHost.DayChanged += OnDayChanged;
            _headPopups.ResetTotal(_merit.DailyMerit);
            RefreshMerit();
        }

        private void UpdateStation()
        {
            TrainJourney journey = _storyHost != null ? _storyHost.Journey : null;
            bool show = journey != null;
            if (_board.gameObject.activeSelf != show)
            {
                _board.gameObject.SetActive(show);
            }

            if (!show || journey.CurrentStationIndex == _shownStation)
            {
                return;
            }

            _shownStation = journey.CurrentStationIndex;
            _stationCaption.text = $"GA {_shownStation + 1} / {journey.FinalStationIndex + 1}";
            _stationName.text = journey.CurrentStationName;
        }

        private void OnMeritChanged(int total)
        {
            _headPopups.OnTotalChanged(total);
            RefreshMerit();
        }

        private void OnDayChanged(int day) => RefreshMerit();

        private void RefreshMerit() => _meritLabel.text = _storyHost.DayMerit.ToString();

        private bool IsHiddenMode()
        {
            if (_gameStateHost == null)
            {
                return false;
            }

            GameMode mode = _gameStateHost.GameState.CurrentMode;
            return mode == GameMode.FocusView || mode == GameMode.Ending;
        }

        private void Build()
        {
            _group = gameObject.GetComponent<CanvasGroup>();
            if (_group == null) _group = gameObject.AddComponent<CanvasGroup>();
            _group.blocksRaycasts = false;
            _group.interactable = false;

            _board = MakeRect("Station and Merit Board", transform);
            _board.anchorMin = _board.anchorMax = _board.pivot = Vector2.up;
            _board.anchoredPosition = _cornerOffset;
            _board.sizeDelta = new Vector2(_stationChipWidth + _meritChipWidth, _chipHeight);
            SystemWindowView.Skinned("Background", _board, _chipSprite, MinigameFrame.Navy, _spritePadding);
            RectTransform divider = SystemWindowView.Rect("Divider", _board, new Vector2(0f, .5f), new Vector2(0f, .5f),
                new Vector2(_stationChipWidth, 0f), new Vector2(2f, _chipHeight * .58f));
            Image dividerImage = divider.gameObject.AddComponent<Image>();
            dividerImage.color = new Color(BoardInk.r, BoardInk.g, BoardInk.b, .28f);
            dividerImage.raycastTarget = false;

            RectTransform merit = MakeSection("Merit", _stationChipWidth, _meritChipWidth);
            MakeIcon(merit, _meritIcon);
            MakeCaption("MeritCaption", merit, "CÔNG ĐỨC");
            _meritLabel = MakeLabel("MeritLabel", merit, "0", 32f, BoardInk, 32f, 44f);

            RectTransform station = MakeSection("Station", 0f, _stationChipWidth);
            MakeIcon(station, _stationIcon);
            _stationCaption = MakeCaption("StationCaption", station, "GA");
            _stationName = MakeLabel("StationName", station, string.Empty, 28f, BoardInk, 33f, 42f);
            _stationName.enableAutoSizing = true;
            _stationName.fontSizeMin = 18f;
            _stationName.fontSizeMax = 28f;

            // Merit changes: above the protagonist's head, over the whole HUD area (not inside the corner group, own visibility).
            RectTransform head = MakeRect("MeritHeadPopups", transform);
            head.anchorMin = Vector2.zero;
            head.anchorMax = Vector2.one;
            head.pivot = new Vector2(0.5f, 0.5f);
            head.offsetMin = head.offsetMax = Vector2.zero;
            _headPopups = head.gameObject.AddComponent<MeritHeadPopupView>();
            _headPopups.Setup(_font, _meritIcon);
        }

        private RectTransform MakeSection(string name, float fromLeft, float width)
        {
            RectTransform chip = MakeRect(name, _board);
            chip.anchorMin = chip.anchorMax = chip.pivot = Vector2.up;
            chip.anchoredPosition = new Vector2(fromLeft, 0f);
            chip.sizeDelta = new Vector2(width, _chipHeight);
            return chip;
        }

        private void MakeIcon(RectTransform chip, Sprite icon)
        {
            const float size = 52f;
            RectTransform backing = MakeRect("IconBacking", chip);
            backing.anchorMin = backing.anchorMax = backing.pivot = new Vector2(0f, 0.5f);
            backing.anchoredPosition = new Vector2(12f, 0f);
            backing.sizeDelta = new Vector2(size, size);
            Image backingImage = backing.gameObject.AddComponent<Image>();
            backingImage.raycastTarget = false;
            backingImage.sprite = _iconBacking;
            backingImage.color = new Color(1f, 1f, 1f, 0.12f);
            backingImage.enabled = _iconBacking != null;

            if (icon == null)
            {
                return;
            }

            RectTransform glyph = MakeRect("Icon", backing);
            glyph.anchorMin = Vector2.zero;
            glyph.anchorMax = Vector2.one;
            glyph.offsetMin = glyph.offsetMax = Vector2.zero;
            Image glyphImage = glyph.gameObject.AddComponent<Image>();
            glyphImage.raycastTarget = false;
            glyphImage.sprite = icon;
            glyphImage.preserveAspect = true;
        }

        private static RectTransform MakeRect(string name, Transform parent)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.layer = parent.gameObject.layer;
            var rect = (RectTransform)go.transform;
            rect.SetParent(parent, false);
            return rect;
        }

        private TextMeshProUGUI MakeCaption(string name, RectTransform parent, string text)
        {
            var label = MakeLabel(name, parent, text, 20f, BoardCaption, 5f, 35f);
            // TMP ellipsis can hide even short captions when the font's line height exceeds the rect.
            label.overflowMode = TextOverflowModes.Overflow;
            return label;
        }

        /// <summary>A one-line label left-aligned after the icon; <paramref name="top"/> is its distance from the board's top.</summary>
        private TextMeshProUGUI MakeLabel(string name, RectTransform parent, string text, float size, Color color,
            float top, float height)
        {
            RectTransform rect = MakeRect(name, parent);
            rect.anchorMin = new Vector2(0f, 1f);
            rect.anchorMax = new Vector2(1f, 1f);
            rect.pivot = new Vector2(0f, 1f);
            rect.anchoredPosition = new Vector2(74f, -top);
            rect.sizeDelta = new Vector2(-90f, height);
            TextMeshProUGUI label = rect.gameObject.AddComponent<TextMeshProUGUI>();
            if (_font != null) label.font = _font;
            label.fontSize = size;
            label.fontStyle = FontStyles.Bold;
            label.color = color;
            label.alignment = TextAlignmentOptions.MidlineLeft;
            label.textWrappingMode = TextWrappingModes.NoWrap;
            label.overflowMode = TextOverflowModes.Ellipsis;
            label.raycastTarget = false;
            UiText.ShowLiterally(label);
            label.text = text;
            return label;
        }
    }
}
