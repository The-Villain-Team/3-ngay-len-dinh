using System;
using CongQuaExpress.Systems;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace CongQuaExpress.UI
{
    /// <summary>
    /// Screen of Anh Hưng's clock mini game (DL-517; look PROPOSED, greybox). Built in code on the UI canvas like
    /// <see cref="PhotoMinigameView"/>. Mouse only (New Input System): press on the dial and drag; the hand nearest to the pointer's
    /// angle is grabbed (the hour hand only when the pointer is within the inner part of the dial). Releasing checks the goal; "Bỏ cuộc"
    /// closes the screen without a win.
    /// </summary>
    public sealed class ClockMinigameView : MonoBehaviour, IClockMinigameView
    {
        private const float DialRadius = 260f;
        private const float HourGrabRadius = 0.62f; // fraction of the dial radius

        private RectTransform _root;
        private RectTransform _dial;
        private RectTransform _minuteHand;
        private RectTransform _hourHand;
        private TMP_Text _request;
        private TMP_Text _hint;
        private ClockPuzzle _puzzle;
        private Action<bool> _finished;
        private int _dragging; // 0 none, 1 minute hand, 2 hour hand
        private float _lastAngle;
        private float _closeDelay;
        private bool _won;
        private static Sprite _circle;

        public static ClockMinigameView Create(Transform parent)
        {
            var go = new GameObject("ClockMinigameView", typeof(RectTransform));
            go.layer = parent.gameObject.layer;
            var rect = (RectTransform)go.transform;
            rect.SetParent(parent, false);
            Stretch(rect);
            rect.SetAsLastSibling();
            return go.AddComponent<ClockMinigameView>();
        }

        public void Play(ClockPuzzle puzzle, Action<bool> finished)
        {
            Build();
            _puzzle = puzzle ?? throw new ArgumentNullException(nameof(puzzle));
            _finished = finished;
            _dragging = 0;
            _won = false;
            _closeDelay = 0f;
            transform.SetAsLastSibling();
            _root.gameObject.SetActive(true);
            _request.text = $"Anh Hưng: \"Em chỉnh giúp anh về đúng {ClockPuzzle.Format(puzzle.TargetMinutes)} nhé.\"";
            _hint.text = "Giữ chuột trái lên một kim rồi kéo. Kéo kim phút thì kim giờ chạy theo; kéo kim giờ thì kim phút quay nhanh gấp 12 lần.";
            Refresh();
        }

        public void Stop()
        {
            _puzzle = null;
            _finished = null;
            if (_root != null)
            {
                _root.gameObject.SetActive(false);
            }
        }

        private void Update()
        {
            if (_puzzle == null)
            {
                return;
            }

            if (_won)
            {
                _closeDelay -= Time.unscaledDeltaTime;
                if (_closeDelay <= 0f)
                {
                    Close(true);
                }

                return;
            }

            Mouse mouse = Mouse.current;
            if (mouse == null || !TryPointer(mouse, out float angle, out float distance))
            {
                return;
            }

            if (mouse.leftButton.wasPressedThisFrame && distance <= 1.15f)
            {
                _dragging = PickHand(angle, distance);
                _lastAngle = angle;
            }
            else if (_dragging != 0 && mouse.leftButton.isPressed)
            {
                float delta = ClockPuzzle.DeltaAngle(_lastAngle, angle);
                _lastAngle = angle;
                if (_dragging == 1)
                {
                    _puzzle.TurnMinuteHand(delta);
                }
                else
                {
                    _puzzle.TurnHourHand(delta);
                }
            }
            else if (_dragging != 0 && !mouse.leftButton.isPressed)
            {
                _dragging = 0;
                if (_puzzle.Release())
                {
                    _won = true;
                    _closeDelay = 1.2f;
                    _hint.text = "Chuẩn rồi!";
                }
            }

            Refresh();
        }

        /// <summary>1 = minute hand, 2 = hour hand: the hand whose angle is nearest; the hour hand only inside the inner dial.</summary>
        private int PickHand(float angle, float distance)
        {
            float toMinute = Mathf.Abs(ClockPuzzle.DeltaAngle(_puzzle.MinuteHandAngle, angle));
            float toHour = Mathf.Abs(ClockPuzzle.DeltaAngle(_puzzle.HourHandAngle, angle));
            return distance <= HourGrabRadius && toHour < toMinute ? 2 : 1;
        }

        /// <summary>Pointer angle (degrees clockwise from 12) and distance from the centre in dial radii.</summary>
        private bool TryPointer(Mouse mouse, out float angle, out float distance)
        {
            angle = 0f;
            distance = 0f;
            Canvas canvas = GetComponentInParent<Canvas>();
            Camera eventCamera = canvas == null || canvas.rootCanvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : canvas.rootCanvas.worldCamera;
            if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(_dial, mouse.position.ReadValue(), eventCamera, out Vector2 local))
            {
                return false;
            }

            distance = local.magnitude / DialRadius;
            angle = Mathf.Atan2(local.x, local.y) * Mathf.Rad2Deg;
            if (angle < 0f)
            {
                angle += 360f;
            }

            return true;
        }

        private void Refresh()
        {
            if (_puzzle == null)
            {
                return;
            }

            _minuteHand.localEulerAngles = new Vector3(0f, 0f, -_puzzle.MinuteHandAngle);
            _hourHand.localEulerAngles = new Vector3(0f, 0f, -_puzzle.HourHandAngle);
        }

        private void Close(bool solved)
        {
            Action<bool> finished = _finished;
            Stop();
            finished?.Invoke(solved);
        }

        // ---------- UI construction ----------

        private void Build()
        {
            if (_root != null)
            {
                return;
            }

            Canvas canvas = GetComponentInParent<Canvas>();
            TMP_Text fontSource = canvas != null ? canvas.rootCanvas.GetComponentInChildren<TMP_Text>(true) : null;

            _root = NewRect("Root", transform);
            Stretch(_root);
            AddImage(_root, new Color(0f, 0f, 0f, 0.85f));

            _request = AddText(Place(NewRect("Request", _root), new Vector2(0f, 420f), new Vector2(1500f, 70f)), fontSource, string.Empty, 40f,
                new Color(1f, 0.9f, 0.55f));
            _hint = AddText(Place(NewRect("Hint", _root), new Vector2(0f, -400f), new Vector2(1500f, 90f)), fontSource, string.Empty, 26f, Color.white);
            _hint.textWrappingMode = TextWrappingModes.Normal;

            _dial = Place(NewRect("Dial", _root), new Vector2(0f, 10f), new Vector2(DialRadius * 2f, DialRadius * 2f));
            Image rim = AddImage(_dial, new Color(0.55f, 0.42f, 0.25f));
            rim.sprite = Circle();
            RectTransform face = Place(NewRect("Face", _dial), Vector2.zero, new Vector2(DialRadius * 2f - 28f, DialRadius * 2f - 28f));
            AddImage(face, new Color(0.97f, 0.94f, 0.86f)).sprite = Circle();

            for (int i = 1; i <= 12; i++)
            {
                float a = i * 30f * Mathf.Deg2Rad;
                Vector2 at = new Vector2(Mathf.Sin(a), Mathf.Cos(a)) * (DialRadius - 92f);
                AddText(Place(NewRect("N" + i, _dial), at, new Vector2(70f, 50f)), fontSource, i.ToString(), 36f, new Color(0.2f, 0.16f, 0.12f));
            }

            for (int i = 0; i < 60; i++)
            {
                RectTransform tick = NewRect("Tick", _dial);
                tick.anchorMin = tick.anchorMax = new Vector2(0.5f, 0.5f);
                tick.pivot = new Vector2(0.5f, 0f);
                tick.sizeDelta = new Vector2(i % 5 == 0 ? 6f : 3f, i % 5 == 0 ? 22f : 12f);
                tick.localEulerAngles = new Vector3(0f, 0f, -i * 6f);
                tick.anchoredPosition = Vector2.zero;
                tick.anchoredPosition = (Vector2)(tick.localRotation * Vector2.up) * (DialRadius - 36f - tick.sizeDelta.y);
                AddImage(tick, new Color(0.3f, 0.25f, 0.2f));
            }

            _hourHand = Hand("HourHand", DialRadius * 0.5f, 16f, new Color(0.15f, 0.15f, 0.18f));
            _minuteHand = Hand("MinuteHand", DialRadius * 0.8f, 9f, new Color(0.65f, 0.15f, 0.12f));
            AddImage(Place(NewRect("Pin", _dial), Vector2.zero, new Vector2(28f, 28f)), new Color(0.1f, 0.1f, 0.1f)).sprite = Circle();

            RectTransform giveUp = Place(NewRect("GiveUp", _root), new Vector2(640f, -300f), new Vector2(220f, 64f));
            Image background = AddImage(giveUp, new Color(0.35f, 0.2f, 0.2f));
            Button button = giveUp.gameObject.AddComponent<Button>();
            button.targetGraphic = background;
            button.onClick.AddListener(() =>
            {
                if (_puzzle != null && !_won)
                {
                    Close(false);
                }
            });
            TMP_Text label = AddText(Place(NewRect("Text", giveUp), Vector2.zero, new Vector2(220f, 64f)), fontSource, "Bỏ cuộc", 28f, Color.white);
            label.raycastTarget = false;

            _root.gameObject.SetActive(false);
        }

        private RectTransform Hand(string name, float length, float width, Color color)
        {
            RectTransform hand = NewRect(name, _dial);
            hand.anchorMin = hand.anchorMax = new Vector2(0.5f, 0.5f);
            hand.pivot = new Vector2(0.5f, 0.1f);
            hand.sizeDelta = new Vector2(width, length);
            hand.anchoredPosition = Vector2.zero;
            AddImage(hand, color).raycastTarget = false;
            return hand;
        }

        private static Sprite Circle()
        {
            if (_circle != null)
            {
                return _circle;
            }

            const int size = 128;
            var texture = new Texture2D(size, size, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
            var pixels = new Color32[size * size];
            float r = size / 2f;
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float d = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), new Vector2(r, r));
                    byte alpha = (byte)(Mathf.Clamp01(r - d) * 255f);
                    pixels[y * size + x] = new Color32(255, 255, 255, alpha);
                }
            }

            texture.SetPixels32(pixels);
            texture.Apply();
            _circle = Sprite.Create(texture, new Rect(0f, 0f, size, size), new Vector2(0.5f, 0.5f));
            return _circle;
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

        private static void Stretch(RectTransform rect)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
        }

        private static Image AddImage(RectTransform rect, Color color)
        {
            Image image = rect.gameObject.AddComponent<Image>();
            image.color = color;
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
