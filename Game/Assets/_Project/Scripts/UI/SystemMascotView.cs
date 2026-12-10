using UnityEngine;
using UnityEngine.UI;

namespace CongQuaExpress.UI
{
    /// <summary>
    /// The system's mascot (user 2026-12-10, DL-561; GREYBOX, look and motion PROPOSED): a winged tyre that flies in from the right
    /// edge when a "Hệ thống" window opens, hovers to the right of the window (bobbing, wings flapping) and flies out when the window
    /// closes. Shown with every system window (<see cref="SystemWindowView"/>). Shapes are generated in code (ring, disc, ellipse); real
    /// art replaces <see cref="Build"/> later. Unscaled time. Visual only: it never takes clicks.
    /// </summary>
    public sealed class SystemMascotView : MonoBehaviour
    {
        // Canvas units (reference 1920 × 1080, centre origin). The window is 1000 wide, centred at y 70: its right edge is at x 500.
        public static readonly Vector2 RestPosition = new Vector2(700f, 150f); // wings reach about 190 units each side
        public static readonly Vector2 OffscreenPosition = new Vector2(1150f, 260f);
        public const float Size = 190f;
        public const float FlyInSeconds = 0.6f;
        public const float FlyOutSeconds = 0.45f;

        private static Sprite _ring;
        private static Sprite _disc;

        private RectTransform _root;
        private RectTransform _body;
        private RectTransform _leftWing;
        private RectTransform _rightWing;
        private State _state = State.Hidden;
        private float _time;
        private float _clock;

        public enum State
        {
            Hidden,
            FlyingIn,
            Hovering,
            FlyingOut,
        }

        public State Current => _state;

        public static SystemMascotView Create(Transform parent)
        {
            var go = new GameObject("SystemMascot", typeof(RectTransform));
            go.transform.SetParent(parent, false);
            SystemMascotView view = go.AddComponent<SystemMascotView>();
            view.Build();
            return view;
        }

        /// <summary>Flies in to the window (no-op when it is already in or coming in).</summary>
        public void FlyIn()
        {
            if (_state == State.FlyingIn || _state == State.Hovering)
            {
                return;
            }

            _state = State.FlyingIn;
            _time = 0f;
            _root.anchoredPosition = OffscreenPosition;
            gameObject.SetActive(true);
        }

        /// <summary>Flies out to the right.</summary>
        public void FlyOut()
        {
            if (_state == State.Hidden || _state == State.FlyingOut)
            {
                return;
            }

            _state = State.FlyingOut;
            _time = 0f;
        }

        /// <summary>Gone at once (skip, a new run).</summary>
        public void Hide()
        {
            _state = State.Hidden;
            gameObject.SetActive(false);
        }

        private void Update()
        {
            float dt = Mathf.Min(Time.unscaledDeltaTime, 1f / 15f);
            _time += dt;
            _clock += dt;

            // Wings flap fast, the body bobs slowly and tilts a little with the bob.
            float flap = Mathf.Sin(_clock * 2f * Mathf.PI * 4f);
            SetWing(_leftWing, flap, -1f);
            SetWing(_rightWing, flap, 1f);
            float bob = Mathf.Sin(_clock * 2f * Mathf.PI * 0.9f);
            _body.anchoredPosition = new Vector2(0f, 10f * bob);
            _body.localRotation = Quaternion.Euler(0f, 0f, 4f * Mathf.Cos(_clock * 2f * Mathf.PI * 0.9f));

            switch (_state)
            {
                case State.FlyingIn:
                {
                    float k = Mathf.Clamp01(_time / FlyInSeconds);
                    float eased = 1f - Mathf.Pow(1f - k, 3f);
                    // A small arc: comes in high and swoops down to its spot.
                    Vector2 position = Vector2.LerpUnclamped(OffscreenPosition, RestPosition, eased);
                    position.y += 40f * Mathf.Sin(Mathf.PI * k);
                    _root.anchoredPosition = position;
                    _root.localRotation = Quaternion.Euler(0f, 0f, 18f * (1f - eased));
                    if (k >= 1f)
                    {
                        _state = State.Hovering;
                        _root.localRotation = Quaternion.identity;
                    }

                    break;
                }

                case State.FlyingOut:
                {
                    float k = Mathf.Clamp01(_time / FlyOutSeconds);
                    float eased = k * k;
                    _root.anchoredPosition = Vector2.LerpUnclamped(RestPosition, OffscreenPosition + new Vector2(0f, 120f), eased);
                    _root.localRotation = Quaternion.Euler(0f, 0f, -20f * eased);
                    if (k >= 1f)
                    {
                        Hide();
                    }

                    break;
                }
            }
        }

        private static void SetWing(RectTransform wing, float flap, float side)
        {
            // Pivot at the tyre's edge: the wing swings up and down around it (side −1 = left wing, turned clockwise to lift).
            wing.localRotation = Quaternion.Euler(0f, 0f, side * (20f + 28f * flap));
        }

        // ----- greybox building -----

        private void Build()
        {
            _root = (RectTransform)transform;
            _root.anchorMin = _root.anchorMax = new Vector2(0.5f, 0.5f);
            _root.sizeDelta = new Vector2(Size, Size);
            _root.anchoredPosition = OffscreenPosition;

            _body = Child("Body", _root, Vector2.zero, new Vector2(Size, Size));

            // Wings behind the tyre: light grey ellipses, pivot at the inner end.
            _leftWing = Wing("WingLeft", -1f);
            _rightWing = Wing("WingRight", 1f);

            // Tyre: dark ring with tread blocks, a grey rim as the face: two eyes and a small mouth.
            Shape("Tyre", _body, Ring(), Vector2.zero, new Vector2(Size, Size), new Color(0.18f, 0.18f, 0.2f));
            for (int i = 0; i < 12; i++)
            {
                float angle = i * 30f;
                Vector2 at = Quaternion.Euler(0f, 0f, angle) * new Vector2(0f, Size * 0.49f);
                RectTransform tread = Shape("Tread", _body, null, at, new Vector2(Size * 0.11f, Size * 0.06f), new Color(0.13f, 0.13f, 0.15f));
                tread.localRotation = Quaternion.Euler(0f, 0f, angle);
            }

            Shape("Rim", _body, Disc(), Vector2.zero, new Vector2(Size * 0.56f, Size * 0.56f), new Color(0.72f, 0.74f, 0.78f));
            Eye(new Vector2(-Size * 0.1f, Size * 0.06f));
            Eye(new Vector2(Size * 0.1f, Size * 0.06f));
            Shape("Mouth", _body, null, new Vector2(0f, -Size * 0.04f), new Vector2(Size * 0.12f, Size * 0.025f), new Color(0.2f, 0.2f, 0.22f));

            gameObject.SetActive(false);
        }

        private RectTransform Wing(string name, float side)
        {
            RectTransform pivot = Child(name, _body, new Vector2(side * Size * 0.4f, Size * 0.12f), Vector2.zero);
            Vector2 wingSize = new Vector2(Size * 0.62f, Size * 0.3f);
            Shape("Feathers", pivot, Disc(), new Vector2(side * wingSize.x * 0.45f, 0f), wingSize, new Color(0.92f, 0.93f, 0.95f));
            Shape("Tip", pivot, Disc(), new Vector2(side * wingSize.x * 0.62f, -wingSize.y * 0.18f), wingSize * 0.55f,
                new Color(0.82f, 0.84f, 0.88f));
            pivot.SetAsFirstSibling(); // behind the tyre
            return pivot;
        }

        private void Eye(Vector2 at)
        {
            Shape("Eye", _body, Disc(), at, new Vector2(Size * 0.11f, Size * 0.13f), Color.white);
            Shape("Pupil", _body, Disc(), at + new Vector2(Size * 0.01f, -Size * 0.01f), new Vector2(Size * 0.055f, Size * 0.065f),
                new Color(0.1f, 0.1f, 0.12f));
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

        private static Sprite Ring() => _ring != null ? _ring : _ring = Circle("MascotRing", 0.62f);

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
