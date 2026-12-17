using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace CongQuaExpress.UI
{
    public sealed class TicketMenu : MonoBehaviour
    {
        [SerializeField] private Texture2D _ticket;
        [SerializeField] private Texture2D _body;
        [SerializeField] private Texture2D _leftWing;
        [SerializeField] private Texture2D _rightWing;
        [SerializeField] private TMP_FontAsset _font;
        [SerializeField] private Sprite _panel;

        private static readonly Color32 Cream = new(255, 243, 218, 255);
        private static readonly Color32 Gold = new(255, 200, 115, 255);
        private readonly TMP_Text[] _rows = new TMP_Text[3];
        private RectTransform _cursor;
        private RectTransform _left;
        private RectTransform _right;
        private float _cursorY = -582;
        private RectTransform _options;
        private RectTransform _guide;
        private EventSystem _events;
        private Button _return;
        private int _selected = -1;
        private bool _loading;
        private float _elapsed;

        private void Awake()
        {
            var root = new GameObject("Morning ticket", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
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
            fill.color = new Color32(203, 221, 162, 255);
            fill.raycastTarget = false;
            var view = Box(root.transform, "Vé metro", 0, 0, 1920, 1080);
            view.anchorMin = view.anchorMax = view.pivot = new Vector2(.5f, .5f);
            view.gameObject.AddComponent<RectMask2D>();
            Picture(view, _ticket, 0, 0, 1920, 1080);
            _options = Box(view, "Menu", 0, 0, 850, 1080);

            string[] titles = { "Bắt đầu", "Cách chơi", "Thoát" };
            for (int i = 0; i < titles.Length; i++)
            {
                int index = i;
                var row = Text(_options, titles[i], 232, 578 + 107 * i, 430, 90, 45);
                _rows[i] = row;
                MakeButton(row).onClick.AddListener(() => Choose(index));
            }
            _cursor = Box(_options, "Lốp Trưởng", 88, 580, 128, 75);
            _left = Picture(_cursor, _leftWing, 0, 0, 128, 75).rectTransform;
            _right = Picture(_cursor, _rightWing, 0, 0, 128, 75).rectTransform;
            Picture(_cursor, _body, 0, 0, 128, 75);
            _guide = Box(view, "Guide", 48, 178, 650, 710);
            var panel = _guide.gameObject.AddComponent<Image>();
            panel.sprite = _panel;
            panel.type = Image.Type.Sliced;
            Text(_guide, "Cách chơi", 70, 48, 630, 90, 50).color = Gold;
            Text(_guide, "Giữ chuột trái bên trái hoặc bên phải nhân vật để di chuyển.\n\nNhấp vào hành khách để trò chuyện.\n\nGiữ chuột trên ghế để ngồi, trên nhân vật để đứng dậy.", 52, 145, 548, 380, 31);

            var back = Text(_guide, "Quay lại", 165, 531, 470, 90, 43);
            back.color = Gold;
            _return = MakeButton(back);
            _return.onClick.AddListener(() => ShowGuide(false));
            _guide.gameObject.SetActive(false);
            _events.firstSelectedGameObject = _rows[0].gameObject;
            Highlight(0);
        }

        private void Update()
        {
            _elapsed += Time.unscaledDeltaTime;
            if (_loading) return;
            if (_guide.gameObject.activeSelf)
            {
                if (Keyboard.current?.escapeKey.wasPressedThisFrame == true) ShowGuide(false);
                return;
            }
            for (int i = 0; i < _rows.Length; i++)
                if (_events.currentSelectedGameObject == _rows[i].gameObject && _selected != i)
                    Highlight(i);

            _cursorY = Mathf.Lerp(_cursorY, -582 - 107 * _selected, 1 - Mathf.Exp(-22 * Time.unscaledDeltaTime));
            _cursor.anchoredPosition = new Vector2(88, _cursorY + 3 * Mathf.Sin(_elapsed * 2.5f));
            float flap = 0.08f * Mathf.Sin(_elapsed * 8);
            _left.localScale = _right.localScale = new Vector3(1, 1 + flap, 1);
        }
        private void Highlight(int index)
        {
            _selected = index;
            for (int i = 0; i < _rows.Length; i++)
                _rows[i].color = i == index ? new Color32(169, 55, 36, 255) : new Color32(39, 57, 82, 255);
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
            image.raycastPadding = new Vector4(-110, 0, 0, 0);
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

