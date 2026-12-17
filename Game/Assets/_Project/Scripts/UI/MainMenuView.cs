using System.Collections;
using CongQuaExpress.Core;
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
    public sealed class MainMenuView : MonoBehaviour
    {
        [SerializeField] private Texture2D _logo;
        [SerializeField] private Texture2D _morning;
        [SerializeField] private Texture2D _sunset;
        [SerializeField] private Texture2D _night;
        [SerializeField] private TMP_FontAsset _font;
        [SerializeField] private Sprite _pill;
        [SerializeField] private Sprite _amber;
        [SerializeField] private Sprite _panel;

        private static readonly Color32 Cream = new(255, 241, 230, 255);
        private static readonly Color32 Indigo = new(45, 52, 108, 255);
        private RectTransform _canvas;
        private RectTransform _scenery;
        private RectTransform _menu;
        private RectTransform _guide;
        private RawImage _current;
        private RawImage _next;
        private Texture2D[] _frames;
        private Button _help;
        private Button _back;
        private float _elapsed;
        private bool _loading;
        private AsyncOperation _sceneLoad;
        private ThreadPriority _previousLoadingPriority;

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

            _frames = new[] { _morning, _sunset, _night };
            _scenery = Box(_canvas, "Carriage", 0, 0, 1920, 1080);
            _current = Picture(_scenery, _morning, 1920, 1080);
            _next = Picture(_scenery, _sunset, 1920, 1080);
            _next.color = Color.clear;

            _menu = Box(_canvas, "Title", -485, 0, 800, 1000);
            Picture(_menu, _logo, 760, 507).rectTransform.anchoredPosition = new Vector2(0, 205);
            DayCheckpoint saved = DayCheckpoint.Read();
            var start = saved == null
                ? ActionButton(_menu, "Bắt đầu", -125, () => Play(null), true)
                : ActionButton(_menu, $"Tiếp tục · Ngày {saved.Day}", -80, () => Play(saved), true);
            if (saved != null) ActionButton(_menu, "Chơi mới", -200, () => Play(null));
            _help = ActionButton(_menu, "Cách chơi", saved == null ? -245 : -320, () => ShowGuide(true));
            ActionButton(_menu, "Thoát", saved == null ? -365 : -440, Quit);

            _guide = Box(_canvas, "Guide", -485, 0, 780, 690);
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
            float phase = _elapsed / 10f;
            int frame = Mathf.FloorToInt(phase) % _frames.Length;
            _current.texture = _frames[frame];
            _next.texture = _frames[(frame + 1) % _frames.Length];
            float fade = Mathf.InverseLerp(.72f, 1f, Mathf.Repeat(phase, 1f));
            _next.color = new Color(1, 1, 1, Mathf.SmoothStep(0, 1, fade));

            // Cover wider windows while keeping the passenger in frame on narrow screens.
            Vector2 size = _canvas.rect.size;
            float cover = Mathf.Max(size.x / 1920, size.y / 1080);
            _scenery.localScale = Vector3.one * cover * (1.035f + .015f * Mathf.Sin(_elapsed * .25f));
            float offset = (size.x - 1920 * cover) * .32f;
            _scenery.anchoredPosition = new Vector2(offset + 12 * Mathf.Sin(_elapsed * .31f),
                4 * Mathf.Sin(_elapsed * 1.7f) + 1.2f * Mathf.Sin(_elapsed * 4.1f));

            if (!_loading && _guide.gameObject.activeSelf && Keyboard.current?.escapeKey.wasPressedThisFrame == true)
                ShowGuide(false);
        }

        private void ShowGuide(bool visible)
        {
            _guide.gameObject.SetActive(visible);
            _menu.gameObject.SetActive(!visible);
            (visible ? _back : _help).Select();
        }

        private void Play(DayCheckpoint saved)
        {
            if (_loading) return;
            const string scene = "BaoEvent_Test";
            if (!Application.CanStreamedLevelBeLoaded(scene))
            {
                Debug.LogError($"Missing scene in build settings: {scene}");
                return;
            }
            _loading = true;
            StartCoroutine(BoardTrain(scene, saved));
        }

        private IEnumerator BoardTrain(string scene, DayCheckpoint saved)
        {
            _menu.gameObject.SetActive(false);
            var loading = Box(_canvas, "Loading", -485, 0, 460, 168);
            Skin(loading, _pill);
            Label(loading, "Đang lên tàu…", 16, 42, Cream);
            var track = Box(loading, "Loading track", 0, -39, 312, 6);
            track.gameObject.AddComponent<Image>().color = new Color(1f, 1f, 1f, .22f);
            var fill = Box(track, "Loading progress", 0, 0, 0, 6);
            fill.anchorMin = fill.anchorMax = new Vector2(0f, .5f);
            fill.pivot = new Vector2(0f, .5f);
            fill.gameObject.AddComponent<Image>().color = new Color32(248, 205, 158, 255);

            // Present the loading UI before Unity starts integrating the train scene.
            yield return null;
            _previousLoadingPriority = Application.backgroundLoadingPriority;
            Application.backgroundLoadingPriority = ThreadPriority.Low;
            _sceneLoad = SceneManager.LoadSceneAsync(scene, LoadSceneMode.Single);
            if (_sceneLoad == null)
            {
                Application.backgroundLoadingPriority = _previousLoadingPriority;
                Destroy(loading.gameObject);
                _menu.gameObject.SetActive(true);
                EventSystem.current?.firstSelectedGameObject?.GetComponent<Button>()?.Select();
                _loading = false;
                yield break;
            }

            _sceneLoad.allowSceneActivation = false;
            float shownProgress = 0f;
            while (_sceneLoad.progress < .9f || shownProgress < 1f)
            {
                float target = Mathf.Clamp01(_sceneLoad.progress / .9f);
                shownProgress = Mathf.MoveTowards(shownProgress, target, Time.unscaledDeltaTime * 4f);
                fill.sizeDelta = new Vector2(track.rect.width * shownProgress, 6f);
                yield return null;
            }

            // The first in-game shot fades in from black. Finish the menu fade before activation.
            RectTransform shade = Box(_canvas, "Boarding fade", 0, 0, 0, 0);
            SystemWindowView.Stretch(shade, 0);
            var fade = shade.gameObject.AddComponent<Image>();
            for (float t = 0f; t < 1f; t += Time.unscaledDeltaTime / .18f)
            {
                fade.color = new Color(0f, 0f, 0f, Mathf.SmoothStep(0f, 1f, t));
                yield return null;
            }
            fade.color = Color.black;
            yield return null;

            if (saved == null) DayCarryOver.Clear();
            else saved.PrepareScene();
            _sceneLoad.allowSceneActivation = true;
        }

        private void OnDestroy()
        {
            if (_sceneLoad == null) return;
            Application.backgroundLoadingPriority = _previousLoadingPriority;
            _sceneLoad.allowSceneActivation = true;
        }

        internal static void Quit()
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

        private Button ActionButton(Transform parent, string title, float y, UnityAction action, bool primary = false)
        {
            var rect = Box(parent, title, 0, y, 460, 136);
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
