using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace CongQuaExpress.UI
{
    public sealed class DepartureMenu : MonoBehaviour
    {
        [SerializeField] private Texture2D _board;
        [SerializeField] private Texture2D _lamp;
        [SerializeField] private Texture2D[] _passengers;
        [SerializeField] private TMP_FontAsset _font;
        [SerializeField] private Sprite _panel;

        private static readonly Color32 Cream = new(255, 243, 218, 255);
        private static readonly Color32 Gold = new(255, 200, 115, 255);
        private readonly TMP_Text[] _rows = new TMP_Text[3];
        private readonly RawImage[] _lamps = new RawImage[3];
        private RawImage _top;
        private RawImage _bottom;
        private RawImage _leaf;
        private int _passenger;
        private RectTransform _options;
        private RectTransform _guide;
        private EventSystem _events;
        private Button _return;
        private int _selected = -1;
        private bool _loading;
        private float _elapsed;

        private void Awake()
        {
            var root = new GameObject("Departure board", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            root.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = root.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
            var input = new GameObject("Menu Input", typeof(EventSystem), typeof(InputSystemUIInputModule));
            _events = input.GetComponent<EventSystem>();
            input.GetComponent<InputSystemUIInputModule>().deselectOnBackgroundClick = false;

            var border = Box(root.transform, "Border", 0, 0, 0, 0);
            border.anchorMin = Vector2.zero;
            border.anchorMax = Vector2.one;
            var fill = border.gameObject.AddComponent<RawImage>();
            fill.color = new Color32(197, 220, 208, 255);
            fill.raycastTarget = false;
            var view = Box(root.transform, "Bảng lật lá", 0, 0, 1920, 1080);
            view.anchorMin = view.anchorMax = view.pivot = new Vector2(.5f, .5f);
            view.gameObject.AddComponent<RectMask2D>();
            Picture(view, _board, 0, 0, 1920, 1080);
            _top = PortraitHalf(view, true);
            _bottom = PortraitHalf(view, false);
            _leaf = PortraitHalf(view, true);
            _leaf.gameObject.SetActive(false);

            _options = Box(view, "Phím chọn", 0, 0, 1920, 1080);
            string[] titles = { "Bắt đầu", "Cách chơi", "Thoát" };
            for (int i = 0; i < titles.Length; i++)
            {
                int index = i;
                int x = 238 + 481 * i;
                var row = Text(_options, titles[i], x, 707, 454, 87, 39);
                row.alignment = TextAlignmentOptions.Center;
                _rows[i] = row;
                MakeButton(row).onClick.AddListener(() => Choose(index));
                _lamps[i] = Picture(_options, _lamp, x + 37, 743, 16, 16);
            }

            _guide = Box(view, "Cách chơi", 193, 185, 1516, 639);
            var panel = _guide.gameObject.AddComponent<Image>();
            panel.sprite = _panel;
            panel.type = Image.Type.Sliced;
            Text(_guide, "Cách chơi", 92, 42, 1320, 95, 54).color = Gold;
            Text(_guide, "Giữ chuột trái bên trái hoặc bên phải nhân vật để di chuyển.\n\nNhấp vào hành khách để trò chuyện.\n\nGiữ chuột trên ghế để ngồi, trên nhân vật để đứng dậy.", 92, 160, 1340, 300, 37);

            var back = Text(_guide, "Quay lại", 92, 493, 470, 90, 43);
            back.color = Gold;
            _return = MakeButton(back);
            _return.onClick.AddListener(() => ShowGuide(false));
            _guide.gameObject.SetActive(false);
            _events.firstSelectedGameObject = _rows[0].gameObject;
            Highlight(0);
        }

        private void Update()
        {
            if (!_guide.gameObject.activeSelf) AnimateBoard(Time.unscaledDeltaTime);
            if (_loading) return;
            if (_guide.gameObject.activeSelf)
            {
                if (Keyboard.current?.escapeKey.wasPressedThisFrame == true) ShowGuide(false);
                return;
            }
            for (int i = 0; i < _rows.Length; i++)
                if (_events.currentSelectedGameObject == _rows[i].gameObject && _selected != i)
                    Highlight(i);
        }

        private RawImage PortraitHalf(Transform parent, bool upper)
        {
            var image = Picture(parent, _passengers[0], 1250, 462, 400, 175);
            SetHalf(image, upper);
            return image;
        }

        private static void SetHalf(RawImage image, bool upper)
        {
            image.rectTransform.pivot = upper ? Vector2.zero : Vector2.up;
            image.uvRect = new Rect(0, upper ? .5f : 0, 1, .5f);
        }

        private void AnimateBoard(float delta)
        {
            const float hold = 3.4f;
            const float turn = .46f;
            _elapsed += delta;
            int next = (_passenger + 1) % _passengers.Length;
            if (_elapsed >= hold + turn)
            {
                _passenger = next;
                _top.texture = _bottom.texture = _passengers[_passenger];
                _leaf.gameObject.SetActive(false);
                _elapsed = 0;
                return;
            }
            if (_elapsed < hold) return;

            float progress = (_elapsed - hold) / turn;
            bool folding = progress < .5f;
            _top.texture = _passengers[next];
            _leaf.gameObject.SetActive(true);
            _leaf.texture = _passengers[folding ? _passenger : next];
            SetHalf(_leaf, folding);
            float height = Mathf.Abs(Mathf.Cos(progress * Mathf.PI));
            _leaf.rectTransform.localScale = new Vector3(1, height, 1);
            float light = .6f + .4f * height;
            _leaf.color = new Color(light, light, light);
        }

        private void Highlight(int index)
        {
            _selected = index;
            for (int i = 0; i < _rows.Length; i++)
            {
                _rows[i].color = i == index ? Gold : Cream;
                _lamps[i].color = i == index ? Gold : new Color32(128, 153, 152, 255);
            }
        }
        private void Choose(int index)
        {
            if (_loading) return;
            switch (index)
            {
                case 0:
                    const string scene = "BaoEvent_Test";
                    if (!Application.CanStreamedLevelBeLoaded(scene))
                    {
                        Debug.LogError($"Missing scene in build settings: {scene}");
                        return;
                    }
                    _loading = true;
                    _rows[0].text = "Đang lên tàu…";
                    Highlight(0);
                    SceneManager.LoadSceneAsync(scene);
                    break;
                case 1:
                    ShowGuide(true);
                    break;
                case 2:
#if UNITY_EDITOR
                    UnityEditor.EditorApplication.isPlaying = false;
#else
                    Application.Quit();
#endif
                    break;
            }
        }

        private void ShowGuide(bool visible)
        {
            _options.gameObject.SetActive(!visible);
            _guide.gameObject.SetActive(visible);
            _events.SetSelectedGameObject(visible ? _return.gameObject : _rows[1].gameObject);
        }

        private static Button MakeButton(TMP_Text image)
        {
            image.raycastTarget = true;

            var button = image.gameObject.AddComponent<Button>();
            button.transition = Selectable.Transition.None;
            var hover = new EventTrigger.Entry { eventID = EventTriggerType.PointerEnter };
            hover.callback.AddListener(_ => button.Select());
            image.gameObject.AddComponent<EventTrigger>().triggers.Add(hover);
            return button;
        }

        private static RectTransform Box(Transform parent, string title, float x, float y, float width, float height)
        {
            var rect = (RectTransform)new GameObject(title, typeof(RectTransform)).transform;
            rect.SetParent(parent, false);
            rect.anchorMin = rect.anchorMax = rect.pivot = Vector2.up;
            rect.sizeDelta = new Vector2(width, height);
            rect.anchoredPosition = new Vector2(x, -y);
            return rect;
        }

        private static RawImage Picture(Transform parent, Texture2D texture, int x, int y, int width, int height)
        {
            var image = Box(parent, texture.name, x, y, width, height).gameObject.AddComponent<RawImage>();
            image.texture = texture;
            image.raycastTarget = false;
            return image;
        }

        private TMP_Text Text(Transform parent, string title, int x, int y, int width, int height, int size)
        {
            var label = Box(parent, "Text", x, y, width, height).gameObject.AddComponent<TextMeshProUGUI>();
            label.font = _font;
            label.fontSize = size;
            label.text = title;
            label.color = Cream;
            label.alignment = TextAlignmentOptions.MidlineLeft;
            label.raycastTarget = false;
            return label;
        }
    }
}




