using System;
using System.Collections.Generic;
using CongQuaExpress.Systems;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace CongQuaExpress.UI
{
    /// <summary>
    /// The opening "Hệ thống Tích Đức" scene (DL-530): "Ting!" chimes, a manhwa-style system window that pops open with an error
    /// sound and a glitch, typed text, an activation bar, protagonist thoughts at the bottom, a "Bỏ qua" button. Mouse only: a click
    /// finishes the typing or goes on. Unscaled time. Built in code on its own overlay canvas (greybox look, timings PROPOSED).
    /// </summary>
    public sealed class SystemWindowView : MonoBehaviour, IOpeningSystemView
    {
        private const float StartDelay = 1.0f;
        private const float CharsPerSecond = 38f;
        private const float OpenSeconds = 0.35f;
        private const float CloseSeconds = 0.25f;
        private const float ActivationSeconds = 1.5f;
        private const float DimAlpha = 0.45f;

        internal static readonly Color Cyan = new Color(0.35f, 0.88f, 1f);
        internal static readonly Color Navy = new Color(0.02f, 0.07f, 0.16f, 0.94f);
        internal static readonly Color HeaderColor = new Color(0.04f, 0.22f, 0.38f, 0.97f);

        private readonly List<TMP_Text> _tings = new List<TMP_Text>();

        private AudioSource _audio;
        private Image _dim;
        private RectTransform _window;
        private CanvasGroup _windowGroup;
        private TMP_Text _body;
        private TMP_Text _after;
        private RectTransform _barRoot;
        private RectTransform _barFill;
        private TMP_Text _barPercent;
        private TMP_Text _hint;
        private GameObject _thoughtRoot;
        private TMP_Text _thought;
        private SystemMascotView _mascot;

        private IReadOnlyList<OpeningSystemStep> _steps;
        private Action<bool> _finished;
        private int _index = -1;
        private float _time;
        private float _typed;
        private int _lastTick;
        private TMP_Text _typing;
        private bool _windowOpen;
        private bool _quickChime;
        private float _startDelay = StartDelay;
        private Stage _stage;

        private enum Stage
        {
            Idle,
            Delay,
            Chime,
            Opening,
            Typing,
            Filling,
            TypingAfter,
            WaitClick,
            Closing,
            Ending,
        }

        public bool IsPlaying => _stage != Stage.Idle;

        /// <summary>Index of the current step (tests / debugging).</summary>
        public int StepIndex => _index;

        public static SystemWindowView Create(Transform parent, TMP_FontAsset font)
        {
            var go = new GameObject("SystemWindowCanvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            go.transform.SetParent(parent, false);
            var canvas = go.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 940; // above the game UI and the dev panel (900), below the day screen (950)
            var scaler = go.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;
            SystemWindowView view = go.AddComponent<SystemWindowView>();
            view.Build(font);
            go.SetActive(false);
            return view;
        }

        public void Play(IReadOnlyList<OpeningSystemStep> steps, Action<bool> finished)
        {
            _steps = steps ?? Array.Empty<OpeningSystemStep>();
            _finished = finished;
            _index = -1;
            _windowOpen = false;
            _startDelay = _steps.Count > 0 && _steps[0].Kind == OpeningSystemStepKind.QuickChime ? 0f : StartDelay;
            gameObject.SetActive(true);
            _window.gameObject.SetActive(false);
            _thoughtRoot.SetActive(false);
            _mascot.Hide();
            SetDim(0f);
            Enter(Stage.Delay);
        }

        public void Stop()
        {
            _stage = Stage.Idle;
            _finished = null;
            gameObject.SetActive(false);
        }

        /// <summary>"Bỏ qua": ends the scene at once.</summary>
        public void Skip()
        {
            if (_stage == Stage.Idle)
            {
                return;
            }

            PlaySound(SystemSound.Next);
            Finish(true);
        }

        /// <summary>A click anywhere: finishes the typing, or goes on when the step waits for a click.</summary>
        public void Advance()
        {
            switch (_stage)
            {
                case Stage.Typing:
                case Stage.TypingAfter:
                    _typed = _typing.text.Length;
                    _typing.maxVisibleCharacters = _typing.text.Length;
                    break;
                case Stage.WaitClick:
                    PlaySound(SystemSound.Next);
                    NextStep();
                    break;
            }
        }

        private void Update()
        {
            if (_stage == Stage.Idle)
            {
                return;
            }

            float dt = Time.unscaledDeltaTime;
            _time += dt;
            AnimateTings();
            if (_windowOpen && _stage != Stage.Opening && _stage != Stage.Closing)
            {
                _hint.alpha = _stage == Stage.WaitClick ? 0.55f + 0.45f * Mathf.Sin(_time * 5f) : 0f;
            }

            switch (_stage)
            {
                case Stage.Delay:
                    if (_time >= _startDelay)
                    {
                        NextStep();
                    }

                    break;
                case Stage.Chime:
                    UpdateChime();
                    break;
                case Stage.Opening:
                    UpdateOpening();
                    break;
                case Stage.Typing:
                case Stage.TypingAfter:
                    UpdateTyping(dt);
                    break;
                case Stage.Filling:
                    UpdateFilling();
                    break;
                case Stage.Closing:
                    float k = Mathf.Clamp01(_time / CloseSeconds);
                    _window.localScale = new Vector3(1f + 0.08f * k, Mathf.Lerp(1f, 0.02f, k), 1f);
                    _windowGroup.alpha = 1f - k;
                    SetDim(DimAlpha * (1f - k));
                    if (k >= 1f)
                    {
                        _window.gameObject.SetActive(false);
                        _windowOpen = false;
                        NextStep();
                    }

                    break;
                case Stage.Ending:
                    if (_time >= 0.2f)
                    {
                        Finish(false);
                    }

                    break;
            }
        }

        private void NextStep()
        {
            _index++;
            if (_index >= _steps.Count)
            {
                _thoughtRoot.SetActive(false);
                Enter(Stage.Ending);
                return;
            }

            OpeningSystemStep step = _steps[_index];
            if (step.Kind != OpeningSystemStepKind.Thought)
            {
                _thoughtRoot.SetActive(false);
            }

            switch (step.Kind)
            {
                case OpeningSystemStepKind.Chime:
                case OpeningSystemStepKind.QuickChime:
                    _quickChime = step.Kind == OpeningSystemStepKind.QuickChime;
                    Enter(Stage.Chime);
                    break;
                case OpeningSystemStepKind.Thought:
                    _thoughtRoot.SetActive(true);
                    StartTyping(_thought, step.Text, Stage.Typing);
                    break;
                case OpeningSystemStepKind.Window:
                case OpeningSystemStepKind.Activation:
                    ShowPage(step);
                    break;
                case OpeningSystemStepKind.CloseWindow:
                    if (_windowOpen)
                    {
                        PlaySound(SystemSound.Close);
                        _mascot.FlyOut(); // DL-561
                        Enter(Stage.Closing);
                    }
                    else
                    {
                        NextStep();
                    }

                    break;
            }
        }

        private void ShowPage(OpeningSystemStep step)
        {
            _body.text = step.Text;
            _body.maxVisibleCharacters = 0;
            _after.text = string.Empty;
            _barRoot.gameObject.SetActive(false);
            SetBar(0f);
            if (_windowOpen)
            {
                StartTyping(_body, step.Text, Stage.Typing);
                return;
            }

            _window.gameObject.SetActive(true);
            _windowOpen = true;
            PlaySound(SystemSound.Error);
            PlaySound(SystemSound.Glitch);
            _mascot.FlyIn(); // DL-561: the winged tyre comes with every system window
            Enter(Stage.Opening);
        }

        private void UpdateChime()
        {
            // "Ting!" at 0.0 s and 0.45 s, then on after 1.5 s; a quick chime: one "Ting!", on after 0.4 s.
            int tings = _quickChime ? Mathf.Min(1, _tings.Count) : _tings.Count;
            for (int i = 0; i < tings; i++)
            {
                float at = i * 0.45f;
                if (_time >= at && !_tings[i].gameObject.activeSelf)
                {
                    _tings[i].gameObject.SetActive(true);
                    _tings[i].alpha = 1f;
                    PlaySound(SystemSound.Ting);
                }
            }

            if (_time >= (_quickChime ? 0.4f : 1.5f))
            {
                NextStep();
            }
        }

        private void AnimateTings()
        {
            foreach (TMP_Text ting in _tings)
            {
                if (ting.gameObject.activeSelf)
                {
                    ting.alpha -= Time.unscaledDeltaTime * 0.7f;
                    ting.rectTransform.anchoredPosition += new Vector2(0f, 40f * Time.unscaledDeltaTime);
                    if (ting.alpha <= 0f)
                    {
                        ting.gameObject.SetActive(false);
                    }
                }
            }
        }

        private void UpdateOpening()
        {
            float k = Mathf.Clamp01(_time / OpenSeconds);
            float eased = 1f - (1f - k) * (1f - k);
            _window.localScale = new Vector3(Mathf.Lerp(1.12f, 1f, eased), Mathf.Lerp(0.02f, 1f, eased), 1f);
            bool flicker = k < 1f && Mathf.Repeat(_time * 37f, 1f) < 0.35f;
            _windowGroup.alpha = flicker ? 0.35f : 1f;
            float jitter = k < 1f ? (Mathf.PerlinNoise(_time * 60f, 0.3f) - 0.5f) * 36f * (1f - k) : 0f;
            _window.anchoredPosition = new Vector2(jitter, WindowY);
            SetDim(DimAlpha * eased);
            if (k >= 1f)
            {
                _window.localScale = Vector3.one;
                _windowGroup.alpha = 1f;
                StartTyping(_body, _body.text, Stage.Typing);
            }
        }

        private void UpdateTyping(float dt)
        {
            _typed += dt * CharsPerSecond;
            int visible = Mathf.Min(_typing.text.Length, Mathf.FloorToInt(_typed));
            _typing.maxVisibleCharacters = visible;
            if (visible / 2 != _lastTick / 2 && visible < _typing.text.Length && !char.IsWhiteSpace(_typing.text[visible]))
            {
                PlaySound(SystemSound.Type);
            }

            _lastTick = visible;
            if (visible < _typing.text.Length)
            {
                return;
            }

            OpeningSystemStep step = _steps[_index];
            if (_stage == Stage.Typing && step.Kind == OpeningSystemStepKind.Activation)
            {
                _barRoot.gameObject.SetActive(true);
                Enter(Stage.Filling);
                return;
            }

            Enter(Stage.WaitClick);
        }

        private void UpdateFilling()
        {
            float k = Mathf.Clamp01(_time / ActivationSeconds);
            // Uneven progress, like a loading bar that stalls for a moment.
            float shown = Mathf.Clamp01(k < 0.55f ? k * 1.2f : k < 0.75f ? 0.66f : 0.66f + (k - 0.75f) / 0.25f * 0.34f);
            SetBar(shown);
            if (k >= 1f)
            {
                SetBar(1f);
                PlaySound(SystemSound.Activated);
                StartTyping(_after, _steps[_index].After, Stage.TypingAfter);
            }
        }

        private void StartTyping(TMP_Text label, string text, Stage stage)
        {
            label.text = text ?? string.Empty;
            label.maxVisibleCharacters = 0;
            _typing = label;
            _typed = 0f;
            _lastTick = 0;
            Enter(stage);
        }

        private void Enter(Stage stage)
        {
            _stage = stage;
            _time = 0f;
        }

        private void Finish(bool skipped)
        {
            Action<bool> finished = _finished;
            _finished = null;
            _stage = Stage.Idle;
            gameObject.SetActive(false);
            finished?.Invoke(skipped);
        }

        private void SetBar(float value)
        {
            _barFill.anchorMax = new Vector2(Mathf.Clamp01(value), 1f);
            _barPercent.text = Mathf.RoundToInt(value * 100f) + "%";
        }

        private void SetDim(float alpha)
        {
            _dim.color = new Color(0f, 0f, 0f, alpha);
        }

        private void PlaySound(SystemSound sound)
        {
            if (_audio != null)
            {
                _audio.PlayOneShot(SystemSounds.Clip(sound));
            }
        }

        // ----- building -----

        private const float WindowY = 70f;

        private void Build(TMP_FontAsset font)
        {
            _audio = gameObject.AddComponent<AudioSource>();
            _audio.playOnAwake = false;
            _audio.ignoreListenerPause = true;

            // The dim layer also catches every click on the screen.
            RectTransform dim = Rect("Dim", transform, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            _dim = dim.gameObject.AddComponent<Image>();
            _dim.color = Color.clear;
            dim.gameObject.AddComponent<ClickCatcher>().Clicked = Advance;

            // Floating "Ting!" words.
            Vector2[] tingSpots = { new Vector2(-420f, 260f), new Vector2(380f, 300f) };
            foreach (Vector2 spot in tingSpots)
            {
                TMP_Text ting = Label("Ting", transform, font, 64f, Cyan, TextAlignmentOptions.Center);
                ting.text = "Ting!";
                ting.fontStyle = FontStyles.Bold | FontStyles.Italic;
                ting.rectTransform.sizeDelta = new Vector2(400f, 100f);
                ting.rectTransform.anchoredPosition = spot;
                ting.gameObject.SetActive(false);
                _tings.Add(ting);
            }

            BuildWindow(font);
            _mascot = SystemMascotView.Create(transform);
            BuildThought(font);
            BuildSkip(font);
        }

        private void BuildWindow(TMP_FontAsset font)
        {
            const float width = 1000f;
            const float height = 470f;
            _window = Rect("Window", transform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(width, height));
            _window.anchoredPosition = new Vector2(0f, WindowY);
            _windowGroup = _window.gameObject.AddComponent<CanvasGroup>();
            _windowGroup.blocksRaycasts = false;

            Fill("Glow2", _window, new Color(Cyan.r, Cyan.g, Cyan.b, 0.07f), -34f);
            Fill("Glow", _window, new Color(Cyan.r, Cyan.g, Cyan.b, 0.16f), -14f);
            Fill("Border", _window, Cyan, -3f);
            Fill("Background", _window, Navy, 0f);

            // Header strip with a "!" badge and the title.
            RectTransform header = Rect("Header", _window, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0f, -70f), Vector2.zero);
            header.gameObject.AddComponent<Image>().color = HeaderColor;
            RectTransform line = Rect("Line", header, new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(0f, 0f), new Vector2(0f, 3f));
            line.gameObject.AddComponent<Image>().color = Cyan;

            RectTransform badge = Rect("Badge", header, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), Vector2.zero, new Vector2(38f, 38f));
            badge.anchoredPosition = new Vector2(48f, 0f);
            badge.localRotation = Quaternion.Euler(0f, 0f, 45f);
            badge.gameObject.AddComponent<Image>().color = Cyan;
            TMP_Text mark = Label("Mark", header, font, 34f, Navy, TextAlignmentOptions.Center);
            mark.text = "!";
            mark.fontStyle = FontStyles.Bold;
            mark.rectTransform.anchorMin = mark.rectTransform.anchorMax = new Vector2(0f, 0.5f);
            mark.rectTransform.sizeDelta = new Vector2(40f, 50f);
            mark.rectTransform.anchoredPosition = new Vector2(48f, 0f);

            TMP_Text title = Label("Title", header, font, 40f, Cyan, TextAlignmentOptions.Center);
            title.text = "[ " + OpeningSystemFlow.Title + " ]";
            title.fontStyle = FontStyles.Bold;
            Stretch(title.rectTransform, 0f);

            // Body.
            _body = Label("Body", _window, font, 36f, Color.white, TextAlignmentOptions.TopLeft);
            Stretch(_body.rectTransform, 0f);
            _body.rectTransform.offsetMin = new Vector2(60f, 140f);
            _body.rectTransform.offsetMax = new Vector2(-60f, -100f);
            _body.lineSpacing = 12f;

            _after = Label("After", _window, font, 38f, Cyan, TextAlignmentOptions.Left);
            _after.fontStyle = FontStyles.Bold;
            _after.rectTransform.anchorMin = new Vector2(0f, 0f);
            _after.rectTransform.anchorMax = new Vector2(1f, 0f);
            _after.rectTransform.offsetMin = new Vector2(60f, 60f);
            _after.rectTransform.offsetMax = new Vector2(-60f, 110f);

            // Activation bar.
            _barRoot = Rect("Bar", _window, new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(60f, 130f), new Vector2(-60f, 160f));
            _barRoot.offsetMin = new Vector2(60f, 125f);
            _barRoot.offsetMax = new Vector2(-170f, 155f);
            Fill("BarBorder", _barRoot, Cyan, -2f);
            Fill("BarBack", _barRoot, new Color(0.01f, 0.03f, 0.07f, 1f), 0f);
            _barFill = Rect("BarFill", _barRoot, Vector2.zero, new Vector2(0f, 1f), new Vector2(3f, 3f), new Vector2(-3f, -3f));
            _barFill.offsetMin = new Vector2(3f, 3f);
            _barFill.offsetMax = new Vector2(-3f, -3f);
            _barFill.gameObject.AddComponent<Image>().color = Cyan;
            _barPercent = Label("Percent", _barRoot, font, 32f, Cyan, TextAlignmentOptions.Left);
            _barPercent.rectTransform.anchorMin = new Vector2(1f, 0f);
            _barPercent.rectTransform.anchorMax = new Vector2(1f, 1f);
            _barPercent.rectTransform.offsetMin = new Vector2(16f, -10f);
            _barPercent.rectTransform.offsetMax = new Vector2(120f, 10f);
            _barRoot.gameObject.SetActive(false);

            _hint = Label("Hint", _window, font, 24f, new Color(0.7f, 0.85f, 0.95f), TextAlignmentOptions.BottomRight);
            _hint.text = "Nhấn chuột để tiếp tục";
            _hint.rectTransform.anchorMin = new Vector2(1f, 0f);
            _hint.rectTransform.anchorMax = new Vector2(1f, 0f);
            _hint.rectTransform.sizeDelta = new Vector2(420f, 40f);
            _hint.rectTransform.anchoredPosition = new Vector2(-230f, 28f);
            _hint.alpha = 0f;

            _window.gameObject.SetActive(false);
        }

        private void BuildThought(TMP_FontAsset font)
        {
            RectTransform root = Rect("Thought", transform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), Vector2.zero, new Vector2(1200f, 130f));
            root.anchoredPosition = new Vector2(0f, 110f);
            Image back = root.gameObject.AddComponent<Image>();
            back.color = new Color(0f, 0f, 0f, 0.72f);
            back.raycastTarget = false;
            _thought = Label("Text", root, font, 38f, new Color(0.88f, 0.88f, 0.92f), TextAlignmentOptions.Center);
            _thought.fontStyle = FontStyles.Italic;
            Stretch(_thought.rectTransform, 20f);
            _thoughtRoot = root.gameObject;
            _thoughtRoot.SetActive(false);
        }

        private void BuildSkip(TMP_FontAsset font)
        {
            RectTransform rect = Rect("Skip", transform, new Vector2(1f, 1f), new Vector2(1f, 1f), Vector2.zero, new Vector2(200f, 60f));
            rect.anchoredPosition = new Vector2(-130f, -60f);
            Image image = rect.gameObject.AddComponent<Image>();
            image.color = new Color(0.02f, 0.07f, 0.16f, 0.8f);
            Button button = rect.gameObject.AddComponent<Button>();
            button.targetGraphic = image;
            button.onClick.AddListener(Skip);
            TMP_Text label = Label("Text", rect, font, 28f, Cyan, TextAlignmentOptions.Center);
            label.text = "Bỏ qua  >>";
            Stretch(label.rectTransform, 0f);
        }

        internal static RectTransform Rect(string name, Transform parent, Vector2 anchorMin, Vector2 anchorMax, Vector2 offsetMin, Vector2 offsetMaxOrSize)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            var rect = (RectTransform)go.transform;
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            if (anchorMin == anchorMax)
            {
                rect.sizeDelta = offsetMaxOrSize;
                rect.anchoredPosition = offsetMin;
            }
            else
            {
                rect.offsetMin = offsetMin;
                rect.offsetMax = offsetMaxOrSize;
            }

            return rect;
        }

        /// <summary>A child image filling the parent, grown outwards by −<paramref name="inset"/> (negative = larger).</summary>
        internal static void Fill(string name, Transform parent, Color color, float inset)
        {
            RectTransform rect = Rect(name, parent, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            Stretch(rect, inset);
            Image image = rect.gameObject.AddComponent<Image>();
            image.color = color;
            image.raycastTarget = false;
        }

        internal static void Stretch(RectTransform rect, float inset)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = new Vector2(inset, inset);
            rect.offsetMax = new Vector2(-inset, -inset);
        }

        internal static TMP_Text Label(string name, Transform parent, TMP_FontAsset font, float size, Color color, TextAlignmentOptions alignment)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            TextMeshProUGUI label = go.AddComponent<TextMeshProUGUI>();
            if (font != null)
            {
                label.font = font;
            }

            UiText.ShowLiterally(label);
            label.fontSize = size;
            label.color = color;
            label.alignment = alignment;
            label.raycastTarget = false;
            label.textWrappingMode = TextWrappingModes.Normal;
            return label;
        }

        /// <summary>Forwards a click on the full-screen layer.</summary>
        private sealed class ClickCatcher : MonoBehaviour, IPointerClickHandler
        {
            public Action Clicked;

            public void OnPointerClick(PointerEventData eventData)
            {
                if (eventData.button == PointerEventData.InputButton.Left)
                {
                    Clicked?.Invoke();
                }
            }
        }
    }
}
