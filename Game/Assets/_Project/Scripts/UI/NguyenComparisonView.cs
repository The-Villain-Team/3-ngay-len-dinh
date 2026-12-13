using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace CongQuaExpress.UI
{
    /// <summary>
    /// The two papers found while investigating Nguyên (user 2026-12-13): blank paper art drawn by ChatGPT, every word placed here
    /// with TextMeshPro on the 1024 x 1536 sheet grid of fe-experiment/work/nguyen_compare/layout.json. Only the unit of the total
    /// differs ("500 tr" against "500 k"); the right answer is one circle on each unit (DAY2_NGUYEN_INVESTIGATE_PLAN.md).
    /// </summary>
    internal sealed class NguyenComparisonView
    {
        private static readonly Color Paper = new Color32(235, 234, 228, 255);
        private static readonly Color Ink = new Color32(52, 50, 92, 255);
        private static readonly Color MarkInk = new Color32(208, 26, 37, 255);
        private const string InitialThought = "Nhiều con số quá, mình không biết giấy tờ này đúng không nữa.";
        private const string WrongThought = "Hmmm, hình như không có gì bất thường";
        private const string SameNumberThought = "Số thì giống nhau… đọc hết dòng xem.";
        private const float SheetW = 1024f, SheetH = 1536f, PaperHeight = 0.72f, TextSize = 33f;
        private const float L = 120f, R = 900f, LabelGap = 290f, Row = 58f, TableRow = 52f;

        private static readonly string[,] Info =
            { { "Mã đợt", "018" }, { "Chương trình", "Quỹ áo ấm" }, { "Ngày", "12/12" }, { "Điểm thu", "7 ga tuyến số 1" }, { "Số lượt góp", "1.284" } };
        private static readonly string[,] Fees = { { "Phí in tem", "120 k" }, { "Phí túi đựng", "85 k" } };
        private static readonly string[,] Stations =
        {
            { "Bến Thành", "86 tr" }, { "Nhà hát TP", "74 tr" }, { "Ba Son", "92 tr" }, { "Văn Thánh", "65 tr" },
            { "Tân Cảng", "58 tr" }, { "Thảo Điền", "71 tr" }, { "An Phú", "54 tr" },
        };
        private static readonly string[,] Items =
            { { "Áo ấm trẻ em", "320 chiếc" }, { "Khăn quàng", "150 chiếc" }, { "Vớ", "200 đôi" }, { "Vận chuyển", "1 chuyến" } };

        private readonly Button _open;
        private readonly RectTransform _panel;
        private readonly TMP_Text _thought;
        private readonly TMP_FontAsset _font;
        private readonly RectTransform[] _papers = new RectTransform[2];
        private readonly RectTransform[] _units = new RectTransform[2];
        private readonly RectTransform[] _numbers = new RectTransform[2];
        private readonly RectTransform[] _marks = new RectTransform[2];
        private readonly Texture2D _markTexture;
        private readonly Texture _markArt;
        private readonly Action _onSolved;

        public NguyenComparisonView(Transform parent, TMP_FontAsset font, Action onSolved,
            Sprite summaryPaper = null, Sprite handoverPaper = null, Sprite penCircle = null, MinigameFrameArt frameArt = null,
            float backgroundAlpha = 1f)
        {
            _onSolved = onSolved;
            _font = font;
            _markArt = penCircle != null ? penCircle.texture : null;
            _markTexture = _markArt == null ? CreateMarkTexture() : null;

            // Same look as every minigame screen (MinigameFrame, user 2026-12-13: "đồng bộ với trong game"): navy dim, amber title chip,
            // navy thought pill, navy / amber pill buttons (the mouse hint pill was removed by the user 2026-12-14).
            var parentFrame = new MinigameFrame((RectTransform)parent, frameArt, font);
            _open = Pill(parentFrame, (RectTransform)parent, "Đối chiếu", true, Open);
            var openRect = (RectTransform)_open.transform;
            openRect.anchorMin = openRect.anchorMax = openRect.pivot = new Vector2(1f, 0f);
            openRect.anchoredPosition = new Vector2(-260f, 150f);

            _panel = AddRect(parent, "Đối chiếu chứng từ", Vector2.zero, Vector2.one);
            var frame = new MinigameFrame(_panel, frameArt, font);
            Image dim = frame.Img(MinigameFrame.Stretch(MinigameFrame.NewRect("Dim", _panel)), null, new Color(0.082f, 0.094f, 0.22f, 0.86f));
            dim.raycastTarget = true;

            RectTransform chip = MinigameFrame.Place(MinigameFrame.NewRect("Title", _panel), new Vector2(0f, 1f), new Vector2(40f - Shadow, -34f + Shadow),
                new Vector2(480f + 2f * Shadow, 68f + 2f * Shadow), new Vector2(0f, 1f));
            frame.Sliced(chip, frame.Art.PillAmber, MinigameFrame.Amber);
            TMP_Text title = frame.Text(MinigameFrame.Stretch(MinigameFrame.NewRect("Text", chip)), "ĐỐI CHIẾU CHỨNG TỪ", 28f, MinigameFrame.Navy, true);
            title.characterSpacing = 4f;

            RectTransform thought = MinigameFrame.Place(MinigameFrame.NewRect("Thought", _panel), new Vector2(0.5f, 1f), new Vector2(230f, -34f + Shadow),
                new Vector2(1060f + 2f * Shadow, 68f + 2f * Shadow), new Vector2(0.5f, 1f));
            frame.Sliced(thought, frame.Art.Pill, MinigameFrame.Navy);
            _thought = frame.Text(MinigameFrame.Stretch(MinigameFrame.NewRect("Text", thought)), InitialThought, 26f, MinigameFrame.Cream, false);
            _thought.fontStyle = FontStyles.Italic;

            AddPaper(0, "Bảng tổng kết", summaryPaper, 0.30f, -1.5f);
            AddPaper(1, "Phiếu bàn giao", handoverPaper, 0.70f, 1.5f);

            Button back = Pill(frame, _panel, "Quay lại", false, Close);
            Button confirm = Pill(frame, _panel, "Xác nhận", true, Confirm);
            PlaceBottomRight(confirm, -40f);
            PlaceBottomRight(back, -260f);

            // Pill backgrounds as see-through as the Investigate cards (FocusView._sideBackgroundAlpha, user 2026-12-13); text stays opaque.
            foreach (Image image in _panel.GetComponentsInChildren<Image>(true))
            {
                if (image.sprite != null && (image.sprite == frame.Art.Pill || image.sprite == frame.Art.PillAmber))
                {
                    Color c = image.color;
                    image.color = new Color(c.r, c.g, c.b, backgroundAlpha);
                }
            }

            Image openBack = _open.GetComponent<Image>();
            openBack.color = new Color(openBack.color.r, openBack.color.g, openBack.color.b, backgroundAlpha);
            SetAvailable(false);
            Close();
        }

        private const float Shadow = 18f;

        private static void PlaceBottomRight(Button button, float right)
        {
            var rect = (RectTransform)button.transform;
            rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(1f, 0f);
            rect.anchoredPosition = new Vector2(right + Shadow, 30f - Shadow);
        }

        /// <summary>A kit pill button: amber with navy text (main action) or navy with cream text.</summary>
        private static Button Pill(MinigameFrame frame, RectTransform parent, string word, bool amber, Action onClick)
        {
            RectTransform pill = MinigameFrame.NewRect(word, parent);
            pill.sizeDelta = new Vector2(200f + 2f * Shadow, 64f + 2f * Shadow);
            Image back = frame.Sliced(pill, amber ? frame.Art.PillAmber : frame.Art.Pill, amber ? MinigameFrame.Amber : MinigameFrame.Navy);
            back.raycastTarget = true;
            back.raycastPadding = new Vector4(Shadow, Shadow, Shadow, Shadow);
            frame.Text(MinigameFrame.Stretch(MinigameFrame.NewRect("Text", pill)), word, 28f, amber ? MinigameFrame.Navy : MinigameFrame.Cream, true);
            Button button = pill.gameObject.AddComponent<Button>();
            button.targetGraphic = back;
            ColorBlock colors = button.colors;
            colors.highlightedColor = new Color(1.12f, 1.12f, 1.12f, 1f);
            colors.pressedColor = new Color(0.85f, 0.85f, 0.85f, 1f);
            button.colors = colors;
            button.onClick.AddListener(() => onClick());
            return button;
        }

        public RectTransform OpenButton => (RectTransform)_open.transform;
        public bool IsOpen => _panel.gameObject.activeSelf;

        public void SetAvailable(bool available) => _open.gameObject.SetActive(available && !IsOpen);

        public void Close() => _panel.gameObject.SetActive(false);

        public void ReleaseTexture()
        {
            if (_markTexture != null)
            {
                UnityEngine.Object.Destroy(_markTexture);
            }
        }

        public void Open()
        {
            foreach (RectTransform mark in _marks)
            {
                mark.gameObject.SetActive(false);
            }

            _thought.text = InitialThought;
            _panel.SetAsLastSibling();
            _panel.gameObject.SetActive(true);
            Canvas.ForceUpdateCanvases();
            float scale = _panel.rect.height * PaperHeight / SheetH;
            foreach (RectTransform paper in _papers)
            {
                paper.localScale = new Vector3(scale, scale, 1f);
            }

            SetAvailable(false);
        }

        private void AddPaper(int index, string name, Sprite art, float centerX, float tilt)
        {
            RectTransform paper = AddRect(_panel, name, new Vector2(centerX, 0.47f), new Vector2(centerX, 0.47f));
            paper.sizeDelta = new Vector2(SheetW, SheetH);
            paper.localRotation = Quaternion.Euler(0f, 0f, tilt);
            var image = paper.gameObject.AddComponent<Image>();
            image.sprite = art;
            image.color = art != null ? Color.white : Paper;
            var pointerDown = new EventTrigger.Entry { eventID = EventTriggerType.PointerDown };
            pointerDown.callback.AddListener(eventData => MarkAt(index, paper, (PointerEventData)eventData));
            paper.gameObject.AddComponent<EventTrigger>().triggers.Add(pointerDown);
            _papers[index] = paper;

            bool summary = index == 0;
            Px(paper, summary ? "TEM TỔNG KẾT ĐỢT" : "PHIẾU BÀN GIAO", 72f, 150f, 952f, 250f, TextAlignmentOptions.Center, 44f, true);
            float y = 280f;
            for (int i = 0; i < Info.GetLength(0); i++, y += Row)
            {
                Field(paper, Info[i, 0], Info[i, 1], y);
            }

            Px(paper, summary ? "Thu theo ga" : "Hạng mục (dự kiến)", L + 4f, y + 20f, R, y + 70f - 6f, TextAlignmentOptions.BottomLeft);
            y += 80f;
            string[,] table = summary ? Stations : Items;
            for (int i = 0; i < table.GetLength(0); i++, y += TableRow)
            {
                Px(paper, table[i, 0], L + 14f, y, 640f, y + TableRow - 10f, TextAlignmentOptions.BottomLeft);
                Px(paper, table[i, 1], 640f, y, R - 14f, y + TableRow - 10f, TextAlignmentOptions.BottomRight);
            }

            y += 16f;
            for (int i = 0; i < Fees.GetLength(0); i++, y += Row)
            {
                Px(paper, Fees[i, 0] + ":", L + 4f, y, R, y + Row - 12f, TextAlignmentOptions.BottomLeft);
                Px(paper, Fees[i, 1], L, y, R - 4f, y + Row - 12f, TextAlignmentOptions.BottomRight);
            }

            // The total row: the same size as every other row (user 2026-12-13: the player has to read, not spot a box).
            y += 6f;
            float bottom = y + 64f - 16f;
            Px(paper, summary ? "Tổng đã nhận:" : "Tổng nhóm đã nhận:", L + 4f, y, R, bottom, TextAlignmentOptions.BottomLeft);
            float unitLeft = summary ? 838f : 852f;
            _units[index] = Px(paper, summary ? "tr" : "k", unitLeft, y, R - 4f, bottom, TextAlignmentOptions.BottomLeft).rectTransform;
            _numbers[index] = Px(paper, "500", 700f, y, unitLeft - 8f, bottom, TextAlignmentOptions.BottomRight).rectTransform;
            y += 70f;
            Field(paper, "Ghi chú", summary ? "Tổng kết đợt" : "Đã chốt đợt", y);
            y += Row + 22f;
            if (summary)
            {
                Px(paper, "Người lập: Nguyên", L + 4f, y, 560f, y + 100f - 16f, TextAlignmentOptions.BottomLeft);
            }
            else
            {
                Px(paper, "Bên giao", L, y, 490f, y + 46f, TextAlignmentOptions.Bottom);
                Px(paper, "Bên nhận", 530f, y, R, y + 46f, TextAlignmentOptions.Bottom);
            }

            RectTransform mark = AddRect(paper, "Vòng tròn", Vector2.one * 0.5f, Vector2.one * 0.5f);
            mark.sizeDelta = _markArt != null ? new Vector2(230f, 115f) : new Vector2(96f, 96f);
            var graphic = mark.gameObject.AddComponent<RawImage>();
            graphic.texture = _markArt != null ? _markArt : _markTexture;
            graphic.color = _markArt != null ? Color.white : MarkInk;
            graphic.raycastTarget = false;
            _marks[index] = mark;
        }

        private void Field(RectTransform paper, string label, string value, float y)
        {
            Px(paper, label + ":", L + 4f, y, L + LabelGap, y + Row - 12f, TextAlignmentOptions.BottomLeft);
            Px(paper, value, L + LabelGap, y, R, y + Row - 12f, TextAlignmentOptions.BottomLeft);
        }

        /// <summary>Text on the sheet grid: pixels from the top-left corner of the 1024 x 1536 paper art.</summary>
        private TMP_Text Px(RectTransform paper, string value, float x0, float y0, float x1, float y1,
            TextAlignmentOptions alignment, float size = TextSize, bool bold = false)
        {
            TMP_Text text = AddText(paper, _font, value, new Vector2(x0 / SheetW, 1f - y1 / SheetH), new Vector2(x1 / SheetW, 1f - y0 / SheetH), Ink, size);
            text.enableAutoSizing = false;
            text.fontSize = size;
            text.alignment = alignment;
            text.overflowMode = TextOverflowModes.Overflow;
            text.textWrappingMode = TextWrappingModes.NoWrap;
            if (bold)
            {
                text.fontStyle = FontStyles.Bold;
            }

            return text;
        }

        private void MarkAt(int index, RectTransform paper, PointerEventData pointer)
        {
            if (pointer.button != PointerEventData.InputButton.Left
                || !RectTransformUtility.ScreenPointToLocalPointInRectangle(paper, pointer.position, pointer.pressEventCamera, out Vector2 point)
                || !paper.rect.Contains(point))
            {
                return;
            }

            RectTransform mark = _marks[index];
            Vector2 anchor = Rect.PointToNormalized(paper.rect, point);
            mark.anchorMin = anchor;
            mark.anchorMax = anchor;
            mark.anchoredPosition = Vector2.zero;
            mark.gameObject.SetActive(true);
            _thought.text = InitialThought;
        }

        private void Confirm()
        {
            if (Marked(_units, 0) && Marked(_units, 1))
            {
                Close();
                _onSolved();
                return;
            }

            _thought.text = Marked(_numbers, 0) && Marked(_numbers, 1) ? SameNumberThought : WrongThought;
        }

        /// <summary>True when the pen loop goes around the word: the word's centre is inside the loop's oval (user 2026-12-13: circling the
        /// whole "500 tr" must count; only checking the loop's centre against the small unit failed).</summary>
        private bool Marked(RectTransform[] targets, int index)
        {
            RectTransform target = targets[index];
            RectTransform mark = _marks[index];
            if (!mark.gameObject.activeSelf)
            {
                return false;
            }

            Vector2 word = mark.InverseTransformPoint(target.TransformPoint(target.rect.center));
            Vector2 half = mark.rect.size * 0.5f * 0.9f;
            float x = word.x / half.x, y = word.y / half.y;
            return x * x + y * y <= 1f;
        }

        private static Texture2D CreateMarkTexture()
        {
            const int size = 96;
            const float radius = 41f;
            const float halfStroke = 3f;
            var pixels = new Color32[size * size];
            var center = Vector2.one * ((size - 1) * 0.5f);
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float distanceFromRing = Mathf.Abs(Vector2.Distance(new Vector2(x, y), center) - radius);
                    byte alpha = (byte)Mathf.RoundToInt(255f * Mathf.Clamp01(halfStroke + 0.5f - distanceFromRing));
                    pixels[y * size + x] = new Color32(255, 255, 255, alpha);
                }
            }

            var texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
            texture.wrapMode = TextureWrapMode.Clamp;
            texture.SetPixels32(pixels);
            texture.Apply(false, true);
            return texture;
        }

        private static RectTransform AddRect(Transform parent, string name, Vector2 min, Vector2 max)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.layer = parent.gameObject.layer;
            var rect = (RectTransform)go.transform;
            rect.SetParent(parent, false);
            rect.anchorMin = min;
            rect.anchorMax = max;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
            return rect;
        }

        private static TMP_Text AddText(Transform parent, TMP_FontAsset font, string value, Vector2 min, Vector2 max, Color color, float size)
        {
            RectTransform rect = AddRect(parent, value, min, max);
            var text = rect.gameObject.AddComponent<TextMeshProUGUI>();
            text.font = font;
            text.text = value;
            text.alignment = TextAlignmentOptions.Center;
            text.color = color;
            text.enableAutoSizing = true;
            text.fontSizeMin = 12;
            text.fontSizeMax = size;
            text.raycastTarget = false;
            return text;
        }
    }
}
