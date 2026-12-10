using System.Collections.Generic;
using CongQuaExpress.Interaction;
using TMPro;
using UnityEngine;

namespace CongQuaExpress.UI
{
    /// <summary>
    /// Hover hint above the world object under the mouse (UI skin, DL-555; the "Nói chuyện" bubble of the REF image, with a left-mouse
    /// icon instead of a key): "Nói chuyện" for an NPC, "Xem" for a prop, "Ngồi xuống" for a seat (texts PROPOSED). Display only: it
    /// reads <see cref="PointerPicker.HoveredTarget"/>, so it appears exactly when the hover highlight does (never while input is
    /// locked, never over UI), and it never blocks clicks (no raycast targets).
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class InteractPromptView : MonoBehaviour
    {
        [SerializeField] private PointerPicker _picker;
        [SerializeField] private Camera _camera;
        [Tooltip("The bubble; pivot at its bottom centre (the tail tip).")]
        [SerializeField] private RectTransform _bubble;
        [SerializeField] private TMP_Text _label;

        [Header("Texts (PROPOSED, DL-555)")]
        [SerializeField] private string _npcText = "Nói chuyện";
        [SerializeField] private string _propText = "Xem";
        [SerializeField] private string _seatText = "Ngồi xuống";

        [Header("Layout (reference pixels)")]
        [SerializeField] private float _gapAboveTarget = 14f;
        [SerializeField] private float _screenMargin = 12f;

        private readonly List<SpriteRenderer> _renderers = new List<SpriteRenderer>();
        private Canvas _canvas;

        /// <summary>The shown hint, or empty when hidden (tests, tools).</summary>
        public string CurrentText => _bubble != null && _bubble.gameObject.activeSelf && _label != null ? _label.text : string.Empty;

        /// <summary>The hint text for a kind of target.</summary>
        public string TextFor(InteractableKind kind)
        {
            switch (kind)
            {
                case InteractableKind.Npc: return _npcText;
                case InteractableKind.Seat: return _seatText;
                default: return _propText;
            }
        }

        private void Awake()
        {
            if (_picker == null) _picker = FindAnyObjectByType<PointerPicker>();
            _canvas = GetComponentInParent<Canvas>();
            UiText.ShowLiterally(_label);
            Show(false);
        }

        private void LateUpdate()
        {
            IInteractable target = _picker != null ? _picker.HoveredTarget : null;
            Camera cam = _camera != null ? _camera : Camera.main;
            if (target == null || cam == null || !(target is Component component) || !TryGetTop(component, out Vector3 top))
            {
                Show(false);
                return;
            }

            _label.text = TextFor(target.Kind);
            Show(true);

            var parent = (RectTransform)_bubble.parent;
            Vector2 screen = cam.WorldToScreenPoint(top);
            Camera uiCamera = _canvas != null && _canvas.renderMode != RenderMode.ScreenSpaceOverlay ? _canvas.worldCamera : null;
            if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(parent, screen, uiCamera, out Vector2 local))
            {
                Show(false);
                return;
            }

            local.y += _gapAboveTarget;
            Rect area = parent.rect;
            float half = _bubble.rect.width * 0.5f;
            local.x = Mathf.Clamp(local.x, area.xMin + _screenMargin + half, area.xMax - _screenMargin - half);
            local.y = Mathf.Min(local.y, area.yMax - _screenMargin - _bubble.rect.height);
            _bubble.anchoredPosition = local - AnchorReference(parent);
        }

        /// <summary>Top centre of the target's visible sprites (falls back to its colliders).</summary>
        private bool TryGetTop(Component target, out Vector3 top)
        {
            top = default;
            bool found = false;
            Bounds bounds = default;
            target.GetComponentsInChildren(false, _renderers);
            foreach (SpriteRenderer renderer in _renderers)
            {
                if (!renderer.enabled || renderer.sprite == null)
                {
                    continue;
                }

                if (found) bounds.Encapsulate(renderer.bounds);
                else bounds = renderer.bounds;
                found = true;
            }

            if (!found)
            {
                foreach (Collider2D collider in target.GetComponentsInChildren<Collider2D>())
                {
                    if (found) bounds.Encapsulate(collider.bounds);
                    else bounds = collider.bounds;
                    found = true;
                }
            }

            if (found)
            {
                top = new Vector3(bounds.center.x, bounds.max.y, bounds.center.z);
            }

            return found;
        }

        // anchoredPosition is measured from the anchor; the local point is measured from the parent's pivot.
        private Vector2 AnchorReference(RectTransform parent)
        {
            Rect area = parent.rect;
            Vector2 anchor = _bubble.anchorMin;
            return new Vector2(area.xMin + area.width * anchor.x, area.yMin + area.height * anchor.y);
        }

        private void Show(bool shown)
        {
            if (_bubble != null && _bubble.gameObject.activeSelf != shown)
            {
                _bubble.gameObject.SetActive(shown);
            }
        }
    }
}
