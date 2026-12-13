using CongQuaExpress.Systems;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace CongQuaExpress.UI
{
    /// <summary>
    /// HUD of Mướp's red light / green light chase (user 2026-12-14; greybox look PROPOSED). Built in code on the UI canvas: a card at
    /// the top centre with a big lamp (green = walk, amber = the cat is turning, red = freeze), a short instruction, three hearts and a
    /// flash when the cat sees a move; a banner at the end. Nothing here takes raycasts: the player keeps walking and clicking the world.
    /// </summary>
    public sealed class CatChaseHudView : MonoBehaviour, ICatChaseView
    {
        private static readonly Color GreenLamp = new Color(0.3f, 0.85f, 0.4f);
        private static readonly Color AmberLamp = new Color(1f, 0.72f, 0.2f);
        private static readonly Color RedLamp = new Color(0.95f, 0.25f, 0.25f);
        private static readonly Color HeartOn = new Color(0.95f, 0.3f, 0.38f);
        private static readonly Color HeartOff = new Color(1f, 1f, 1f, 0.18f);
        private const float FlashSeconds = 1.1f;

        private RectTransform _root;
        private Image _lamp;
        private Image _lampGlow;
        private TMP_Text _title;
        private TMP_Text _hint;
        private Image[] _hearts;
        private TMP_Text _flash;
        private TMP_Text _banner;
        private TMP_FontAsset _font;
        private CatRedLightGame _game;
        private float _flashLeft;
        private static Sprite _circle;

        public static CatChaseHudView Create(Transform parent)
        {
            var go = new GameObject("CatChaseHud", typeof(RectTransform));
            go.layer = parent.gameObject.layer;
            var rect = (RectTransform)go.transform;
            rect.SetParent(parent, false);
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = rect.offsetMax = Vector2.zero;
            return go.AddComponent<CatChaseHudView>();
        }

        public void Show(CatRedLightGame game)
        {
            Build();
            Unhook();
            _game = game;
            if (_game != null)
            {
                _game.Spotted += OnSpotted;
            }

            _flashLeft = 0f;
            _flash.gameObject.SetActive(false);
            _banner.gameObject.SetActive(false);
            transform.SetAsLastSibling();
            _root.gameObject.SetActive(true);
            Refresh();
        }

        public void ShowResult(bool won)
        {
            if (_root == null)
            {
                return;
            }

            _banner.gameObject.SetActive(true);
            _banner.text = won ? "Bắt được Mướp rồi!" : "Mướp chạy mất rồi...";
            _banner.color = won ? new Color(0.6f, 1f, 0.65f) : new Color(1f, 0.6f, 0.55f);
            _flash.gameObject.SetActive(false);
        }

        public void Hide()
        {
            Unhook();
            _game = null;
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
                _game.Spotted -= OnSpotted;
            }
        }

        private void OnSpotted()
        {
            _flash.text = _game != null && _game.Hearts > 0 ? "Mướp thấy rồi! Mất 1 tim" : "Mướp thấy rồi!";
            _flash.gameObject.SetActive(true);
            _flashLeft = FlashSeconds;
        }

        private void Update()
        {
            if (_game == null || _root == null || !_root.gameObject.activeSelf)
            {
                return;
            }

            if (_flashLeft > 0f)
            {
                _flashLeft -= Time.unscaledDeltaTime;
                if (_flashLeft <= 0f)
                {
                    _flash.gameObject.SetActive(false);
                }
            }

            Refresh();
        }

        private void Refresh()
        {
            if (_game == null)
            {
                return;
            }

            Color lamp;
            switch (_game.Phase)
            {
                case CatLight.Green:
                    lamp = GreenLamp;
                    _title.text = "ĐÈN XANH";
                    _hint.text = "Mướp quay đi rồi: bước tới!";
                    break;
                case CatLight.Turning:
                    lamp = AmberLamp;
                    _title.text = "SẮP QUAY LẠI!";
                    _hint.text = "Dừng lại ngay!";
                    break;
                case CatLight.Red:
                    lamp = RedLamp;
                    _title.text = "ĐÈN ĐỎ";
                    _hint.text = "Đứng im như tượng!";
                    break;
                default:
                    lamp = RedLamp;
                    _title.text = "MƯỚP CHẠY!";
                    _hint.text = "Nó chạy ra xa hơn rồi...";
                    break;
            }

            _lamp.color = lamp;
            float pulse = _game.Phase == CatLight.Turning ? 0.5f + 0.5f * Mathf.Sin(Time.unscaledTime * 20f) : 0.35f;
            _lampGlow.color = new Color(lamp.r, lamp.g, lamp.b, 0.25f + 0.3f * pulse);
            _title.color = lamp;
            for (int i = 0; i < _hearts.Length; i++)
            {
                _hearts[i].color = i < _game.Hearts ? HeartOn : HeartOff;
            }
        }

        private void Build()
        {
            if (_root != null)
            {
                return;
            }

            Canvas canvas = GetComponentInParent<Canvas>();
            TMP_Text fontSource = canvas != null ? canvas.rootCanvas.GetComponentInChildren<TMP_Text>(true) : null;
            _font = fontSource != null ? fontSource.font : null;

            _root = NewRect("Root", transform);
            _root.anchorMin = _root.anchorMax = new Vector2(0.5f, 1f);
            _root.pivot = new Vector2(0.5f, 1f);
            _root.sizeDelta = new Vector2(460f, 128f);
            _root.anchoredPosition = new Vector2(0f, -24f);
            AddImage(_root, new Color(0.08f, 0.09f, 0.14f, 0.78f), null);

            _lampGlow = AddImage(Place(NewRect("LampGlow", _root), new Vector2(0f, 0.5f), new Vector2(68f, 0f), new Vector2(112f, 112f)),
                Color.white, Circle());
            _lamp = AddImage(Place(NewRect("Lamp", _root), new Vector2(0f, 0.5f), new Vector2(68f, 0f), new Vector2(80f, 80f)),
                GreenLamp, Circle());

            _title = AddText(Place(NewRect("Title", _root), new Vector2(0f, 0.5f), new Vector2(290f, 30f), new Vector2(300f, 44f)), 34f,
                TextAlignmentOptions.Left, FontStyles.Bold);
            _hint = AddText(Place(NewRect("Hint", _root), new Vector2(0f, 0.5f), new Vector2(290f, -6f), new Vector2(300f, 30f)), 21f,
                TextAlignmentOptions.Left, FontStyles.Normal);
            _hint.color = new Color(1f, 1f, 1f, 0.9f);

            _hearts = new Image[CatRedLightGame.StartHearts];
            for (int i = 0; i < _hearts.Length; i++)
            {
                _hearts[i] = AddImage(Place(NewRect("Heart" + i, _root), new Vector2(0f, 0.5f), new Vector2(156f + i * 34f, -42f),
                    new Vector2(24f, 24f)), HeartOn, Circle());
            }

            TMP_Text keys = AddText(Place(NewRect("Keys", _root), new Vector2(0f, 0.5f), new Vector2(340f, -42f), new Vector2(200f, 26f)),
                16f, TextAlignmentOptions.Right, FontStyles.Normal);
            keys.text = "A / D: đi";
            keys.color = new Color(1f, 1f, 1f, 0.55f);

            _flash = AddText(Place(NewRect("Flash", _root), new Vector2(0.5f, 0f), new Vector2(0f, -26f), new Vector2(520f, 40f)), 28f,
                TextAlignmentOptions.Center, FontStyles.Bold);
            _flash.color = new Color(1f, 0.55f, 0.5f);

            _banner = AddText(Place(NewRect("Banner", _root), new Vector2(0.5f, 0f), new Vector2(0f, -70f), new Vector2(700f, 60f)), 44f,
                TextAlignmentOptions.Center, FontStyles.Bold);
            _root.gameObject.SetActive(false);
        }

        private static RectTransform NewRect(string name, Transform parent)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.layer = parent.gameObject.layer;
            var rect = (RectTransform)go.transform;
            rect.SetParent(parent, false);
            return rect;
        }

        private static RectTransform Place(RectTransform rect, Vector2 anchor, Vector2 position, Vector2 size)
        {
            rect.anchorMin = rect.anchorMax = anchor;
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = position;
            rect.sizeDelta = size;
            return rect;
        }

        private static Image AddImage(RectTransform rect, Color color, Sprite sprite)
        {
            Image image = rect.gameObject.AddComponent<Image>();
            image.sprite = sprite;
            image.color = color;
            image.raycastTarget = false;
            return image;
        }

        private TMP_Text AddText(RectTransform rect, float size, TextAlignmentOptions alignment, FontStyles style)
        {
            TextMeshProUGUI text = rect.gameObject.AddComponent<TextMeshProUGUI>();
            if (_font != null)
            {
                text.font = _font;
            }

            text.fontSize = size;
            text.alignment = alignment;
            text.fontStyle = style;
            text.color = Color.white;
            text.raycastTarget = false;
            text.textWrappingMode = TextWrappingModes.NoWrap;
            return text;
        }

        private static Sprite Circle()
        {
            if (_circle != null)
            {
                return _circle;
            }

            const int size = 64;
            var texture = new Texture2D(size, size, TextureFormat.RGBA32, false) { name = "CatChaseCircle", wrapMode = TextureWrapMode.Clamp };
            float r = size / 2f;
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float d = Mathf.Sqrt((x + 0.5f - r) * (x + 0.5f - r) + (y + 0.5f - r) * (y + 0.5f - r));
                    texture.SetPixel(x, y, new Color(1f, 1f, 1f, Mathf.Clamp01(r - d)));
                }
            }

            texture.Apply();
            _circle = Sprite.Create(texture, new Rect(0f, 0f, size, size), new Vector2(0.5f, 0.5f), 100f);
            return _circle;
        }
    }
}
