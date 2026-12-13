using System;
using System.Collections.Generic;
using CongQuaExpress.Systems;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

namespace CongQuaExpress.UI
{
    public sealed class ShipperMapView : MonoBehaviour, IShipperMapView
    {
        private static readonly Color Ink = new Color32(30, 51, 58, 255);
        private static readonly Color Paper = new Color32(235, 239, 221, 255);
        private static readonly Color Teal = new Color32(23, 105, 95, 255);
        private static readonly Color Amber = new Color32(248, 192, 86, 255);
        private static readonly Color White = new Color32(255, 252, 242, 255);
        private static readonly Color Rose = new Color32(167, 55, 59, 255);

        private static readonly string[] Messages =
        {
            "Qua Chợ Hoa Sứ, em gặp rào chắn giữa Trúc và Cau.",
            "Em quay đầu, qua một ngã tư rồi rẽ trái ở ngã tư kế.",
            "Em quẹo trái vào đường đầu tiên song song với Hoa Sứ.",
            "Em quên đếm. Em tấp lề giữa đoạn, còn cách ngã tư phía trước một khúc.",
            "Nhìn thẳng phía trước, qua thêm một ngã tư là tới nhà thuốc.",
        };

        private readonly Dictionary<string, Image> _pins = new Dictionary<string, Image>();
        private readonly Image[] _hearts = new Image[ShipperMapSession.MaxLives];
        private readonly TMP_Text[] _heartLabels = new TMP_Text[ShipperMapSession.MaxLives];
        private ShipperMapSession _session;
        private TMP_Text _feedback;
        private TMP_Text _confirmLabel;
        private Button _confirm;
        private Button _hint;
        private TMP_Text _tooltip;
        private Action _finish;
        private bool _showHint;

        public static ShipperMapView Create(Transform parent, TMP_FontAsset font, Sprite heart)
        {
            var root = new GameObject("ShipperMapCanvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            root.transform.SetParent(parent, false);
            root.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
            root.GetComponent<Canvas>().sortingOrder = 935;
            var scaler = root.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
            scaler.referenceResolution = new Vector2(1600, 900);
            var view = root.AddComponent<ShipperMapView>();
            view.Build((RectTransform)root.transform, font, heart);
            root.SetActive(false);
            return view;
        }

        public void Show(ShipperMapSession session, Action finish)
        {
            _session = session;
            _finish = finish;
            _showHint = false;
            _tooltip.transform.parent.gameObject.SetActive(false);
            gameObject.SetActive(true);
            Render();
        }

        public void Hide()
        {
            gameObject.SetActive(false);
            _finish = null;
        }

        private void Update()
        {
            if (Keyboard.current?.escapeKey.wasPressedThisFrame == true)
            {
                if (_showHint)
                {
                    ToggleHint();
                }
                else
                {
                    _finish?.Invoke();
                }
            }
        }

        private void Build(RectTransform root, TMP_FontAsset font, Sprite heart)
        {
            var dim = root.gameObject.AddComponent<Image>();
            dim.color = new Color(0.05f, 0.09f, 0.13f, 0.84f);
            RectTransform layout = Box(root, "Shipper map and phone", -762, -403, 1524, 806, new Vector2(0.5f, 0.5f));
            RectTransform map = BuildMap(layout, font, 0, 0, OnPin, _pins);
            RectTransform tooltip = Box(map, "Landmark tooltip", 412, 24, 308, 46);
            Round(Fill(tooltip, Ink), 18);
            _tooltip = Label(tooltip, "Name", "", 0, 0, 308, 46, 22, White, font, true, TextAlignmentOptions.Center);
            foreach (ShipperLandmarkLabel label in map.GetComponentsInChildren<ShipperLandmarkLabel>())
            {
                label.Tooltip = _tooltip;
            }
            tooltip.gameObject.SetActive(false);

            RectTransform phone = Box(layout, "Phone", 966, 0, 558, 806);
            Round(Fill(phone, Ink), 40);
            RectTransform screen = Box(phone, "Screen", 14, 14, 530, 778);
            Round(Fill(screen, new Color32(221, 239, 231, 255)), 29);
            Round(Fill(Box(screen, "Header", 0, 0, 530, 71), Teal), 26);
            Fill(Box(screen, "Header base", 0, 38, 530, 33), Teal);
            Round(Fill(Box(screen, "Avatar", 22, 12, 48, 48), Amber), 24);
            Label(screen, "Initial", "S", 22, 12, 48, 48, 28, Ink, font, true, TextAlignmentOptions.Center);
            Label(screen, "Contact", "Shipper", 84, 10, 250, 48, 28, White, font, true);
            var exit = CreateButton(screen, "Ra ngoài", 375, 14, 132, 42, White, Ink, font,
                () => _finish?.Invoke(), out _);
            Round((Image)exit.targetGraphic, 18);
            Label(screen, "Question", "Shipper đang đợi ở điểm nào?", 24, 74, 482, 40, 28, Ink, font, true);
            for (int i = 0; i < _hearts.Length; i++)
            {
                if (heart != null)
                {
                    _hearts[i] = Fill(Box(screen, "Life", 24 + i * 37, 120, 29, 25), Rose);
                    _hearts[i].sprite = heart;
                    _hearts[i].preserveAspect = true;
                }
                else
                {
                    _heartLabels[i] = Label(screen, "Life", "♥", 24 + i * 37, 115, 32, 34, 27, Rose, font);
                }
            }

            for (int i = 0; i < Messages.Length; i++)
            {
                float top = 159 + i * 78;
                Round(Fill(Box(screen, "Shadow", 48, top + 3, 466, 70), new Color32(172, 203, 192, 255)), 17);
                RectTransform bubble = Box(screen, "Tin " + (i + 1), 48, top, 466, 70);
                Round(Fill(bubble, White), 17);
                Round(Fill(Box(bubble, "Step", -36, 17, 36, 36), Teal), 18);
                Label(bubble, "Number", (i + 1).ToString(), -36, 17, 36, 36, 20, White, font, true, TextAlignmentOptions.Center);
                TMP_Text message = Label(bubble, "Message", Messages[i], 16, 2, 434, 66, 23, Ink, font);
                message.textWrappingMode = TextWrappingModes.Normal;
                message.enableAutoSizing = true;
                message.fontSizeMin = 18;
                message.fontSizeMax = 23;
            }

            _hint = CreateButton(screen, "Xin gợi ý", 331, 115, 175, 36, Amber, Ink, font, ToggleHint, out _);
            Round((Image)_hint.targetGraphic, 16);
            Round(Fill(Box(screen, "Note", 16, 555, 498, 134), new Color32(255, 243, 209, 255)), 16);
            _feedback = Label(screen, "Feedback", "", 32, 560, 466, 124, 23, Rose, font);
            _feedback.textWrappingMode = TextWrappingModes.Normal;
            _feedback.enableAutoSizing = true;
            _feedback.fontSizeMin = 18;
            _feedback.fontSizeMax = 23;
            _confirm = CreateButton(screen, "Xác nhận vị trí", 24, 704, 482, 54, Teal, White, font, Confirm, out _confirmLabel);
            Round((Image)_confirm.targetGraphic, 20);
            Round(Fill(Box(screen, "Home", 203, 766, 124, 5), Ink), 2);
        }

        private static void Round(Image image, float radius)
        {
            image.sprite = PhotoMinigameView.RoundedSprite();
            image.type = Image.Type.Sliced;
            image.pixelsPerUnitMultiplier = 40f / radius;
        }

        public static RectTransform BuildDialogueMap(Transform parent, TMP_FontAsset font, bool delivered)
        {
            RectTransform holder = Box(parent, "Vị trí shipper", -356, -420, 712, 483, new Vector2(0.5f, 0.5f));
            RectTransform map = BuildMap(holder, font, 0, 0, null, null, delivered);
            map.localScale = Vector3.one * 0.75f;
            return holder;
        }

        private static RectTransform BuildMap(Transform parent, TMP_FontAsset font, float x, float y,
            Action<string> select, Dictionary<string, Image> pins, bool delivered = false)
        {
            RectTransform map = Box(parent, "Bản đồ", x, y, 950, select != null ? 806 : 644);
            Round(Fill(map, Ink), 30);
            Round(Fill(Box(map, "Paper", 6, 6, 938, map.sizeDelta.y - 12), Paper), 24);
            Round(Fill(Box(map, "Title tab", 22, 19, delivered ? 442 : 365, 56), Amber), 16);
            Label(map, "Title", delivered ? "Đã gặp shipper ở C4" : "Bản đồ khu phố", 42, 19, 420, 55, 34, Ink, font, true);
            if (select != null)
            {
                Round(Fill(Box(map, "Legend", 20, 615, 910, 170), White), 20);
                Label(map, "Legend title", "ĐỊA ĐIỂM", 42, 625, 240, 32, 21, Teal, font, true);
                Fill(Box(map, "Rule", 182, 641, 720, 2), Paper);
            }
            Label(map, "North", "BẮC", 780, 15, 118, 31, 22, Teal, font, true, TextAlignmentOptions.Center);
            Stroke(map, 839, 67, 839, 49, Teal);
            Stroke(map, 831, 56, 839, 48, Teal);
            Stroke(map, 839, 48, 847, 56, Teal);
            Label(map, "West", "TÂY", 751, 62, 47, 31, 19, Teal, font, true, TextAlignmentOptions.Center);
            Label(map, "East", "ĐÔNG", 879, 62, 61, 31, 19, Teal, font, true, TextAlignmentOptions.Center);
            Stroke(map, 821, 77, 803, 77, Teal);
            Stroke(map, 803, 77, 809, 71, Teal);
            Stroke(map, 803, 77, 809, 83, Teal);
            Stroke(map, 856, 77, 874, 77, Teal);
            Stroke(map, 868, 71, 874, 77, Teal);
            Stroke(map, 868, 83, 874, 77, Teal);

            float[] crossX = { 325, 492, 762 };
            float[] edges = { 128, 325, 492, 762, 934 };
            float[] roadY = { 211, 384, 527 };
            for (int col = 0; col < edges.Length - 1; col++)
            {
                for (int row = 0; row < roadY.Length - 1; row++)
                {
                    Color block = (col + row) % 2 == 0 ? new Color32(204, 224, 195, 255) : new Color32(238, 217, 186, 255);
                    Round(Fill(Box(map, "Block", edges[col] + 22, roadY[row] + 22,
                        edges[col + 1] - edges[col] - 44, roadY[row + 1] - roadY[row] - 44), block), 18);
                }
            }
            string[] verticalNames = { "Bàng", "Trúc", "Cau" };
            for (int i = 0; i < crossX.Length; i++)
            {
                Road(map, crossX[i] - 15, 130, 30, 457);
                Label(map, verticalNames[i], verticalNames[i], crossX[i] - 65, 86, 130, 39, 25, Ink, font, true, TextAlignmentOptions.Center);
            }

            string[] rowNames = { "Hoa Sứ", "Mộc Lan", "Ngọc Lan" };
            for (int i = 0; i < roadY.Length; i++)
            {
                Road(map, 146, roadY[i] - 15, 768, 30);
                Label(map, rowNames[i], rowNames[i], 20, roadY[i] - 19, 124, 38, 24, Ink, font, true);
            }

            float[] outerX = { 190, crossX[0], crossX[1], 606, crossX[2], 880 };
            float[] middleX = { crossX[0], 408, crossX[1], 606, crossX[2], 880 };
            for (int i = 0; i < outerX.Length; i++)
            {
                Pin(map, "A" + (i + 1), outerX[i], roadY[0], font, select, pins);
                Pin(map, "C" + (i + 1), middleX[i], roadY[1], font, select, pins, delivered);
                Pin(map, "D" + (i + 1), outerX[i], roadY[2], font, select, pins);
            }

            Pin(map, "B1", crossX[1], 299, font, select, pins);
            Pin(map, "B2", crossX[2], 299, font, select, pins);
            Label(map, "Market", "Chợ Hoa Sứ [CH]", 109, 150, 184, 33, 22, Teal, font, true);
            Image barrier = Fill(Box(map, "Barrier", 671, 189, 29, 44), Rose);
            for (int i = 0; i < 3; i++)
            {
                Fill(Box(barrier.transform, "Stripe", 4, 7 + i * 12, 21, 5), White).rectTransform.localEulerAngles = new Vector3(0, 0, 25);
            }
            Label(map, "Barrier label", "Rào chắn [RC]", 623, 150, 170, 33, 22, Rose, font, true);

            if (select != null) LegendEntry(map, font, 0, "[CH]", "Chợ Hoa Sứ");
            Landmark(map, "[XB]", "Trạm xe buýt", 845, 246, font, select != null, 1);
            Landmark(map, "[TH]", "Tiệm tạp hóa", 525, 282, font, select != null, 2);
            Landmark(map, "[CV]", "Công viên", 795, 282, font, select != null, 3);
            Landmark(map, "[CT]", "Cổng trường", 366, 419, font, select != null, 4);
            Landmark(map, "[BM]", "Tiệm bánh mì", 567, 419, font, select != null, 5);
            Landmark(map, "[NT]", "Nhà thuốc", 843, 419, font, select != null, 6);
            Landmark(map, "[CF]", "Quán cà phê", 567, 562, font, select != null, 7);
            return map;
        }

        private static void LegendEntry(Transform map, TMP_FontAsset font, int index, string code, string name)
        {
            float x = 38 + index % 4 * 220;
            float y = 669 + index / 4 * 54;
            Round(Fill(Box(map, "Key", x, y, 54, 36), Teal), 10);
            Label(map, "Code", code, x, y, 54, 36, 18, White, font, true, TextAlignmentOptions.Center);
            TMP_Text caption = Label(map, "Place", name, x + 62, y, 151, 36, 20, Ink, font);
            caption.enableAutoSizing = true;
            caption.fontSizeMin = 16;
            caption.fontSizeMax = 20;
        }

        private static void Road(Transform parent, float x, float y, float width, float height)
        {
            RectTransform road = Box(parent, "Road", x, y, width, height);
            Fill(road, new Color32(158, 170, 155, 255));
            Fill(Box(road, "Pavement", 3, 3, width - 6, height - 6), White);
            bool horizontal = width > height;
            for (float d = 9; d < Mathf.Max(width, height) - 12; d += 25)
            {
                Fill(Box(road, "Lane", horizontal ? d : 13, horizontal ? 13 : d,
                    horizontal ? 12 : 4, horizontal ? 4 : 12), new Color32(207, 193, 157, 255));
            }
        }

        private static void Pin(Transform parent, string id, float x, float y, TMP_FontAsset font,
            Action<string> select, Dictionary<string, Image> pins, bool delivered = false)
        {
            if (select == null)
            {
                bool selected = id == ShipperMapSession.Answer;
                bool confirmed = selected && delivered;
                RectTransform pin = Box(parent, id, x - 32, y - 20, 64, 40);
                Round(Fill(pin, selected ? Amber : Ink), 15);
                Label(pin, "Pin", id, 0, 0, confirmed ? 42 : 64, 40, 22, selected ? Ink : White, font, true, TextAlignmentOptions.Center);
                if (confirmed)
                {
                    Stroke(pin, 42, 21, 47, 26, Ink);
                    Stroke(pin, 47, 26, 57, 15, Ink);
                }
                return;
            }

            Button button = CreateButton(parent, id, x - 32, y - 20, 64, 40, Ink, White, font,
                () => select(id), out _);
            var image = (Image)button.targetGraphic;
            Round(image, 15);
            image.rectTransform.pivot = new Vector2(0.5f, 0.5f);
            image.rectTransform.anchoredPosition = new Vector2(x, -y);
            pins.Add(id, image);
        }

        private static void Stroke(Transform parent, float x, float y, float endX, float endY, Color color)
        {
            var direction = new Vector2(endX - x, y - endY);
            RectTransform line = Box(parent, "Stroke", x, y, direction.magnitude, 3);
            line.pivot = new Vector2(0, 0.5f);
            line.localEulerAngles = new Vector3(0, 0, Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg);
            Fill(line, color);
        }

        private static void Landmark(Transform parent, string code, string name, float x, float y,
            TMP_FontAsset font, bool interactive, int legendIndex)
        {
            TMP_Text label = Label(parent, code, code, x, y, 72, 32, 20, White, font, true, TextAlignmentOptions.Center);
            RectTransform background = Box(parent, name, x, y, 72, 32);
            Image image = Fill(background, Teal);
            Round(image, 10);
            background.SetSiblingIndex(label.transform.GetSiblingIndex());
            if (interactive)
            {
                LegendEntry(parent, font, legendIndex, code, name);
                image.raycastTarget = true;
                background.gameObject.AddComponent<ShipperLandmarkLabel>().Text = name + " " + code;
            }
        }

        private void OnPin(string pin)
        {
            _session.Select(pin);
            _tooltip.transform.parent.gameObject.SetActive(false);
            _showHint = false;
            Render();
        }

        private void Confirm()
        {
            if (_session.Solved || _session.Lives == 0)
            {
                _finish?.Invoke();
                return;
            }

            _session.Confirm();
            Render();
            if (_session.Solved)
            {
                _finish?.Invoke();
            }
        }

        private void ToggleHint()
        {
            _showHint = !_showHint;
            Render();
        }

        private void Render()
        {
            foreach (var pin in _pins)
            {
                bool selected = pin.Key == _session.Selected;
                pin.Value.color = selected ? Amber : Ink;
                pin.Value.GetComponentInChildren<TMP_Text>().color = selected ? Ink : White;
                pin.Value.transform.localScale = Vector3.one * (selected ? 1.16f : 1f);
            }

            for (int i = 0; i < _hearts.Length; i++)
            {
                Color life = i < _session.Lives ? Rose : new Color32(173, 173, 168, 255);
                if (_hearts[i] != null) _hearts[i].color = life;
                if (_heartLabels[i] != null) _heartLabels[i].color = life;
            }

            _feedback.text = _showHint ? "NVC (nghĩ)\n" + ShipperMapSession.Hint
                : _session.Feedback ?? (_session.Selected == null
                    ? "Chọn một ghim trên bản đồ. Bạn có thể đổi ghim trước khi xác nhận."
                    : "Đang chọn ghim <b>" + _session.Selected + "</b>.\nXác nhận sai sẽ mất một trái tim.");
            _feedback.color = _showHint || _session.Feedback == null ? Teal : Rose;
            _hint.gameObject.SetActive(_session.Lives == 1 && !_session.Solved);
            _hint.GetComponentInChildren<TMP_Text>().text = _showHint ? "Đóng gợi ý" : "Xin gợi ý";
            _confirm.interactable = !_showHint && (_session.CanConfirm || _session.Lives == 0);
            _confirmLabel.text = _session.Lives == 0 ? "Tiếp tục" : "Xác nhận vị trí " + _session.Selected;
        }

        internal static RectTransform Box(Transform parent, string name, float x, float y, float width, float height,
            Vector2? anchor = null)
        {
            var rect = (RectTransform)new GameObject(name, typeof(RectTransform)).transform;
            rect.SetParent(parent, false);
            rect.anchorMin = rect.anchorMax = anchor ?? new Vector2(0, 1);
            rect.pivot = new Vector2(0, 1);
            rect.anchoredPosition = new Vector2(x, -y);
            rect.sizeDelta = new Vector2(width, height);
            return rect;
        }

        internal static Image Fill(RectTransform rect, Color color)
        {
            Image image = rect.gameObject.AddComponent<Image>();
            image.color = color;
            image.raycastTarget = false;
            return image;
        }

        internal static TMP_Text Label(Transform parent, string name, string value, float x, float y, float width, float height,
            float size, Color color, TMP_FontAsset font, bool bold = false, TextAlignmentOptions align = TextAlignmentOptions.MidlineLeft)
        {
            TMP_Text text = Box(parent, name, x, y, width, height).gameObject.AddComponent<TextMeshProUGUI>();
            if (font != null) text.font = font;
            text.text = value;
            text.color = color;
            text.fontSize = size;
            text.fontStyle = bold ? FontStyles.Bold : FontStyles.Normal;
            text.alignment = align;
            text.textWrappingMode = TextWrappingModes.NoWrap;
            text.raycastTarget = false;
            return text;
        }

        internal static Button CreateButton(Transform parent, string value, float x, float y, float width, float height,
            Color background, Color foreground, TMP_FontAsset font, Action action, out TMP_Text text, Vector2? anchor = null)
        {
            RectTransform rect = Box(parent, value, x, y, width, height, anchor);
            Image image = Fill(rect, background);
            image.raycastTarget = true;
            Button button = rect.gameObject.AddComponent<Button>();
            button.targetGraphic = image;
            button.onClick.AddListener(() => action());
            text = Label(rect, "Label", value, 0, 0, width, height, 24, foreground, font, true, TextAlignmentOptions.Center);
            return button;
        }
    }

    public sealed class ShipperLandmarkLabel : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler
    {
        public TMP_Text Tooltip { get; set; }
        public string Text { get; set; }

        public void OnPointerEnter(PointerEventData eventData) => Show();

        public void OnPointerExit(PointerEventData eventData)
        {
            if (Tooltip.text == Text
                && !(eventData is ExtendedPointerEventData pointer && pointer.pointerType == UIPointerType.Touch))
            {
                Tooltip.transform.parent.gameObject.SetActive(false);
            }
        }

        public void OnPointerClick(PointerEventData eventData) => Show();

        private void Show()
        {
            Tooltip.text = Text;
            Tooltip.transform.parent.gameObject.SetActive(true);
        }
    }
}
