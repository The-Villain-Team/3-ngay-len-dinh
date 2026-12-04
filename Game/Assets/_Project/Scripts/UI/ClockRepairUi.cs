using System;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace CongQuaExpress.UI
{
    /// <summary>
    /// Code-built greybox UI helpers shared by the clock repair screens (<see cref="ClockMinigameView"/>, <see cref="ClockGearStage"/>,
    /// <see cref="ClockOilStage"/>). Sprites are generated once and cached.
    /// </summary>
    internal static class ClockRepairUi
    {
        private static Sprite _circle;
        private static Sprite _gear;
        private static Sprite _ring;
        private static Sprite _ratchet;
        private static Sprite _arrow;

        public static RectTransform NewRect(string name, Transform parent)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.layer = parent.gameObject.layer;
            var rect = (RectTransform)go.transform;
            rect.SetParent(parent, false);
            return rect;
        }

        public static RectTransform Place(RectTransform rect, Vector2 position, Vector2 size)
        {
            rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = position;
            rect.sizeDelta = size;
            return rect;
        }

        public static void Stretch(RectTransform rect)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
        }

        public static Image AddImage(RectTransform rect, Color color, Sprite sprite = null)
        {
            Image image = rect.gameObject.AddComponent<Image>();
            image.color = color;
            image.sprite = sprite;
            image.raycastTarget = false;
            return image;
        }

        public static TMP_Text AddText(RectTransform rect, TMP_Text fontSource, string text, float size, Color color)
        {
            TextMeshProUGUI label = rect.gameObject.AddComponent<TextMeshProUGUI>();
            if (fontSource != null && fontSource.font != null)
            {
                label.font = fontSource.font;
            }

            UiText.ShowLiterally(label);
            label.text = text;
            label.fontSize = size;
            label.color = color;
            label.alignment = TextAlignmentOptions.Center;
            label.textWrappingMode = TextWrappingModes.NoWrap;
            label.raycastTarget = false;
            return label;
        }

        public static Button AddButton(RectTransform parent, string name, Vector2 position, Vector2 size, string text, Color color,
            TMP_Text fontSource, Action onClick)
        {
            RectTransform rect = Place(NewRect(name, parent), position, size);
            Image background = AddImage(rect, color);
            background.raycastTarget = true;
            Button button = rect.gameObject.AddComponent<Button>();
            button.targetGraphic = background;
            button.onClick.AddListener(() => onClick());
            AddText(Place(NewRect("Text", rect), Vector2.zero, size), fontSource, text, 28f, Color.white);
            return button;
        }

        /// <summary>Pointer position in <paramref name="rect"/>'s local space.</summary>
        public static bool PointerLocal(Component owner, RectTransform rect, Mouse mouse, out Vector2 local)
        {
            Canvas canvas = owner.GetComponentInParent<Canvas>();
            Camera eventCamera = canvas == null || canvas.rootCanvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : canvas.rootCanvas.worldCamera;
            return RectTransformUtility.ScreenPointToLocalPointInRectangle(rect, mouse.position.ReadValue(), eventCamera, out local);
        }

        public static Sprite Circle() => _circle != null ? _circle : _circle = Generate(128, (d, a) => d <= 1f ? Mathf.Clamp01((1f - d) * 64f) : 0f);

        /// <summary>A thin ring (empty shaft marker).</summary>
        public static Sprite Ring() => _ring != null ? _ring : _ring = Generate(128, (d, a) => Mathf.Clamp01((0.08f - Mathf.Abs(d - 0.9f)) * 64f));

        /// <summary>A white gear with 14 teeth and a centre hole.</summary>
        public static Sprite Gear()
        {
            if (_gear != null)
            {
                return _gear;
            }

            const int teeth = 14;
            _gear = Generate(256, (d, a) =>
            {
                float tooth = Mathf.Cos(a * teeth) > 0f ? 1f : 0.84f;
                float body = Mathf.Clamp01((tooth - d) * 128f);
                float hole = Mathf.Clamp01((d - 0.14f) * 128f);
                return body * hole;
            });
            return _gear;
        }

        /// <summary>A ratchet wheel with 12 saw teeth: each tooth rises slowly counter-clockwise and drops sharply (mirror the image
        /// for the other direction).</summary>
        public static Sprite Ratchet()
        {
            if (_ratchet != null)
            {
                return _ratchet;
            }

            const int teeth = 12;
            _ratchet = Generate(256, (d, a) =>
            {
                float t = Mathf.Repeat(a / (2f * Mathf.PI) * teeth, 1f);
                float edge = 0.72f + 0.28f * t;
                return Mathf.Clamp01((edge - d) * 128f) * Mathf.Clamp01((d - 0.12f) * 128f);
            });
            return _ratchet;
        }

        /// <summary>A thick arc over the top (from the right, 25°, to the left, 155°) ending in an arrow head: it points
        /// counter-clockwise. Mirror it (scale x = −1) for clockwise.</summary>
        public static Sprite CurvedArrow()
        {
            if (_arrow != null)
            {
                return _arrow;
            }

            const float inner = 0.74f;
            const float outer = 0.86f;
            const float startAngle = 25f * Mathf.Deg2Rad;
            const float endAngle = 140f * Mathf.Deg2Rad;
            const float headAngle = 32f * Mathf.Deg2Rad;
            _arrow = Generate(256, (d, a) =>
            {
                if (a < -Mathf.PI / 2f) a += 2f * Mathf.PI;
                float mid = (inner + outer) / 2f;
                if (a >= startAngle && a <= endAngle)
                {
                    return Mathf.Clamp01(((outer - inner) / 2f - Mathf.Abs(d - mid)) * 128f);
                }

                if (a > endAngle && a <= endAngle + headAngle)
                {
                    float half = (1f - (a - endAngle) / headAngle) * (outer - inner) * 1.4f;
                    return Mathf.Clamp01((half - Mathf.Abs(d - mid)) * 128f);
                }

                return 0f;
            });
            return _arrow;
        }

        // ---------- The clock itself (look PROPOSED, flat greybox) ----------

        public static readonly Color Wood = new Color(0.42f, 0.24f, 0.13f);
        public static readonly Color WoodDark = new Color(0.27f, 0.15f, 0.08f);
        public static readonly Color Brass = new Color(0.78f, 0.62f, 0.32f);
        public static readonly Color BrassDark = new Color(0.55f, 0.42f, 0.2f);
        public static readonly Color Steel = new Color(0.78f, 0.8f, 0.84f);

        /// <summary>
        /// A round wooden clock case with a brass bezel around a disc of <paramref name="innerRadius"/> filled with
        /// <paramref name="inner"/> (the movement plate, the back cover or the dial). Returns the case root (destroy it to remove the
        /// case); <paramref name="disc"/> is the inner disc centred on <paramref name="centre"/>.
        /// </summary>
        public static RectTransform AddClockCase(RectTransform parent, string name, Vector2 centre, float innerRadius, Color inner, out RectTransform disc)
        {
            RectTransform shadow = Place(NewRect(name, parent), centre + new Vector2(10f, -14f), Vector2.one * (innerRadius + 58f) * 2f);
            AddImage(shadow, new Color(0f, 0f, 0f, 0.35f), Circle());
            RectTransform wood = Place(NewRect("Wood", shadow), new Vector2(-10f, 14f), Vector2.one * (innerRadius + 54f) * 2f);
            AddImage(wood, Wood, Circle());
            AddImage(Place(NewRect("Groove", wood), Vector2.zero, Vector2.one * (innerRadius + 34f) * 2f), WoodDark, Circle());
            AddImage(Place(NewRect("Bezel", wood), Vector2.zero, Vector2.one * (innerRadius + 16f) * 2f), Brass, Circle());
            disc = Place(NewRect("Inner", wood), Vector2.zero, Vector2.one * innerRadius * 2f);
            AddImage(disc, inner, Circle());
            return shadow;
        }

        /// <summary>A slotted screw head (the slot is a child bar, so rotating the rect turns the slot).</summary>
        public static RectTransform AddScrew(RectTransform parent, string name, Vector2 position, float size)
        {
            RectTransform screw = Place(NewRect(name, parent), position, Vector2.one * size);
            AddImage(screw, Steel, Circle());
            AddImage(Place(NewRect("Slot", screw), Vector2.zero, new Vector2(size * 0.78f, size * 0.16f)), new Color(0.25f, 0.25f, 0.28f));
            return screw;
        }

        /// <summary>A small cuckoo bird facing left (body, wing, head, beak, eye), pivot at its feet.</summary>
        public static RectTransform AddCuckoo(RectTransform parent, Vector2 position)
        {
            RectTransform bird = NewRect("Cuckoo", parent);
            bird.anchorMin = bird.anchorMax = new Vector2(0.5f, 0.5f);
            bird.pivot = new Vector2(0.5f, 0f);
            bird.sizeDelta = new Vector2(90f, 80f);
            bird.anchoredPosition = position;
            var feather = new Color(0.95f, 0.85f, 0.55f);
            AddImage(Place(NewRect("Body", bird), new Vector2(8f, -4f), new Vector2(66f, 50f)), feather, Circle());
            AddImage(Place(NewRect("Wing", bird), new Vector2(18f, -6f), new Vector2(34f, 24f)), new Color(0.8f, 0.6f, 0.3f), Circle());
            AddImage(Place(NewRect("Head", bird), new Vector2(-20f, 20f), new Vector2(40f, 40f)), feather, Circle());
            RectTransform beak = Place(NewRect("Beak", bird), new Vector2(-44f, 18f), new Vector2(18f, 18f));
            beak.localEulerAngles = new Vector3(0f, 0f, 45f);
            AddImage(beak, new Color(1f, 0.55f, 0.15f));
            AddImage(Place(NewRect("Eye", bird), new Vector2(-26f, 26f), new Vector2(9f, 9f)), new Color(0.1f, 0.08f, 0.06f), Circle());
            return bird;
        }

        /// <summary>Generates a square white sprite; <paramref name="alpha"/>(distance from centre in radii, angle in radians).</summary>
        private static Sprite Generate(int size, Func<float, float, float> alpha)
        {
            var texture = new Texture2D(size, size, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
            var pixels = new Color32[size * size];
            float r = size / 2f;
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float dx = x + 0.5f - r;
                    float dy = y + 0.5f - r;
                    float value = alpha(Mathf.Sqrt(dx * dx + dy * dy) / r, Mathf.Atan2(dy, dx));
                    pixels[y * size + x] = new Color32(255, 255, 255, (byte)(Mathf.Clamp01(value) * 255f));
                }
            }

            texture.SetPixels32(pixels);
            texture.Apply();
            return Sprite.Create(texture, new Rect(0f, 0f, size, size), new Vector2(0.5f, 0.5f));
        }
    }
}
