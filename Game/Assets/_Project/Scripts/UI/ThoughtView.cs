using System;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace CongQuaExpress.UI
{
    /// <summary>
    /// Greybox Thought UI (P1-23), implementing <see cref="IThoughtView"/>. Shows the caller's text exactly, with no speaker name and a
    /// look distinct from the dialogue box. Close (DL-455, resolves GD-08): click anywhere, Space or Enter; no timer.
    /// While shown, a full-screen raycast target keeps clicks from reaching the world.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class ThoughtView : MonoBehaviour, IThoughtView
    {
        [SerializeField] private GameObject _root;
        [SerializeField] private Button _closeArea;
        [SerializeField] private TMP_Text _text;
        [SerializeField] private InputActionReference _advanceAction;

        private int _shownFrame = -1;

        public event Action Closed;

        public bool IsShowing => _root != null && _root.activeSelf;

        public string CurrentText => _text != null ? _text.text : string.Empty;

        public void ShowThought(string text)
        {
            _text.text = text ?? string.Empty;
            _root.SetActive(true);
            _shownFrame = Time.frameCount;
        }

        public void Hide()
        {
            if (_root != null)
            {
                _root.SetActive(false);
            }
        }

        /// <summary>Same as the player's close input; used by the close area and by tests/tools.</summary>
        public void RequestClose()
        {
            if (!IsShowing)
            {
                return;
            }

            Hide();
            Closed?.Invoke();
        }

        private void Awake()
        {
            UiText.ShowLiterally(_text);
            if (_closeArea != null)
            {
                _closeArea.onClick.AddListener(RequestClose);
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
            // The key press that opened the thought must not also close it.
            if (Time.frameCount != _shownFrame)
            {
                RequestClose();
            }
        }
    }
}
