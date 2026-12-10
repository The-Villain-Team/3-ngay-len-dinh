using System;
using UnityEngine;
using UnityEngine.UI;

namespace CongQuaExpress.UI
{
    /// <summary>Art of the system mascot (DL-563): the tyre body and the two wings, same-size layers cut from one drawing.
    /// Pivots come from the sprites: body = tyre centre, wings = wing root (they rotate around it).</summary>
    [Serializable]
    public sealed class SystemMascotArt
    {
        public Sprite Body;
        public Sprite WingLeft;
        public Sprite WingRight;

        public bool IsComplete => Body != null && WingLeft != null && WingRight != null;
    }

    /// <summary>
    /// The system's mascot "Lốp Trưởng" (DL-561, art and motion DL-563; values PROPOSED): a winged tyre. It pops in with a burst
    /// (<see cref="Appear"/>), flies back and forth around its spot (wings flapping, body bobbing and banking into the motion), glides
    /// beside the system window when that opens (<see cref="MoveTo"/>) and vanishes with a burst (<see cref="Disappear"/>).
    /// Without art it draws the old code greybox. Unscaled time. Visual only: it never takes clicks.
    /// </summary>
    public sealed class SystemMascotView : MonoBehaviour
    {
        // Canvas units (reference 1920 × 1080, centre origin). The window is 1000 wide, centred at y 70: its right edge is at x 500.
        /// <summary>Spot above the open window, centred on it (DL-563, user: centred composition, never touching the window).</summary>
        public static readonly Vector2 RestPosition = new Vector2(0f, 300f);
        /// <summary>Where it shows up before the window opens: above the protagonist's head (he sits at the screen centre), clear of every head.</summary>
        public static readonly Vector2 FreePosition = new Vector2(0f, 155f);
        /// <summary>How far it flies back and forth (x) and up and down (y) around its spot.</summary>
        public static readonly Vector2 FreeSwing = new Vector2(70f, 14f);
        public static readonly Vector2 RestSwing = new Vector2(40f, 6f);
        /// <summary>Size factor above the open window (it grows a little when the window comes, user 2026-12-10).</summary>
        public const float RestScale = 1.2f;

        /// <summary>Tyre diameter (tread tips) in canvas units.</summary>
        public const float Size = 110f;
        public const float AppearSeconds = 0.55f;
        public const float DisappearSeconds = 0.45f;
        public const float SwingPeriod = 3.6f;
        private const float GlideRate = 3.5f; // 1/s, exponential glide of the spot / swing
        private const float BurstSeconds = 0.5f;
        private const int Sparkles = 10;

        private static Sprite _ring;
        private static Sprite _disc;

        private RectTransform _flyer;
        private RectTransform _body;
        private RectTransform _leftWing;
        private RectTransform _rightWing;
        private RectTransform _burst;
        private Image _burstRing;
        private readonly RectTransform[] _sparkles = new RectTransform[Sparkles];
        private readonly Vector2[] _sparkleDirections = new Vector2[Sparkles];

        private State _state = State.Hidden;
        private float _time;
        private float _clock;
        private float _burstTime = -1f;
        private Vector2 _spot;
        private Vector2 _targetSpot;
        private Vector2 _swing;
        private Vector2 _targetSwing;
        private Vector2 _lastPosition;
        private float _scale = 1f;
        private float _targetScale = 1f;

        public enum State
        {
            Hidden,
            Appearing,
            Hovering,
            Disappearing,
        }

        public State Current => _state;

        /// <summary>On screen (appearing or hovering).</summary>
        public bool IsShown => _state == State.Appearing || _state == State.Hovering;

        /// <summary>Seconds since it last appeared (0 when hidden).</summary>
        public float ShownSeconds { get; private set; }

        /// <summary>Where the flyer is now (canvas units).</summary>
        public Vector2 Position => _flyer.anchoredPosition;

        public static SystemMascotView Create(Transform parent, SystemMascotArt art = null)
        {
            var go = new GameObject("SystemMascot", typeof(RectTransform));
            go.transform.SetParent(parent, false);
            SystemMascotView view = go.AddComponent<SystemMascotView>();
            view.Build(art);
            return view;
        }

        /// <summary>Pops in at <paramref name="spot"/> (no-op while already shown).</summary>
        public void Appear(Vector2 spot, Vector2 swing)
        {
            if (IsShown)
            {
                return;
            }

            gameObject.SetActive(true);
            _state = State.Appearing;
            _time = 0f;
            ShownSeconds = 0f;
            _spot = _targetSpot = spot;
            _swing = _targetSwing = swing;
            _scale = _targetScale = 1f;
            _clock = 0f;
            _flyer.anchoredPosition = _lastPosition = spot;
            _flyer.localScale = Vector3.zero;
            StartBurst(spot);
        }

        /// <summary>Glides to a new spot, swing and size (e.g. beside the window that just opened, a little bigger).</summary>
        public void MoveTo(Vector2 spot, Vector2 swing, float scale = 1f)
        {
            _targetSpot = spot;
            _targetSwing = swing;
            _targetScale = scale;
        }

        /// <summary>Current size factor (1 = <see cref="Size"/>).</summary>
        public float Scale => _scale;

        /// <summary>Vanishes with a burst where it is.</summary>
        public void Disappear()
        {
            if (!IsShown)
            {
                return;
            }

            _state = State.Disappearing;
            _time = 0f;
        }

        /// <summary>Gone at once (skip, a new run).</summary>
        public void Hide()
        {
            _state = State.Hidden;
            ShownSeconds = 0f;
            _burstTime = -1f;
            _burst.gameObject.SetActive(false);
            gameObject.SetActive(false);
        }

        /// <summary>Offset of the back-and-forth flight at a time: a lazy figure eight (one full left-right sweep per period).</summary>
        public static Vector2 SwingOffset(float time, Vector2 swing)
        {
            float a = time * 2f * Mathf.PI / SwingPeriod;
            return new Vector2(swing.x * Mathf.Sin(a), swing.y * Mathf.Sin(2f * a));
        }

        /// <summary>Pop-in scale: overshoots a little, then settles at 1.</summary>
        public static float AppearScale(float k)
        {
            k = Mathf.Clamp01(k);
            const float c1 = 2.2f;
            const float c3 = c1 + 1f;
            float t = k - 1f;
            return 1f + c3 * t * t * t + c1 * t * t;
        }

        /// <summary>Vanish scale: a quick swell (anticipation) then shrinks to nothing.</summary>
        public static float DisappearScale(float k)
        {
            k = Mathf.Clamp01(k);
            return k < 0.3f ? Mathf.Lerp(1f, 1.18f, k / 0.3f) : Mathf.Lerp(1.18f, 0f, (k - 0.3f) / 0.7f * ((k - 0.3f) / 0.7f));
        }

        private void Update()
        {
            float dt = Mathf.Min(Time.unscaledDeltaTime, 1f / 15f);
            _time += dt;
            _clock += dt;
            if (IsShown)
            {
                ShownSeconds += dt;
            }

            float glide = 1f - Mathf.Exp(-GlideRate * dt);
            _spot = Vector2.Lerp(_spot, _targetSpot, glide);
            _swing = Vector2.Lerp(_swing, _targetSwing, glide);
            _scale = Mathf.Lerp(_scale, _targetScale, glide);
            Vector2 position = _spot + SwingOffset(_clock, _swing);
            _flyer.anchoredPosition = position;

            // Banks into the motion; wings flap; the body bobs a little on top of the flight.
            float vx = dt > 0f ? (position.x - _lastPosition.x) / dt : 0f;
            _lastPosition = position;
            float bank = Mathf.Clamp(-vx * 0.045f, -14f, 14f);
            float flap = Mathf.Sin(_clock * 2f * Mathf.PI * 3.5f);
            _leftWing.localRotation = Quaternion.Euler(0f, 0f, -(6f + 16f * flap));
            _rightWing.localRotation = Quaternion.Euler(0f, 0f, 6f + 16f * flap);
            _body.anchoredPosition = new Vector2(0f, 6f * Mathf.Sin(_clock * 2f * Mathf.PI * 1.75f));

            switch (_state)
            {
                case State.Appearing:
                {
                    float k = _time / AppearSeconds;
                    _flyer.localScale = Vector3.one * (AppearScale(k) * _scale);
                    _flyer.localRotation = Quaternion.Euler(0f, 0f, bank + 200f * (1f - Mathf.Clamp01(k)) * (1f - Mathf.Clamp01(k)));
                    if (k >= 1f)
                    {
                        _state = State.Hovering;
                    }

                    break;
                }

                case State.Hovering:
                    _flyer.localScale = Vector3.one * _scale;
                    _flyer.localRotation = Quaternion.Euler(0f, 0f, bank);
                    break;

                case State.Disappearing:
                {
                    float k = _time / DisappearSeconds;
                    if (k >= 0.3f && _burstTime < 0f)
                    {
                        StartBurst(position);
                    }

                    _flyer.localScale = Vector3.one * (DisappearScale(k) * _scale);
                    _flyer.localRotation = Quaternion.Euler(0f, 0f, bank - 240f * Mathf.Clamp01((k - 0.3f) / 0.7f));
                    if (k >= 1f)
                    {
                        _flyer.localScale = Vector3.zero;
                        _state = State.Hidden;
                        ShownSeconds = 0f;
                    }

                    break;
                }
            }

            UpdateBurst(dt);
            if (_state == State.Hidden && _burstTime < 0f)
            {
                gameObject.SetActive(false);
            }
        }

        // ----- burst (appear / disappear) -----

        private void StartBurst(Vector2 at)
        {
            _burstTime = 0f;
            _burst.anchoredPosition = at;
            _burst.gameObject.SetActive(true);
            for (int i = 0; i < Sparkles; i++)
            {
                float angle = (i + 0.5f * (i % 2)) * 2f * Mathf.PI / Sparkles + 0.3f;
                _sparkleDirections[i] = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * (i % 2 == 0 ? 1f : 0.7f);
            }

            UpdateBurst(0f);
        }

        private void UpdateBurst(float dt)
        {
            if (_burstTime < 0f)
            {
                return;
            }

            _burstTime += dt;
            float k = Mathf.Clamp01(_burstTime / BurstSeconds);
            float eased = 1f - (1f - k) * (1f - k) * (1f - k);
            float ring = Mathf.Lerp(0.4f, 1.9f, eased) * Size;
            _burstRing.rectTransform.sizeDelta = new Vector2(ring, ring);
            _burstRing.color = new Color(SystemWindowView.Amber.r, SystemWindowView.Amber.g, SystemWindowView.Amber.b, 0.85f * (1f - k));
            for (int i = 0; i < Sparkles; i++)
            {
                RectTransform sparkle = _sparkles[i];
                sparkle.anchoredPosition = _sparkleDirections[i] * Size * Mathf.Lerp(0.3f, 1.25f, eased);
                float s = Mathf.Lerp(1f, 0.2f, k) * (i % 2 == 0 ? 0.13f : 0.09f) * Size;
                sparkle.sizeDelta = new Vector2(s, s);
                sparkle.GetComponent<Image>().color = new Color(1f, 1f, 1f, 1f - k * k);
            }

            if (k >= 1f)
            {
                _burstTime = -1f;
                _burst.gameObject.SetActive(false);
            }
        }

        // ----- building -----

        private void Build(SystemMascotArt art)
        {
            var root = (RectTransform)transform;
            root.anchorMin = root.anchorMax = new Vector2(0.5f, 0.5f);
            root.sizeDelta = Vector2.zero;
            root.anchoredPosition = Vector2.zero;

            _burst = Child("Burst", root, Vector2.zero, Vector2.zero);
            _burstRing = Shape("Ring", _burst, Ring(), Vector2.zero, Vector2.one * Size, Color.clear).GetComponent<Image>();
            for (int i = 0; i < Sparkles; i++)
            {
                _sparkles[i] = Shape("Sparkle", _burst, Disc(), Vector2.zero, Vector2.one * 20f, Color.white);
            }

            _burst.gameObject.SetActive(false);

            _flyer = Child("Flyer", root, FreePosition, new Vector2(Size, Size));
            _body = Child("Body", _flyer, Vector2.zero, new Vector2(Size, Size));
            if (art != null && art.IsComplete)
            {
                BuildArt(art);
            }
            else
            {
                BuildGreybox();
            }

            gameObject.SetActive(false);
        }

        private void BuildArt(SystemMascotArt art)
        {
            // Same-size layers: the body sprite's pivot is the tyre centre; its tread tips span the middle of the image.
            Sprite body = art.Body;
            float scale = Size / TyreWidthPixels(body);
            Vector2 layerSize = body.rect.size * scale;
            Vector2 bodyPivot = Pivot(body);
            _leftWing = Layer("WingLeft", art.WingLeft, layerSize, bodyPivot);
            _rightWing = Layer("WingRight", art.WingRight, layerSize, bodyPivot);
            Layer("Tyre", body, layerSize, bodyPivot);
        }

        private RectTransform Layer(string name, Sprite sprite, Vector2 layerSize, Vector2 bodyPivot)
        {
            Vector2 pivot = Pivot(sprite);
            RectTransform rect = Child(name, _body, Vector2.Scale(pivot - bodyPivot, layerSize), layerSize);
            rect.pivot = pivot;
            Image image = rect.gameObject.AddComponent<Image>();
            image.sprite = sprite;
            image.raycastTarget = false;
            return rect;
        }

        private static Vector2 Pivot(Sprite sprite) => new Vector2(sprite.pivot.x / sprite.rect.width, sprite.pivot.y / sprite.rect.height);

        /// <summary>Width of the tyre in the body sprite: the opaque row span through the pivot.</summary>
        private static float TyreWidthPixels(Sprite sprite)
        {
            Texture2D texture = sprite.texture;
            if (texture != null && texture.isReadable)
            {
                int y = Mathf.RoundToInt(sprite.rect.y + sprite.pivot.y);
                int min = -1;
                int max = -1;
                for (int x = 0; x < (int)sprite.rect.width; x++)
                {
                    if (texture.GetPixel((int)sprite.rect.x + x, y).a > 0.5f)
                    {
                        min = min < 0 ? x : min;
                        max = x;
                    }
                }

                if (max > min)
                {
                    return max - min + 1;
                }
            }

            return sprite.rect.width * 0.56f; // the cut art: tyre 583 px of a 1045 px layer
        }

        private void BuildGreybox()
        {
            _leftWing = GreyWing("WingLeft", -1f);
            _rightWing = GreyWing("WingRight", 1f);
            Shape("Tyre", _body, Ring(), Vector2.zero, new Vector2(Size, Size), new Color(0.18f, 0.18f, 0.2f));
            for (int i = 0; i < 12; i++)
            {
                float angle = i * 30f;
                Vector2 at = Quaternion.Euler(0f, 0f, angle) * new Vector2(0f, Size * 0.49f);
                RectTransform tread = Shape("Tread", _body, null, at, new Vector2(Size * 0.11f, Size * 0.06f), new Color(0.13f, 0.13f, 0.15f));
                tread.localRotation = Quaternion.Euler(0f, 0f, angle);
            }

            Shape("Rim", _body, Disc(), Vector2.zero, new Vector2(Size * 0.56f, Size * 0.56f), new Color(0.72f, 0.74f, 0.78f));
            foreach (float side in new[] { -1f, 1f })
            {
                Shape("Eye", _body, Disc(), new Vector2(side * Size * 0.1f, Size * 0.06f), new Vector2(Size * 0.05f, Size * 0.07f),
                    new Color(0.16f, 0.15f, 0.18f));
            }

            Shape("Mouth", _body, null, new Vector2(0f, -Size * 0.04f), new Vector2(Size * 0.12f, Size * 0.02f), new Color(0.16f, 0.15f, 0.18f));
        }

        private RectTransform GreyWing(string name, float side)
        {
            RectTransform pivot = Child(name, _body, new Vector2(side * Size * 0.4f, Size * 0.12f), Vector2.zero);
            Vector2 wingSize = new Vector2(Size * 0.62f, Size * 0.3f);
            Shape("Feathers", pivot, Disc(), new Vector2(side * wingSize.x * 0.45f, 0f), wingSize, new Color(0.92f, 0.93f, 0.95f));
            pivot.SetAsFirstSibling(); // behind the tyre
            return pivot;
        }

        private static RectTransform Child(string name, Transform parent, Vector2 position, Vector2 size)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            var rect = (RectTransform)go.transform;
            rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.sizeDelta = size;
            rect.anchoredPosition = position;
            return rect;
        }

        private static RectTransform Shape(string name, Transform parent, Sprite sprite, Vector2 position, Vector2 size, Color color)
        {
            RectTransform rect = Child(name, parent, position, size);
            Image image = rect.gameObject.AddComponent<Image>();
            image.sprite = sprite;
            image.color = color;
            image.raycastTarget = false;
            return rect;
        }

        private static Sprite Ring() => _ring != null ? _ring : _ring = Circle("MascotRing", 0.86f);

        private static Sprite Disc() => _disc != null ? _disc : _disc = Circle("MascotDisc", 0f);

        /// <summary>A white anti-aliased circle (or ring when <paramref name="hole"/> &gt; 0, as a share of the radius).</summary>
        private static Sprite Circle(string name, float hole)
        {
            const int size = 128;
            var texture = new Texture2D(size, size, TextureFormat.RGBA32, false) { name = name, wrapMode = TextureWrapMode.Clamp };
            var pixels = new Color32[size * size];
            float radius = size * 0.5f - 1f;
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float d = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), new Vector2(size * 0.5f, size * 0.5f));
                    float outer = Mathf.Clamp01(radius - d + 0.5f);
                    float inner = hole > 0f ? Mathf.Clamp01(d - radius * hole + 0.5f) : 1f;
                    pixels[y * size + x] = new Color32(255, 255, 255, (byte)(255f * outer * inner));
                }
            }

            texture.SetPixels32(pixels);
            texture.Apply();
            return Sprite.Create(texture, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 100f);
        }
    }
}
