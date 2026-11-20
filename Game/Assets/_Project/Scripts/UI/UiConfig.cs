using CongQuaExpress.Core;
using UnityEngine;

namespace CongQuaExpress.UI
{
    /// <summary>
    /// UI section of the shared tuning configuration (P1-04 option (b), DL-443), referenced by <see cref="TuningConfig.Ui"/>.
    /// Only the values that P1-21 – P1-23 need. Thought UI has no duration: it closes on player input, with no timer (DL-455).
    /// </summary>
    [CreateAssetMenu(fileName = "UiConfig", menuName = "Cong Qua Express/Config/UI Config")]
    public sealed class UiConfig : ScriptableObject
    {
        [Tooltip("How long a toast stays visible, in seconds (unscaled time). Source: \"khoảng 1,2 giây\" (P1-21), PROPOSED.")]
        [SerializeField] private float _toastDurationSeconds = 1.2f;

        [SerializeField] private ConfigValueStatus _toastDurationStatus = ConfigValueStatus.Proposed;

        public float ToastDurationSeconds => _toastDurationSeconds;

        public ConfigValueStatus ToastDurationStatus => _toastDurationStatus;
    }
}
