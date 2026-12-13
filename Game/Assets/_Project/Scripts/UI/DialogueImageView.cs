using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace CongQuaExpress.UI
{
    /// <summary>
    /// Picture shown above the dialogue box or a thought (user 2026-11-30, DL-526; PROPOSED): a dialogue node's <c>image</c> key, or an
    /// Investigate spot's <c>image</c> key while its thought is on screen. Built in code on the UI canvas like
    /// <see cref="ClockMinigameView"/>; nothing in it takes clicks. Each frame it reads the key given by <c>currentKey</c> (null = none).
    /// <para>Pictures are placeholders drawn in code until real art exists: <c>CHU_TRAN_NOTEBOOK</c> = a notebook page on which
    /// Chú Trần practises writing his daughter's name; <c>HANH_BAG</c> = Cô Hạnh's bag, taped-up parcels that look suspicious.
    /// Day 3 (DL-528, draw.io blue boxes; art still missing, so each is a labelled greybox card): <c>GIA_HUY_TATTOO</c> (a king on a
    /// throne in a wasteland), <c>BAO_WALLET</c> (black wallet with a blue cat), <c>BI_DRAWING</c> (Bi's family drawing, a sun badge on the
    /// father's shirt), <c>DUNG_SUN_BADGE</c> (Anh Dũng's sun badge), <c>GIA_HUY_GLARE</c> (Gia Huy glares and walks off).
    /// An unknown key logs one warning and shows nothing.</para>
    /// </summary>
    public sealed class DialogueImageView : MonoBehaviour
    {
        public const string ChuTranNotebook = "CHU_TRAN_NOTEBOOK";
        public const string HanhBag = "HANH_BAG";
        public const string GiaHuyTattoo = "GIA_HUY_TATTOO";
        public const string BaoWallet = "BAO_WALLET";
        public const string BiDrawing = "BI_DRAWING";
        public const string DungSunBadge = "DUNG_SUN_BADGE";
        public const string GiaHuyGlare = "GIA_HUY_GLARE";
        public const string ThuShipperSelected = "THU_SHIPPER_SELECTED";
        public const string ThuShipperConfirmed = "THU_SHIPPER_CONFIRMED";

        private readonly Dictionary<string, RectTransform> _pictures = new Dictionary<string, RectTransform>(StringComparer.Ordinal);
        private readonly HashSet<string> _warned = new HashSet<string>(StringComparer.Ordinal);
        private Func<string> _currentKey;
        private string _shown;

        public static DialogueImageView Create(Transform parent, Func<string> currentKey)
        {
            var go = new GameObject("DialogueImageView", typeof(RectTransform));
            go.layer = parent.gameObject.layer;
            var rect = (RectTransform)go.transform;
            rect.SetParent(parent, false);
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
            rect.SetAsLastSibling();
            DialogueImageView view = go.AddComponent<DialogueImageView>();
            view._currentKey = currentKey;
            return view;
        }

        /// <summary>The key of the picture on screen, or null.</summary>
        public string Shown => _shown;

        private void Update()
        {
            string key = _currentKey != null ? _currentKey() : null;
            if (key == _shown)
            {
                return;
            }

            if (_shown != null && _pictures.TryGetValue(_shown, out RectTransform old))
            {
                old.gameObject.SetActive(false);
            }

            _shown = null;
            if (key == null)
            {
                return;
            }

            RectTransform picture = Picture(key);
            if (picture == null)
            {
                if (_warned.Add(key))
                {
                    Debug.LogWarning($"[DialogueImageView] Unknown picture '{key}'; nothing is shown.");
                }

                return;
            }

            transform.SetAsLastSibling();
            picture.gameObject.SetActive(true);
            _shown = key;
        }

        private RectTransform Picture(string key)
        {
            if (_pictures.TryGetValue(key, out RectTransform picture))
            {
                return picture;
            }

            switch (key)
            {
                case ChuTranNotebook: picture = BuildNotebook(); break;
                case HanhBag: picture = BuildBag(); break;
                case GiaHuyTattoo: picture = BuildTattoo(); break;
                case BaoWallet: picture = BuildWallet(); break;
                case BiDrawing: picture = BuildDrawing(); break;
                case DungSunBadge: picture = BuildSunBadge(); break;
                case GiaHuyGlare: picture = BuildGlare(); break;
                case ThuShipperSelected:
                case ThuShipperConfirmed:
                    TMP_Text fontSource = GetComponentInParent<Canvas>()?.rootCanvas.GetComponentInChildren<TMP_Text>(true);
                    picture = ShipperMapView.BuildDialogueMap(transform, fontSource != null ? fontSource.font : null,
                        key == ThuShipperConfirmed);
                    break;
                default: picture = null; break;
            }

            if (picture != null)
            {
                _pictures.Add(key, picture);
            }

            return picture;
        }

        // ---------- Placeholder drawings ----------

        private RectTransform BuildNotebook()
        {
            Canvas canvas = GetComponentInParent<Canvas>();
            TMP_Text fontSource = canvas != null ? canvas.rootCanvas.GetComponentInChildren<TMP_Text>(true) : null;

            const float width = 560f;
            const float height = 600f;
            RectTransform root = Place(NewRect("Notebook", transform), new Vector2(0f, 170f), new Vector2(width + 40f, height + 30f));
            root.localEulerAngles = new Vector3(0f, 0f, 2.5f);

            AddImage(Place(NewRect("Shadow", root), new Vector2(10f, -12f), new Vector2(width + 30f, height + 20f)), new Color(0f, 0f, 0f, 0.35f));
            AddImage(Place(NewRect("Cover", root), Vector2.zero, new Vector2(width + 30f, height + 20f)), new Color(0.36f, 0.24f, 0.16f));
            RectTransform page = Place(NewRect("Page", root), new Vector2(8f, 0f), new Vector2(width, height));
            AddImage(page, new Color(0.97f, 0.94f, 0.84f));

            // Spiral rings on the left edge.
            for (int i = 0; i < 12; i++)
            {
                AddImage(Place(NewRect("Ring", root), new Vector2(-width / 2f - 6f, height / 2f - 30f - i * 49f), new Vector2(26f, 10f)),
                    new Color(0.55f, 0.55f, 0.58f));
            }

            const float lineGap = 46f;
            float top = height / 2f - 70f;
            for (int i = 0; i < 12; i++)
            {
                AddImage(Place(NewRect("Rule", page), new Vector2(0f, top - i * lineGap - 20f), new Vector2(width - 20f, 2f)),
                    new Color(0.55f, 0.7f, 0.9f, 0.7f));
            }

            AddImage(Place(NewRect("Margin", page), new Vector2(-width / 2f + 70f, 0f), new Vector2(2f, height)), new Color(0.85f, 0.35f, 0.35f, 0.8f));

            // The name written again and again: shaky at first, neater further down.
            var random = new System.Random(7);
            Color ink = new Color(0.12f, 0.18f, 0.45f);
            for (int i = 0; i < 11; i++)
            {
                float shake = Mathf.Lerp(5f, 0.8f, i / 10f);
                for (int j = 0; j < 2; j++)
                {
                    float x = -width / 2f + 190f + j * 230f + (float)(random.NextDouble() - 0.5) * shake * 3f;
                    float y = top - i * lineGap + (float)(random.NextDouble() - 0.5) * shake;
                    TMP_Text word = AddText(Place(NewRect("Name", page), new Vector2(x, y), new Vector2(220f, 44f)), fontSource, "Ánh Dương",
                        Mathf.Lerp(30f, 33f, i / 10f), ink);
                    word.fontStyle = FontStyles.Italic;
                    word.rectTransform.localEulerAngles = new Vector3(0f, 0f, (float)(random.NextDouble() - 0.5) * shake * 1.6f);
                }
            }

            root.gameObject.SetActive(false);
            return root;
        }

        private RectTransform BuildBag()
        {
            Canvas canvas = GetComponentInParent<Canvas>();
            TMP_Text fontSource = canvas != null ? canvas.rootCanvas.GetComponentInChildren<TMP_Text>(true) : null;

            RectTransform root = Place(NewRect("Bag", transform), new Vector2(0f, 150f), new Vector2(620f, 460f));
            AddImage(Place(NewRect("Frame", root), Vector2.zero, new Vector2(620f, 460f)), new Color(0.12f, 0.12f, 0.14f, 0.92f));

            // The open bag: a woven plastic bag seen from above.
            AddImage(Place(NewRect("BagBody", root), new Vector2(0f, -20f), new Vector2(520f, 360f)), new Color(0.62f, 0.2f, 0.22f));
            AddImage(Place(NewRect("BagInside", root), new Vector2(0f, -10f), new Vector2(480f, 320f)), new Color(0.25f, 0.08f, 0.1f));

            // Bundles wrapped in black plastic and criss-crossed with brown tape.
            Bundle(root, new Vector2(-120f, 40f), new Vector2(190f, 120f), -8f);
            Bundle(root, new Vector2(110f, 50f), new Vector2(170f, 110f), 6f);
            Bundle(root, new Vector2(-20f, -90f), new Vector2(230f, 120f), 3f);

            // Small clear bags of white powder, half hidden between the bundles.
            for (int i = 0; i < 3; i++)
            {
                RectTransform pouch = Place(NewRect("Pouch", root), new Vector2(150f + i * 18f, -95f + i * 34f), new Vector2(80f, 56f));
                pouch.localEulerAngles = new Vector3(0f, 0f, -15f + i * 14f);
                AddImage(pouch, new Color(0.85f, 0.9f, 0.95f, 0.55f));
                AddImage(Place(NewRect("Powder", pouch), new Vector2(0f, -6f), new Vector2(64f, 34f)), new Color(0.97f, 0.97f, 0.97f, 0.95f));
                AddImage(Place(NewRect("Zip", pouch), new Vector2(0f, 22f), new Vector2(80f, 5f)), new Color(0.75f, 0.2f, 0.2f));
            }

            TMP_Text label = AddText(Place(NewRect("Tag", root), new Vector2(-170f, -175f), new Vector2(200f, 40f)), fontSource, "???", 28f,
                new Color(1f, 0.85f, 0.3f));
            label.fontStyle = FontStyles.Bold;

            root.gameObject.SetActive(false);
            return root;
        }

        // ---------- Day 3 greybox cards (DL-528): a frame, a few shapes and a caption, until real art exists ----------

        private RectTransform Card(string name, string caption, out RectTransform content, out TMP_Text fontSource)
        {
            Canvas canvas = GetComponentInParent<Canvas>();
            fontSource = canvas != null ? canvas.rootCanvas.GetComponentInChildren<TMP_Text>(true) : null;
            RectTransform root = Place(NewRect(name, transform), new Vector2(0f, 150f), new Vector2(560f, 440f));
            AddImage(Place(NewRect("Frame", root), Vector2.zero, new Vector2(560f, 440f)), new Color(0.12f, 0.12f, 0.14f, 0.92f));
            content = Place(NewRect("Content", root), new Vector2(0f, 20f), new Vector2(500f, 340f));
            AddText(Place(NewRect("Caption", root), new Vector2(0f, -195f), new Vector2(520f, 36f)), fontSource, caption, 22f,
                new Color(0.85f, 0.85f, 0.85f));
            return root;
        }

        private static RectTransform Shape(RectTransform parent, Vector2 position, Vector2 size, Color color, float angle = 0f)
        {
            RectTransform rect = Place(NewRect("Shape", parent), position, size);
            rect.localEulerAngles = new Vector3(0f, 0f, angle);
            AddImage(rect, color);
            return rect;
        }

        private static void Sun(RectTransform parent, Vector2 center, float radius, Color color)
        {
            for (int i = 0; i < 8; i++)
            {
                Shape(parent, center, new Vector2(radius * 2.6f, radius * 0.28f), color, i * 22.5f);
            }

            Shape(parent, center, new Vector2(radius * 1.5f, radius * 1.5f), color, 45f);
            Shape(parent, center, new Vector2(radius * 1.5f, radius * 1.5f), color);
        }

        private RectTransform BuildTattoo()
        {
            RectTransform root = Card("Tattoo", "[Ảnh tạm] Hình xăm: một vị vua ngồi trên ngai vàng giữa mảnh đất hoang tàn", out RectTransform c, out _);
            Shape(c, Vector2.zero, new Vector2(500f, 340f), new Color(0.86f, 0.74f, 0.62f)); // skin
            Color ink = new Color(0.12f, 0.16f, 0.22f);
            Shape(c, new Vector2(0f, -130f), new Vector2(420f, 14f), ink); // barren ground
            Shape(c, new Vector2(-150f, -110f), new Vector2(40f, 30f), ink, 20f);
            Shape(c, new Vector2(160f, -112f), new Vector2(30f, 24f), ink, -15f);
            Shape(c, new Vector2(0f, -20f), new Vector2(120f, 190f), ink); // throne back
            Shape(c, new Vector2(0f, -85f), new Vector2(170f, 40f), ink); // seat
            Shape(c, new Vector2(0f, 10f), new Vector2(46f, 46f), new Color(0.86f, 0.74f, 0.62f)); // head
            Shape(c, new Vector2(0f, 48f), new Vector2(60f, 20f), new Color(0.75f, 0.6f, 0.15f)); // crown
            root.gameObject.SetActive(false);
            return root;
        }

        private RectTransform BuildWallet()
        {
            RectTransform root = Card("Wallet", "[Ảnh tạm] Ví màu đen có hình con mèo màu xanh", out RectTransform c, out _);
            Shape(c, new Vector2(0f, 0f), new Vector2(360f, 230f), new Color(0.07f, 0.07f, 0.08f), -6f);
            Color cat = new Color(0.25f, 0.55f, 0.95f);
            Shape(c, new Vector2(0f, -10f), new Vector2(110f, 90f), cat, -6f); // head
            Shape(c, new Vector2(-38f, 42f), new Vector2(34f, 34f), cat, 39f); // ears
            Shape(c, new Vector2(38f, 34f), new Vector2(34f, 34f), cat, 39f);
            Shape(c, new Vector2(-22f, -2f), new Vector2(12f, 12f), Color.white);
            Shape(c, new Vector2(22f, -6f), new Vector2(12f, 12f), Color.white);
            root.gameObject.SetActive(false);
            return root;
        }

        private RectTransform BuildDrawing()
        {
            RectTransform root = Card("Drawing", "[Ảnh tạm] Tranh bé Bi: gia đình vui vẻ, huy hiệu mặt trời trên áo ba", out RectTransform c, out _);
            Shape(c, Vector2.zero, new Vector2(480f, 330f), new Color(0.98f, 0.97f, 0.92f), 1.5f);
            Shape(c, new Vector2(0f, -130f), new Vector2(460f, 30f), new Color(0.45f, 0.75f, 0.35f)); // grass
            Person(c, new Vector2(-130f, -20f), 1.15f, new Color(0.3f, 0.45f, 0.8f)); // ba
            Sun(c, new Vector2(-130f, 0f), 10f, new Color(1f, 0.75f, 0.1f)); // the badge on his shirt
            Person(c, new Vector2(0f, -45f), 0.75f, new Color(0.95f, 0.55f, 0.2f)); // Bi
            Person(c, new Vector2(130f, -25f), 1.05f, new Color(0.9f, 0.35f, 0.55f)); // mẹ
            Sun(c, new Vector2(190f, 120f), 22f, new Color(1f, 0.82f, 0.2f)); // the sky
            root.gameObject.SetActive(false);
            return root;
        }

        private static void Person(RectTransform parent, Vector2 feet, float scale, Color shirt)
        {
            Shape(parent, feet + new Vector2(0f, 40f) * scale, new Vector2(60f, 90f) * scale, shirt);
            Shape(parent, feet + new Vector2(0f, 110f) * scale, new Vector2(50f, 50f) * scale, new Color(0.96f, 0.8f, 0.65f));
            Shape(parent, feet + new Vector2(-15f, -25f) * scale, new Vector2(12f, 50f) * scale, new Color(0.25f, 0.25f, 0.3f));
            Shape(parent, feet + new Vector2(15f, -25f) * scale, new Vector2(12f, 50f) * scale, new Color(0.25f, 0.25f, 0.3f));
        }

        private RectTransform BuildSunBadge()
        {
            RectTransform root = Card("SunBadge", "[Ảnh tạm] Huy hiệu mặt trời trên áo anh Dũng", out RectTransform c, out _);
            Shape(c, Vector2.zero, new Vector2(500f, 340f), new Color(0.32f, 0.34f, 0.4f)); // shirt
            Shape(c, Vector2.zero, new Vector2(200f, 200f), new Color(0.85f, 0.85f, 0.88f), 45f); // pin
            Sun(c, Vector2.zero, 50f, new Color(1f, 0.75f, 0.1f));
            root.gameObject.SetActive(false);
            return root;
        }

        private RectTransform BuildGlare()
        {
            RectTransform root = Card("Glare", "[Ảnh tạm] Gia Huy lườm mình rồi bỏ đi", out RectTransform c, out _);
            Shape(c, Vector2.zero, new Vector2(500f, 340f), new Color(0.2f, 0.2f, 0.24f));
            Shape(c, new Vector2(0f, 0f), new Vector2(220f, 260f), new Color(0.86f, 0.74f, 0.62f)); // face
            Shape(c, new Vector2(-50f, 40f), new Vector2(60f, 14f), new Color(0.1f, 0.1f, 0.1f), -15f); // narrowed eyes
            Shape(c, new Vector2(50f, 40f), new Vector2(60f, 14f), new Color(0.1f, 0.1f, 0.1f), 15f);
            Shape(c, new Vector2(0f, -70f), new Vector2(70f, 8f), new Color(0.35f, 0.15f, 0.15f));
            root.gameObject.SetActive(false);
            return root;
        }

        private static void Bundle(RectTransform parent, Vector2 position, Vector2 size, float angle)
        {
            RectTransform bundle = Place(NewRect("Bundle", parent), position, size);
            bundle.localEulerAngles = new Vector3(0f, 0f, angle);
            AddImage(bundle, new Color(0.08f, 0.08f, 0.09f));
            AddImage(Place(NewRect("Shine", bundle), new Vector2(-size.x * 0.2f, size.y * 0.25f), new Vector2(size.x * 0.35f, 6f)),
                new Color(1f, 1f, 1f, 0.18f));
            Color tape = new Color(0.72f, 0.55f, 0.3f);
            AddImage(Place(NewRect("TapeH", bundle), Vector2.zero, new Vector2(size.x, 16f)), tape);
            AddImage(Place(NewRect("TapeV", bundle), Vector2.zero, new Vector2(16f, size.y)), tape);
            RectTransform diagonal = Place(NewRect("TapeD", bundle), Vector2.zero, new Vector2(size.x * 1.05f, 12f));
            diagonal.localEulerAngles = new Vector3(0f, 0f, 30f);
            AddImage(diagonal, tape);
        }

        private static RectTransform NewRect(string name, Transform parent)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.layer = parent.gameObject.layer;
            var rect = (RectTransform)go.transform;
            rect.SetParent(parent, false);
            return rect;
        }

        private static RectTransform Place(RectTransform rect, Vector2 position, Vector2 size)
        {
            rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = position;
            rect.sizeDelta = size;
            return rect;
        }

        private static Image AddImage(RectTransform rect, Color color)
        {
            Image image = rect.gameObject.AddComponent<Image>();
            image.color = color;
            image.raycastTarget = false;
            return image;
        }

        private static TMP_Text AddText(RectTransform rect, TMP_Text fontSource, string text, float size, Color color)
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
    }
}
