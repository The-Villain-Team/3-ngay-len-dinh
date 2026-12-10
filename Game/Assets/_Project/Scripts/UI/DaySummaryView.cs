using System;
using CongQuaExpress.Systems;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace CongQuaExpress.UI
{
    /// <summary>
    /// End-of-day "Hệ thống Tích Đức" summary window (user 2026-12-06; greybox look and wording PROPOSED). Same manhwa system-window
    /// look as <see cref="SystemWindowView"/>: day title, one line per Merit award, the day's total against the threshold, and the
    /// result ("PHẦN THƯỞNG" or "HÌNH PHẠT", no concrete content yet, ST-05). The button "Tiếp tục" (or a click on the result) closes it.
    /// Mouse only, unscaled time, own overlay canvas. Built in code.
    /// </summary>
    public sealed class DaySummaryView : MonoBehaviour, IDaySummaryView
    {
        private const int MaxRows = 8;
        private const float OpenSeconds = 0.3f;

        private static readonly Color Gold = new Color(1f, 0.85f, 0.35f);
        private static readonly Color Red = new Color(1f, 0.38f, 0.38f);
        private static readonly Color Green = new Color(0.5f, 0.95f, 0.6f);

        private AudioSource _audio;
        private RectTransform _window;
        private CanvasGroup _group;
        private Image _dim;
        private TMP_Text _title;
        private TMP_Text _rows;
        private TMP_Text _more;
        private TMP_Text _total;
        private TMP_Text _result;
        private TMP_Text _resultNote;
        private Image _resultBack;
        private Action _closed;
        private float _time;
        private bool _open;

        public bool IsOpen => _open;

        public static DaySummaryView Create(Transform parent, TMP_FontAsset font)
        {
            var go = new GameObject("DaySummaryCanvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            go.transform.SetParent(parent, false);
            var canvas = go.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 940; // same layer as the opening system window: above the game UI and dev panel, below the day screen
            var scaler = go.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;
            DaySummaryView view = go.AddComponent<DaySummaryView>();
            view.Build(font);
            go.SetActive(false);
            return view;
        }

        public void Show(DaySummary summary, Action closed)
        {
            _closed = closed;
            Fill(summary);
            _open = true;
            _time = 0f;
            _group.alpha = 0f;
            gameObject.SetActive(true);
            _audio.PlayOneShot(SystemSounds.Clip(SystemSound.Error));
        }

        public void Hide()
        {
            _open = false;
            _closed = null;
            gameObject.SetActive(false);
        }

        private void Update()
        {
            if (!_open)
            {
                return;
            }

            _time += Time.unscaledDeltaTime;
            float k = Mathf.Clamp01(_time / OpenSeconds);
            float eased = 1f - (1f - k) * (1f - k);
            _window.localScale = new Vector3(Mathf.Lerp(1.1f, 1f, eased), Mathf.Lerp(0.05f, 1f, eased), 1f);
            _group.alpha = eased;
            _dim.color = new Color(0f, 0f, 0f, 0.55f * eased);
        }

        private void Close()
        {
            if (!_open)
            {
                return;
            }

            Action closed = _closed;
            Hide();
            closed?.Invoke();
        }

        private void Fill(DaySummary summary)
        {
            _title.text = "TỔNG KẾT NGÀY " + summary.Day;

            var builder = new System.Text.StringBuilder();
            int shown = Math.Min(MaxRows, summary.Rows.Count);
            for (int i = 0; i < shown; i++)
            {
                DaySummaryRow row = summary.Rows[i];
                string color = row.Value > 0 ? "#80F299" : "#FF6161";
                builder.Append(row.Label).Append("   <color=").Append(color).Append(">")
                    .Append(row.Value > 0 ? "+" : string.Empty).Append(row.Value).Append("</color>");
                if (i < shown - 1)
                {
                    builder.Append('\n');
                }
            }

            if (summary.Rows.Count == 0)
            {
                builder.Append("Hôm nay bạn chưa tích được Công đức nào.");
            }

            _rows.text = builder.ToString();
            _more.text = summary.Rows.Count > shown ? "… và " + (summary.Rows.Count - shown) + " mục khác" : string.Empty;

            _total.text = "Công đức hôm nay:  <b>" + summary.Total + "</b> / " + summary.Threshold;
            _total.color = summary.Eligible ? Green : Red;

            bool eligible = summary.Eligible;
            _result.text = eligible ? "PHẦN THƯỞNG" : "HÌNH PHẠT";
            _result.color = eligible ? Gold : Red;
            _resultBack.color = eligible ? new Color(0.35f, 0.28f, 0.05f, 0.9f) : new Color(0.3f, 0.05f, 0.05f, 0.9f);
            _resultNote.text = eligible ? "Đủ Công đức. (Nội dung phần thưởng sẽ được cập nhật)" : "Chưa đủ Công đức. (Nội dung hình phạt sẽ được cập nhật)";
        }

        // ----- building -----

        private void Build(TMP_FontAsset font)
        {
            _audio = gameObject.AddComponent<AudioSource>();
            _audio.playOnAwake = false;
            _audio.ignoreListenerPause = true;
            Color cyan = SystemWindowView.Cyan;

            // The dim layer also swallows every click behind the window.
            RectTransform dim = SystemWindowView.Rect("Dim", transform, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            _dim = dim.gameObject.AddComponent<Image>();
            _dim.color = Color.clear;

            const float width = 1000f;
            const float height = 760f;
            _window = SystemWindowView.Rect("Window", transform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(width, height));
            _group = _window.gameObject.AddComponent<CanvasGroup>();

            SystemWindowView.Fill("Glow2", _window, new Color(cyan.r, cyan.g, cyan.b, 0.07f), -34f);
            SystemWindowView.Fill("Glow", _window, new Color(cyan.r, cyan.g, cyan.b, 0.16f), -14f);
            SystemWindowView.Fill("Border", _window, cyan, -3f);
            SystemWindowView.Fill("Background", _window, SystemWindowView.Navy, 0f);

            RectTransform header = SystemWindowView.Rect("Header", _window, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0f, -70f), Vector2.zero);
            header.gameObject.AddComponent<Image>().color = SystemWindowView.HeaderColor;
            RectTransform line = SystemWindowView.Rect("Line", header, new Vector2(0f, 0f), new Vector2(1f, 0f), Vector2.zero, new Vector2(0f, 3f));
            line.gameObject.AddComponent<Image>().color = cyan;
            TMP_Text headerText = SystemWindowView.Label("Title", header, font, 40f, cyan, TextAlignmentOptions.Center);
            headerText.text = "[ " + OpeningSystemFlow.Title + " ]";
            headerText.fontStyle = FontStyles.Bold;
            SystemWindowView.Stretch(headerText.rectTransform, 0f);

            _title = SystemWindowView.Label("DayTitle", _window, font, 44f, Color.white, TextAlignmentOptions.Center);
            _title.fontStyle = FontStyles.Bold;
            Anchor(_title.rectTransform, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(40f, -150f), new Vector2(-40f, -85f));

            _rows = SystemWindowView.Label("Rows", _window, font, 32f, Color.white, TextAlignmentOptions.TopLeft);
            _rows.lineSpacing = 14f;
            _rows.richText = true;
            Anchor(_rows.rectTransform, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(70f, -400f), new Vector2(-70f, -160f));

            _more = SystemWindowView.Label("More", _window, font, 24f, new Color(0.7f, 0.85f, 0.95f), TextAlignmentOptions.Left);
            Anchor(_more.rectTransform, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(70f, -435f), new Vector2(-70f, -400f));

            _total = SystemWindowView.Label("Total", _window, font, 40f, Color.white, TextAlignmentOptions.Center);
            _total.richText = true;
            Anchor(_total.rectTransform, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(40f, -500f), new Vector2(-40f, -445f));

            RectTransform resultRect = SystemWindowView.Rect("ResultBack", _window, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 165f), new Vector2(820f, 150f));
            _resultBack = resultRect.gameObject.AddComponent<Image>();
            _resultBack.raycastTarget = false;
            _result = SystemWindowView.Label("Result", resultRect, font, 56f, Gold, TextAlignmentOptions.Center);
            _result.fontStyle = FontStyles.Bold;
            Anchor(_result.rectTransform, new Vector2(0f, 0.45f), new Vector2(1f, 1f), Vector2.zero, Vector2.zero);
            _resultNote = SystemWindowView.Label("ResultNote", resultRect, font, 26f, new Color(0.88f, 0.92f, 0.96f), TextAlignmentOptions.Center);
            Anchor(_resultNote.rectTransform, new Vector2(0f, 0f), new Vector2(1f, 0.45f), new Vector2(10f, 0f), new Vector2(-10f, 0f));

            RectTransform button = SystemWindowView.Rect("Continue", _window, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 55f), new Vector2(300f, 70f));
            Image image = button.gameObject.AddComponent<Image>();
            image.color = new Color(0.04f, 0.22f, 0.38f, 0.97f);
            Button click = button.gameObject.AddComponent<Button>();
            click.targetGraphic = image;
            click.onClick.AddListener(() =>
            {
                _audio.PlayOneShot(SystemSounds.Clip(SystemSound.Next));
                Close();
            });
            TMP_Text label = SystemWindowView.Label("Text", button, font, 32f, cyan, TextAlignmentOptions.Center);
            label.text = "Tiếp tục  >>";
            SystemWindowView.Stretch(label.rectTransform, 0f);

            _rows.raycastTarget = false;
        }

        private static void Anchor(RectTransform rect, Vector2 min, Vector2 max, Vector2 offsetMin, Vector2 offsetMax)
        {
            rect.anchorMin = min;
            rect.anchorMax = max;
            rect.offsetMin = offsetMin;
            rect.offsetMax = offsetMax;
        }
    }
}
