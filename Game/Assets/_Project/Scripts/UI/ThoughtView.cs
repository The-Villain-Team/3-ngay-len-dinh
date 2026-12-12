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
        private CanvasGroup _group;
        private UiFadeIn _fadeIn;
        private bool _linked;
        private bool _closing;

        public event Action Closed;

        /// <summary>False as soon as the player closes it, even while a linked panel is still fading out.</summary>
        public bool IsShowing => _root != null && _root.activeSelf && !_closing;

        /// <summary>True after a close while the linked panel is still visible, fading out with what it is linked to.</summary>
        public bool IsFadingOut => _root != null && _root.activeSelf && _closing;

        public string CurrentText => _text != null ? _text.text : string.Empty;

        public void ShowThought(string text)
        {
            Unlink();
            _closing = false;
            _text.text = text ?? string.Empty;
            _root.SetActive(true);
            _shownFrame = Time.frameCount;
        }

        public void Hide()
        {
            _closing = false;
            if (_root != null)
            {
                _root.SetActive(false);
            }

            Unlink();
        }

        /// <summary>Same as the player's close input; used by the close area and by tests/tools.</summary>
        public void RequestClose()
        {
            if (!IsShowing)
            {
                return;
            }

            if (_linked)
            {
                // The linker fades the panel out with its own picture, then calls Hide (Investigate detail card, user 2026-12-12).
                _closing = true;
                if (_group != null)
                {
                    _group.blocksRaycasts = false;
                }
            }
            else
            {
                Hide();
            }

            Closed?.Invoke();
        }

        /// <summary>
        /// Lets another view drive the panel's opacity, so the thought appears and disappears together with it (Investigate: the
        /// detail card, user 2026-12-12). Call every frame while linked; <see cref="Hide"/> or a new thought ends the link.
        /// </summary>
        public void SetLinkedAlpha(float alpha)
        {
            if (_root == null)
            {
                return;
            }

            if (_group == null)
            {
                _group = _root.GetComponent<CanvasGroup>();
                _fadeIn = _root.GetComponent<UiFadeIn>();
            }

            if (_group == null)
            {
                return;
            }

            if (_fadeIn != null && _fadeIn.enabled)
            {
                _fadeIn.enabled = false;
            }

            _linked = true;
            _group.alpha = Mathf.Clamp01(alpha);
        }

        private void Unlink()
        {
            if (!_linked)
            {
                return;
            }

            _linked = false;
            if (_group != null)
            {
                _group.alpha = 1f;
                _group.blocksRaycasts = true;
            }

            if (_fadeIn != null)
            {
                _fadeIn.enabled = true; // re-enabled while hidden or just before a new thought, so its normal fade-in still runs
            }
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
