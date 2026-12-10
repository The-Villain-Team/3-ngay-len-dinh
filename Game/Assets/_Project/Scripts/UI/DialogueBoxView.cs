using System;
using System.Collections.Generic;
using CongQuaExpress.Dialogue;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace CongQuaExpress.UI
{
    /// <summary>
    /// Greybox dialogue box and choice list (P1-22), implementing the runner ↔ view contract <see cref="IDialogueView"/>.
    /// Presentation only: it never evaluates conditions, runs effects or decides the flow (DL-112).
    /// <list type="bullet">
    /// <item>Advance: a click anywhere on the dialogue overlay (DL-456: whole screen), Space or Enter (Player/Advance action,
    /// DL-417). Only while no choices are shown. No auto-advance.</item>
    /// <item>Choices: left click on a choice button (DL-112). Space/Enter never pick a choice.</item>
    /// <item>Leave: a click on the overlay while choices are shown raises <see cref="LeaveRequested"/>; the runner ends the dialogue
    /// only if the node allows it (DL-506, replaces the "Mà thôi." choice).</item>
    /// <item>The choice <see cref="InvestigateChoiceText"/> is drawn as a magnifier icon button above the box's right edge instead
    /// of a text row (DL-505, PROPOSED placeholder icon). Same index and same event as any other choice; the data is unchanged.</item>
    /// <item>No leakage: while open, a full-screen raycast target sits under the box, so world clicks hit UI instead
    /// (see <see cref="UiPointerGuard"/>); gameplay input is also locked by the runner's Dialogue mode.</item>
    /// </list>
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class DialogueBoxView : MonoBehaviour, IDialogueView, IDialogueLeaveSource
    {
        /// <summary>Choice text shown as the Investigate icon (DL-501 / DL-505).</summary>
        public const string InvestigateChoiceText = "Investigate";

        [SerializeField] private GameObject _root;
        [SerializeField] private Button _advanceArea;
        [SerializeField] private TMP_Text _speaker;
        [SerializeField] private TMP_Text _text;
        [SerializeField] private GameObject _advanceIndicator;
        [SerializeField] private RectTransform _choiceContainer;
        [SerializeField] private Button _choiceTemplate;
        [SerializeField] private InputActionReference _advanceAction;

        [Tooltip("Optional holder of the speaker name (UI skin, DL-548): hidden when a line has no speaker.")]
        [SerializeField] private GameObject _speakerTag;

        [Header("Investigate icon (DL-505, reference 1920 × 1080)")]
        [SerializeField] private Vector2 _investigateIconAnchor = new Vector2(1f, 0f);
        [SerializeField] private Vector2 _investigateIconOffset = new Vector2(-96f, 352f);
        [SerializeField] private float _investigateIconSize = 88f;
        [Tooltip("Inset of the glyph inside the icon button, in reference pixels.")]
        [SerializeField] private float _investigateGlyphInset = 14f;
        [Tooltip("Optional art (DL-548). Empty = the code-drawn placeholder magnifier, tinted like the choice text.")]
        [SerializeField] private Sprite _investigateGlyph;
        [Tooltip("Optional background of the icon button (DL-548). Empty = the choice button's own background.")]
        [SerializeField] private Sprite _investigateButton;

        private readonly List<Button> _choiceButtons = new List<Button>();
        private RectTransform _iconSlot;
        private static Sprite _magnifier;
        private bool _acceptsAdvance;
        private int _shownFrame = -1;

        public event Action AdvanceRequested;

        public event Action<int> ChoiceSelected;

        public event Action LeaveRequested;

        public bool IsShowing => _root != null && _root.activeSelf;

        public string SpeakerText => _speaker != null ? _speaker.text : string.Empty;

        public string BodyText => _text != null ? _text.text : string.Empty;

        public int ChoiceCount => _choiceButtons.Count;

        public void ShowLine(string speaker, string text)
        {
            ClearChoices();
            _root.SetActive(true);
            _speaker.text = speaker ?? string.Empty;
            if (_speakerTag != null)
            {
                _speakerTag.SetActive(!string.IsNullOrEmpty(speaker));
            }

            _text.text = text ?? string.Empty;
            SetAcceptsAdvance(true);
            _shownFrame = Time.frameCount;
        }

        public void ShowChoices(IReadOnlyList<string> choiceTexts)
        {
            ClearChoices();
            int count = choiceTexts?.Count ?? 0;
            for (int i = 0; i < count; i++)
            {
                int index = i;
                bool icon = choiceTexts[i] == InvestigateChoiceText && IconSlot() != null;
                Button button = Instantiate(_choiceTemplate, icon ? IconSlot() : _choiceContainer);
                button.gameObject.name = $"Choice {i}";
                button.gameObject.SetActive(true);
                TMP_Text label = button.GetComponentInChildren<TMP_Text>(true);
                UiText.ShowLiterally(label);
                label.text = choiceTexts[i] ?? string.Empty;
                if (icon)
                {
                    MakeIcon(button, label);
                }

                button.onClick.AddListener(() => ChoiceSelected?.Invoke(index));
                _choiceButtons.Add(button);
            }

            SetAcceptsAdvance(count == 0);
        }

        public void Hide()
        {
            ClearChoices();
            SetAcceptsAdvance(false);
            if (_root != null)
            {
                _root.SetActive(false);
            }
        }

        /// <summary>Same as a click on the overlay; used by the advance area and by tests/tools.</summary>
        public void RequestAdvance()
        {
            if (IsShowing && _acceptsAdvance)
            {
                AdvanceRequested?.Invoke();
            }
        }

        /// <summary>Click on the overlay: advances a line, or asks to leave while choices are shown (DL-506).</summary>
        public void ClickOverlay()
        {
            if (!IsShowing)
            {
                return;
            }

            if (_acceptsAdvance)
            {
                AdvanceRequested?.Invoke();
            }
            else if (_choiceButtons.Count > 0)
            {
                LeaveRequested?.Invoke();
            }
        }

        /// <summary>Same as a left click on choice <paramref name="index"/>; for tests/tools.</summary>
        public void ClickChoice(int index)
        {
            if (index >= 0 && index < _choiceButtons.Count)
            {
                _choiceButtons[index].onClick.Invoke();
            }
        }

        /// <summary>Holder of the Investigate icon, a sibling of the choice list (created on first use).</summary>
        private RectTransform IconSlot()
        {
            if (_iconSlot == null && _choiceContainer != null && _choiceContainer.parent != null)
            {
                var go = new GameObject("InvestigateIconSlot", typeof(RectTransform));
                go.layer = _choiceContainer.gameObject.layer;
                _iconSlot = (RectTransform)go.transform;
                _iconSlot.SetParent(_choiceContainer.parent, false);
                _iconSlot.anchorMin = _iconSlot.anchorMax = _investigateIconAnchor;
                _iconSlot.pivot = new Vector2(1f, 0f);
                _iconSlot.anchoredPosition = _investigateIconOffset;
                _iconSlot.sizeDelta = new Vector2(_investigateIconSize, _investigateIconSize);
            }

            return _iconSlot;
        }

        /// <summary>Turns a choice button into the square magnifier button; the label stays (hidden) so tools can read the text.</summary>
        private void MakeIcon(Button button, TMP_Text label)
        {
            if (button.TryGetComponent(out HorizontalLayoutGroup row)) row.enabled = false;
            if (button.TryGetComponent(out LayoutElement element)) element.ignoreLayout = true;
            var rect = (RectTransform)button.transform;
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = rect.offsetMax = Vector2.zero;
            label.enabled = false;
            if (button.TryGetComponent(out ChoiceButtonSkin skin)) skin.UseScaleOnly();
            if (_investigateButton != null && button.targetGraphic is Image background)
            {
                background.sprite = _investigateButton;
                background.type = Image.Type.Simple;
                background.preserveAspect = true;
            }

            var glyph = new GameObject("Icon", typeof(RectTransform), typeof(Image));
            glyph.layer = button.gameObject.layer;
            var glyphRect = (RectTransform)glyph.transform;
            glyphRect.SetParent(rect, false);
            glyphRect.anchorMin = Vector2.zero;
            glyphRect.anchorMax = Vector2.one;
            glyphRect.offsetMin = new Vector2(_investigateGlyphInset, _investigateGlyphInset);
            glyphRect.offsetMax = new Vector2(-_investigateGlyphInset, -_investigateGlyphInset);
            Image image = glyph.GetComponent<Image>();
            image.sprite = _investigateGlyph != null ? _investigateGlyph : Magnifier();
            image.preserveAspect = true;
            image.raycastTarget = false;
            image.color = _investigateGlyph != null ? Color.white : label.color;
        }

        /// <summary>Placeholder magnifier (ring + handle), drawn once in code until the art exists.</summary>
        private static Sprite Magnifier()
        {
            if (_magnifier != null)
            {
                return _magnifier;
            }

            const int size = 64;
            var texture = new Texture2D(size, size, TextureFormat.RGBA32, false) { name = "InvestigateIcon", hideFlags = HideFlags.DontSave };
            var pixels = new Color32[size * size];
            var center = new Vector2(26f, 38f);
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    var p = new Vector2(x + 0.5f, y + 0.5f);
                    float ring = Mathf.Abs(Vector2.Distance(p, center) - 17f) - 4f;
                    float handle = DistanceToSegment(p, new Vector2(39f, 25f), new Vector2(56f, 8f)) - 5f;
                    float alpha = Mathf.Clamp01(0.5f - Mathf.Min(ring, handle));
                    pixels[y * size + x] = new Color32(255, 255, 255, (byte)(alpha * 255f));
                }
            }

            texture.SetPixels32(pixels);
            texture.Apply(false, true);
            _magnifier = Sprite.Create(texture, new Rect(0f, 0f, size, size), new Vector2(0.5f, 0.5f));
            _magnifier.hideFlags = HideFlags.DontSave;
            return _magnifier;
        }

        private static float DistanceToSegment(Vector2 p, Vector2 a, Vector2 b)
        {
            Vector2 ab = b - a;
            float t = Mathf.Clamp01(Vector2.Dot(p - a, ab) / ab.sqrMagnitude);
            return Vector2.Distance(p, a + ab * t);
        }

        private void Awake()
        {
            UiText.ShowLiterally(_speaker);
            UiText.ShowLiterally(_text);
            if (_choiceTemplate != null)
            {
                _choiceTemplate.gameObject.SetActive(false);
            }

            if (_advanceArea != null)
            {
                _advanceArea.onClick.AddListener(ClickOverlay);
            }

            Hide();
        }

        private void OnEnable()
        {
            if (_advanceAction != null && _advanceAction.action != null)
            {
                _advanceAction.action.performed += OnAdvanceAction;
                _advanceAction.action.Enable();
            }
        }

        private void OnDisable()
        {
            if (_advanceAction != null && _advanceAction.action != null)
            {
                _advanceAction.action.performed -= OnAdvanceAction;
            }
        }

        private void OnAdvanceAction(InputAction.CallbackContext context)
        {
            // The key press that showed this line must not also advance it.
            if (Time.frameCount != _shownFrame)
            {
                RequestAdvance();
            }
        }

        private void SetAcceptsAdvance(bool accepts)
        {
            _acceptsAdvance = accepts;
            if (_advanceIndicator != null)
            {
                _advanceIndicator.SetActive(accepts && IsShowing);
            }
        }

        private void ClearChoices()
        {
            foreach (Button button in _choiceButtons)
            {
                if (button != null)
                {
                    button.onClick.RemoveAllListeners();
                    button.gameObject.SetActive(false);
                    Destroy(button.gameObject);
                }
            }

            _choiceButtons.Clear();
        }
    }
}
