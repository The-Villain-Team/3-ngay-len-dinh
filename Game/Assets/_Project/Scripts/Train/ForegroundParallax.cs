using UnityEngine;

namespace CongQuaExpress.Train
{
    /// <summary>
    /// Visual only: a foreground object (closer to the viewer than the gameplay plane, e.g. the front poles) slides a little faster
    /// than the train when the camera moves, which gives the side view depth. It runs after the camera rig has moved
    /// (<see cref="DefaultExecutionOrderAttribute"/>), only in Play Mode, and only moves this transform on x. No collider, no gameplay.
    /// </summary>
    [DefaultExecutionOrder(1000)]
    public sealed class ForegroundParallax : MonoBehaviour
    {
        [Tooltip("Extra screen speed compared with the train: 0 = moves with the train, 0.25 = 25 % faster.")]
        [SerializeField] private float _strength = 0.25f;

        private Camera _camera;
        private float _baseX;

        private void Start()
        {
            _baseX = transform.position.x;
            _camera = Camera.main;
        }

        private void LateUpdate()
        {
            if (_camera == null)
            {
                _camera = Camera.main;
                if (_camera == null)
                {
                    return;
                }
            }

            Vector3 p = transform.position;
            p.x = _baseX + (_baseX - _camera.transform.position.x) * _strength;
            transform.position = p;
        }
    }
}
