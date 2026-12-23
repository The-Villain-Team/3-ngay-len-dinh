using UnityEngine;

namespace CongQuaExpress.NPC
{
    // Apply after idle gestures and dialogue acting have picked the final frame.
    [DefaultExecutionOrder(210), DisallowMultipleComponent]
    public sealed class GamerKidPose : MonoBehaviour
    {
        private SpriteRenderer _body;
        private Sprite _last;
        private float _baseWidth;

        private void Awake()
        {
            _body = transform.Find("Body")?.GetComponent<SpriteRenderer>();
            if (_body != null) _baseWidth = Mathf.Abs(_body.transform.localScale.x);
        }

        // Match the waist and shorts of the neutral pose, ignoring raised arms.
        public static float WidthFor(string frame) => frame switch
        {
            "NPC_GAMER_KID_Stand_Angry" => 1.07f,
            "NPC_GAMER_KID_Stand_Cheer" => 1.07f,
            "NPC_GAMER_KID_Stand_Focus" => 0.96f,
            "NPC_GAMER_KID_Stand_Startled" => 0.93f,
            "NPC_GAMER_KID_Stand_Tease" => 0.935f,
            _ => 1f
        };

        private void LateUpdate()
        {
            if (_body == null || _last == _body.sprite) return;
            _last = _body.sprite;
            SetWidth(_last != null ? WidthFor(_last.name) : 1f);
        }

        private void OnDisable()
        {
            _last = null;
            if (_body != null) SetWidth(1f);
        }

        private void SetWidth(float factor)
        {
            Vector3 scale = _body.transform.localScale;
            scale.x = Mathf.Sign(scale.x) * _baseWidth * factor;
            _body.transform.localScale = scale;
        }
    }
}