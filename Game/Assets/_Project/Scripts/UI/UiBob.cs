using UnityEngine;

namespace CongQuaExpress.UI
{
    /// <summary>
    /// Small idle bob for a UI hint (UI motion, DL-549), e.g. the dialogue "next" arrow: moves the rect up and down around its
    /// placed position on unscaled time. Visual only; it has no raycast target.
    /// </summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(RectTransform))]
    public sealed class UiBob : MonoBehaviour
    {
        [SerializeField] private float _amplitude = 4f;
        [SerializeField] private float _speed = 3.5f;

        private RectTransform _rect;
        private Vector2 _home;

        private void Awake()
        {
            _rect = (RectTransform)transform;
            _home = _rect.anchoredPosition;
        }

        private void OnDisable()
        {
            if (_rect != null) _rect.anchoredPosition = _home;
        }

        private void Update()
        {
            _rect.anchoredPosition = _home + new Vector2(0f, Mathf.Sin(Time.unscaledTime * _speed) * _amplitude);
        }
    }
}
