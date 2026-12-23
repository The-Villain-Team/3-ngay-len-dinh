using System;
using System.Collections.Generic;
using CongQuaExpress.Systems;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace CongQuaExpress.UI
{
    public sealed class ShipperMapView : MonoBehaviour, IShipperMapView
    {
        private static readonly Color Ink = new Color32(36, 43, 76, 255);
        private static readonly Color Paper = MinigameFrame.Cream;
        private static readonly Color Navy = MinigameFrame.Navy;
        private static readonly Color Amber = MinigameFrame.Amber;
        private static readonly Color White = new Color32(255, 252, 242, 255);
        private static readonly Color Rose = new Color32(167, 55, 59, 255);

        private static readonly string[] Messages =
        {
            "Qua <b>Chợ Hoa Sứ</b>, em gặp rào chắn giữa <b>Trúc</b> và <b>Cau</b>.",
            "Em quay đầu, qua một ngã tư rồi <b>rẽ trái</b> ở ngã tư kế.",
            "Em <b>quẹo trái</b> vào đường đầu tiên song song với <b>Hoa Sứ</b>.",
            "Em tấp lề <b>giữa đoạn</b>, còn cách ngã tư phía trước một khúc.",
            "Nhìn thẳng phía trước, qua thêm một ngã tư là tới <b>nhà thuốc</b>.",
        };

        private readonly Dictionary<string, Image> _pins = new Dictionary<string, Image>();
        private readonly Image[] _hearts = new Image[ShipperMapSession.MaxLives];
        private readonly TMP_Text[] _heartLabels = new TMP_Text[ShipperMapSession.MaxLives];
        private ShipperMapSession _session;
        private TMP_Text _feedback;
        private TMP_Text _confirmLabel;
        private Button _confirm;
        private Button _hint;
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
            dim.color = new Color(0.082f, 0.094f, 0.22f, 0.86f);
            RectTransform layout = Box(root, "Shipper map and phone", -762, -403, 1524, 806, new Vector2(0.5f, 0.5f));
            BuildMap(layout, font, 0, 0, OnPin, _pins);

            RectTransform phone = Box(layout, "Phone", 978, 0, 546, 806);
            Round(Fill(phone, Ink), 46);
            Round(Fill(Box(phone, "Rim", 5, 5, 536, 796), new Color32(99, 104, 151, 255)), 42);
            Round(Fill(Box(phone, "Bezel", 8, 8, 530, 790), Ink), 40);
            RectTransform screen = Box(phone, "Screen", 15, 15, 516, 776);
            Round(Fill(screen, Paper), 34);
            Round(Fill(Box(screen, "Header", 0, 0, 516, 96), Navy), 32);
            Fill(Box(screen, "Header base", 0, 50, 516, 46), Navy);
            Round(Fill(Box(screen, "Speaker", 208, 8, 100, 8), Ink), 4);
            Round(Fill(Box(screen, "Avatar", 20, 28, 50, 50), Amber), 25);
            Label(screen, "Initial", "S", 20, 28, 50, 50, 28, Ink, font, true, TextAlignmentOptions.Center);
            Label(screen, "Contact", "Shipper", 85, 27, 152, 50, 28, White, font, true);
            var exit = CreateButton(screen, "Ra ngoài", 369, 30, 127, 44, Paper, Ink, font,
                () => _finish?.Invoke(), out TMP_Text exitText);
            exitText.fontSize = 21;
            Round((Image)exit.targetGraphic, 22);

            for (int i = 0; i < _hearts.Length; i++)
            {
                float x = 225 + i * 34;
                if (heart != null)
                {
                    _hearts[i] = Fill(Box(screen, "Life", x, 40, 28, 25), Color.white);
                    _hearts[i].sprite = heart;
                    _hearts[i].preserveAspect = true;
                }
                else
                {
                    _heartLabels[i] = Label(screen, "Life", "♥", x, 34, 30, 34, 27, Amber, font);
                }
            }

            for (int i = 0; i < Messages.Length; i++)
            {
                float top = 111 + i * 84;
                Round(Fill(Box(screen, "Outline", 36, top, 461, 75), Ink), 19);
                Round(Fill(Box(screen, "Bubble", 39, top + 3, 455, 67), White), 16);
                Round(Fill(Box(screen, "Step", 14, top + 17, 41, 41), Navy), 20);
                Label(screen, "Number", (i + 1).ToString(), 14, top + 17, 41, 41, 20, White, font, true, TextAlignmentOptions.Center);
                TMP_Text message = Label(screen, "Message", Messages[i], 66, top + 3, 416, 66, 21, Ink, font);
                Wrap(message, 21);
            }

            _hint = CreateButton(screen, "Xin gợi ý", 330, 545, 166, 40, Navy, White, font, ToggleHint, out TMP_Text hintText);
            hintText.fontSize = 21;
            Round((Image)_hint.targetGraphic, 20);
            Fill(Box(screen, "Divider", 23, 535, 470, 2), new Color32(211, 191, 182, 255));
            _feedback = Label(screen, "Feedback", "", 25, 545, 466, 119, 23, Navy, font, false, TextAlignmentOptions.Center);
            Wrap(_feedback, 23);
            _confirm = CreateButton(screen, "Xác nhận vị trí", 22, 677, 472, 64, Amber, Ink, font, Confirm, out _confirmLabel);
            Round((Image)_confirm.targetGraphic, 32);
            Round(Fill(Box(screen, "Home", 189, 757, 138, 5), Ink), 2);
        }

        private static void Wrap(TMP_Text text, float size)
        {
            text.textWrappingMode = TextWrappingModes.Normal;
            text.enableAutoSizing = true;
            text.fontSizeMin = 17;
            text.fontSizeMax = size;
        }

        private static void Round(Image image, float radius)
        {
            image.sprite = PhotoMinigameView.RoundedSprite();
            image.type = Image.Type.Sliced;
            image.pixelsPerUnitMultiplier = 40f / radius;
        }

        public static RectTransform BuildDialogueMap(Transform parent, TMP_FontAsset font, bool delivered)
        {
            RectTransform holder = Box(parent, "Vị trí shipper", -285, -420, 570, 484, new Vector2(0.5f, 0.5f));
            RectTransform map = BuildMap(holder, font, 0, 0, null, null, delivered);
            map.localScale = Vector3.one * 0.60f;
            return holder;
        }

        private static RectTransform BuildMap(Transform parent, TMP_FontAsset font, float x, float y,
            Action<string> select, Dictionary<string, Image> pins, bool delivered = false)
        {
            RectTransform map = Box(parent, "Bản đồ", x, y, 950, 806);
            Round(Fill(map, Ink), 30);
            Round(Fill(Box(map, "Frame", 5, 5, 940, 796), Navy), 26);
            Label(map, "Title", delivered ? "Đã gặp shipper ở C4" : select == null ? "Vị trí shipper" : "Shipper đang đợi ở đâu?",
                30, 10, 720, 58, 32, Paper, font, true);

            // The painted street centres are at quarter widths and y = 276, 548, 819 on the 1086px source.
            var art = Box(map, "Khu phố", 17, 99, 916, 690).gameObject.AddComponent<RawImage>();
            art.texture = Resources.Load<Texture2D>("ShipperNeighborhood");
            art.raycastTarget = false;
            float[] crossX = { 246, 475, 704 };
            float[] roadY = { 275, 447, 619 };
            string[] verticalNames = { "Bàng", "Trúc", "Cau" };
            string[] rowNames = { "Hoa Sứ", "Mộc Lan", "Ngọc Lan" };
            for (int i = 0; i < crossX.Length; i++)
            {
                Sign(map, font, verticalNames[i], crossX[i], 94, 115, Amber, Ink);
                Sign(map, font, rowNames[i], 74, roadY[i], 120, Amber, Ink);
            }

            Caption(map, font, "Chợ Hoa Sứ", 125, 242);
            Caption(map, font, "Trạm xe buýt", 825, 242);
            Caption(map, font, "Tiệm tạp hóa", 590, 414);
            Caption(map, font, "Công viên", 825, 414);
            Caption(map, font, "Cổng trường", 360, 586);
            Caption(map, font, "Tiệm bánh mì", 590, 586);
            Caption(map, font, "Nhà thuốc", 825, 586);
            Caption(map, font, "Quán cà phê", 590, 769);

            float[] outerX = { 180, crossX[0], crossX[1], 566, crossX[2], 825 };
            float[] middleX = { crossX[0], 360, crossX[1], 590, crossX[2], 825 };
            for (int i = 0; i < outerX.Length; i++)
            {
                Pin(map, "A" + (i + 1), outerX[i], roadY[0], font, select, pins);
                Pin(map, "C" + (i + 1), middleX[i], roadY[1], font, select, pins, delivered);
                Pin(map, "D" + (i + 1), outerX[i], roadY[2], font, select, pins);
            }

            Pin(map, "B1", crossX[1], 361, font, select, pins);
            Pin(map, "B2", crossX[2], 361, font, select, pins);
            Round(Fill(Box(map, "Barrier", 623, 249, 26, 52), Rose), 5);
            for (int i = 0; i < 4; i++)
            {
                Stroke(map, 627, 261 + i * 11, 645, 253 + i * 11, White);
            }
            return map;
        }

        private static void Caption(Transform map, TMP_FontAsset font, string text, float x, float y)
        {
            RectTransform caption = Box(map, text, x - 75, y - 13, 150, 26);
            Round(Fill(caption, White), 13);
            Label(caption, "Name", text, 0, 0, 150, 26, 18, Ink, font, true, TextAlignmentOptions.Center);
        }

        private static void Sign(Transform map, TMP_FontAsset font, string text, float x, float y, float width, Color fill, Color ink)
        {
            RectTransform sign = Box(map, text, x - width / 2, y - 17, width, 36);
            Round(Fill(sign, Ink), 13);
            Round(Fill(Box(sign, "Face", 2, 2, width - 4, 30), fill), 11);
            Label(sign, "Name", text, 0, 0, width, 33, fill == Amber ? 21 : 19, ink, font, true, TextAlignmentOptions.Center);
        }

        private static void Pin(Transform parent, string id, float x, float y, TMP_FontAsset font,
            Action<string> select, Dictionary<string, Image> pins, bool delivered = false)
        {
            Round(Fill(Box(parent, "Pin border", x - 28, y - 21, 56, 42), White), 20);
            if (select == null)
            {
                bool selected = id == ShipperMapSession.Answer;
                bool confirmed = selected && delivered;
                RectTransform pin = Box(parent, id, x - 25, y - 18, 50, 36);
                Round(Fill(pin, selected ? Amber : Ink), 15);
                Label(pin, "Pin", id, 0, 0, confirmed ? 33 : 50, 36, 18, selected ? Ink : White, font, true, TextAlignmentOptions.Center);
                if (confirmed)
                {
                    Stroke(pin, 33, 19, 37, 23, Ink);
                    Stroke(pin, 37, 23, 45, 14, Ink);
                }
                return;
            }

            Button button = CreateButton(parent, id, x - 25, y - 18, 50, 36, Ink, White, font,
                () => select(id), out TMP_Text label);
            label.fontSize = 20;
            var image = (Image)button.targetGraphic;
            Round(image, 18);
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

        private void OnPin(string pin)
        {
            _session.Select(pin);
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
                pin.Value.transform.localScale = Vector3.one * (selected ? 1.23f : 1f);
            }

            for (int i = 0; i < _hearts.Length; i++)
            {
                Color life = i < _session.Lives ? new Color32(255, 125, 124, 255) : new Color32(134, 137, 167, 255);
                if (_hearts[i] != null) _hearts[i].color = life;
                if (_heartLabels[i] != null) _heartLabels[i].color = life;
            }

            bool hintAvailable = _session.Lives == 1 && !_session.Solved;
            _feedback.rectTransform.anchoredPosition = new Vector2(25, hintAvailable ? -588 : -545);
            _feedback.rectTransform.sizeDelta = new Vector2(466, hintAvailable ? 82 : 119);
            _feedback.text = _showHint ? ShipperMapSession.Hint
                : _session.Feedback ?? (_session.Selected == null
                    ? "Chọn ghim trên bản đồ rồi xác nhận.\nChọn sai sẽ mất một tim."
                    : "Đang chọn <b>" + _session.Selected + "</b>.\nXác nhận sai sẽ mất một trái tim.");
            _feedback.color = _showHint || _session.Feedback == null ? Navy : Rose;
            _hint.gameObject.SetActive(hintAvailable);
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

}
