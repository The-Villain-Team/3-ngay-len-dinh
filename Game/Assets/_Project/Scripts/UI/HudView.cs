using System.Collections.Generic;
using CongQuaExpress.Core;
using CongQuaExpress.Systems;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace CongQuaExpress.UI
{
    /// <summary>
    /// Temporary corner HUD (DL-504, PROPOSED; the full HUD is P1-42): the daily Merit total in the
    /// top-right corner (top-left holds the test scenes' debug text), with a short "+N / -N Công đức" popup whenever Merit changes. Display only, no gameplay logic.
    /// Builds its own child objects at start, so the only set-up is this component under a Canvas. Missing references are
    /// looked up in the scene (story host, game state). Stamina was removed (DL-505).
    /// </summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(RectTransform))]
    public sealed class HudView : MonoBehaviour
    {
        private static readonly Color GainColor = new Color(0.55f, 0.9f, 0.55f);
        private static readonly Color LossColor = new Color(0.95f, 0.45f, 0.4f);

        [SerializeField] private StorySystemsHost _storyHost;
        [SerializeField] private GameStateHost _gameStateHost;
        [SerializeField] private TMP_FontAsset _font;

        [Header("Layout (reference 1920 × 1080)")]
        [SerializeField] private Vector2 _cornerOffset = new Vector2(-28f, -24f);
        [SerializeField] private float _fontSize = 22f;
        [SerializeField] private float _popupSeconds = 1.6f;
        [SerializeField] private float _popupRise = 36f;

        private readonly List<TextMeshProUGUI> _popupLabels = new List<TextMeshProUGUI>();
        private MeritPopupQueue _popups;
        private IMeritLedger _merit;
        private CanvasGroup _group;
        private TextMeshProUGUI _meritLabel;
        private RectTransform _popupRoot;

        private void Awake()
        {
            _popups = new MeritPopupQueue(_popupSeconds);
            if (_storyHost == null) _storyHost = FindAnyObjectByType<StorySystemsHost>();
            if (_gameStateHost == null) _gameStateHost = FindAnyObjectByType<GameStateHost>();
            if (_font == null) _font = TMP_Settings.defaultFontAsset;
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
            _group.alpha = IsHiddenMode() ? 0f : 1f;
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
            _meritLabel.text = MeritText(_merit.DailyMerit);
        }

        private void OnMeritChanged(int total)
        {
            _popups.OnTotalChanged(total);
            _meritLabel.text = MeritText(total);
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
            while (_popupLabels.Count < active.Count)
            {
                TextMeshProUGUI label = MakeLabel("MeritPopup", _popupRoot, _fontSize);
                label.alignment = TextAlignmentOptions.MidlineRight;
                _popupLabels.Add(label);
            }

            for (int i = 0; i < _popupLabels.Count; i++)
            {
                TextMeshProUGUI label = _popupLabels[i];
                bool on = i < active.Count;
                label.gameObject.SetActive(on);
                if (!on)
                {
                    continue;
                }

                MeritPopup popup = active[i];
                float t = Mathf.Clamp01(_popups.Progress(popup));
                label.text = MeritPopupQueue.Format(popup.Delta);
                Color color = popup.Delta > 0 ? GainColor : LossColor;
                color.a = t < 0.7f ? 1f : 1f - (t - 0.7f) / 0.3f;
                label.color = color;
                label.rectTransform.anchoredPosition = new Vector2(0f, t * _popupRise - i * (_fontSize + 4f));
            }
        }

        private static string MeritText(int total) => "Công đức: " + total;

        private void Build()
        {
            _group = gameObject.GetComponent<CanvasGroup>();
            if (_group == null) _group = gameObject.AddComponent<CanvasGroup>();
            _group.blocksRaycasts = false;
            _group.interactable = false;

            RectTransform panel = MakeRect("HudCorner", transform);
            panel.anchorMin = panel.anchorMax = panel.pivot = new Vector2(1f, 1f);
            panel.anchoredPosition = _cornerOffset;
            panel.sizeDelta = new Vector2(190f, _fontSize + 8f);

            // Faint backing so the text stays readable on any background (no outline: it would edit the shared font material).
            RectTransform backing = MakeRect("Backing", panel);
            backing.anchorMin = Vector2.zero;
            backing.anchorMax = Vector2.one;
            backing.offsetMin = new Vector2(-10f, -6f);
            backing.offsetMax = new Vector2(10f, 6f);
            Image backingImage = backing.gameObject.AddComponent<Image>();
            backingImage.color = new Color(0f, 0f, 0f, 0.28f);
            backingImage.raycastTarget = false;

            _meritLabel = MakeLabel("MeritLabel", panel, _fontSize);
            _meritLabel.text = MeritText(0);
            Place(_meritLabel.rectTransform, new Vector2(0f, -2f), new Vector2(170f, _fontSize + 4f));

            _popupRoot = MakeRect("MeritPopups", panel);
            // Popups appear just left of the panel, beside the Merit line.
            Place(_popupRoot, new Vector2(-218f, -2f), new Vector2(200f, _fontSize + 4f));
        }

        private static void Place(RectTransform rect, Vector2 topLeft, Vector2 size)
        {
            rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(0f, 1f);
            rect.anchoredPosition = topLeft;
            rect.sizeDelta = size;
        }

        private static RectTransform MakeRect(string name, Transform parent)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.layer = parent.gameObject.layer;
            var rect = (RectTransform)go.transform;
            rect.SetParent(parent, false);
            return rect;
        }

        private TextMeshProUGUI MakeLabel(string name, Transform parent, float size)
        {
            RectTransform rect = MakeRect(name, parent);
            Place(rect, Vector2.zero, new Vector2(200f, size + 4f));
            TextMeshProUGUI label = rect.gameObject.AddComponent<TextMeshProUGUI>();
            if (_font != null) label.font = _font;
            label.fontSize = size;
            label.color = new Color(1f, 1f, 1f, 0.92f);
            label.alignment = TextAlignmentOptions.MidlineLeft;
            label.textWrappingMode = TextWrappingModes.NoWrap;
            label.raycastTarget = false;
            UiText.ShowLiterally(label);
            return label;
        }
    }
}
