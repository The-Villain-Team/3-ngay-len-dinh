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
    /// <item>No leakage: while open, a full-screen raycast target sits under the box, so world clicks hit UI instead
    /// (see <see cref="UiPointerGuard"/>); gameplay input is also locked by the runner's Dialogue mode.</item>
    /// </list>
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class DialogueBoxView : MonoBehaviour, IDialogueView
    {
        [SerializeField] private GameObject _root;
        [SerializeField] private Button _advanceArea;
        [SerializeField] private TMP_Text _speaker;
        [SerializeField] private TMP_Text _text;
        [SerializeField] private GameObject _advanceIndicator;
        [SerializeField] private RectTransform _choiceContainer;
        [SerializeField] private Button _choiceTemplate;
        [SerializeField] private InputActionReference _advanceAction;

        private readonly List<Button> _choiceButtons = new List<Button>();
        private bool _acceptsAdvance;
        private int _shownFrame = -1;

        public event Action AdvanceRequested;

        public event Action<int> ChoiceSelected;

        public bool IsShowing => _root != null && _root.activeSelf;

        public string SpeakerText => _speaker != null ? _speaker.text : string.Empty;

        public string BodyText => _text != null ? _text.text : string.Empty;

        public int ChoiceCount => _choiceButtons.Count;

        public void ShowLine(string speaker, string text)
        {
            ClearChoices();
            _root.SetActive(true);
            _speaker.text = speaker ?? string.Empty;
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
                Button button = Instantiate(_choiceTemplate, _choiceContainer);
                button.gameObject.name = $"Choice {i}";
                button.gameObject.SetActive(true);
                TMP_Text label = button.GetComponentInChildren<TMP_Text>(true);
                UiText.ShowLiterally(label);
                label.text = choiceTexts[i] ?? string.Empty;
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

        /// <summary>Same as a left click on choice <paramref name="index"/>; for tests/tools.</summary>
        public void ClickChoice(int index)
        {
            if (index >= 0 && index < _choiceButtons.Count)
            {
                _choiceButtons[index].onClick.Invoke();
            }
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
                _advanceArea.onClick.AddListener(RequestAdvance);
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
