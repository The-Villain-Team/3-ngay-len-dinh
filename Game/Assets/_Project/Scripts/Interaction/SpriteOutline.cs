using UnityEngine;

namespace CongQuaExpress.Interaction
{
    /// <summary>
    /// Hover outline that follows the shape of a sprite (DL-549; replaces the greybox rectangle behind NPCs and props). Lives on the
    /// object a <see cref="HoverHighlight"/> switches on: while active it copies the source sprite (pose swaps, walk frames, flips and
    /// the depth-lane offset included) into a few flat-colour copies drawn just behind the source, shifted a little in every direction,
    /// which reads as a soft warm rim. Presentation only.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class SpriteOutline : MonoBehaviour
    {
        private const int Directions = 8;

        [SerializeField] private SpriteRenderer _source;
        [Tooltip("Flat-colour material (Sprite/Silhouette shader).")]
        [SerializeField] private Material _silhouette;
        [SerializeField] private Color _color = new Color32(0xFF, 0xE9, 0xC4, 0xF2);
        [Tooltip("Rim width in world units.")]
        [SerializeField] private float _width = 0.022f;
        [Tooltip("Gentle breathing of the rim's opacity (0 = none).")]
        [SerializeField] private float _pulse = 0.18f;
        [SerializeField] private float _pulseSpeed = 4f;

        private readonly SpriteRenderer[] _copies = new SpriteRenderer[Directions];
        private bool _built;

        public SpriteRenderer Source => _source;

        private void OnEnable()
        {
            Build();
            Follow();
        }

        private void LateUpdate() => Follow();

        private void Build()
        {
            if (_built || _source == null)
            {
                return;
            }

            _built = true;
            // The greybox rectangle on this object is no longer drawn.
            if (TryGetComponent(out SpriteRenderer own))
            {
                own.enabled = false;
            }

            for (int i = 0; i < Directions; i++)
            {
                var go = new GameObject("Rim " + i);
                go.layer = gameObject.layer;
                go.transform.SetParent(transform, false);
                SpriteRenderer copy = go.AddComponent<SpriteRenderer>();
                if (_silhouette != null) copy.sharedMaterial = _silhouette;
                _copies[i] = copy;
            }
        }

        private void Follow()
        {
            if (!_built)
            {
                return;
            }

            Transform source = _source.transform;
            transform.localPosition = source.localPosition;
            transform.localRotation = source.localRotation;
            transform.localScale = source.localScale;

            Color color = _color;
            if (_pulse > 0f)
            {
                color.a *= 1f - _pulse * 0.5f * (1f + Mathf.Sin(Time.unscaledTime * _pulseSpeed));
            }

            Vector3 scale = transform.lossyScale;
            for (int i = 0; i < Directions; i++)
            {
                SpriteRenderer copy = _copies[i];
                copy.sprite = _source.sprite;
                copy.flipX = _source.flipX;
                copy.flipY = _source.flipY;
                copy.color = color;
                copy.sortingLayerID = _source.sortingLayerID;
                copy.sortingOrder = _source.sortingOrder - 1;
                float angle = i * Mathf.PI * 2f / Directions;
                copy.transform.localPosition = new Vector3(
                    Mathf.Cos(angle) * _width / Mathf.Max(0.0001f, Mathf.Abs(scale.x)),
                    Mathf.Sin(angle) * _width / Mathf.Max(0.0001f, Mathf.Abs(scale.y)),
                    0f);
            }
        }
    }
}
