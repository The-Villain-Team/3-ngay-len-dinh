using CongQuaExpress.Core;
using CongQuaExpress.Systems;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace CongQuaExpress.UI
{
    public sealed class GameSettingsView : MonoBehaviour
    {
        private const string VolumeKey = "audio.masterPercent";
        private static readonly Color Cream = new Color32(255, 241, 230, 255);
        private static readonly Color Navy = new Color32(41, 52, 77, 255);
        private static readonly Color Amber = new Color32(248, 205, 158, 255);
        private static readonly Vector2 Center = new(.5f, .5f);
        private StorySystemsHost _story;
        private GameStateHost _state;
        private DayCheckpoint _checkpoint;
        private TMP_FontAsset _font;
        private static readonly Color Muted = new Color32(99, 84, 71, 255);
        private static readonly Color Rule = new Color32(209, 192, 163, 255);
        private static readonly Color Sand = new Color32(231, 212, 180, 255);
        private RectTransform _ticket;
        private CanvasGroup _fade;
        private Slider _slider;
        private float _reveal;
        private Button _open, _resume, _cancel;
        private RectTransform _overlay, _settings, _confirm;
        private TMP_Text _volume, _saveCaption, _guideNumber;
        private Button _controls;
        private RectTransform _guide;
        private GameObject[] _pages;
        private int _page;
        private InputLockHandle _lock;
        private float _previousScale;
        private int _previousOrder;
        public bool IsOpen => _lock != null;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void ApplyVolume() => AudioListener.volume = Mathf.Clamp(PlayerPrefs.GetInt(VolumeKey, 100), 0, 100) / 100f;

        public void Build(StorySystemsHost story, GameStateHost state, DayCheckpoint checkpoint, TMP_FontAsset font)
        {
            _story = story;
            _state = state;
            _checkpoint = checkpoint;
            _font = font;
            var opener = Box(transform, "Cài đặt", 0, 0, 76, 76);
            opener.anchorMin = opener.anchorMax = Vector2.one;
            opener.anchoredPosition = new Vector2(-61, -60);
            opener.localScale = Vector3.one * 0.82f;
            var gear = Picture(opener, "SettingsGear");
            _open = opener.gameObject.AddComponent<Button>();
            _open.targetGraphic = gear;
            _open.onClick.AddListener(Open);
            Tint(_open);
            _open.gameObject.SetActive(false);

            _overlay = SystemWindowView.Rect("Pause backdrop", transform, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            _overlay.gameObject.AddComponent<Image>().color = new Color(.046f, .063f, .11f, .76f);
            _fade = _overlay.gameObject.AddComponent<CanvasGroup>();
            _ticket = Box(_overlay, "Vé hành trình", 0, 0, 920, 540);
            Picture(_ticket, "SettingsRailTicket").raycastTarget = false;
            Label(_ticket, "NGÀY", -332, 201, 190, 24, Amber, TextAlignmentOptions.Center);
            Label(_ticket, checkpoint.Day.ToString("00"), -332, 145, 180, 72, Cream, TextAlignmentOptions.Center);

            _settings = Box(_ticket, "Settings", 130, 0, 562, 490);
            Label(_settings, "Cài đặt", 0, 195, 562, 51, Navy).fontStyle = FontStyles.Bold;
            Bar(_settings, 0, 150, 562, 2, Rule);
            Label(_settings, "Âm lượng", -105, 104, 352, 31, Navy);
            _volume = Label(_settings, "", 222, 104, 118, 27, Muted, TextAlignmentOptions.Right);
            _slider = VolumeSlider();
            Bar(_settings, 0, 13, 562, 2, Rule);
            _controls = Action(_settings, "Điều khiển", 0, -65, 562, () => ShowGuide(true));
            Bar(_settings, 0, -142, 562, 2, Rule);
            var save = Action(_settings, "Lưu game", -192, -196, 178, Save);
            _saveCaption = save.GetComponentInChildren<TMP_Text>();
            var exit = Action(_settings, "Thoát game", 0, -196, 178, () => Confirm(true));
            _resume = Action(_settings, "Chơi tiếp", 192, -196, 178, Close, true);
            Link(_slider, _controls, save, exit, _resume);
            var nav = _slider.navigation;
            nav.selectOnLeft = nav.selectOnRight = null;
            _slider.navigation = nav;

            _confirm = Box(_ticket, "Quit confirmation", 130, 0, 562, 490);
            Label(_confirm, "Thoát game?", 0, 129, 562, 48, Navy).fontStyle = FontStyles.Bold;
            Bar(_confirm, 0, 80, 562, 2, Rule);
            Label(_confirm, "Tiến trình sau mốc đã lưu sẽ mất.", 0, 17, 562, 30, Muted);
            _cancel = Action(_confirm, "Ở lại", -173, -139, 216, () => Confirm(false), true);
            var quit = Action(_confirm, "Thoát game", 173, -139, 216, MainMenuView.Quit);
            Link(_cancel, quit);
            _overlay.gameObject.SetActive(false);
        }

        private void Update()
        {
            bool available = !IsOpen && _story.CanSkipDay;
            _open.gameObject.SetActive(available);
            if (IsOpen)
            {
                _reveal = Mathf.MoveTowards(_reveal, 1f, Time.unscaledDeltaTime * 7f);
                LayoutTicket();
            }
            if (Keyboard.current?.escapeKey.wasPressedThisFrame != true) return;
            if (IsOpen && _guide != null && _guide.gameObject.activeSelf) ShowGuide(false);
            else if (IsOpen && _confirm.gameObject.activeSelf) Confirm(false);
            else if (IsOpen) Close();
            else if (available) Open();
        }

        private void Open()
        {
            if (IsOpen || !_story.CanSkipDay) return;
            _lock = _state.InputLock.Acquire(InputLockReason.Settings, this);
            _previousScale = Time.timeScale;
            Time.timeScale = 0;
            var canvas = GetComponent<Canvas>();
            _previousOrder = canvas.sortingOrder;
            canvas.sortingOrder = 2000;
            _open.gameObject.SetActive(false);
            _overlay.gameObject.SetActive(true);
            _reveal = 0;
            LayoutTicket();
            int percent = Mathf.RoundToInt(AudioListener.volume * 100);
            _slider.SetValueWithoutNotify(percent);
            _volume.text = $"{percent}%";
            _saveCaption.text = "Lưu game";
            Confirm(false);
        }

        private void Confirm(bool visible)
        {
            _confirm.gameObject.SetActive(visible);
            _settings.gameObject.SetActive(!visible);
            (visible ? _cancel : _resume).Select();
        }

        private void ShowGuide(bool visible)
        {
            if (_guide == null) BuildGuide();
            _guide.gameObject.SetActive(visible);
            _settings.gameObject.SetActive(!visible);
            if (visible)
            {
                SetPage(0);
                _guide.GetComponentInChildren<Button>().Select();
            }
            else _controls.Select();
        }

        private void BuildGuide()
        {
            _guide = Box(_ticket, "Controls", 130, 0, 562, 490);
            Label(_guide, "Điều khiển", -41, 202, 480, 46, Navy).fontStyle = FontStyles.Bold;
            _guideNumber = Label(_guide, "", 226, 202, 110, 25, Muted, TextAlignmentOptions.Right);
            Bar(_guide, 0, 161, 562, 2, Rule);
            _pages = new[]
            {
                GuidePage("ControlsWalk", "Di chuyển", "Giữ A để đi trái, D để đi phải.", "A", "D"),
                GuidePage("ControlsSit", "Ngồi xuống", "Đứng gần ghế trống rồi nhấn S.", "S"),
                GuidePage("ControlsStand", "Đứng dậy", "Khi đang ngồi, nhấn W để đứng dậy.", "W"),
                GuidePage("ControlsTalk", "Tương tác", "Bấm vào hành khách ở gần để trò chuyện. Khi có biểu tượng kính lúp, bấm vào để Investigate.", null),
                GuidePage("InvestigateHover", "Investigate · Tìm điểm", "Rê chuột qua nhân vật để tìm chi tiết sáng lên.", null),
                GuidePage("InvestigateHold", "Investigate · Xem chi tiết", "Giữ chuột trái trên điểm sáng đến khi hiện kết quả. Mỗi lần hoàn tất tốn một lượt.", null),
                GuidePage("InvestigateExit", "Investigate · Quay lại", "Esc đóng kết quả trước, rồi thoát. Khi chưa mở kết quả, có thể bấm ngoài khung để thoát.", "Esc", null, 60)
            };
            var next = Action(_guide, ">", 241, -196, 80, () => SetPage(_page + 1));
            var prev = Action(_guide, "<", 143, -196, 80, () => SetPage(_page - 1));
            var back = Action(_guide, "Quay lại", -196, -196, 170, () => ShowGuide(false));
            Link(back, prev, next);
        }

        private GameObject GuidePage(string resource, string title, string instruction, string key, string secondKey = null, float keyWidth = 40)
        {
            var page = Box(_guide, title, 0, 0, 562, 350);
            Picture(Box(page, title, 0, 47, 562, 200), resource).raycastTarget = false;
            Label(page, title, 0, -87, 562, 29, Navy).fontStyle = FontStyles.Bold;
            GuideIcon(page, -281 + keyWidth / 2, key, keyWidth);
            float left = -266 + keyWidth;
            if (secondKey != null)
            {
                GuideIcon(page, -213, secondKey, 40);
                left += 48;
            }
            Label(page, instruction, (left + 281) / 2, -134, 281 - left, 23, Muted);
            return page.gameObject;
        }

        private void GuideIcon(Transform page, float x, string key, float width)
        {
            var rect = Box(page, key ?? "Chuột trái", x, -134, width, 40);
            var icon = rect.gameObject.AddComponent<Image>();
            icon.sprite = key == null ? MovementHintView.MouseSprite() : MovementHintView.KeySprite();
            icon.color = Navy;
            icon.preserveAspect = key == null;
            icon.raycastTarget = false;
            if (key != null) Label(rect, key, 0, 2, width, 23, Navy, TextAlignmentOptions.Center);
        }

        private void SetPage(int index)
        {
            _page = (index + _pages.Length) % _pages.Length;
            for (int i = 0; i < _pages.Length; i++) _pages[i].SetActive(i == _page);
            _guideNumber.text = $"{_page + 1} / {_pages.Length}";
        }

        private void LayoutTicket()
        {
            float fit = Mathf.Min(1f, (_overlay.rect.width - 32f) / 920f, (_overlay.rect.height - 32f) / 540f);
            float ease = 1f - (1f - _reveal) * (1f - _reveal);
            _ticket.localScale = Vector3.one * Mathf.Max(.01f, fit);
            _ticket.anchoredPosition = new Vector2(0, Mathf.Lerp(-14f, 0, ease));
            _fade.alpha = ease;
        }

        private void ChangeVolume(float value)
        {
            int percent = Mathf.RoundToInt(value);
            AudioListener.volume = percent / 100f;
            _volume.text = $"{percent}%";
            PlayerPrefs.SetInt(VolumeKey, percent);
        }
        private void Save()
        {
            _checkpoint.Save();
            _saveCaption.text = "Đã lưu";
        }

        private void Close()
        {
            if (!IsOpen) return;
            _overlay.gameObject.SetActive(false);
            GetComponent<Canvas>().sortingOrder = _previousOrder;
            Time.timeScale = _previousScale;
            PlayerPrefs.Save();
            _lock.Dispose();
            _lock = null;
            EventSystem.current?.SetSelectedGameObject(null);
        }

        private void OnDisable() => Close();

        private static RectTransform Box(Transform parent, string name, float x, float y, float w, float h)
            => SystemWindowView.Rect(name, parent, Center, Center, new Vector2(x, y), new Vector2(w, h));

        private TMP_Text Label(Transform parent, string title, float x, float y, float width, float size, Color color,
            TextAlignmentOptions align = TextAlignmentOptions.Left)
        {
            var area = Box(parent, "Caption", x, y, width, Mathf.Max(60f, size * 1.4f));
            var text = SystemWindowView.Label("Text", area, _font, size, color, align);
            SystemWindowView.Stretch(text.rectTransform, 0);
            text.text = title;
            return text;
        }

        private static RawImage Picture(RectTransform rect, string resource)
        {
            var image = rect.gameObject.AddComponent<RawImage>();
            image.texture = Resources.Load<Texture2D>(resource);
            return image;
        }

        private static RectTransform Bar(Transform parent, float x, float y, float w, float h, Color color)
        {
            var rect = Box(parent, "Rule", x, y, w, h);
            var image = rect.gameObject.AddComponent<Image>();
            image.color = color;
            image.raycastTarget = false;
            return rect;
        }

        private Slider VolumeSlider()
        {
            var hit = Box(_settings, "Âm lượng", 0, 54, 562, 52);
            hit.gameObject.AddComponent<Image>().color = Color.clear;
            var track = Bar(hit, 0, 0, 538, 7, Rule);
            var fill = Bar(track, 0, 0, 0, 0, Navy);
            SystemWindowView.Stretch(fill, 0);
            var travel = Box(hit, "Handle travel", 0, 0, 538, 30);
            var handle = Bar(travel, 0, 0, 24, 30, new Color32(171, 102, 55, 255));
            handle.sizeDelta = new Vector2(24, 0);
            var slider = hit.gameObject.AddComponent<Slider>();
            slider.fillRect = fill;
            slider.handleRect = handle;
            slider.targetGraphic = handle.GetComponent<Image>();
            slider.minValue = 0;
            slider.maxValue = 100;
            slider.wholeNumbers = true;
            slider.onValueChanged.AddListener(ChangeVolume);
            Tint(slider);
            return slider;
        }

        private Button Action(Transform parent, string title, float x, float y, float width, UnityAction action, bool primary = false)
        {
            var rect = Box(parent, title, x, y, width, 62);
            var face = rect.gameObject.AddComponent<Image>();
            face.color = primary ? Navy : Sand;
            var button = rect.gameObject.AddComponent<Button>();
            button.targetGraphic = face;
            button.onClick.AddListener(action);
            Tint(button);
            Label(rect, title, 0, 0, width, 27, primary ? Cream : Navy, TextAlignmentOptions.Center).fontStyle = FontStyles.Bold;
            return button;
        }

        private static void Tint(Selectable control)
        {
            var colors = control.colors;
            colors.highlightedColor = colors.selectedColor = new Color(1f, .83f, .61f);
            colors.pressedColor = new Color(.79f, .66f, .52f);
            control.colors = colors;
        }
        private static void Link(params Selectable[] buttons)
        {
            for (int i = 0; i < buttons.Length; i++)
            {
                var next = buttons[(i + 1) % buttons.Length];
                var previous = buttons[(i + buttons.Length - 1) % buttons.Length];
                buttons[i].navigation = new Navigation { mode = Navigation.Mode.Explicit,
                    selectOnRight = next, selectOnDown = next, selectOnLeft = previous, selectOnUp = previous };
            }
        }
    }
}
