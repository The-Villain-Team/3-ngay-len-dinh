using UnityEngine;

namespace CongQuaExpress.Train
{
    /// <summary>
    /// Visual only: keeps a camera-child decoration (the screen-corner leaves) at a fixed distance from a screen corner, whatever
    /// the aspect ratio and orthographic size (wider screens see more of the train, DL-546, so a fixed local x would drift
    /// away from the edge). The parent must be the orthographic camera.
    /// </summary>
    [DefaultExecutionOrder(1000)]
    public sealed class ScreenCornerAnchor : MonoBehaviour
    {
        [Tooltip("Distance from the right (positive) or left (negative) screen edge to this transform, in world units.")]
        [SerializeField] private float _insetFromRight = 0.93f;
        [Tooltip("Distance from the bottom screen edge to this transform, in world units.")]
        [SerializeField] private float _insetFromBottom = 0.9f;

        private Camera _camera;

        private void Awake()
        {
            _camera = GetComponentInParent<Camera>();
        }

        private void LateUpdate()
        {
            if (_camera == null || !_camera.orthographic)
            {
                return;
            }

            float halfHeight = _camera.orthographicSize;
            float halfWidth = halfHeight * _camera.aspect;
            Vector3 p = transform.localPosition;
            p.x = halfWidth - _insetFromRight;
            p.y = -halfHeight + _insetFromBottom;
            transform.localPosition = p;
        }
    }
}
