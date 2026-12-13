using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace CongQuaExpress.UI
{
    /// <summary>Greybox of the two papers found while investigating Nguyên.</summary>
    internal sealed class NguyenComparisonView
    {
        private static readonly Color Paper = new Color32(235, 234, 228, 255);
        private static readonly Color Ink = new Color32(28, 29, 32, 255);
        private static readonly Color MarkInk = new Color32(208, 26, 37, 255);
        private const string InitialThought = "Nhiều con số quá, mình không biết giấy tờ này đúng không nữa.";

        private readonly Button _open;
        private readonly RectTransform _panel;
        private readonly TMP_Text _thought;
        private readonly RectTransform[] _amounts = new RectTransform[2];
        private readonly RectTransform[] _marks = new RectTransform[2];
        private readonly Texture2D _markTexture;
        private readonly Action _onSolved;

        public NguyenComparisonView(Transform parent, TMP_FontAsset font, Action onSolved)
        {
            _onSolved = onSolved;
            _markTexture = CreateMarkTexture();
            _open = AddButton(parent, font, "Đối chiếu", new Vector2(0.70f, 0.11f), new Vector2(0.90f, 0.19f), Paper, Ink, Open);
            _panel = AddRect(parent, "Đối chiếu chứng từ", Vector2.zero, Vector2.one);
            _panel.gameObject.AddComponent<Image>().color = new Color32(20, 21, 24, 247);

            AddText(_panel, font, "Hãy đánh dấu điểm bất thường (nếu có)",
                new Vector2(0.10f, 0.78f), new Vector2(0.90f, 0.92f), Paper, 34);
            _thought = AddText(_panel, font, InitialThought,
                new Vector2(0.10f, 0.23f), new Vector2(0.90f, 0.31f), Paper, 23);
            _thought.fontStyle = FontStyles.Italic;
            AddText(_panel, font, "Bấm vào mỗi tờ để đặt hoặc dời vòng tròn.",
                new Vector2(0.10f, 0.17f), new Vector2(0.90f, 0.23f), Paper, 21);

            AddPaper(0, font, "Bảng tổng kết", "Tổng tiền quyên góp", "500 triệu", 0.13f);
            AddPaper(1, font, "Phiếu bàn giao", "Số tiền nhóm đã nhận", "500 nghìn", 0.53f);

            AddButton(_panel, font, "Quay lại", new Vector2(0.24f, 0.09f), new Vector2(0.45f, 0.17f), Paper, Ink, Close);
            AddButton(_panel, font, "Xác nhận", new Vector2(0.55f, 0.09f), new Vector2(0.76f, 0.17f), Paper, Ink, Confirm);
            SetAvailable(false);
            Close();
        }

        public RectTransform OpenButton => (RectTransform)_open.transform;
        public bool IsOpen => _panel.gameObject.activeSelf;

        public void SetAvailable(bool available) => _open.gameObject.SetActive(available && !IsOpen);

        public void Close() => _panel.gameObject.SetActive(false);
        public void ReleaseTexture() => UnityEngine.Object.Destroy(_markTexture);

        public void Open()
        {
            foreach (RectTransform mark in _marks)
            {
                mark.gameObject.SetActive(false);
            }

            _thought.text = InitialThought;
            _panel.SetAsLastSibling();
            _panel.gameObject.SetActive(true);
            SetAvailable(false);
        }

        private void AddPaper(int index, TMP_FontAsset font, string title, string line, string amount, float left)
        {
            RectTransform paper = AddRect(_panel, title, new Vector2(left, 0.32f), new Vector2(left + 0.34f, 0.75f));
            paper.gameObject.AddComponent<Image>().color = Paper;
            var pointerDown = new EventTrigger.Entry { eventID = EventTriggerType.PointerDown };
            pointerDown.callback.AddListener(eventData => MarkAt(index, paper, (PointerEventData)eventData));
            paper.gameObject.AddComponent<EventTrigger>().triggers.Add(pointerDown);
            AddText(paper, font, title, new Vector2(0.08f, 0.73f), new Vector2(0.92f, 0.95f), Ink, 28);
            AddText(paper, font, "Áo ấm · Đợt 018", new Vector2(0.08f, 0.58f), new Vector2(0.92f, 0.72f), Ink, 21);
            AddText(paper, font, line, new Vector2(0.08f, 0.37f), new Vector2(0.92f, 0.53f), Ink, 20);
            _amounts[index] = AddText(paper, font, amount, new Vector2(0.32f, 0.16f), new Vector2(0.68f, 0.36f), Ink, 24).rectTransform;

            RectTransform mark = AddRect(paper, "Vòng tròn", Vector2.one * 0.5f, Vector2.one * 0.5f);
            mark.sizeDelta = new Vector2(96f, 96f);
            var graphic = mark.gameObject.AddComponent<RawImage>();
            graphic.texture = _markTexture;
            graphic.color = MarkInk;
            graphic.raycastTarget = false;
            _marks[index] = mark;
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
            if (MarkedAmount(0) && MarkedAmount(1))
            {
                Close();
                _onSolved();
                return;
            }

            _thought.text = "Hmmm, hình như không có gì bất thường";
        }

        private bool MarkedAmount(int index)
        {
            RectTransform amount = _amounts[index];
            RectTransform mark = _marks[index];
            return mark.gameObject.activeSelf && amount.rect.Contains(amount.InverseTransformPoint(mark.position));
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

        private static Button AddButton(Transform parent, TMP_FontAsset font, string value, Vector2 min, Vector2 max,
            Color background, Color foreground, Action onClick)
        {
            RectTransform rect = AddRect(parent, value, min, max);
            var image = rect.gameObject.AddComponent<Image>();
            image.color = background;
            var button = rect.gameObject.AddComponent<Button>();
            button.targetGraphic = image;
            button.onClick.AddListener(() => onClick());
            AddText(rect, font, value, Vector2.zero, Vector2.one, foreground, 26);
            return button;
        }
    }
}
