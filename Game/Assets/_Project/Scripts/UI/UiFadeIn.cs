using UnityEngine;

namespace CongQuaExpress.UI
{
    /// <summary>
    /// Soft appearance for a UI block (UI motion, DL-556): each time the object is enabled its <see cref="CanvasGroup"/> fades from 0 to
    /// 1 over a short unscaled time, optionally after a delay per sibling index (choices appear one after another). Opacity only: the
    /// block never moves and never stops clicks, so input and tests behave exactly as without it.
    /// </summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(CanvasGroup))]
    public sealed class UiFadeIn : MonoBehaviour
    {
        [SerializeField] private float _seconds = 0.16f;
        [Tooltip("Extra delay per sibling index (0 = all at once).")]
        [SerializeField] private float _staggerPerSibling;

        private CanvasGroup _group;
        private float _time;
        private float _delay;

        private void OnEnable()
        {
            if (_group == null) _group = GetComponent<CanvasGroup>();
            _time = 0f;
            _delay = _staggerPerSibling * transform.GetSiblingIndex();
            _group.alpha = _seconds > 0f ? 0f : 1f;
        }

        private void OnDisable()
        {
            if (_group != null) _group.alpha = 1f;
        }

        private void Update()
        {
            if (_group.alpha >= 1f)
            {
                return;
            }

            _time += Time.unscaledDeltaTime;
            float t = Mathf.Clamp01((_time - _delay) / Mathf.Max(0.0001f, _seconds));
            _group.alpha = 1f - (1f - t) * (1f - t); // ease out
        }
    }
}
