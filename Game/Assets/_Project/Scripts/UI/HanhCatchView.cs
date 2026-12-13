using System;
using System.Collections.Generic;
using CongQuaExpress.Systems;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace CongQuaExpress.UI
{
    /// <summary>
    /// Screen of Cô Hạnh's catch game (DL-609; greybox look PROPOSED). Built in code on the UI canvas like <see cref="PhoneGameView"/>:
    /// a panel with <see cref="HanhCatchGame"/> drawn in it, the bag following the mouse x (New Input System). Her things are coloured
    /// shapes with a short label; litter is grey / brown with a red X mark so it reads as "do not catch". A short countdown first, a
    /// banner on each jolt and at the end; "Bỏ cuộc" ends it as a loss.
    /// </summary>
    public sealed class HanhCatchView : MonoBehaviour, IHanhCatchView
    {
        private const float Scale = 70f; // canvas units per field unit (16 x 9 field = 1120 x 630)
        private const float CountdownSeconds = 2f;
        private const float EndBannerSeconds = 1.6f;
        private const float FlashSeconds = 0.6f;

        private RectTransform _root;
        private RectTransform _field;
        private RectTransform _itemLayer;
        private RectTransform _bag;
        private Image[] _hearts;
        private TMP_Text _time;
        private TMP_Text _count;
        private TMP_Text _banner;
        private TMP_Text _flash;
        private TMP_FontAsset _font;
        private readonly Dictionary<HanhCatchItem, RectTransform> _drawn = new Dictionary<HanhCatchItem, RectTransform>();
        private HanhCatchGame _game;
        private Action<bool> _finished;
        private float _countdown;
        private float _endDelay;
        private float _bannerLeft;
        private float _flashLeft;
        private static Sprite _circle;

        public static HanhCatchView Create(Transform parent)
        {
            var go = new GameObject("HanhCatchView", typeof(RectTransform));
            go.layer = parent.gameObject.layer;
            var rect = (RectTransform)go.transform;
            rect.SetParent(parent, false);
            Stretch(rect);
            rect.SetAsLastSibling();
            return go.AddComponent<HanhCatchView>();
        }

        public void Play(HanhCatchGame game, Action<bool> finished)
        {
            Build();
            Unhook();
            ClearItems();
            _game = game ?? throw new ArgumentNullException(nameof(game));
            _finished = finished;
            _game.ItemCaught += OnCaught;
            _game.Jolted += OnJolted;
            _countdown = CountdownSeconds;
            _endDelay = 0f;
            _bannerLeft = 0f;
            _flashLeft = 0f;
            _flash.gameObject.SetActive(false);
            transform.SetAsLastSibling();
            _root.gameObject.SetActive(true);
            _banner.gameObject.SetActive(true);
            Refresh();
        }

        public void Stop()
        {
            Unhook();
            _game = null;
            _finished = null;
            ClearItems();
            if (_root != null)
            {
                _root.gameObject.SetActive(false);
            }
        }

        private void OnDestroy() => Unhook();

        private void Unhook()
        {
            if (_game != null)
            {
                _game.ItemCaught -= OnCaught;
                _game.Jolted -= OnJolted;
            }
        }

        private void OnCaught(HanhCatchItem item)
        {
            if (item.IsHers)
            {
                return;
            }

            _flash.text = item.Kind == HanhCatchKind.Rat ? "Cô Hạnh: ÁAAA! CHUỘT!!!"
                : item.Kind == HanhCatchKind.Slipper ? "Dép của ai thế này..." : "Ơ, rác mà!";
            _flash.gameObject.SetActive(true);
            _flashLeft = FlashSeconds;
        }

        private void OnJolted() => ShowBanner("Tàu giật!", new Color(1f, 0.55f, 0.4f), 0.7f);

        private void ShowBanner(string text, Color color, float seconds)
        {
            _banner.gameObject.SetActive(true);
            _banner.text = text;
            _banner.color = color;
            _bannerLeft = seconds;
        }

        private void Update()
        {
            if (_game == null)
            {
                return;
            }

            float dt = Mathf.Min(Time.unscaledDeltaTime, 0.05f);
            if (_countdown > 0f)
            {
                _countdown -= dt;
                _banner.text = _countdown > 0.5f ? $"Sẵn sàng... {Mathf.CeilToInt(_countdown - 0.4f)}" : "Hứng nào!";
                _banner.color = Color.white;
                if (_countdown <= 0f)
                {
                    _banner.gameObject.SetActive(false);
                }

                Refresh();
                return;
            }

            if (_endDelay > 0f)
            {
                _endDelay -= dt;
                if (_endDelay <= 0f)
                {
                    Close(_game.Won);
                }

                return;
            }

            if (_bannerLeft > 0f)
            {
                _bannerLeft -= dt;
                if (_bannerLeft <= 0f)
                {
                    _banner.gameObject.SetActive(false);
                }
            }

            if (_flashLeft > 0f)
            {
                _flashLeft -= dt;
                if (_flashLeft <= 0f)
                {
                    _flash.gameObject.SetActive(false);
                }
            }

            _game.Tick(dt, ReadPointerX(_game.BagX));
            Refresh();
            if (_game.IsOver)
            {
                _banner.gameObject.SetActive(true);
                _banner.text = _game.Won ? "Hứng gọn hết rồi!" : _game.LoseReason;
                _banner.color = _game.Won ? new Color(0.5f, 1f, 0.55f) : new Color(1f, 0.45f, 0.4f);
                _endDelay = EndBannerSeconds;
            }
        }

        private float ReadPointerX(float fallback)
        {
            Mouse mouse = Mouse.current;
            if (mouse == null)
            {
                return fallback;
            }

            Canvas canvas = GetComponentInParent<Canvas>();
            Camera eventCamera = canvas == null || canvas.rootCanvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : canvas.rootCanvas.worldCamera;
            return RectTransformUtility.ScreenPointToLocalPointInRectangle(_field, mouse.position.ReadValue(), eventCamera, out Vector2 local)
                ? local.x / Scale // _field's pivot is its bottom-left corner
                : fallback;
        }

        private void Refresh()
        {
            if (_game == null)
            {
                return;
            }

            _bag.anchoredPosition = new Vector2(_game.BagX * Scale, HanhCatchGame.BagY * Scale);
            for (int i = 0; i < _hearts.Length; i++)
            {
                _hearts[i].color = i < _game.Hearts ? new Color(1f, 0.3f, 0.35f) : new Color(1f, 1f, 1f, 0.15f);
            }

            _time.text = $"{Mathf.CeilToInt(_game.TimeLeft)}s";
            _count.text = $"Đồ của cô: {_game.Caught}/{HanhCatchGame.CatchToWin}";
            _count.color = _game.Caught >= HanhCatchGame.CatchToWin ? new Color(0.5f, 1f, 0.55f) : Color.white;
            DrawItems();
        }

        private void DrawItems()
        {
            var alive = new HashSet<HanhCatchItem>(_game.Falling);
            var gone = new List<HanhCatchItem>();
            foreach (KeyValuePair<HanhCatchItem, RectTransform> pair in _drawn)
            {
                if (!alive.Contains(pair.Key))
                {
                    gone.Add(pair.Key);
                }
            }

            foreach (HanhCatchItem item in gone)
            {
                Destroy(_drawn[item].gameObject);
                _drawn.Remove(item);
            }

            foreach (HanhCatchItem item in _game.Falling)
            {
                if (!_drawn.TryGetValue(item, out RectTransform rect))
                {
                    rect = NewItem(item.Kind);
                    _drawn[item] = rect;
                }

                rect.anchoredPosition = item.Position * Scale;
            }
        }

        /// <summary>Greybox look per kind: size, colour, round or not, label; litter gets a red X.</summary>
        private RectTransform NewItem(HanhCatchKind kind)
        {
            Vector2 size;
            Color color;
            bool round;
            string label;
            switch (kind)
            {
                case HanhCatchKind.RiceBox:
                    size = new Vector2(64f, 46f); color = new Color(0.97f, 0.95f, 0.86f); round = false; label = "Cơm";
                    break;
                case HanhCatchKind.Fruit:
                    size = new Vector2(52f, 52f); color = new Color(1f, 0.55f, 0.15f); round = true; label = "Cam";
                    break;
                case HanhCatchKind.WaterBottle:
                    size = new Vector2(30f, 66f); color = new Color(0.45f, 0.75f, 1f); round = false; label = "Nước";
                    break;
                case HanhCatchKind.BananaPeel:
                    size = new Vector2(58f, 30f); color = new Color(0.55f, 0.45f, 0.15f); round = false; label = "Vỏ chuối";
                    break;
                case HanhCatchKind.EmptyCan:
                    size = new Vector2(34f, 50f); color = new Color(0.55f, 0.57f, 0.6f); round = false; label = "Lon rỗng";
                    break;
                case HanhCatchKind.Rat:
                    size = new Vector2(56f, 34f); color = new Color(0.5f, 0.47f, 0.45f); round = true; label = "Chuột!";
                    break;
                default:
                    size = new Vector2(66f, 26f); color = new Color(0.35f, 0.3f, 0.45f); round = false; label = "Dép";
                    break;
            }

            RectTransform rect = NewRect(kind.ToString(), _itemLayer);
            rect.anchorMin = rect.anchorMax = Vector2.zero;
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.sizeDelta = size;
            Image image = AddImage(rect, color);
            image.raycastTarget = false;
            if (round)
            {
                image.sprite = Circle();
            }

            bool hers = HanhCatchGame.IsHers(kind);
            TMP_Text text = AddText(Place(NewRect("Label", rect), new Vector2(0f, -size.y / 2f - 16f), new Vector2(160f, 28f)), label, 20f,
                hers ? Color.white : new Color(1f, 0.6f, 0.55f));
            text.fontStyle = FontStyles.Bold;
            if (!hers)
            {
                foreach (float angle in new[] { 45f, -45f })
                {
                    RectTransform bar = Place(NewRect("X", rect), Vector2.zero, new Vector2(Mathf.Max(size.x, size.y) * 0.9f, 6f));
                    bar.localEulerAngles = new Vector3(0f, 0f, angle);
                    AddImage(bar, new Color(0.95f, 0.2f, 0.2f, 0.85f)).raycastTarget = false;
                }
            }

            return rect;
        }

        private void ClearItems()
        {
            foreach (RectTransform rect in _drawn.Values)
            {
                if (rect != null)
                {
                    Destroy(rect.gameObject);
                }
            }

            _drawn.Clear();
        }

        private void Close(bool won)
        {
            Action<bool> finished = _finished;
            Stop();
            finished?.Invoke(won);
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
            _font = fontSource != null ? fontSource.font : null;
            Vector2 size = new Vector2(HanhCatchGame.FieldWidth, HanhCatchGame.FieldHeight) * Scale;

            _root = NewRect("Root", transform);
            Stretch(_root);
            AddImage(_root, new Color(0f, 0f, 0f, 0.85f));

            RectTransform frame = Place(NewRect("Frame", _root), Vector2.zero, size + new Vector2(24f, 24f));
            AddImage(frame, new Color(0.18f, 0.18f, 0.2f));

            _field = NewRect("Field", frame);
            _field.anchorMin = _field.anchorMax = new Vector2(0.5f, 0.5f);
            _field.pivot = Vector2.zero;
            _field.sizeDelta = size;
            _field.anchoredPosition = -size / 2f;
            AddImage(_field, new Color(0.84f, 0.86f, 0.9f));
            _field.gameObject.AddComponent<RectMask2D>();

            RectTransform floor = NewRect("Floor", _field);
            floor.anchorMin = Vector2.zero;
            floor.anchorMax = new Vector2(1f, 0f);
            floor.pivot = new Vector2(0.5f, 0f);
            floor.sizeDelta = new Vector2(0f, 0.5f * Scale);
            floor.anchoredPosition = Vector2.zero;
            AddImage(floor, new Color(0.6f, 0.62f, 0.66f));

            _itemLayer = NewRect("Items", _field);
            Stretch(_itemLayer);
            _itemLayer.pivot = Vector2.zero;

            // The bag: pivot at its mouth (top centre), body below it.
            _bag = NewRect("Bag", _field);
            _bag.anchorMin = _bag.anchorMax = Vector2.zero;
            _bag.pivot = new Vector2(0.5f, 1f);
            _bag.sizeDelta = new Vector2(HanhCatchGame.BagHalfWidth * 2f * Scale, 0.75f * Scale);
            AddImage(_bag, new Color(0.25f, 0.45f, 0.75f)).raycastTarget = false;
            RectTransform rim = Place(NewRect("Rim", _bag), Vector2.zero, new Vector2(HanhCatchGame.BagHalfWidth * 2f * Scale + 12f, 10f));
            rim.anchorMin = rim.anchorMax = new Vector2(0.5f, 1f);
            AddImage(rim, new Color(0.15f, 0.3f, 0.55f)).raycastTarget = false;
            AddText(Place(NewRect("Label", _bag), new Vector2(0f, 0f), new Vector2(200f, 40f)), "Túi của cô", 22f, Color.white);

            _hearts = new Image[HanhCatchGame.StartHearts];
            for (int i = 0; i < _hearts.Length; i++)
            {
                RectTransform heart = Place(NewRect("Heart" + i, _root), new Vector2(-540f + i * 46f, 400f), new Vector2(36f, 36f));
                _hearts[i] = AddImage(heart, Color.white);
                _hearts[i].sprite = Circle();
            }

            AddText(Place(NewRect("Title", _root), new Vector2(0f, 440f), new Vector2(1200f, 50f)), "Hứng đồ giúp cô Hạnh", 38f,
                new Color(1f, 0.9f, 0.55f)).fontStyle = FontStyles.Bold;
            _count = AddText(Place(NewRect("Count", _root), new Vector2(0f, 392f), new Vector2(600f, 50f)), string.Empty, 32f, Color.white);
            _time = AddText(Place(NewRect("Time", _root), new Vector2(500f, 400f), new Vector2(200f, 60f)), string.Empty, 40f, Color.white);
            _banner = AddText(Place(NewRect("Banner", _root), new Vector2(0f, 60f), new Vector2(1200f, 120f)), string.Empty, 64f, Color.white);
            _banner.fontStyle = FontStyles.Bold;
            _flash = AddText(Place(NewRect("Flash", _root), new Vector2(0f, -120f), new Vector2(900f, 60f)), string.Empty, 40f,
                new Color(1f, 0.55f, 0.5f));
            _flash.fontStyle = FontStyles.Bold;
            AddText(Place(NewRect("Hint", _root), new Vector2(0f, -400f), new Vector2(1500f, 60f)),
                "Hứng đồ của cô  •  Né rác, dép, chuột", 26f, Color.white); // user 2026-12-13: keep it short

            RectTransform giveUp = Place(NewRect("GiveUp", _root), new Vector2(760f, -400f), new Vector2(200f, 60f));
            Image background = AddImage(giveUp, new Color(0.35f, 0.2f, 0.2f));
            Button button = giveUp.gameObject.AddComponent<Button>();
            button.targetGraphic = background;
            button.onClick.AddListener(() =>
            {
                if (_game != null && !_game.IsOver && _endDelay <= 0f)
                {
                    _game.GiveUp();
                }
            });
            AddText(Place(NewRect("Text", giveUp), Vector2.zero, new Vector2(200f, 60f)), "Bỏ cuộc", 28f, Color.white);

            _root.gameObject.SetActive(false);
        }

        private static Sprite Circle()
        {
            if (_circle != null)
            {
                return _circle;
            }

            const int size = 64;
            var texture = new Texture2D(size, size, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
            var pixels = new Color32[size * size];
            float r = size / 2f;
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float d = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), new Vector2(r, r));
                    pixels[y * size + x] = new Color32(255, 255, 255, (byte)(Mathf.Clamp01(r - d) * 255f));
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

        private TMP_Text AddText(RectTransform rect, string text, float size, Color color)
        {
            TextMeshProUGUI label = rect.gameObject.AddComponent<TextMeshProUGUI>();
            if (_font != null)
            {
                label.font = _font;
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
