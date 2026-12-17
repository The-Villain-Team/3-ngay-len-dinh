using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace CongQuaExpress.UI
{
    /// <summary>
    /// Greybox yes/no prompt (integrated slice, DL-492), implementing <see cref="IConfirmPromptView"/>: a centred panel over a dimmed,
    /// click-blocking overlay with a title, a body line and two buttons. Esc answers "cancel". Generic: the caller supplies every text.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class ConfirmPromptView : MonoBehaviour, IConfirmPromptView
    {
        [SerializeField] private GameObject _root;
        [SerializeField] private TMP_Text _title;
        [SerializeField] private TMP_Text _body;
        [SerializeField] private Button _confirmButton;
        [SerializeField] private TMP_Text _confirmLabel;
        [SerializeField] private Button _cancelButton;
        [SerializeField] private TMP_Text _cancelLabel;

        private Action _onConfirm;
        private Action _onCancel;
        private int _shownFrame = -1;
        private GameObject _dayReceipt;
        private GameObject _standardPanel;
        private Button _receiptCancel;
        private Button _receiptConfirm;

        public bool IsShowing => _root != null && _root.activeSelf;

        public string Title => _title != null ? _title.text : string.Empty;

        public string Body => _body != null ? _body.text : string.Empty;

        public string ConfirmLabel => _confirmLabel != null ? _confirmLabel.text : string.Empty;

        public string CancelLabel => _cancelLabel != null ? _cancelLabel.text : string.Empty;

        public void Show(string title, string body, string confirmLabel, string cancelLabel, Action onConfirm, Action onCancel)
        {
            UseDayReceipt(false);
            SetText(_title, title);
            SetText(_body, body);
            SetText(_confirmLabel, confirmLabel);
            SetText(_cancelLabel, cancelLabel);
            _onConfirm = onConfirm;
            _onCancel = onCancel;
            _shownFrame = Time.frameCount;
            _root.SetActive(true);
        }

        public void ShowSkipDay(Action onConfirm, Action onCancel)
        {
            if (_dayReceipt == null) BuildDayReceipt();
            Show(UiMessages.SkipDayTitle, UiMessages.SkipDayBody, UiMessages.SkipDayConfirm, UiMessages.SkipDayCancel, onConfirm, onCancel);
            UseDayReceipt(true);
            _receiptCancel.Select();
        }

        public void Hide()
        {
            var events = EventSystem.current;
            if (events != null && _dayReceipt != null &&
                (events.currentSelectedGameObject == _receiptCancel.gameObject || events.currentSelectedGameObject == _receiptConfirm.gameObject))
                events.SetSelectedGameObject(null);
            _onConfirm = null;
            _onCancel = null;
            if (_root != null)
            {
                _root.SetActive(false);
            }
        }

        private void UseDayReceipt(bool visible)
        {
            if (_dayReceipt == null) return;
            _dayReceipt.SetActive(visible);
            _standardPanel.SetActive(!visible);
        }

        private void BuildDayReceipt()
        {
            _standardPanel = _title.transform.parent.gameObject;
            var receipt = ReceiptBox(_root.transform, "Skip day receipt", 0f, 0f, 730f, 326f);
            _dayReceipt = receipt.gameObject;
            var paper = receipt.gameObject.AddComponent<RawImage>();
            paper.texture = Resources.Load<Texture2D>("SettingsDayReceipt");
            Color navy = new Color32(41, 52, 77, 255);
            Color cream = new Color32(252, 241, 219, 255);
            ReceiptLabel(receipt, UiMessages.SkipDayTitle, 0f, 114f, 646f, 38f, cream).fontStyle = FontStyles.Bold;
            ReceiptLabel(receipt, UiMessages.SkipDayBody, 0f, 8f, 628f, 27f, navy);
            _receiptCancel = ReceiptButton(receipt, UiMessages.SkipDayCancel, -211f, new Color32(231, 212, 180, 255), navy, RequestCancel);
            _receiptConfirm = ReceiptButton(receipt, UiMessages.SkipDayConfirm, 211f, navy, cream, RequestConfirm);
            _receiptCancel.navigation = new Navigation { mode = Navigation.Mode.Explicit, selectOnRight = _receiptConfirm };
            _receiptConfirm.navigation = new Navigation { mode = Navigation.Mode.Explicit, selectOnLeft = _receiptCancel };
        }

        private Button ReceiptButton(Transform parent, string text, float x, Color background, Color foreground, Action action)
        {
            var rect = ReceiptBox(parent, text, x, -107f, 240f, 60f);
            var face = rect.gameObject.AddComponent<Image>();
            face.color = background;
            var button = rect.gameObject.AddComponent<Button>();
            button.targetGraphic = face;
            var colors = button.colors;
            colors.highlightedColor = colors.selectedColor = new Color(1f, .86f, .7f);
            button.colors = colors;
            button.onClick.AddListener(() => action());
            ReceiptLabel(rect, text, 0f, 0f, 240f, 28f, foreground).fontStyle = FontStyles.Bold;
            return button;
        }

        private TMP_Text ReceiptLabel(Transform parent, string text, float x, float y, float width, float fontSize, Color color)
        {
            var area = ReceiptBox(parent, "Label", x, y, width, 70f);
            var label = SystemWindowView.Label("Text", area, _title.font, fontSize, color, TextAlignmentOptions.Center);
            SystemWindowView.Stretch(label.rectTransform, 0f);
            label.text = text;
            return label;
        }

        private static RectTransform ReceiptBox(Transform parent, string name, float x, float y, float width, float height)
        {
            var center = new Vector2(.5f, .5f);
            return SystemWindowView.Rect(name, parent, center, center, new Vector2(x, y), new Vector2(width, height));
        }

        /// <summary>Same as pressing the confirm button (button, tests, tools).</summary>
        public void RequestConfirm() => Answer(true);

        /// <summary>Same as pressing the cancel button or Esc.</summary>
        public void RequestCancel() => Answer(false);

        private void Awake()
        {
            UiText.ShowLiterally(_title);
            UiText.ShowLiterally(_body);
            UiText.ShowLiterally(_confirmLabel);
            UiText.ShowLiterally(_cancelLabel);
            if (_confirmButton != null)
            {
                _confirmButton.onClick.AddListener(RequestConfirm);
            }

            if (_cancelButton != null)
            {
                _cancelButton.onClick.AddListener(RequestCancel);
            }

            if (_root != null && _root != gameObject)
            {
                _root.SetActive(false);
            }
        }

        private void OnDestroy()
        {
            if (_confirmButton != null)
            {
                _confirmButton.onClick.RemoveListener(RequestConfirm);
            }

            if (_cancelButton != null)
            {
                _cancelButton.onClick.RemoveListener(RequestCancel);
            }
        }

        private void Update()
        {
            // Not in the frame the prompt opened, so the key that opened it cannot answer it.
            Keyboard keyboard = Keyboard.current;
            if (IsShowing && Time.frameCount != _shownFrame && keyboard != null && keyboard.escapeKey.wasPressedThisFrame)
            {
                RequestCancel();
            }
        }

        private void Answer(bool confirmed)
        {
            if (!IsShowing)
            {
                return;
            }

            Action callback = confirmed ? _onConfirm : _onCancel;
            Hide();
            callback?.Invoke();
        }

        private static void SetText(TMP_Text target, string value)
        {
            if (target != null)
            {
                target.text = value ?? string.Empty;
            }
        }
    }
}
