using System.Collections.Generic;
using CongQuaExpress.Core;
using CongQuaExpress.Systems;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace CongQuaExpress.UI
{
    /// <summary>
    /// Corner HUD (DL-504, PROPOSED; the full HUD is P1-42; skin DL-555): two rounded chips in the top-right corner like the REF image —
    /// the current station ("GA n / N" + name) and the daily Merit total — with a short "+N / -N Công đức" chip whenever Merit changes.
    /// Display only, no gameplay logic. Builds its own child objects at start, so the only set-up is this component under a Canvas;
    /// sprites and fonts are optional (empty = plain coloured boxes). Missing references are looked up in the scene (story host,
    /// game state). Stamina was removed (DL-505). The station chip hides when the scene has no journey.
    /// </summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(RectTransform))]
    public sealed class HudView : MonoBehaviour
    {
        private static readonly Color OffWhite = new Color32(0xFF, 0xF1, 0xE6, 0xFF);
        private static readonly Color Amber = new Color32(0xF4, 0xBE, 0x8A, 0xFF);
        private static readonly Color Navy = new Color32(0x2D, 0x34, 0x6C, 0xFF);
        private static readonly Color LossText = new Color32(0xF2, 0xA0, 0xB0, 0xFF);

        [SerializeField] private StorySystemsHost _storyHost;
        [SerializeField] private GameStateHost _gameStateHost;
        [SerializeField] private TMP_FontAsset _font;

        [Header("Skin (DL-555; all optional)")]
        [Tooltip("9-slice chip background; its transparent shadow margin is _spritePadding on every side.")]
        [SerializeField] private Sprite _chipSprite;
        [Tooltip("9-slice background of a gain popup (a loss popup uses the chip sprite).")]
        [SerializeField] private Sprite _gainPopupSprite;
        [SerializeField] private Sprite _iconBacking;
        [SerializeField] private Sprite _stationIcon;
        [SerializeField] private Sprite _meritIcon;
        [SerializeField] private float _spritePadding = 18f;

        [Header("Layout (reference 1920 × 1080)")]
        [SerializeField] private Vector2 _cornerOffset = new Vector2(-40f, -32f);
        [SerializeField] private float _chipHeight = 68f;
        [SerializeField] private float _stationChipWidth = 470f;
        [SerializeField] private float _meritChipWidth = 240f;
        [SerializeField] private float _chipGap = 20f;
        [SerializeField] private float _popupSeconds = 1.6f;
        [SerializeField] private float _popupRise = 36f;

        private readonly List<PopupChip> _popupChips = new List<PopupChip>();
        private MeritPopupQueue _popups;
        private IMeritLedger _merit;
        private CanvasGroup _group;
        private TextMeshProUGUI _meritLabel;
        private TextMeshProUGUI _stationCaption;
        private TextMeshProUGUI _stationName;
        private RectTransform _stationChip;
        private RectTransform _popupRoot;
        private FocusView _focusView;
        private int _shownStation = -1;

        /// <summary>Text of the Merit number (tests, tools).</summary>
        public string MeritText => _meritLabel != null ? _meritLabel.text : string.Empty;

        /// <summary>Text of the station name, empty when hidden (tests, tools).</summary>
        public string StationText => _stationChip != null && _stationChip.gameObject.activeSelf ? _stationName.text : string.Empty;

        private void Awake()
        {
            _popups = new MeritPopupQueue(_popupSeconds);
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
            }
        }

        private void Update()
        {
            TryBindMerit();
            UpdateStation();
            // User 2026-12-11: the station and Merit chips stay hidden on the Investigate screen (also under the mascot's guide).
            bool investigating = _focusView != null && _focusView.IsShowing;
            _group.alpha = investigating || IsHiddenMode() ? 0f : 1f;
            if (_popups.Tick(Time.unscaledDeltaTime))
            {
                DrawPopups();
            }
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
            _popups.Reset(_merit.DailyMerit);
            _meritLabel.text = _merit.DailyMerit.ToString();
        }

        private void UpdateStation()
        {
            TrainJourney journey = _storyHost != null ? _storyHost.Journey : null;
            bool show = journey != null;
            if (_stationChip.gameObject.activeSelf != show)
            {
                _stationChip.gameObject.SetActive(show);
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
            _popups.OnTotalChanged(total);
            _meritLabel.text = total.ToString();
            DrawPopups();
        }

        private bool IsHiddenMode()
        {
            if (_gameStateHost == null)
            {
                return false;
            }

            GameMode mode = _gameStateHost.GameState.CurrentMode;
            return mode == GameMode.FocusView || mode == GameMode.Ending;
        }

        private void DrawPopups()
        {
            IReadOnlyList<MeritPopup> active = _popups.Active;
            while (_popupChips.Count < active.Count)
            {
                _popupChips.Add(MakePopupChip());
            }

            for (int i = 0; i < _popupChips.Count; i++)
            {
                PopupChip chip = _popupChips[i];
                bool on = i < active.Count;
                chip.Root.gameObject.SetActive(on);
                if (!on)
                {
                    continue;
                }

                MeritPopup popup = active[i];
                float t = Mathf.Clamp01(_popups.Progress(popup));
                bool gain = popup.Delta > 0;
                chip.Label.text = MeritPopupQueue.Format(popup.Delta);
                bool amberChip = gain && _chipSprite != null && _gainPopupSprite != null;
                chip.Label.color = amberChip ? Navy : gain ? Amber : LossText;
                if (_chipSprite != null)
                {
                    chip.Background.sprite = gain && _gainPopupSprite != null ? _gainPopupSprite : _chipSprite;
                }

                float width = chip.Label.preferredWidth + 44f + 2f * Padding;
                chip.Root.sizeDelta = new Vector2(width, 44f + 2f * Padding);
                chip.Group.alpha = t < 0.7f ? 1f : 1f - (t - 0.7f) / 0.3f;
                // Rises gently into place just under the Merit chip, then fades.
                chip.Root.anchoredPosition = new Vector2(Padding, Padding - (1f - Mathf.Min(1f, t * 4f)) * _popupRise * 0.5f - i * 52f);
            }
        }

        private float Padding => _chipSprite != null ? _spritePadding : 0f;

        private void Build()
        {
            _group = gameObject.GetComponent<CanvasGroup>();
            if (_group == null) _group = gameObject.AddComponent<CanvasGroup>();
            _group.blocksRaycasts = false;
            _group.interactable = false;

            RectTransform corner = MakeRect("HudCorner", transform);
            corner.anchorMin = corner.anchorMax = corner.pivot = new Vector2(1f, 1f);
            corner.anchoredPosition = _cornerOffset;
            corner.sizeDelta = new Vector2(_stationChipWidth + _chipGap + _meritChipWidth, _chipHeight);

            // Merit chip (right), station chip (left of it).
            RectTransform merit = MakeChip("MeritChip", corner, 0f, _meritChipWidth);
            MakeIcon(merit, _meritIcon);
            MakeLabel("MeritCaption", merit, "CÔNG ĐỨC", 17f, Amber, FontStyles.Bold, 9f, 24f);
            _meritLabel = MakeLabel("MeritLabel", merit, "0", 30f, OffWhite, FontStyles.Bold, 25f, 42f);

            _stationChip = MakeChip("StationChip", corner, _meritChipWidth + _chipGap, _stationChipWidth);
            MakeIcon(_stationChip, _stationIcon);
            _stationCaption = MakeLabel("StationCaption", _stationChip, "GA", 17f, Amber, FontStyles.Bold, 9f, 24f);
            _stationName = MakeLabel("StationName", _stationChip, string.Empty, 26f, OffWhite, FontStyles.Bold, 29f, 38f);

            // Popups hang under the Merit chip, right-aligned.
            _popupRoot = MakeRect("MeritPopups", merit);
            _popupRoot.anchorMin = _popupRoot.anchorMax = _popupRoot.pivot = new Vector2(1f, 0f);
            _popupRoot.anchoredPosition = new Vector2(0f, -12f);
            _popupRoot.sizeDelta = Vector2.zero;
        }

        /// <summary>A chip whose visible box is <paramref name="width"/> × chip height, ending <paramref name="fromRight"/> from the corner.</summary>
        private RectTransform MakeChip(string name, RectTransform parent, float fromRight, float width)
        {
            RectTransform chip = MakeRect(name, parent);
            chip.anchorMin = chip.anchorMax = chip.pivot = new Vector2(1f, 1f);
            chip.anchoredPosition = new Vector2(-fromRight, 0f);
            chip.sizeDelta = new Vector2(width, _chipHeight);

            RectTransform back = MakeRect("Background", chip);
            back.anchorMin = Vector2.zero;
            back.anchorMax = Vector2.one;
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

            return chip;
        }

        private void MakeIcon(RectTransform chip, Sprite icon)
        {
            const float size = 48f;
            RectTransform backing = MakeRect("IconBacking", chip);
            backing.anchorMin = backing.anchorMax = backing.pivot = new Vector2(0f, 0.5f);
            backing.anchoredPosition = new Vector2(12f, 0f);
            backing.sizeDelta = new Vector2(size, size);
            Image backingImage = backing.gameObject.AddComponent<Image>();
            backingImage.raycastTarget = false;
            backingImage.sprite = _iconBacking;
            backingImage.color = new Color(OffWhite.r, OffWhite.g, OffWhite.b, 0.1f);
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

        private PopupChip MakePopupChip()
        {
            RectTransform root = MakeRect("MeritPopup", _popupRoot);
            root.anchorMin = root.anchorMax = root.pivot = new Vector2(1f, 1f);
            var chip = new PopupChip { Root = root, Group = root.gameObject.AddComponent<CanvasGroup>() };
            chip.Background = root.gameObject.AddComponent<Image>();
            chip.Background.raycastTarget = false;
            if (_chipSprite != null)
            {
                chip.Background.type = Image.Type.Sliced;
            }
            else
            {
                chip.Background.color = new Color(Navy.r, Navy.g, Navy.b, 0.9f);
            }

            chip.Label = MakeLabel("Label", root, string.Empty, 22f, Navy, FontStyles.Bold, 0f, 0f);
            RectTransform label = chip.Label.rectTransform;
            label.anchorMin = Vector2.zero;
            label.anchorMax = Vector2.one;
            label.offsetMin = new Vector2(Padding, Padding);
            label.offsetMax = new Vector2(-Padding, -Padding);
            chip.Label.alignment = TextAlignmentOptions.Center;
            return chip;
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

        private sealed class PopupChip
        {
            public RectTransform Root;
            public CanvasGroup Group;
            public Image Background;
            public TextMeshProUGUI Label;
        }
    }
}
