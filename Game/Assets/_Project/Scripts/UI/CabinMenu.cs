using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace CongQuaExpress.UI
{
    public sealed class CabinMenu : MonoBehaviour
    {
        [SerializeField] private Texture2D _logo;
        [SerializeField] private Texture2D _sunlight;
        [SerializeField] private Texture2D _city;
        [SerializeField] private Texture2D _wall;
        [SerializeField] private Texture2D _rail;
        [SerializeField] private Texture2D _strap;
        [SerializeField] private Texture2D _bench;
        [SerializeField] private Texture2D _player;
        [SerializeField] private Texture2D _forward;
        [SerializeField] private Texture2D _reading;
        [SerializeField] private Texture2D _blink;
        [SerializeField] private Texture2D _body;
        [SerializeField] private Texture2D _leftWing;
        [SerializeField] private Texture2D _rightWing;
        [SerializeField] private TMP_FontAsset _font;
        [SerializeField] private Sprite _pill;
        [SerializeField] private Sprite _amber;
        [SerializeField] private Sprite _panel;

        private static readonly Color32 Cream = new(255, 241, 230, 255);
        private static readonly Color32 Indigo = new(45, 52, 108, 255);
        private RectTransform _canvas;
        private readonly RectTransform[] _handles = new RectTransform[4];
        private RectTransform _skyline;
        private RectTransform _mascot;
        private RectTransform _left;
        private RectTransform _right;
        private RawImage _student;
        private RawImage _reader;
        private RectTransform _menu;
        private RectTransform _guide;
        private Button _help;
        private Button _back;
        private float _elapsed;
        private bool _loading;

        private void Awake()
        {
            var root = new GameObject("Main Menu", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            _canvas = (RectTransform)root.transform;
            root.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = root.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
            var events = new GameObject("Menu Input", typeof(EventSystem), typeof(InputSystemUIInputModule));
            var input = events.GetComponent<InputSystemUIInputModule>();
            input.deselectOnBackgroundClick = false;

            var border = Box(_canvas, "Frame", 0, 0, 0, 0);
            border.anchorMin = Vector2.zero;
            border.anchorMax = Vector2.one;
            var fill = border.gameObject.AddComponent<RawImage>();
            fill.color = Indigo;
            fill.raycastTarget = false;
            var cabin = Box(_canvas, "Carriage", 0, 0, 1920, 1080);
            cabin.gameObject.AddComponent<RectMask2D>();
            _skyline = Box(cabin, "Passing city", 0, 0, 1920, 1080);
            Layer(_skyline, _city, 0, -60, 1921, 895);
            Layer(_skyline, _city, 1920, -60, 1921, 895);
            Layer(cabin, _wall, -50, -38, 2020, 1280);
            Layer(cabin, _rail, 0, 0, 1920, 40);
            int[] positions = { 154, 459, 1345, 1650 };
            for (int i = 0; i < _handles.Length; i++)
            {
                var handle = Box(cabin, "Handle", positions[i] + 58 - 960, 540, 116, 276);
                handle.pivot = new Vector2(.5f, 1);
                Picture(handle, _strap, 116, 276).rectTransform.anchoredPosition = new Vector2(0, 24);
                _handles[i] = handle;
            }
            Layer(cabin, _bench, -25, 635, 1970, 785);
            _student = Layer(cabin, _player, 215, 432, 302, 881);
            _reader = Layer(cabin, _reading, 1379, 438, 361, 886);
            Layer(cabin, _sunlight, 0, 0, 1920, 1080);
            _menu = Box(cabin, "Title", 0, 0, 1920, 1080);
            Layer(_menu, _logo, 501, 187, 917, 375);
            _mascot = Box(_menu, "Lốp Trưởng", 0, 435, 264, 154);
            _left = Picture(_mascot, _leftWing, 264, 154).rectTransform;
            _right = Picture(_mascot, _rightWing, 264, 154).rectTransform;
            Picture(_mascot, _body, 264, 154);
            var start = ActionButton(_menu, "Bắt đầu", -80, Play, true);
            _help = ActionButton(_menu, "Cách chơi", -201, () => ShowGuide(true));
            ActionButton(_menu, "Thoát", -322, Quit);

            _guide = Box(_canvas, "Guide", 0, 0, 780, 690);
            Skin(_guide, _panel);
            Label(_guide, "Cách chơi", 235, 52, new Color32(248, 205, 158, 255));
            Label(_guide, "Giữ chuột trái bên trái hoặc bên phải\nnhân vật để đi về phía đó.", 110, 34, Cream);
            Label(_guide, "Nhấp vào hành khách để trò chuyện\nhoặc tìm manh mối.", -10, 34, Cream);
            Label(_guide, "Giữ chuột trên ghế để ngồi,\ntrên nhân vật để đứng dậy.", -130, 34, Cream);
            _back = ActionButton(_guide, "Quay lại", -245, () => ShowGuide(false), true);
            _guide.gameObject.SetActive(false);
            events.GetComponent<EventSystem>().firstSelectedGameObject = start.gameObject;
        }

        private void Update()
        {
            _elapsed += Time.unscaledDeltaTime;
            _skyline.anchoredPosition = Vector2.left * Mathf.Repeat(_elapsed * 82, 1920);
            for (int i = 0; i < _handles.Length; i++)
            {
                float sway = 3.5f * Mathf.Sin(_elapsed * 1.8f + .16f * i);
                _handles[i].localRotation = Quaternion.Euler(0, 0, sway);
            }
            _student.texture = _elapsed % 8 < 5.5f ? _player : _forward;
            _reader.texture = _elapsed % 4.7f > 4.48f ? _blink : _reading;
            _mascot.anchoredPosition = new Vector2(33 * Mathf.Sin(_elapsed), 435 + 9 * Mathf.Sin(2 * _elapsed));
            float flap = 7 * Mathf.Sin(9 * _elapsed);
            _left.localRotation = Quaternion.Euler(0, 0, flap);
            _right.localRotation = Quaternion.Euler(0, 0, -flap);

            if (!_loading && _guide.gameObject.activeSelf && Keyboard.current?.escapeKey.wasPressedThisFrame == true)
                ShowGuide(false);
        }

        private void ShowGuide(bool visible)
        {
            _guide.gameObject.SetActive(visible);
            _menu.gameObject.SetActive(!visible);
            (visible ? _back : _help).Select();
        }

        private void Play()
        {
            if (_loading) return;
            const string scene = "BaoEvent_Test";
            if (!Application.CanStreamedLevelBeLoaded(scene))
            {
                Debug.LogError($"Missing scene in build settings: {scene}");
                return;
            }
            _loading = true;
            _menu.gameObject.SetActive(false);
            var loading = Box(_canvas, "Loading", 0, 0, 460, 136);
            Skin(loading, _pill);
            Label(loading, "Đang lên tàu…", 0, 42, Cream);
            SceneManager.LoadSceneAsync(scene, LoadSceneMode.Single);
        }

        private static void Quit()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }

        private static RectTransform Box(Transform parent, string title, float x, float y, float width, float height)
        {
            var rect = (RectTransform)new GameObject(title, typeof(RectTransform)).transform;
            rect.SetParent(parent, false);
            rect.sizeDelta = new Vector2(width, height);
            rect.anchoredPosition = new Vector2(x, y);
            return rect;
        }

        // Art coordinates use the top-left corner of the 1920 x 1080 composition.
        private static RawImage Layer(Transform parent, Texture2D art, float x, float y, float width, float height)
        {
            var image = Picture(parent, art, width, height);
            image.rectTransform.anchoredPosition = new Vector2(x + width / 2 - 960, 540 - y - height / 2);
            return image;
        }

        private static RawImage Picture(Transform parent, Texture2D art, float width, float height)
        {
            var image = Box(parent, art.name, 0, 0, width, height).gameObject.AddComponent<RawImage>();
            image.texture = art;
            image.raycastTarget = false;
            return image;
        }

        private static Image Skin(RectTransform rect, Sprite sprite)
        {
            var image = rect.gameObject.AddComponent<Image>();
            image.sprite = sprite;
            image.type = Image.Type.Sliced;
            return image;
        }

        private TMP_Text Label(RectTransform parent, string text, float y, int size, Color color)
        {
            var rect = Box(parent, "Label", 0, y, parent.sizeDelta.x - 60, 110);
            var label = rect.gameObject.AddComponent<TextMeshProUGUI>();
            label.font = _font;
            label.fontSize = size;
            label.color = color;
            label.text = text;
            label.alignment = TextAlignmentOptions.Center;
            label.raycastTarget = false;
            return label;
        }

        private Button ActionButton(Transform parent, string title, float y, UnityAction action, bool primary = false)
        {
            var rect = Box(parent, title, 0, y, 480, 144);
            var image = Skin(rect, primary ? _amber : _pill);
            image.raycastPadding = Vector4.one * 18;
            var button = rect.gameObject.AddComponent<Button>();
            button.targetGraphic = image;
            button.onClick.AddListener(action);
            var colors = button.colors;
            colors.colorMultiplier = 1.25f;
            colors.normalColor = new Color(.8f, .8f, .8f, .8f);
            colors.selectedColor = colors.highlightedColor = new Color(1f, 1f, 1f, .8f);
            colors.pressedColor = new Color(.65f, .65f, .72f, .8f);
            button.colors = colors;
            rect.gameObject.AddComponent<ChoiceButtonSkin>().UseScaleOnly();
            Label(rect, title, 0, 42, primary ? Indigo : Cream);
            return button;
        }
    }
}


