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
    public sealed class ComicMenu : MonoBehaviour
    {
        [SerializeField] private Texture2D[] _portraits;
        [SerializeField] private Texture2D _footer;
        [SerializeField] private Texture2D _logo;
        [SerializeField] private TMP_FontAsset _font;
        [SerializeField] private Sprite _pill;
        [SerializeField] private Sprite _amber;
        [SerializeField] private Sprite _panel;

        private static readonly Color32 Cream = new(255, 241, 230, 255);
        private static readonly Color32 Indigo = new(45, 52, 108, 255);
        private RectTransform _canvas;
        private RectTransform[] _strips;
        private RectTransform _menu;
        private RectTransform _guide;
        private Button _help;
        private Button _back;
        private float _elapsed;
        private bool _loading;

        private void Awake()
        {
            var root = new GameObject("Comic Menu", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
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
            var page = Box(_canvas, "Comic page", 0, 0, 1920, 1080);
            page.gameObject.AddComponent<RectMask2D>();
            _strips = new RectTransform[_portraits.Length];
            for (int i = 0; i < _strips.Length; i++)
            {
                var strip = Picture(page, _portraits[i], 640, 820).rectTransform;
                strip.anchoredPosition = new Vector2((i - 2) * 384, 165);
                _strips[i] = strip;
            }
            Picture(page, _footer, 1920, 1080);
            _menu = Box(page, "Menu", 0, 0, 1920, 1080);
            Picture(_menu, _logo, 1350, 360).rectTransform.anchoredPosition = new Vector2(0, -125);
            var start = ActionButton(_menu, "Bắt đầu", 0, -394, Play, true);
            _help = ActionButton(_menu, "Cách chơi", -450, -394, () => ShowGuide(true));
            ActionButton(_menu, "Thoát", 450, -394, Quit);

            _guide = Box(page, "Guide", 0, 0, 1920, 1080);
            var shade = _guide.gameObject.AddComponent<RawImage>();
            shade.color = new Color32(27, 31, 72, 165);
            var instructions = Box(_guide, "Instructions", 0, 0, 780, 690);
            Skin(instructions, _panel);
            Label(instructions, "Cách chơi", 235, 52, new Color32(248, 205, 158, 255));
            Label(instructions, "Giữ chuột trái bên trái hoặc bên phải\nnhân vật để đi về phía đó.", 110, 34, Cream);
            Label(instructions, "Nhấp vào hành khách để trò chuyện\nhoặc tìm manh mối.", -10, 34, Cream);
            Label(instructions, "Giữ chuột trên ghế để ngồi,\ntrên nhân vật để đứng dậy.", -130, 34, Cream);
            _back = ActionButton(instructions, "Quay lại", 0, -245, () => ShowGuide(false), true);
            _guide.gameObject.SetActive(false);
            events.GetComponent<EventSystem>().firstSelectedGameObject = start.gameObject;
        }

        private void Update()
        {
            _elapsed += Time.unscaledDeltaTime;
            // Each strip has bleed above the frame and behind the footer.
            for (int i = 0; i < _strips.Length; i++)
            {
                float drift = Mathf.Sin(_elapsed * .85f + i * 1.4f) * 8f;
                float intro = Mathf.SmoothStep(1, 0, (_elapsed - i * .075f) / .55f);
                _strips[i].anchoredPosition = new Vector2((i - 2) * 384, 165 + drift - intro * 24);
            }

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

        private Button ActionButton(Transform parent, string title, float x, float y, UnityAction action, bool primary = false)
        {
            var rect = Box(parent, title, x, y, 420, 144);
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


