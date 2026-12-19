using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
using CongQuaExpress.Core;
using System.Collections;
using UnityEngine.UI;

namespace CongQuaExpress.UI
{
    [DefaultExecutionOrder(-1000)]
    [RequireComponent(typeof(EventSystem), typeof(InputSystemUIInputModule))]
    public sealed class MetroPosterMenu : MonoBehaviour
    {
        [SerializeField] private GameObject _gameplay;
        [SerializeField] private Texture2D _city;
        [SerializeField] private Texture2D _trees;
        [SerializeField] private Texture2D _train;
        [SerializeField] private Texture2D _logo;
        [SerializeField] private Texture2D _active;
        [SerializeField] private Texture2D _stop;
        [SerializeField] private Texture2D _here;
        [SerializeField] private TMP_FontAsset _font;

        private static readonly Color32 Ink = new(45, 52, 108, 255);
        private static readonly Color32 Paper = new(255, 240, 223, 255);
        private RawImage[] _rows;
        private RawImage[] _stations;
        private TMP_Text[] _labels;
        private RectTransform _carriage;
        private RectTransform _options;
        private RectTransform _guide;
        private EventSystem _events;
        private Button _return;
        private int _selected = -1;
        private bool _loading;
        private float _elapsed;

        private GameObject _canvas;
        private DayCheckpoint _saved;
        private int _firstRowY;
        private static bool _launching;

        // Only the initial scene gets a menu. Day changes and dev restarts reload gameplay directly.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void BeginLaunch() => _launching = true;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void EndLaunch() => _launching = false;

        private void Awake()
        {
            if (!_launching || DayCarryOver.HasPending)
            {
                Destroy(this);
                return;
            }

            // Stop the hosts before their Awake methods read the selected day's state.
            _gameplay.SetActive(false);
            _saved = DayCheckpoint.Read();
            var root = new GameObject("Metro Poster", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            _canvas = root;
            var camera = new GameObject("Menu Camera", typeof(Camera), typeof(AudioListener));
            camera.transform.SetParent(root.transform, false);
            camera.GetComponent<Camera>().cullingMask = 0;
            root.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = root.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
            _events = GetComponent<EventSystem>();
            GetComponent<InputSystemUIInputModule>().deselectOnBackgroundClick = false;

            // Keep the print proportions intact and frame it on wider or taller displays.
            var border = Box(root.transform, "Border", 0, 0, 0, 0);
            border.anchorMin = Vector2.zero;
            border.anchorMax = Vector2.one;
            var frame = border.gameObject.AddComponent<RawImage>();
            frame.color = Ink;
            frame.raycastTarget = false;
            var poster = Box(root.transform, "Print", 0, 0, 1920, 1080);
            poster.anchorMin = poster.anchorMax = new Vector2(.5f, .5f);
            poster.pivot = new Vector2(.5f, .5f);
            Picture(poster, _city, 0, 0, 1920, 1080);
            var track = Box(poster, "Viaduct", 890, 600, 1030, 150);
            track.gameObject.AddComponent<RectMask2D>();
            _carriage = Picture(track, _train, 210, 0, 1650, 150).rectTransform;
            Picture(poster, _trees, 0, 0, 1920, 1080);
            Picture(poster, _logo, 106, 71, 720, 450);

            _options = Box(poster, "Line 1", 0, 0, 720, 960);
            string[] titles = _saved == null
                ? new[] { "Bắt đầu", "Cách chơi", "Thoát" }
                : new[] { $"Tiếp tục · Ngày {_saved.Day}", "Chơi mới", "Cách chơi", "Thoát" };
            _rows = new RawImage[titles.Length];
            _stations = new RawImage[titles.Length];
            _labels = new TMP_Text[titles.Length];
            _firstRowY = _saved == null ? 594 : 546;
            var line = Box(_options, "Route", 139, _firstRowY + 48, 6, 115 * (titles.Length - 1)).gameObject.AddComponent<RawImage>();
            line.color = Ink;
            line.raycastTarget = false;
            for (int i = 0; i < titles.Length; i++)
            {
                int index = i;
                int y = _firstRowY + 115 * index;
                _stations[i] = Picture(_options, _stop, 126, y + 32, 32, 32);
                _rows[i] = Picture(_options, _active, 189, y, 460, 96);
                _labels[i] = Text(_rows[i].transform, titles[i], 37, 0, 395, 96, _saved != null && i == 0 ? 38 : 43);
                var button = MakeButton(_rows[i]);
                button.onClick.AddListener(() => Choose(index));
            }
            _guide = Box(poster, "Guide", 120, 542, 610, 418);
            Text(_guide, "Giữ chuột trái ở một bên nhân vật\nđể đi về phía đó.\nNhấp vào hành khách để trò chuyện.\nGiữ chuột trên ghế để ngồi hoặc trên\nnhân vật để đứng dậy.", 0, 0, 600, 250, 31);
            var back = Picture(_guide, _active, 0, 263, 460, 96);
            Text(back.transform, "Quay lại", 37, 0, 340, 96, 43).color = Paper;
            _return = MakeButton(back);
            _return.onClick.AddListener(() => ShowGuide(false));
            _guide.gameObject.SetActive(false);
            _events.firstSelectedGameObject = _rows[0].gameObject;
            Highlight(0);
        }

        private void Update()
        {
            _elapsed += Time.unscaledDeltaTime;
            // Enter from the right and disappear behind the tree canopy before looping.
            float distance = Mathf.Repeat(840 + _elapsed * 155, 2880);
            _carriage.anchoredPosition = new Vector2(1050 - distance, 0);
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
            for (int i = 0; i < _rows.Length; i++)
            {
                bool selected = i == index;
                _rows[i].color = selected ? Color.white : Color.clear;
                _labels[i].color = selected ? Paper : Ink;
                _stations[i].texture = selected ? _here : _stop;
                var rect = _stations[i].rectTransform;
                float radius = selected ? 21 : 16;
                rect.sizeDelta = Vector2.one * (2 * radius);
                rect.anchoredPosition = new Vector2(142 - radius, radius - _firstRowY - 48 - 115 * i);
            }
        }

        private void Choose(int index)
        {
            if (_loading) return;
            if (index == _rows.Length - 1) Quit();
            else if (index == _rows.Length - 2) ShowGuide(true);
            else StartCoroutine(Board(index == 0 ? _saved : null));
        }

        private IEnumerator Board(DayCheckpoint checkpoint)
        {
            _loading = true;
            _canvas.GetComponent<GraphicRaycaster>().enabled = false;
            _events.SetSelectedGameObject(null);
            _events.firstSelectedGameObject = null;
            var shade = Box(_canvas.transform, "Boarding", 0, 0, 0, 0);
            shade.anchorMin = Vector2.zero;
            shade.anchorMax = Vector2.one;
            var fade = shade.gameObject.AddComponent<Image>();
            for (float t = 0; t < 1f; t += Time.unscaledDeltaTime / .18f)
            {
                fade.color = new Color(0, 0, 0, Mathf.SmoothStep(0, 1, t));
                yield return null;
            }
            fade.color = Color.black;
            yield return null;

            if (checkpoint == null) DayCarryOver.Clear();
            else checkpoint.PrepareScene();
            _canvas.SetActive(false);
            Destroy(_canvas);
            _gameplay.SetActive(true);
            Destroy(this);
        }

        internal static void Quit()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }

        private void ShowGuide(bool visible)
        {
            _options.gameObject.SetActive(!visible);
            _guide.gameObject.SetActive(visible);
            _events.SetSelectedGameObject(visible ? _return.gameObject : _rows[_rows.Length - 2].gameObject);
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
