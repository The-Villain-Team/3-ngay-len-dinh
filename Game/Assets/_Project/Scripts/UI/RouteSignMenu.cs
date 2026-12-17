using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace CongQuaExpress.UI
{
    public sealed class RouteSignMenu : MonoBehaviour
    {
        [SerializeField] private Texture2D _board;
        [SerializeField] private Texture2D _pointer;
        [SerializeField] private TMP_FontAsset _font;
        [SerializeField] private Sprite _panel;

        private static readonly Color32 Cream = new(255, 243, 218, 255);
        private static readonly Color32 MenuInk = new(52, 60, 112, 255);
        private static readonly Color32 ActiveInk = new(137, 58, 88, 255);
        private static readonly Color32 Gold = new(255, 200, 115, 255);
        private readonly TMP_Text[] _rows = new TMP_Text[3];
        private readonly RawImage[] _pointers = new RawImage[3];
        private const float TrainSpeed = 200f;
        private const float TrackWidth = 1770f;
        private const float TrainWidth = 2038f;
        private const float TrainStart = 160f;
        private const int TrackLeft = 150;
        private const int TrainTop = 584;
        private const int TrainHeight = 322;
        private const float EmptyTrackSeconds = 2f;
        private float _trainLeft = TrainStart;
        private RawImage _movingTrain;
        private RectTransform _options;
        private RectTransform _guide;
        private EventSystem _events;
        private Button _return;
        private int _selected = -1;
        private bool _loading;

        private void Awake()
        {
            var root = new GameObject("Biển tuyến metro", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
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
            fill.color = new Color32(233, 231, 238, 255);
            fill.raycastTarget = false;
            var view = Box(root.transform, "Toàn cảnh thành phố", 0, 0, 1920, 1080);
            view.anchorMin = view.anchorMax = view.pivot = new Vector2(.5f, .5f);
            view.gameObject.AddComponent<RectMask2D>();
            Picture(view, _board, 0, 0, 1920, 1080);
            var track = Resources.Load<Texture2D>("V7MetroTrack");
            _movingTrain = Picture(view, track, TrackLeft, TrainTop, (int)TrainWidth, TrainHeight);
            AdvanceTrain(0f);
            _options = Box(view, "Phím chọn trên biển", 223, 135, 1453, 303);
            _options.localRotation = Quaternion.Euler(0f, 0f, 0.65f);
            string[] titles = { "Bắt đầu", "Cách chơi", "Thoát" };
            for (int i = 0; i < titles.Length; i++)
            {
                int index = i;
                int x = 25 + 467 * i;
                var row = Text(_options, titles[i], x, 193, 467, 83, 39);
                row.alignment = TextAlignmentOptions.Center;
                _rows[i] = row;
                MakeButton(row).onClick.AddListener(() => Choose(index));
                _pointers[i] = Picture(_options, _pointer, x + 89, 224, 18, 23);
                _pointers[i].color = ActiveInk;
            }

            _guide = Box(view, "Cách chơi", 179, 179, 1453, 581);
            var panel = _guide.gameObject.AddComponent<Image>();
            panel.sprite = _panel;
            panel.type = Image.Type.Sliced;
            Text(_guide, "Cách chơi", 84, 32, 1300, 75, 50).color = Gold;
            Text(_guide, "Trò chuyện với hành khách, tìm manh mối và quyết định cách ứng xử trên chuyến tàu.\n\nGiữ chuột trái bên trái hoặc bên phải nhân vật để di chuyển.\n\nNhấp vào hành khách để trò chuyện.\n\nGiữ chuột trên ghế để ngồi, trên nhân vật để đứng dậy.", 84, 127, 1280, 300, 33);

            var back = Text(_guide, "Quay lại", 84, 463, 480, 80, 42);
            back.color = Gold;
            _return = MakeButton(back);
            _return.onClick.AddListener(() => ShowGuide(false));
            _guide.gameObject.SetActive(false);
            _events.firstSelectedGameObject = _rows[0].gameObject;
            Highlight(0);
        }

        private void Update()
        {
            if (_loading) return;
            if (_guide.gameObject.activeSelf)
            {
                if (Keyboard.current?.escapeKey.wasPressedThisFrame == true) ShowGuide(false);
                return;
            }
            AdvanceTrain(Time.unscaledDeltaTime);
            for (int i = 0; i < _rows.Length; i++)
                if (_events.currentSelectedGameObject == _rows[i].gameObject && _selected != i)
                    Highlight(i);
        }

        private void AdvanceTrain(float deltaTime)
        {
            float cycle = TrackWidth + TrainWidth + TrainSpeed * EmptyTrackSeconds;
            _trainLeft = TrackWidth - Mathf.Repeat(TrackWidth - _trainLeft + TrainSpeed * deltaTime, cycle);

            float left = Mathf.Max(0f, _trainLeft);
            float right = Mathf.Min(TrackWidth, _trainLeft + TrainWidth);
            float visibleWidth = right - left;
            _movingTrain.enabled = visibleWidth > 0f;
            if (visibleWidth <= 0f) return;

            var rect = _movingTrain.rectTransform;
            rect.anchoredPosition = new Vector2(TrackLeft + left, -TrainTop);
            rect.sizeDelta = new Vector2(visibleWidth, TrainHeight);
            float textureOffset = left - _trainLeft;
            _movingTrain.uvRect = new Rect(textureOffset / TrainWidth, 0f, visibleWidth / TrainWidth, 1f);
        }

        private void Highlight(int index)
        {
            _selected = index;
            for (int i = 0; i < _rows.Length; i++)
            {
                _rows[i].color = i == index ? ActiveInk : MenuInk;
                _pointers[i].enabled = i == index;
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
