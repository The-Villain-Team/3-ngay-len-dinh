using System;
using TMPro;
using UnityEngine;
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

        public bool IsShowing => _root != null && _root.activeSelf;

        public string Title => _title != null ? _title.text : string.Empty;

        public string Body => _body != null ? _body.text : string.Empty;

        public string ConfirmLabel => _confirmLabel != null ? _confirmLabel.text : string.Empty;

        public string CancelLabel => _cancelLabel != null ? _cancelLabel.text : string.Empty;

        public void Show(string title, string body, string confirmLabel, string cancelLabel, Action onConfirm, Action onCancel)
        {
            SetText(_title, title);
            SetText(_body, body);
            SetText(_confirmLabel, confirmLabel);
            SetText(_cancelLabel, cancelLabel);
            _onConfirm = onConfirm;
            _onCancel = onCancel;
            _shownFrame = Time.frameCount;
            _root.SetActive(true);
        }

        public void Hide()
        {
            _onConfirm = null;
            _onCancel = null;
            if (_root != null)
            {
                _root.SetActive(false);
            }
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
