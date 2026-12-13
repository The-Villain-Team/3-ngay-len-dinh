using System.Collections.Generic;
using CongQuaExpress.Player;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace CongQuaExpress.UI
{
    /// <summary>
    /// Merit change feedback above the protagonist's head (user 2026-12-13, PROPOSED; replaces the small chip under the corner Merit chip).
    /// <list type="bullet">
    /// <item>Content = "+N [Merit icon]" only, no frame (user 2026-12-13); a navy drop shadow keeps it readable.</item>
    /// <item>Gain: a warm flash and a shock ring behind a gold "+N" that pops in with an overshoot, sparkles burst out and drift up,
    /// it floats up and fades; a bright arpeggio plays.</item>
    /// <item>Loss: a rose pulse behind a pink "-N" that pops in and shakes, drops fall from it, it sags and drops while fading; two
    /// soft falling notes play.</item>
    /// </list>
    /// Display only. Built in code by <see cref="HudView"/> (a stretched child of the HUD), fed by the HUD's Merit binding; while
    /// <see cref="Paused"/> (Investigate, Focus View, ending) nothing is shown and the popups wait. Curves: <see cref="MeritBurstMotion"/>.
    /// The particle sprites are generated at runtime (no art assets).
    /// </summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(RectTransform))]
    public sealed class MeritHeadPopupView : MonoBehaviour
    {
        private const float NumberSize = 46f;
        private const float IconSize = 48f;
        private const float IconGap = 5f;
        private static readonly Vector2 ShadowOffset = new Vector2(2.5f, -3.5f);
        private static readonly Color OffWhite = new Color32(0xFF, 0xF1, 0xE6, 0xFF);
        private static readonly Color Gold = new Color32(0xFF, 0xD7, 0x7A, 0xFF);
        private static readonly Color Navy = new Color32(0x2D, 0x34, 0x6C, 0xFF);
        private static readonly Color Rose = new Color32(0xD7, 0x7A, 0x91, 0xFF);
        private static readonly Color LossText = new Color32(0xF2, 0xA0, 0xB0, 0xFF);
        private static readonly Color Burgundy = new Color32(0x9C, 0x3C, 0x5C, 0xFF);
        private static readonly Color SoftPurple = new Color32(0x6C, 0x5C, 0x94, 0xFF);

        private static Sprite _glowSprite;
        private static Sprite _ringSprite;
        private static Sprite _starSprite;
        private static Sprite _dotSprite;

        [Header("Timing / layout (reference 1920 × 1080, PROPOSED)")]
        [SerializeField] private float _lifetime = 2.4f;
        [Tooltip("Changes of the same sign within this time add up into one popup.")]
        [SerializeField] private float _mergeSeconds = 0.4f;
        [SerializeField] private float _gapAboveHead = 34f;
        [SerializeField] private float _stackSpacing = 68f;
        [SerializeField] private float _screenMargin = 16f;
        [SerializeField] private int _sparkleCount = 12;
        [SerializeField] private int _dropCount = 7;

        [Header("Sound")]
        [SerializeField] private bool _playSounds = true;
        [SerializeField, Range(0f, 1f)] private float _volume = 0.6f;

        private readonly List<Burst> _bursts = new List<Burst>();
        private readonly List<SpriteRenderer> _renderers = new List<SpriteRenderer>();
        private MeritPopupQueue _queue;
        private CanvasGroup _group;
        private AudioSource _audio;
        private Canvas _canvas;
        private TMP_FontAsset _font;
        private Sprite _icon;
        private Transform _player;
        private float _nextPlayerSearch;
        private Vector2 _anchor;
        private bool _hasAnchor;
        private int _seed = 1;

        /// <summary>True while popups must not be seen (they wait, then play).</summary>
        public bool Paused { get; set; }

        /// <summary>Number of popups currently playing (tests, tools).</summary>
        public int ActiveCount => _queue != null ? _queue.Active.Count : 0;

        /// <summary>Called by <see cref="HudView"/> right after AddComponent. Without an icon only the number shows.</summary>
        public void Setup(TMP_FontAsset font, Sprite icon)
        {
            _font = font;
            _icon = icon;
        }

        /// <summary>Dev panel: plays a popup of <paramref name="delta"/> without touching the Merit ledger.</summary>
        public void PlayPreview(int delta) => Queue.Show(delta);

        /// <summary>Sets the starting total without a popup.</summary>
        public void ResetTotal(int total) => Queue.Reset(total);

        /// <summary>A new daily Merit total; a change shows a popup.</summary>
        public void OnTotalChanged(int total) => Queue.OnTotalChanged(total);

        private MeritPopupQueue Queue => _queue ?? (_queue = new MeritPopupQueue(_lifetime, 3, _mergeSeconds));

        private void Awake()
        {
            _canvas = GetComponentInParent<Canvas>();
            _group = gameObject.AddComponent<CanvasGroup>();
            _group.blocksRaycasts = false;
            _group.interactable = false;
            _audio = gameObject.AddComponent<AudioSource>();
            _audio.playOnAwake = false;
            _audio.spatialBlend = 0f;
            EnsureSprites();
        }

        private void LateUpdate()
        {
            _group.alpha = Paused ? 0f : 1f;
            if (Paused)
            {
                return;
            }

            Queue.Tick(Time.unscaledDeltaTime);
            IReadOnlyList<MeritPopup> active = Queue.Active;
            if (active.Count == 0)
            {
                HideFrom(0);
                return;
            }

            UpdateAnchor();
            while (_bursts.Count < active.Count)
            {
                _bursts.Add(MakeBurst());
            }

            for (int i = 0; i < active.Count; i++)
            {
                // The newest sits on the head; older ones are pushed up the stack.
                Draw(_bursts[i], active[i], (active.Count - 1 - i) * _stackSpacing);
            }

            HideFrom(active.Count);
        }

        private void HideFrom(int index)
        {
            for (int i = index; i < _bursts.Count; i++)
            {
                if (_bursts[i].Root.gameObject.activeSelf)
                {
                    _bursts[i].Root.gameObject.SetActive(false);
                    _bursts[i].Popup = null;
                }
            }
        }

        // Head of the protagonist in this rect's local space, smoothed (walk frames change the sprite height a little).
        private void UpdateAnchor()
        {
            var rect = (RectTransform)transform;
            Vector2 target;
            if (TryGetHeadScreenPoint(out Vector2 screen))
            {
                Camera uiCamera = _canvas != null && _canvas.renderMode != RenderMode.ScreenSpaceOverlay ? _canvas.worldCamera : null;
                if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(rect, screen, uiCamera, out target))
                {
                    target = new Vector2(0f, rect.rect.height * 0.15f);
                }
            }
            else
            {
                target = new Vector2(0f, rect.rect.height * 0.15f);
            }

            target.y += _gapAboveHead;
            float k = 1f - Mathf.Exp(-14f * Time.unscaledDeltaTime);
            _anchor = _hasAnchor ? Vector2.Lerp(_anchor, target, k) : target;
            _hasAnchor = true;
        }

        private bool TryGetHeadScreenPoint(out Vector2 screen)
        {
            screen = default;
            if (_player == null && Time.unscaledTime >= _nextPlayerSearch)
            {
                _nextPlayerSearch = Time.unscaledTime + 1f;
                PlayerController player = FindAnyObjectByType<PlayerController>();
                _player = player != null ? player.transform : null;
            }

            Camera cam = Camera.main;
            if (_player == null || cam == null)
            {
                return false;
            }

            bool found = false;
            Bounds bounds = default;
            _player.GetComponentsInChildren(false, _renderers);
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

            Vector3 top = found ? new Vector3(bounds.center.x, bounds.max.y, bounds.center.z) : _player.position;
            Vector3 point = cam.WorldToScreenPoint(top);
            if (point.z < 0f)
            {
                return false;
            }

            screen = point;
            return true;
        }

        private void Draw(Burst burst, MeritPopup popup, float stackOffset)
        {
            bool gain = popup.Delta > 0;
            if (burst.Popup != popup || burst.Delta != popup.Delta)
            {
                Restart(burst, popup, gain);
            }

            float s = popup.Age;
            float alpha = MeritBurstMotion.Alpha(s, _lifetime);
            burst.Root.gameObject.SetActive(true);

            // Position: head anchor + stack + float/sag + shake, kept inside the screen.
            var area = ((RectTransform)transform).rect;
            float halfWidth = burst.PillWidth * 0.5f + 10f;
            float x = Mathf.Clamp(_anchor.x, area.xMin + _screenMargin + halfWidth, area.xMax - _screenMargin - halfWidth);
            float y = Mathf.Min(_anchor.y + stackOffset, area.yMax - _screenMargin - 60f);
            x += gain ? 0f : MeritBurstMotion.Shake(s);
            y += MeritBurstMotion.Rise(gain, s, _lifetime);
            burst.Root.anchoredPosition = new Vector2(x, y);

            // Chip.
            float scale = MeritBurstMotion.PopScale(s, gain ? MeritBurstMotion.GainOvershoot : MeritBurstMotion.LossOvershoot);
            burst.Pill.localScale = new Vector3(scale, scale, 1f);
            burst.PillGroup.alpha = alpha;

            // Glow behind the chip.
            float glow = MeritBurstMotion.Glow(s) * alpha;
            Color glowColor = gain ? Gold : Burgundy;
            glowColor.a = glow * (gain ? 0.85f : 0.6f);
            burst.Glow.color = glowColor;
            float glowSize = (gain ? 200f : 160f) * (0.85f + 0.15f * scale);
            burst.Glow.rectTransform.sizeDelta = new Vector2(glowSize * 1.5f, glowSize);

            // Shock ring.
            float ring = MeritBurstMotion.Ring(s);
            bool ringOn = ring < 1f;
            burst.Ring.enabled = ringOn;
            if (ringOn)
            {
                float ringSize = Mathf.Lerp(60f, gain ? 230f : 170f, MeritBurstMotion.EaseOutCubic(ring));
                burst.Ring.rectTransform.sizeDelta = new Vector2(ringSize * 1.35f, ringSize);
                Color ringColor = gain ? OffWhite : Rose;
                ringColor.a = (1f - ring) * (gain ? 0.9f : 0.55f);
                burst.Ring.color = ringColor;
            }

            for (int i = 0; i < burst.Particles.Count; i++)
            {
                DrawParticle(burst.Particles[i], gain, s, alpha);
            }
        }

        private static void DrawParticle(Particle p, bool gain, float s, float alpha)
        {
            float local = s - p.Delay;
            float life = gain ? 1.05f : 0.95f;
            bool on = local > 0f && local < life;
            p.Image.enabled = on;
            if (!on)
            {
                return;
            }

            float t = local / life;
            Vector2 position;
            float size;
            if (gain)
            {
                // Bursts out, slows down, drifts up; shrinks while it twinkles.
                position = p.Direction * (p.Distance * MeritBurstMotion.EaseOutCubic(t * 1.4f)) + new Vector2(0f, 40f * t);
                size = p.Size * (1f - t) * (0.8f + 0.2f * Mathf.Sin(local * 30f + p.Spin));
                p.Image.rectTransform.localRotation = Quaternion.Euler(0f, 0f, p.Spin + 160f * local * Mathf.Sign(p.Direction.x));
            }
            else
            {
                // Falls from the chip under gravity.
                position = new Vector2(p.Direction.x * p.Distance * t, -14f + p.Direction.y * local - 900f * local * local);
                size = p.Size * (1f - 0.5f * t);
            }

            p.Image.rectTransform.anchoredPosition = position;
            p.Image.rectTransform.sizeDelta = gain ? new Vector2(size, size) : new Vector2(size * 0.75f, size);
            Color c = p.Color;
            c.a = alpha * (t < 0.6f ? 1f : 1f - (t - 0.6f) / 0.4f);
            p.Image.color = c;
        }

        private void Restart(Burst burst, MeritPopup popup, bool gain)
        {
            burst.Popup = popup;
            burst.Delta = popup.Delta;
            string text = MeritPopupQueue.FormatNumber(popup.Delta);
            burst.Number.text = text;
            burst.NumberShadow.text = text;
            burst.Number.color = gain ? Gold : LossText;
            // A loss greys the icon down a little so the sign reads at a glance.
            burst.Icon.color = gain ? Color.white : new Color(0.85f, 0.72f, 0.8f, 1f);

            LayoutPill(burst);
            if (_playSounds && _audio != null)
            {
                _audio.PlayOneShot(SystemSounds.Clip(gain ? SystemSound.MeritGain : SystemSound.MeritLoss), _volume);
            }

            var random = new System.Random(_seed++);
            float Range(float a, float b) => a + (float)random.NextDouble() * (b - a);
            int count = gain ? _sparkleCount : _dropCount;
            while (burst.Particles.Count < count)
            {
                burst.Particles.Add(MakeParticle(burst.ParticleRoot));
            }

            for (int i = 0; i < burst.Particles.Count; i++)
            {
                Particle p = burst.Particles[i];
                bool on = i < count;
                p.Image.gameObject.SetActive(on);
                if (!on)
                {
                    continue;
                }

                if (gain)
                {
                    // Evenly spread round the chip with jitter, a little more upward.
                    float angle = (i + Range(-0.35f, 0.35f)) / count * Mathf.PI * 2f;
                    p.Direction = new Vector2(Mathf.Cos(angle) * 1.35f, Mathf.Sin(angle) * 0.85f + 0.25f);
                    p.Distance = Range(80f, 140f);
                    p.Size = Range(18f, 34f);
                    p.Delay = Range(0.02f, 0.12f);
                    p.Spin = Range(0f, 90f);
                    p.Color = i % 3 == 0 ? OffWhite : Gold;
                    p.Image.sprite = _starSprite;
                }
                else
                {
                    p.Direction = new Vector2(Range(-1f, 1f), Range(60f, 150f));
                    p.Distance = Range(40f, burst.PillWidth * 0.45f);
                    p.Size = Range(12f, 20f);
                    p.Delay = Range(0.08f, 0.35f);
                    p.Spin = 0f;
                    p.Color = i % 2 == 0 ? Rose : SoftPurple;
                    p.Image.sprite = _dotSprite;
                    p.Image.rectTransform.localRotation = Quaternion.identity;
                }
            }
        }

        private void LayoutPill(Burst burst)
        {
            // "+N [icon]" with no frame; a soft navy drop shadow keeps it readable over any background.
            float number = burst.Number.preferredWidth;
            bool icon = _icon != null;
            float width = number + (icon ? IconGap + IconSize : 0f);
            burst.PillWidth = width;
            burst.Pill.sizeDelta = new Vector2(width, 60f);

            float x = -width * 0.5f;
            Place(burst.Number.rectTransform, burst.NumberShadow.rectTransform, new Vector2(x + number * 0.5f, 0f),
                new Vector2(number + 6f, 60f));
            x += number + IconGap;
            if (icon)
            {
                Place(burst.Icon.rectTransform, burst.IconShadow.rectTransform, new Vector2(x + IconSize * 0.5f, 2f),
                    new Vector2(IconSize, IconSize));
            }
        }

        private static void Place(RectTransform item, RectTransform shadow, Vector2 position, Vector2 size)
        {
            item.anchoredPosition = position;
            item.sizeDelta = size;
            shadow.anchoredPosition = position + ShadowOffset;
            shadow.sizeDelta = size;
        }

        private Burst MakeBurst()
        {
            RectTransform root = MakeRect("MeritBurst", transform);
            root.anchorMin = root.anchorMax = new Vector2(0.5f, 0.5f);
            root.pivot = new Vector2(0.5f, 0.5f);
            root.sizeDelta = Vector2.zero;

            var burst = new Burst { Root = root };
            burst.Glow = MakeImage("Glow", root, _glowSprite);
            burst.Ring = MakeImage("Ring", root, _ringSprite);

            burst.Pill = MakeRect("Chip", root);
            burst.Pill.anchorMin = burst.Pill.anchorMax = burst.Pill.pivot = new Vector2(0.5f, 0.5f);
            burst.PillGroup = burst.Pill.gameObject.AddComponent<CanvasGroup>();

            // Shadows first (drawn behind).
            Color shadow = new Color(Navy.r, Navy.g, Navy.b, 0.8f);
            burst.NumberShadow = MakeLabel("NumberShadow", burst.Pill, NumberSize, FontStyles.Bold);
            burst.NumberShadow.color = shadow;
            burst.IconShadow = MakeImage("IconShadow", burst.Pill, _icon);
            burst.IconShadow.preserveAspect = true;
            burst.IconShadow.color = shadow;
            burst.IconShadow.enabled = _icon != null;

            burst.Number = MakeLabel("Number", burst.Pill, NumberSize, FontStyles.Bold);
            burst.Icon = MakeImage("Icon", burst.Pill, _icon);
            burst.Icon.preserveAspect = true;
            burst.Icon.enabled = _icon != null;

            burst.ParticleRoot = MakeRect("Particles", root);
            burst.ParticleRoot.anchorMin = burst.ParticleRoot.anchorMax = new Vector2(0.5f, 0.5f);
            burst.ParticleRoot.sizeDelta = Vector2.zero;
            return burst;
        }

        private static Particle MakeParticle(RectTransform parent) => new Particle { Image = MakeImage("Particle", parent, null) };

        private static Image MakeImage(string name, RectTransform parent, Sprite sprite)
        {
            RectTransform rect = MakeRect(name, parent);
            rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(0.5f, 0.5f);
            Image image = rect.gameObject.AddComponent<Image>();
            image.raycastTarget = false;
            image.sprite = sprite;
            return image;
        }

        private TextMeshProUGUI MakeLabel(string name, RectTransform parent, float size, FontStyles style)
        {
            RectTransform rect = MakeRect(name, parent);
            rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(0.5f, 0.5f);
            TextMeshProUGUI label = rect.gameObject.AddComponent<TextMeshProUGUI>();
            if (_font != null) label.font = _font;
            label.fontSize = size;
            label.fontStyle = style;
            label.alignment = TextAlignmentOptions.Center;
            label.textWrappingMode = TextWrappingModes.NoWrap;
            label.overflowMode = TextOverflowModes.Overflow;
            label.raycastTarget = false;
            UiText.ShowLiterally(label);
            return label;
        }

        private static RectTransform MakeRect(string name, Transform parent)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.layer = parent.gameObject.layer;
            var rect = (RectTransform)go.transform;
            rect.SetParent(parent, false);
            return rect;
        }

        // Soft particle shapes, generated once (white; tinted by Image.color).
        private static void EnsureSprites()
        {
            if (_glowSprite == null) _glowSprite = MakeSprite("FX_MeritGlow", 128, (u, v) =>
            {
                float r = Mathf.Sqrt(u * u + v * v);
                float a = Mathf.Clamp01(1f - r);
                return a * a * a;
            });
            if (_ringSprite == null) _ringSprite = MakeSprite("FX_MeritRing", 128, (u, v) =>
            {
                float r = Mathf.Sqrt(u * u + v * v);
                float d = (r - 0.82f) / 0.07f;
                return Mathf.Exp(-d * d);
            });
            if (_starSprite == null) _starSprite = MakeSprite("FX_MeritStar", 64, (u, v) =>
            {
                // Four-point sparkle (astroid) with a soft core.
                float shape = Mathf.Sqrt(Mathf.Abs(u)) + Mathf.Sqrt(Mathf.Abs(v));
                float star = Mathf.Clamp01((1f - shape) / 0.25f);
                float core = Mathf.Exp(-(u * u + v * v) * 18f);
                return Mathf.Clamp01(star + 0.7f * core);
            });
            if (_dotSprite == null) _dotSprite = MakeSprite("FX_MeritDot", 32, (u, v) =>
                Mathf.Clamp01((1f - Mathf.Sqrt(u * u + v * v)) / 0.25f));
        }

        private static Sprite MakeSprite(string name, int size, System.Func<float, float, float> alpha)
        {
            var texture = new Texture2D(size, size, TextureFormat.RGBA32, false)
            {
                name = name,
                wrapMode = TextureWrapMode.Clamp,
                filterMode = FilterMode.Bilinear,
                hideFlags = HideFlags.DontSave,
            };
            var pixels = new Color32[size * size];
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float u = (x + 0.5f) / size * 2f - 1f;
                    float v = (y + 0.5f) / size * 2f - 1f;
                    pixels[y * size + x] = new Color32(255, 255, 255, (byte)Mathf.RoundToInt(255f * Mathf.Clamp01(alpha(u, v))));
                }
            }

            texture.SetPixels32(pixels);
            texture.Apply(false, true);
            Sprite sprite = Sprite.Create(texture, new Rect(0f, 0f, size, size), new Vector2(0.5f, 0.5f), 100f);
            sprite.name = name;
            sprite.hideFlags = HideFlags.DontSave;
            return sprite;
        }

        private sealed class Burst
        {
            public RectTransform Root;
            public Image Glow;
            public Image Ring;
            public RectTransform Pill;
            public CanvasGroup PillGroup;
            public Image Icon;
            public Image IconShadow;
            public TextMeshProUGUI Number;
            public TextMeshProUGUI NumberShadow;
            public RectTransform ParticleRoot;
            public readonly List<Particle> Particles = new List<Particle>();
            public MeritPopup Popup;
            public int Delta;
            public float PillWidth;
        }

        private sealed class Particle
        {
            public Image Image;
            public Vector2 Direction;
            public float Distance;
            public float Size;
            public float Delay;
            public float Spin;
            public Color Color;
        }
    }
}
