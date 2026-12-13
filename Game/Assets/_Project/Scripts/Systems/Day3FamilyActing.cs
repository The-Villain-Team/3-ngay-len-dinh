using System;
using CongQuaExpress.NPC;
using UnityEngine;

namespace CongQuaExpress.Systems
{
    /// <summary>Family body language in the carriage, visible when the player walks back to them.</summary>
    [DefaultExecutionOrder(210)]
    public sealed class Day3FamilyActing : MonoBehaviour
    {
        private SpriteRenderer _dung;
        private SpriteRenderer _xuan;
        private SpriteRenderer _bi;
        private Func<bool> _together;
        private Func<bool> _happy;
        private Quaternion _xuanRest;
        private Quaternion _biRest;
        private bool _dungFlip;
        private bool _biFlip;
        private bool _acting;
        private SpriteRenderer[] _tears;
        private Sprite _tearSprite;
        private Texture2D _tearTexture;

        public static void Create(GameObject host, NpcActor dung, NpcActor xuan, NpcActor bi, Func<bool> together, Func<bool> happy)
        {
            SpriteRenderer dungBody = dung.transform.Find("Body")?.GetComponent<SpriteRenderer>();
            SpriteRenderer xuanBody = xuan.transform.Find("Body")?.GetComponent<SpriteRenderer>();
            SpriteRenderer biBody = bi.transform.Find("Body")?.GetComponent<SpriteRenderer>();
            if (dungBody == null || xuanBody == null || biBody == null)
            {
                return;
            }

            Day3FamilyActing acting = host.AddComponent<Day3FamilyActing>();
            acting._dung = dungBody;
            acting._xuan = xuanBody;
            acting._bi = biBody;
            acting._together = together;
            acting._happy = happy;
        }

        private void LateUpdate()
        {
            if (!_together())
            {
                Restore();
                return;
            }

            if (!_acting)
            {
                _acting = true;
                _dungFlip = _dung.flipX;
                _biFlip = _bi.flipX;
                _xuanRest = _xuan.transform.localRotation;
                _biRest = _bi.transform.localRotation;
            }

            bool happy = _happy();
            // The walk animator already mirrors Body when Dũng arrives from the left.
            _dung.flipX = (_dung.transform.localScale.x < 0f) == happy;
            _bi.flipX = happy;
            if (happy)
            {
                return;
            }

            _xuan.transform.localRotation = _xuanRest * Quaternion.Euler(0f, 0f, -5f);
            float sob = Mathf.Sin(Time.time * 16f) * 1.4f;
            _bi.transform.localRotation = _biRest * Quaternion.Euler(0f, 0f, 5f + sob);
            _tears ??= CreateTears();
            Bounds face = _bi.bounds;
            for (int i = 0; i < _tears.Length; i++)
            {
                SpriteRenderer tear = _tears[i];
                float falling = Mathf.Repeat(Time.time * 1.2f + i * 0.4f, 1f);
                tear.transform.position = new Vector3(face.center.x - face.size.x * (0.24f - i * 0.12f),
                    face.min.y + face.size.y * (0.76f - falling * 0.12f), face.center.z);
                tear.transform.localScale = face.size.y * new Vector3(0.027f, 0.045f, 1f);
                tear.sortingOrder = _bi.sortingOrder + 1;
                tear.color = new Color(0.73f, 0.9f, 1f, 1f - falling);
                tear.enabled = true;
            }
        }

        private SpriteRenderer[] CreateTears()
        {
            const int size = 16;
            _tearTexture = new Texture2D(size, size) { wrapMode = TextureWrapMode.Clamp };
            var pixels = new Color32[size * size];
            Vector2 center = Vector2.one * ((size - 1) * 0.5f);
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float alpha = Mathf.Clamp01(size * 0.5f - Vector2.Distance(new Vector2(x, y), center));
                    pixels[y * size + x] = new Color(1f, 1f, 1f, alpha);
                }
            }

            _tearTexture.SetPixels32(pixels);
            _tearTexture.Apply();
            _tearSprite = Sprite.Create(_tearTexture, new Rect(0f, 0f, size, size), Vector2.one * 0.5f, size);
            var tears = new SpriteRenderer[2];
            for (int i = 0; i < tears.Length; i++)
            {
                var tear = new GameObject("Tear");
                tear.transform.SetParent(_bi.transform.parent, false);
                tears[i] = tear.AddComponent<SpriteRenderer>();
                tears[i].sprite = _tearSprite;
                tears[i].sortingLayerID = _bi.sortingLayerID;
            }

            return tears;
        }

        private void Restore()
        {
            if (!_acting)
            {
                return;
            }

            _acting = false;
            if (_dung != null) { _dung.flipX = _dungFlip; }
            if (_bi != null)
            {
                _bi.flipX = _biFlip;
                _bi.transform.localRotation = _biRest;
            }

            if (_xuan != null) { _xuan.transform.localRotation = _xuanRest; }
            if (_tears != null)
            {
                foreach (SpriteRenderer tear in _tears)
                {
                    if (tear != null) { tear.enabled = false; }
                }
            }
        }

        private void OnDisable() => Restore();

        private void OnDestroy()
        {
            if (_tears != null)
            {
                foreach (SpriteRenderer tear in _tears)
                {
                    if (tear != null) { Destroy(tear.gameObject); }
                }
            }

            Destroy(_tearSprite);
            Destroy(_tearTexture);
        }
    }
}
