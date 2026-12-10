using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace CongQuaExpress.UI
{
    /// <summary>
    /// Hover look of a dialogue choice button (UI skin, DL-555): swaps the background sprite, the label colour / weight, shows a small
    /// marker and scales the button up slightly while the pointer is over it. Presentation only; the click still goes through the
    /// <see cref="Button"/> and <see cref="DialogueBoxView"/>.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class ChoiceButtonSkin : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
    {
        [SerializeField] private Image _background;
        [SerializeField] private Sprite _normalSprite;
        [SerializeField] private Sprite _hoverSprite;
        [SerializeField] private TMP_Text _label;
        [SerializeField] private Color _normalTextColor = new Color32(0xFF, 0xF1, 0xE6, 0xFF);
        [SerializeField] private Color _hoverTextColor = new Color32(0x2D, 0x34, 0x6C, 0xFF);
        [SerializeField] private GameObject _hoverMarker;
        [SerializeField] private float _hoverScale = 1.03f;
        [Tooltip("Only scale on hover (buttons whose art and text stay the same).")]
        [SerializeField] private bool _scaleOnly;

        public bool IsHovered { get; private set; }

        /// <summary>Keeps only the hover scale (used by the round Investigate icon button, which has its own art).</summary>
        public void UseScaleOnly()
        {
            _scaleOnly = true;
            if (_hoverMarker != null)
            {
                _hoverMarker.SetActive(false);
            }
        }

        public void OnPointerEnter(PointerEventData eventData) => Apply(true);

        public void OnPointerExit(PointerEventData eventData) => Apply(false);

        private void OnEnable() => Apply(false);

        private void OnDisable() => Apply(false);

        private void Apply(bool hovered)
        {
            IsHovered = hovered;
            transform.localScale = Vector3.one * (hovered ? _hoverScale : 1f);
            if (_scaleOnly)
            {
                return;
            }

            if (_background != null && _normalSprite != null && _hoverSprite != null)
            {
                _background.sprite = hovered ? _hoverSprite : _normalSprite;
            }

            if (_label != null)
            {
                _label.color = hovered ? _hoverTextColor : _normalTextColor;
                _label.fontStyle = hovered ? FontStyles.Bold : FontStyles.Normal;
            }

            if (_hoverMarker != null)
            {
                _hoverMarker.SetActive(hovered);
            }
        }
    }
}
