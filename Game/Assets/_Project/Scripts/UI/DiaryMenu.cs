using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace CongQuaExpress.UI
{
    public sealed class DiaryMenu : MonoBehaviour
    {
        [SerializeField] private Texture2D _desk;
        [SerializeField] private Texture2D _photos;
        [SerializeField] private Texture2D _logo;
        [SerializeField] private Texture2D _mark;
        [SerializeField] private Texture2D _tick;
        [SerializeField] private Texture2D _box;
        [SerializeField] private Texture2D _star;
        [SerializeField] private Texture2D _steam;
        [SerializeField] private TMP_FontAsset _font;

        private static readonly Color32 Ink = new(48, 55, 101, 255);
        private readonly RawImage[] _rows = new RawImage[3];
        private readonly RawImage[] _checks = new RawImage[3];
        private readonly RawImage[] _sparkles = new RawImage[3];
        private readonly RawImage[] _wisps = new RawImage[2];
        private RawImage _stroke;
        private TMP_Text _start;
        private float _strokeTime;
        private RectTransform _options;
        private RectTransform _guide;
        private EventSystem _events;
        private Button _return;
        private int _selected = -1;
        private bool _loading;
        private float _elapsed;

        private void Awake()
        {
            var root = new GameObject("Travel diary", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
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
            fill.color = Ink;
            fill.raycastTarget = false;
            var desk = Box(root.transform, "Desk", 0, 0, 1920, 1080);
            desk.anchorMin = desk.anchorMax = desk.pivot = new Vector2(.5f, .5f);
            desk.gameObject.AddComponent<RectMask2D>();
            Picture(desk, _desk, 0, 0, 1920, 1080);
            Picture(desk, _photos, 1020, 0, 900, 1080);
            _sparkles[0] = Picture(desk, _star, 1120, 114, 45, 64);
            _sparkles[1] = Picture(desk, _star, 1770, 437, 44, 60);
            _sparkles[2] = Picture(desk, _star, 1822, 412, 20, 29);
            for (int i = 0; i < _wisps.Length; i++)
                _wisps[i] = Picture(desk, _steam, 0, 0, 65, 112);

            // All page coordinates are relative to the top-left corner of the printed grid.
            var page = Box(desk, "Notebook", 115, 118, 920, 950);
            page.localRotation = Quaternion.Euler(0, 0, 5);
            Picture(page, _logo, 141, 55, 704, 366);
            _options = Box(page, "Checklist", 184, 460, 550, 348);
            _stroke = Picture(_options, _mark, 0, 0, 550, 106);
            string[] titles = { "Bắt đầu", "Cách chơi", "Thoát" };
            for (int i = 0; i < titles.Length; i++)
            {
                int index = i;
                _rows[i] = Picture(_options, _mark, 0, 121 * i, 550, 106);
                _rows[i].color = Color.clear;
                Transform row = _rows[i].transform;
                _checks[i] = Picture(row, _box, 27, 24, 60, 60);
                var label = Text(row, titles[i], 126, 0, 424, 106, 54);
                if (i == 0) _start = label;
                MakeButton(_rows[i]).onClick.AddListener(() => Choose(index));
            }

            _guide = Box(page, "Guide", 161, 419, 680, 410);
            Text(_guide, "Giữ chuột trái bên trái hoặc bên phải nhân vật để di chuyển.\nNhấp vào hành khách để trò chuyện.\nGiữ chuột trên ghế để ngồi, trên nhân vật để đứng dậy.", 0, 0, 660, 280, 34);
            var back = Picture(_guide, _mark, 23, 291, 550, 106);
            Picture(back.transform, _tick, 26, 6, 74, 72);
            Text(back.transform, "Quay lại", 126, 0, 424, 106, 54);
            _return = MakeButton(back);
            _return.onClick.AddListener(() => ShowGuide(false));
            _guide.gameObject.SetActive(false);
            _events.firstSelectedGameObject = _rows[0].gameObject;
            Highlight(0);
        }

        private void Update()
        {
            _elapsed += Time.unscaledDeltaTime;
            for (int i = 0; i < _sparkles.Length; i++)
            {
                float pulse = Mathf.Sin(_elapsed * 2.7f + i * 2);
                _sparkles[i].color = new Color(1, 1, 1, .6f + .4f * pulse);
            }
            for (int i = 0; i < _wisps.Length; i++)
            {
                float phase = Mathf.Repeat(_elapsed * .35f + i * .5f, 1);
                _wisps[i].rectTransform.anchoredPosition = new Vector2(
                    1700 + 62 * i + 14 * Mathf.Sin(phase * 6), -83 + phase * 173);
                _wisps[i].color = new Color(1, 1, 1, .36f * Mathf.Sin(phase * Mathf.PI));
            }

            if (_strokeTime < 1)
            {
                _strokeTime = Mathf.Min(1, _strokeTime + Time.unscaledDeltaTime * 6);
                float progress = Mathf.SmoothStep(0, 1, _strokeTime);
                _stroke.uvRect = new Rect(0, 0, progress, 1);
                _stroke.rectTransform.sizeDelta = new Vector2(550 * progress, 106);
            }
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

        private void Highlight(int index)
        {
            _selected = index;
            _strokeTime = 0;
            _stroke.rectTransform.anchoredPosition = _rows[index].rectTransform.anchoredPosition;
            for (int i = 0; i < _checks.Length; i++)
            {
                bool active = i == index;
                _checks[i].texture = active ? _tick : _box;
                var rect = _checks[i].rectTransform;
                rect.sizeDelta = active ? new Vector2(74, 72) : new Vector2(60, 60);
                rect.anchoredPosition = active ? new Vector2(26, -6) : new Vector2(27, -24);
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
                    _start.text = "Đang lên tàu…";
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

        private static Button MakeButton(RawImage image)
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
            label.color = Ink;
            label.alignment = TextAlignmentOptions.MidlineLeft;
            label.raycastTarget = false;
            return label;
        }
    }
}
