using CongQuaExpress.Core;
using UnityEngine;

namespace CongQuaExpress.Systems
{
    /// <summary>
    /// Camera section of the shared tuning configuration (P1-04, P1-16, P1-17). Placement in <c>Systems/</c> follows the
    /// ARCHITECTURE §2.2 placeholder for camera code (TA-12).
    /// </summary>
    [CreateAssetMenu(fileName = "CameraConfig", menuName = "Cong Qua Express/Config/Camera Config")]
    public sealed class CameraConfig : ScriptableObject
    {
        [Tooltip("Orthographic size of the gameplay camera (DL-412 / DL-423: seated-view baseline at 16:9; follow framing GD-15).")]
        [SerializeField] private TunedFloat _orthographicSize;

        [Tooltip("World Y of the camera centre; the follow camera moves horizontally only (DL-202).")]
        [SerializeField] private TunedFloat _viewCenterY;

        [Tooltip("Smoothing time for follow and override transitions, seconds. 0 = snap.")]
        [SerializeField] private TunedFloat _smoothTime;

        public TunedFloat OrthographicSize => _orthographicSize;

        public TunedFloat ViewCenterY => _viewCenterY;

        [Tooltip("Extra world units the follow camera may show beyond each inner end of the train (end-wall art, DL-546). 0 = stop at the inner ends.")]
        [SerializeField] private TunedFloat _endMargin;

        public TunedFloat SmoothTime => _smoothTime;

        public TunedFloat EndMargin => _endMargin;
    }
}
