using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace CongQuaExpress.UI
{
    /// <summary>
    /// Controls hint (DL-566, user 2026-12-10): one faint white line at the bottom of the screen, in the empty strip under the seat row:
    /// "[W][S] Đứng lên ngồi xuống | [A][D] Di chuyển | (mouse icon) Tương tác" (key icons, user 2026-12-10). Shown while gameplay input is free, faded out during dialogue,
    /// prompts, windows and cutscenes (the story host calls <see cref="SetVisible"/> every frame). Built in code on its own overlay canvas
    /// (no scene set-up, no raycast targets). Look and position PROPOSED.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class MovementHintView : MonoBehaviour
    {
        public const string StandSitText = "Đứng lên ngồi xuống";
        public const string MoveText = "Di chuyển";
        public const string InteractText = "Tương tác";

        /// <summary>Side of a key icon, reference pixels. PROPOSED.</summary>
        public const float KeySize = 56f;

        /// <summary>Text size, reference pixels (user 2026-12-10: bigger, Quicksand Bold). PROPOSED.</summary>
        public const float FontSize = 42f;

        /// <summary>Opacity of the line when shown. PROPOSED.</summary>
        public const float ShownAlpha = 0.32f;

        /// <summary>Distance of the line's left edge from the left of the screen, reference pixels (user: near the bottom-left corner). PROPOSED.</summary>
        public const float LeftOffset = 48f;

        /// <summary>Distance of the line's centre from the bottom of the screen, reference pixels (1920 × 1080): the empty floor under the seat row. PROPOSED.</summary>
        public const float BottomOffset = 112f;

        private const float FadeSpeed = 4f;
        private static Sprite _mouseSprite;
        private static Sprite _keySprite;

        private CanvasGroup _group;
        private bool _visible;

        /// <summary>True while the line is (being) shown (tests).</summary>
        public bool IsShowing => _visible;

        public static MovementHintView Create(Transform parent, TMP_FontAsset font)
        {
            var root = new GameObject("ControlsHint", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(CanvasGroup));
            root.transform.SetParent(parent, false);
            var canvas = root.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 860; // above the world and HUD; it fades out whenever a window or dialogue takes the input
            var scaler = root.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;

            var view = root.AddComponent<MovementHintView>();
            view._group = root.GetComponent<CanvasGroup>();
            view._group.alpha = 0f;
            view._group.interactable = false;
            view._group.blocksRaycasts = false;
            view.Build(font);
            return view;
        }

        public void SetVisible(bool visible)
        {
            _visible = visible;
        }

        private void Update()
        {
            float target = _visible ? ShownAlpha : 0f;
            _group.alpha = Mathf.MoveTowards(_group.alpha, target, FadeSpeed * Time.unscaledDeltaTime);
        }

        private void Build(TMP_FontAsset font)
        {
            var rowGo = new GameObject("Row", typeof(RectTransform), typeof(HorizontalLayoutGroup), typeof(ContentSizeFitter));
            rowGo.transform.SetParent(transform, false);
            var row = (RectTransform)rowGo.transform;
            row.anchorMin = row.anchorMax = new Vector2(0f, 0f); // bottom-left corner (user 2026-12-10)
            row.pivot = new Vector2(0f, 0.5f);
            row.anchoredPosition = new Vector2(LeftOffset, BottomOffset);
            var layout = rowGo.GetComponent<HorizontalLayoutGroup>();
            layout.spacing = 8f;
            layout.childAlignment = TextAnchor.MiddleLeft;
            layout.childControlWidth = layout.childControlHeight = true;
            layout.childForceExpandWidth = layout.childForceExpandHeight = false;
            var fitter = rowGo.GetComponent<ContentSizeFitter>();
            fitter.horizontalFit = fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            // [W][S] đứng lên ngồi xuống  |  [A][D] di chuyển  |  (mouse) tương tác  (user 2026-12-10: key icons, not letters)
            AddKey(row, font, "W");
            AddKey(row, font, "S");
            AddLabel(row, font, StandSitText);
            AddSeparator(row, font);
            AddKey(row, font, "A");
            AddKey(row, font, "D");
            AddLabel(row, font, MoveText);
            AddSeparator(row, font);

            var mouseGo = new GameObject("Mouse", typeof(RectTransform), typeof(Image), typeof(LayoutElement));
            mouseGo.transform.SetParent(row, false);
            Image mouse = mouseGo.GetComponent<Image>();
            mouse.sprite = MouseSprite();
            mouse.preserveAspect = true;
            mouse.raycastTarget = false;
            var element = mouseGo.GetComponent<LayoutElement>();
            element.preferredWidth = 33f;
            element.preferredHeight = 44f;

            AddLabel(row, font, InteractText);
        }

        /// <summary>A keyboard key icon: a rounded keycap with its letter.</summary>
        private static void AddKey(Transform row, TMP_FontAsset font, string letter)
        {
            var go = new GameObject("Key_" + letter, typeof(RectTransform), typeof(Image), typeof(LayoutElement));
            go.transform.SetParent(row, false);
            Image cap = go.GetComponent<Image>();
            cap.sprite = KeySprite();
            cap.raycastTarget = false;
            var element = go.GetComponent<LayoutElement>();
            element.preferredWidth = element.preferredHeight = KeySize;

            var labelGo = new GameObject("Letter", typeof(RectTransform));
            labelGo.transform.SetParent(go.transform, false);
            var rect = (RectTransform)labelGo.transform;
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = new Vector2(0f, KeySize * 0.1f); // the cap's lip is at the bottom
            rect.offsetMax = Vector2.zero;
            var label = labelGo.AddComponent<TextMeshProUGUI>();
            if (font != null)
            {
                label.font = font;
            }

            UiText.ShowLiterally(label);
            label.text = letter;
            label.fontSize = FontSize * 0.82f;
            label.color = Color.white;
            label.alignment = TextAlignmentOptions.Center;
            label.textWrappingMode = TextWrappingModes.NoWrap;
            label.raycastTarget = false;
        }

        /// <summary>A "|" centred in a fixed-width slot (TMP trims trailing spaces, so spaces cannot pad it evenly).</summary>
        private static void AddSeparator(Transform row, TMP_FontAsset font)
        {
            AddLabel(row, font, "|");
            Transform last = row.GetChild(row.childCount - 1);
            LayoutElement element = last.gameObject.AddComponent<LayoutElement>();
            element.preferredWidth = FontSize * 1.4f;
        }

        private static void AddLabel(Transform row, TMP_FontAsset font, string text)
        {
            var go = new GameObject("Label", typeof(RectTransform));
            go.transform.SetParent(row, false);
            var label = go.AddComponent<TextMeshProUGUI>();
            if (font != null)
            {
                label.font = font;
            }

            UiText.ShowLiterally(label);
            label.text = text;
            label.fontSize = FontSize;
            label.color = Color.white;
            label.alignment = TextAlignmentOptions.Center;
            label.textWrappingMode = TextWrappingModes.NoWrap;
            label.raycastTarget = false;
        }

        /// <summary>Placeholder keycap drawn once in code: white outline only (empty middle), thicker lip at the bottom.</summary>
        internal static Sprite KeySprite()
        {
            if (_keySprite != null)
            {
                return _keySprite;
            }

            const int size = 64;
            const float radius = 12f;
            const float stroke = 3.5f;
            const float lip = 7f; // extra thickness at the bottom: reads as a physical key
            var pixels = new Color32[size * size];
            var center = new Vector2(size * 0.5f, size * 0.5f);
            var half = new Vector2(size * 0.5f - 2f, size * 0.5f - 2f);
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    var p = new Vector2(x + 0.5f, y + 0.5f) - center;
                    var q = new Vector2(Mathf.Abs(p.x) - (half.x - radius), Mathf.Abs(p.y) - (half.y - radius));
                    float d = Vector2.Max(q, Vector2.zero).magnitude + Mathf.Min(Mathf.Max(q.x, q.y), 0f) - radius;
                    float edge = Mathf.Clamp01(0.5f - d); // inside the cap
                    float bottom = p.y < -half.y + lip + stroke ? 1f : 0f;
                    float rim = Mathf.Clamp01(d + stroke + 0.5f); // within the stroke band from the edge
                    float a = edge * Mathf.Max(rim, bottom); // outline only: no face fill (user: blends into the background)
                    pixels[y * size + x] = new Color32(255, 255, 255, (byte)(a * 255f));
                }
            }

            var texture = new Texture2D(size, size, TextureFormat.RGBA32, false) { name = "ControlsHintKey", hideFlags = HideFlags.DontSave };
            texture.SetPixels32(pixels);
            texture.Apply();
            _keySprite = Sprite.Create(texture, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 100f);
            _keySprite.hideFlags = HideFlags.DontSave;
            return _keySprite;
        }

        /// <summary>Placeholder mouse icon drawn once in code: white outline, left button filled.</summary>
        internal static Sprite MouseSprite()
        {
            if (_mouseSprite != null)
            {
                return _mouseSprite;
            }

            const int w = 48;
            const int h = 64;
            var pixels = new Color32[w * h];
            var center = new Vector2(w * 0.5f, h * 0.5f);
            var half = new Vector2(19f, 28f);
            const float radius = 17f;
            const float stroke = 3.5f;
            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    var p = new Vector2(x + 0.5f, y + 0.5f) - center;
                    // signed distance to a rounded rectangle
                    var q = new Vector2(Mathf.Abs(p.x) - (half.x - radius), Mathf.Abs(p.y) - (half.y - radius));
                    float d = Vector2.Max(q, Vector2.zero).magnitude + Mathf.Min(Mathf.Max(q.x, q.y), 0f) - radius;
                    float outline = Mathf.Clamp01(stroke * 0.5f + 0.5f - Mathf.Abs(d + stroke * 0.5f));
                    bool inside = d < -stroke;
                    bool topHalf = p.y > 2f;
                    bool divider = inside && ((topHalf && Mathf.Abs(p.x) < 1.4f) || Mathf.Abs(p.y - 2f) < 1.4f);
                    bool leftButton = inside && topHalf && p.x < -1.4f;
                    float alpha = Mathf.Max(outline, divider ? 1f : 0f, leftButton ? 1f : 0f);
                    pixels[y * w + x] = new Color32(255, 255, 255, (byte)(alpha * 255f));
                }
            }

            var texture = new Texture2D(w, h, TextureFormat.RGBA32, false) { name = "ControlsHintMouse", hideFlags = HideFlags.DontSave };
            texture.SetPixels32(pixels);
            texture.Apply();
            _mouseSprite = Sprite.Create(texture, new Rect(0, 0, w, h), new Vector2(0.5f, 0.5f), 100f);
            _mouseSprite.hideFlags = HideFlags.DontSave;
            return _mouseSprite;
        }
    }
}
