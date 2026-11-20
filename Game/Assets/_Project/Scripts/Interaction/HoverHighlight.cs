using UnityEngine;

namespace CongQuaExpress.Interaction
{
    /// <summary>
    /// Greybox hover feedback (P1-19, GDD §5.2 "viền sáng nhẹ"): enables an outline object behind the target's sprite.
    /// Purely visual; the click is the real interaction. Shown only for interactable targets (cameo/background NPCs never).
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class HoverHighlight : MonoBehaviour
    {
        [SerializeField] private GameObject _outline;

        public bool IsShown => _outline != null && _outline.activeSelf;

        public void SetShown(bool shown)
        {
            if (_outline != null && _outline.activeSelf != shown)
            {
                _outline.SetActive(shown);
            }
        }

        private void Awake()
        {
            SetShown(false);
        }
    }
}
