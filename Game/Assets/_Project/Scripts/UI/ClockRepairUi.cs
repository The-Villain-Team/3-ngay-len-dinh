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

        // ---------- Styled parts (UI pass 2026-12-13, normal REF style: soft fills, dark-brown outline, gentle light from the top) ----------

        private static readonly Color Outline = new Color(0.33f, 0.2f, 0.11f);
        private static Sprite _brassGear;
        private static Sprite _screw;
        private static Sprite _knob;
        private static Sprite _dashedRing;
        private static Sprite _hourHand;
        private static Sprite _minuteHand;

        /// <summary>
        /// A brass gear (white-ish brass, tint it): 14 rounded teeth, a dark outline, a groove ring, 5 spoke windows (see-through) and a hub
        /// with its hole. The pitch circle sits at 0.92 of the image radius, like <see cref="Gear"/>.
        /// </summary>
        public static Sprite BrassGear()
        {
            if (_brassGear != null)
            {
                return _brassGear;
            }

            const int size = 256;
            const int teeth = 14;
            const float px = 2f / size;
            var light = new Color(1f, 0.93f, 0.72f);
            var dark = new Color(0.86f, 0.66f, 0.36f);
            var groove = new Color(0.72f, 0.52f, 0.26f);
            _brassGear = GenerateColor(size, (d, a, y) =>
            {
                // Signed distance (in radii, positive inside) to the gear edge: rounded teeth between 0.84 and 1.
                float wave = Mathf.Cos(a * teeth);
                float edge = 0.85f + 0.13f * Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((wave + 0.25f) / 0.9f));
                float inside = edge - d;
                // Spoke windows between radius 0.32 and 0.64, 5 of them, rounded.
                float sector = Mathf.Repeat(a * Mathf.Rad2Deg + 36f, 72f) - 36f; // −36 … 36 around each spoke gap centre
                float window = Mathf.Min(Mathf.Min(d - 0.33f, 0.63f - d), (24f - Mathf.Abs(sector)) * Mathf.Deg2Rad * d);
                float hole = d - 0.08f;
                float body = Mathf.Min(inside, Mathf.Min(-window, hole));
                if (body < -px)
                {
                    return Color.clear;
                }

                float alpha = Mathf.Clamp01(body / px + 1f);
                bool outline = body < 0.03f || Mathf.Abs(d - 0.7f) < 0.012f || Mathf.Abs(d - 0.27f) < 0.015f;
                Color fill = Color.Lerp(dark, light, Mathf.Clamp01(0.5f + y * 0.6f));
                if (d > 0.66f && d < 0.74f)
                {
                    fill = Color.Lerp(fill, groove, 0.35f);
                }

                if (d < 0.27f)
                {
                    fill = Color.Lerp(light, dark, 0.3f - y * 0.3f);
                }

                Color c = outline ? Outline : fill;
                c.a = alpha;
                return c;
            });
            return _brassGear;
        }

        /// <summary>A slotted screw head: silver-cream disc, dark outline, the slot baked in (rotate the rect to turn it).</summary>
        public static Sprite ScrewHead()
        {
            if (_screw != null)
            {
                return _screw;
            }

            const int size = 128;
            const float px = 2f / size;
            _screw = GenerateColor(size, (d, a, y) =>
            {
                float body = 0.96f - d;
                if (body < -px)
                {
                    return Color.clear;
                }

                float x = d * Mathf.Cos(a);
                float yy = d * Mathf.Sin(a);
                bool slot = Mathf.Abs(yy) < 0.1f && Mathf.Abs(x) < 0.72f;
                bool outline = body < 0.1f;
                Color fill = Color.Lerp(new Color(0.72f, 0.7f, 0.68f), new Color(0.98f, 0.96f, 0.9f), Mathf.Clamp01(0.5f + y * 0.7f));
                Color c = outline || slot ? Outline : fill;
                c.a = Mathf.Clamp01(body / px + 1f);
                return c;
            });
            return _screw;
        }

        /// <summary>A round knob / pin: white fill (tint it) with a dark outline and a soft top light.</summary>
        public static Sprite Knob()
        {
            if (_knob != null)
            {
                return _knob;
            }

            const int size = 96;
            const float px = 2f / size;
            _knob = GenerateColor(size, (d, a, y) =>
            {
                float body = 0.95f - d;
                if (body < -px)
                {
                    return Color.clear;
                }

                Color c = body < 0.16f ? Outline : Color.Lerp(new Color(0.8f, 0.8f, 0.8f), Color.white, Mathf.Clamp01(0.5f + y));
                c.a = Mathf.Clamp01(body / px + 1f);
                return c;
            });
            return _knob;
        }

        /// <summary>A dashed thin ring (an empty shaft).</summary>
        public static Sprite DashedRing()
        {
            if (_dashedRing != null)
            {
                return _dashedRing;
            }

            _dashedRing = Generate(128, (d, a) =>
            {
                float dash = Mathf.Repeat(a * Mathf.Rad2Deg, 30f) < 18f ? 1f : 0f;
                return dash * Mathf.Clamp01((0.07f - Mathf.Abs(d - 0.88f)) * 64f);
            });
            return _dashedRing;
        }

        /// <summary>Pixel height of <see cref="ClockHand"/> (64 px wide): the hour hand is shorter so both hands keep a natural width.</summary>
        public static int ClockHandHeight(bool hour) => hour ? 320 : 512;

        /// <summary>A clock hand pointing up (pivot at 12 % from the bottom): dark brown, tapered, a round boss at the pivot and a short tail.</summary>
        public static Sprite ClockHand(bool hour)
        {
            if (hour && _hourHand != null)
            {
                return _hourHand;
            }

            if (!hour && _minuteHand != null)
            {
                return _minuteHand;
            }

            const int width = 64;
            int height = ClockHandHeight(hour);
            var texture = new Texture2D(width, height, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
            var pixels = new Color32[width * height];
            var fill = new Color(0.2f, 0.13f, 0.1f);
            float pivotY = height * 0.12f;
            float baseHalf = hour ? 22f : 15f;
            float tipHalf = hour ? 7f : 4f;
            for (int py = 0; py < height; py++)
            {
                for (int x = 0; x < width; x++)
                {
                    float dx = Mathf.Abs(x + 0.5f - width / 2f);
                    float yy = py + 0.5f;
                    float inside;
                    if (yy >= pivotY)
                    {
                        float t = (yy - pivotY) / (height - 6f - pivotY);
                        float half = Mathf.Lerp(baseHalf * 0.75f, tipHalf, t);
                        inside = Mathf.Min(half - dx, height - 6f - yy);
                        // Round tip.
                        float tipY = height - 6f - tipHalf;
                        if (yy > tipY)
                        {
                            inside = Mathf.Min(inside, tipHalf - Vector2.Distance(new Vector2(dx, yy), new Vector2(0f, tipY)));
                        }
                    }
                    else
                    {
                        inside = Mathf.Min(baseHalf * 0.45f - dx, yy - 8f); // tail
                    }

                    inside = Mathf.Max(inside, baseHalf - Vector2.Distance(new Vector2(dx, yy), new Vector2(0f, pivotY))); // boss
                    float alpha = Mathf.Clamp01(inside + 0.5f);
                    Color c = fill;
                    c.a = alpha;
                    pixels[py * width + x] = c;
                }
            }

            texture.SetPixels32(pixels);
            texture.Apply();
            Sprite sprite = Sprite.Create(texture, new Rect(0f, 0f, width, height), new Vector2(0.5f, 0.12f));
            if (hour)
            {
                _hourHand = sprite;
            }
            else
            {
                _minuteHand = sprite;
            }

            return sprite;
        }

        /// <summary>
        /// One of the clock pictures (<see cref="ClockMinigameArt"/>) placed so that its feature (the dial or the opening, at
        /// <paramref name="featureOffset"/> px from the image centre, radius <paramref name="featureRadius"/> px) lands on
        /// <paramref name="centre"/> with radius <paramref name="radius"/> in <paramref name="parent"/>'s units. Returns the image rect.
        /// </summary>
        public static RectTransform AddClockPicture(RectTransform parent, string name, Sprite sprite, Vector2 centre, float radius, Vector2 featureOffset,
            float featureRadius)
        {
            float scale = radius / featureRadius;
            RectTransform rect = Place(NewRect(name, parent), centre - featureOffset * scale, ClockArtGeometry.Size * scale);
            AddImage(rect, Color.white, sprite);
            return rect;
        }

        /// <summary>Like <see cref="Generate"/> but each pixel's colour comes from <paramref name="color"/>(distance, angle, y in −1 … 1).</summary>
        private static Sprite GenerateColor(int size, Func<float, float, float, Color> color)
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
                    pixels[y * size + x] = color(Mathf.Sqrt(dx * dx + dy * dy) / r, Mathf.Atan2(dy, dx), dy / r);
                }
            }

            texture.SetPixels32(pixels);
            texture.Apply();
            return Sprite.Create(texture, new Rect(0f, 0f, size, size), new Vector2(0.5f, 0.5f));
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
