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
        private static readonly Color OffWhite = new Color32(0xFF, 0xF1, 0xE6, 0xFF);
        private static readonly Color Navy = new Color32(0x2D, 0x34, 0x6C, 0xFF);
        private static readonly Color BoardInk = new Color32(41, 52, 77, 255);
        private static readonly Color BoardCaption = new Color32(121, 72, 41, 255);
        private static readonly Vector4 BoardMargin = new Vector4(12f, 0f, 0f, 0f);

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
        [SerializeField] private float _chipHeight = 68f;
        [SerializeField] private float _stationChipWidth = 340f;
        [SerializeField] private float _meritChipWidth = 210f;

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
            // User 2026-12-11: the station and Merit chips stay hidden on the Investigate screen (also under the mascot's guide).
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

        private float Padding => _chipSprite != null ? _spritePadding : 0f;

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
            _board.localScale = Vector3.one * 0.82f;
            BuildBoardBackground();

            RectTransform merit = MakeSection("Merit", _stationChipWidth, _meritChipWidth);
            var divider = MakeRect("Divider", merit);
            divider.anchorMin = divider.anchorMax = divider.pivot = new Vector2(0f, 0.5f);
            divider.sizeDelta = new Vector2(2f, 42f);
            var dividerImage = divider.gameObject.AddComponent<Image>();
            dividerImage.color = new Color32(216, 191, 157, 255);
            dividerImage.raycastTarget = false;
            MakeIcon(merit, _meritIcon, new Color32(222, 206, 181, 255));
            var meritCaption = MakeLabel("MeritCaption", merit, "CÔNG ĐỨC", 17f, BoardCaption, FontStyles.Bold, 7f, 24f);
            _meritLabel = MakeLabel("MeritLabel", merit, "0", 30f, BoardInk, FontStyles.Bold, 25f, 42f);
            meritCaption.margin = _meritLabel.margin = BoardMargin;

            RectTransform station = MakeSection("Station", 0f, _stationChipWidth);
            MakeIcon(station, _stationIcon, new Color(OffWhite.r, OffWhite.g, OffWhite.b, 0.1f));
            _stationCaption = MakeLabel("StationCaption", station, "GA", 17f, BoardCaption, FontStyles.Bold, 7f, 24f);
            _stationName = MakeLabel("StationName", station, string.Empty, 26f, BoardInk, FontStyles.Bold, 27f, 38f);
            _stationCaption.margin = _stationName.margin = BoardMargin;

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

        private void BuildBoardBackground()
        {
            RectTransform back = MakeRect("Background", _board);
            back.anchorMin = Vector2.zero;
            back.anchorMax = Vector2.one;
            var texture = Resources.Load<Texture2D>("SettingsStationBoard");
            if (texture != null)
            {
                var board = back.gameObject.AddComponent<RawImage>();
                board.texture = texture;
                board.raycastTarget = false;
                back.offsetMin = back.offsetMax = Vector2.zero;
                return;
            }
            back.offsetMin = new Vector2(-Padding, -Padding);
            back.offsetMax = new Vector2(Padding, Padding);
            Image image = back.gameObject.AddComponent<Image>();
            image.raycastTarget = false;
            if (_chipSprite != null)
            {
                image.sprite = _chipSprite;
                image.type = Image.Type.Sliced;
            }
            else
            {
                image.color = new Color(Navy.r, Navy.g, Navy.b, 0.9f);
            }

        }

        private void MakeIcon(RectTransform chip, Sprite icon, Color backingColor)
        {
            const float size = 48f;
            RectTransform backing = MakeRect("IconBacking", chip);
            backing.anchorMin = backing.anchorMax = backing.pivot = new Vector2(0f, 0.5f);
            backing.anchoredPosition = new Vector2(12f, 0f);
            backing.sizeDelta = new Vector2(size, size);
            Image backingImage = backing.gameObject.AddComponent<Image>();
            backingImage.raycastTarget = false;
            backingImage.sprite = _iconBacking;
            backingImage.color = backingColor;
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

        /// <summary>A one-line label left-aligned after the icon; <paramref name="top"/> is its distance from the chip's top.</summary>
        private TextMeshProUGUI MakeLabel(string name, RectTransform parent, string text, float size, Color color, FontStyles style,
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
            label.fontStyle = style;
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
