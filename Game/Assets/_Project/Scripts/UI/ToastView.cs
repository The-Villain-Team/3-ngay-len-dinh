using CongQuaExpress.Core;
using TMPro;
using UnityEngine;

namespace CongQuaExpress.UI
{
    /// <summary>
    /// Greybox toast (P1-21). Shows a message for <see cref="UiConfig.ToastDurationSeconds"/> (unscaled time) and hides itself.
    /// The toast never blocks clicks (CanvasGroup.blocksRaycasts = false).
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class ToastView : MonoBehaviour, INotificationView
    {
        [SerializeField] private TuningConfig _tuning;
        [SerializeField] private CanvasGroup _group;
        [SerializeField] private TMP_Text _label;

        private readonly ToastState _state = new ToastState();

        public bool IsVisible => _state.IsVisible;

        public string CurrentText => _label != null ? _label.text : string.Empty;

        public void Show(string message)
        {
            if (_tuning == null || _tuning.Ui == null)
            {
                Debug.LogError("[ToastView] TuningConfig with a UI section is not assigned; the toast duration is unknown.", this);
                return;
            }

            _label.text = message ?? string.Empty;
            _state.Show(_tuning.Ui.ToastDurationSeconds);
            Apply();
        }

        /// <summary>Shows the Too Far message (GDD §5.1).</summary>
        public void ShowTooFar() => Show(UiMessages.TooFar);

        private void Awake()
        {
            UiText.ShowLiterally(_label);
            if (_group != null)
            {
                _group.blocksRaycasts = false;
                _group.interactable = false;
            }

            Apply();
        }

        private void Update()
        {
            if (_state.Tick(Time.unscaledDeltaTime))
            {
                Apply();
            }
        }

        private void Apply()
        {
            if (_group != null)
            {
                _group.alpha = _state.IsVisible ? 1f : 0f;
            }
        }
    }
}
