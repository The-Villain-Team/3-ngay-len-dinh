using System;
using System.Collections.Generic;
using CongQuaExpress.Systems;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace CongQuaExpress.UI
{
    /// <summary>DL-564: sprites of the game's UI kit (UI skin v1, DL-555) used by the system window. Missing sprites fall back to flat
    /// colours.</summary>
    [Serializable]
    public sealed class SystemWindowSkin
    {
        [Tooltip("UI_Kit_Panel (9-slice, 28 px shadow margin at 1x).")]
        public Sprite Panel;
        [Tooltip("UI_Kit_PillAmber (9-slice, 18 px shadow margin).")]
        public Sprite PillAmber;
        [Tooltip("UI_Kit_PillOutline.")]
        public Sprite PillOutline;
        [Tooltip("UI_Hud_IconMerit (lotus).")]
        public Sprite Lotus;
        [Tooltip("UI_Kit_IconMouseLeft.")]
        public Sprite Mouse;
        [Tooltip("UI_Thought_Panel.")]
        public Sprite ThoughtPanel;

        internal Image ButtonFace(RectTransform root, bool primary)
        {
            // Keep the baked shadow outside the clickable area.
            root.gameObject.AddComponent<Image>().color = Color.clear;
            var face = SystemWindowView.Skinned("Face", root, primary ? PillAmber : PillOutline,
                primary ? SystemWindowView.Amber : MinigameFrame.Navy, 18f);
            root.gameObject.AddComponent<ChoiceButtonSkin>().UseScaleOnly();
            return face;
        }
    }

    /// <summary>
    /// The opening "Hệ thống Tích Đức" scene (DL-530): "Ting!" chimes, a system window that pops open with an error
    /// sound and a glitch, typed text, an activation bar, protagonist thoughts at the bottom (no skip button since DL-569). Mouse only: a click
    /// finishes the typing or goes on. Unscaled time. Built in code on its own overlay canvas, skinned with the game's UI kit (DL-564; timings PROPOSED).
    /// </summary>
    public sealed class SystemWindowView : MonoBehaviour, IOpeningSystemView
    {
        private const float StartDelay = 1.0f;
        private const float CharsPerSecond = 38f;
        private const float OpenSeconds = 0.35f;
        private const float CloseSeconds = 0.25f;
        private const float ActivationSeconds = 1.5f;
        private const float DimAlpha = 0.5f;

        // UI skin v1 palette (DL-555).
        private static readonly Color Cream = new Color32(0xFF, 0xF1, 0xE6, 0xFF);
        internal static readonly Color Amber = new Color32(0xF8, 0xCD, 0x9E, 0xFF);
        private static readonly Color InkNavy = new Color32(0x2D, 0x34, 0x6C, 0xFF);
        private static readonly Color DimNavy = new Color32(0x1B, 0x1F, 0x48, 0xFF);
        private static readonly Color PanelNavy = new Color32(0x33, 0x3A, 0x73, 0xF0);

        /// <summary>DL-563: the mascot shows up this long before the window opens.</summary>
        public const float MascotLeadSeconds = 3f;

        /// <summary>DL-563: in a thought right before a window, the mascot pops in this long after the thought starts; the window then
        /// opens by itself <see cref="MascotLeadSeconds"/> later (no click).</summary>
        public const float MascotAfterThoughtSeconds = 2.2f;

        /// <summary>The mascot starts rising to its spot above the window this long before the window opens.</summary>
        public const float MascotRiseSeconds = 0.9f;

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
        private CanvasGroup _hintGroup;
        private SystemWindowSkin _skin;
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
        private bool _summonInThought;
        private float _stepTime;
        private float _startDelay = StartDelay;
        private bool _fast;

        /// <summary>Fast play (a <see cref="OpeningSystemStepKind.FastChime"/> first step): mascot lead, typing and pop (user 2026-12-13).</summary>
        public const float FastMascotLeadSeconds = 0.5f;
        public const float FastCharsPerSecond = 75f;
        public const float FastOpenSeconds = 0.2f;

        private float MascotLead => _fast ? FastMascotLeadSeconds : MascotLeadSeconds;
        private Stage _stage;

        private enum Stage
        {
            Idle,
            Delay,
            Chime,
            Summoning,
            Opening,
            Typing,
            Filling,
            TypingAfter,
            WaitClick,
            Closing,
            Ending,
        }

        public bool IsPlaying => _stage != Stage.Idle;

        /// <summary>Raised when a step begins (presentation hooks, e.g. the protagonist's acting in the opening scene).</summary>
        public event Action<OpeningSystemStep> StepStarted;

        /// <summary>Index of the current step (tests / debugging).</summary>
        public int StepIndex => _index;

        public static SystemWindowView Create(Transform parent, TMP_FontAsset font, SystemMascotArt mascotArt = null, SystemWindowSkin skin = null)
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
            view._skin = skin;
            view.Build(font, mascotArt);
            go.SetActive(false);
            return view;
        }

        public void Play(IReadOnlyList<OpeningSystemStep> steps, Action<bool> finished)
        {
            _steps = steps ?? Array.Empty<OpeningSystemStep>();
            _finished = finished;
            _index = -1;
            _windowOpen = false;
            _fast = _steps.Count > 0 && _steps[0].Kind == OpeningSystemStepKind.FastChime;
            _startDelay = _steps.Count > 0 && (_steps[0].Kind == OpeningSystemStepKind.QuickChime || _fast) ? 0f : StartDelay;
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

        /// <summary>Ends the scene at once (dev panel / tests; the on-screen "Bỏ qua" button was removed, DL-569).</summary>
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
            _stepTime += dt;
            AnimateTings();
            // DL-563: shortly before the window opens the mascot rises (and grows) to its spot above the window, so the opening
            // window never runs into it.
            if (_mascot.IsShown && !_windowOpen && (_stage == Stage.Summoning || _summonInThought)
                && _mascot.ShownSeconds >= MascotLead - MascotRiseSeconds)
            {
                _mascot.MoveTo(SystemMascotView.RestPosition, SystemMascotView.RestSwing, SystemMascotView.RestScale);
            }

            if (_summonInThought)
            {
                if (!_mascot.IsShown && _stepTime >= MascotAfterThoughtSeconds)
                {
                    _mascot.Appear(SystemMascotView.FreePosition, SystemMascotView.FreeSwing);
                }

                if (_stage == Stage.WaitClick && _mascot.IsShown && _mascot.ShownSeconds >= MascotLead)
                {
                    NextStep(); // the window comes by itself
                    return;
                }
            }

            if (_windowOpen && _stage != Stage.Opening && _stage != Stage.Closing)
            {
                _hintGroup.alpha = _stage == Stage.WaitClick ? 0.6f + 0.4f * Mathf.Sin(_time * 4f) : 0f;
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
                case Stage.Summoning:
                    if (_mascot.ShownSeconds >= MascotLead || !_mascot.IsShown)
                    {
                        OpenWindow();
                    }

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
                    _window.localScale = Vector3.one * Mathf.Lerp(1f, 0.9f, k);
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
            _stepTime = 0f;
            _summonInThought = step.Kind == OpeningSystemStepKind.Thought && !_windowOpen && _index + 1 < _steps.Count
                && (_steps[_index + 1].Kind == OpeningSystemStepKind.Window || _steps[_index + 1].Kind == OpeningSystemStepKind.Activation);
            if (step.Kind != OpeningSystemStepKind.Thought)
            {
                _thoughtRoot.SetActive(false);
            }

            StepStarted?.Invoke(step);

            switch (step.Kind)
            {
                case OpeningSystemStepKind.Chime:
                case OpeningSystemStepKind.QuickChime:
                case OpeningSystemStepKind.FastChime:
                    _quickChime = step.Kind != OpeningSystemStepKind.Chime;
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
                        _mascot.Disappear(); // DL-563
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

            // DL-563: the mascot comes first (it pops in after the "Ting!"); the window opens once it has been on screen for a while.
            if (!_mascot.IsShown)
            {
                _mascot.Appear(SystemMascotView.FreePosition, SystemMascotView.FreeSwing);
            }

            if (_mascot.ShownSeconds < MascotLead)
            {
                Enter(Stage.Summoning);
                return;
            }

            OpenWindow();
        }

        private void OpenWindow()
        {
            _window.gameObject.SetActive(true);
            _windowOpen = true;
            PlaySound(SystemSound.Error);
            PlaySound(SystemSound.Glitch);
            _mascot.MoveTo(SystemMascotView.RestPosition, SystemMascotView.RestSwing, SystemMascotView.RestScale); // above the window, bigger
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
            // DL-564: a soft pop like the game's other panels (no glitch flicker): fades in, grows from 0.85 with a small overshoot.
            float k = Mathf.Clamp01(_time / (_fast ? FastOpenSeconds : OpenSeconds));
            float t = k - 1f;
            float pop = 1f + 2.6f * t * t * t + 1.6f * t * t;
            _window.localScale = Vector3.one * Mathf.LerpUnclamped(0.85f, 1f, pop);
            _windowGroup.alpha = Mathf.Clamp01(k * 2.5f);
            _window.anchoredPosition = new Vector2(0f, WindowY);
            SetDim(DimAlpha * (1f - (1f - k) * (1f - k)));
            if (k >= 1f)
            {
                _window.localScale = Vector3.one;
                _windowGroup.alpha = 1f;
                StartTyping(_body, _body.text, Stage.Typing);
            }
        }

        private void UpdateTyping(float dt)
        {
            _typed += dt * (_fast ? FastCharsPerSecond : CharsPerSecond);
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
            // The amber pill grows from a round dot (as wide as it is tall) to the full track.
            const float inset = 6f;
            float track = 1000f - 2f * 70f - 120f - 2f * inset;
            float thick = 46f - 2f * inset;
            _barFill.anchorMin = Vector2.zero;
            _barFill.anchorMax = new Vector2(0f, 1f);
            _barFill.offsetMin = new Vector2(inset, inset);
            _barFill.offsetMax = new Vector2(inset + Mathf.Lerp(thick, track, Mathf.Clamp01(value)), -inset);
            _barPercent.text = Mathf.RoundToInt(value * 100f) + "%";
        }

        private void SetDim(float alpha)
        {
            _dim.color = new Color(DimNavy.r, DimNavy.g, DimNavy.b, alpha); // the Focus View's navy dim (DL-556)
        }

        private void PlaySound(SystemSound sound)
        {
            if (_audio != null)
            {
                _audio.PlayOneShot(SystemSounds.Clip(sound));
            }
        }

        // ----- building -----

        /// <summary>Window centre (y), size and outer glow in canvas units (DL-563: lowered so the mascot sits centred above it).</summary>
        public const float WindowY = -30f;
        public const float WindowHeight = 400f;
        public const float WindowGlow = 34f;

        private void Build(TMP_FontAsset font, SystemMascotArt mascotArt)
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
                TMP_Text ting = Label("Ting", transform, font, 64f, Amber, TextAlignmentOptions.Center); // DL-564: kit amber
                ting.text = "Ting!";
                ting.fontStyle = FontStyles.Bold | FontStyles.Italic;
                ting.rectTransform.sizeDelta = new Vector2(400f, 100f);
                ting.rectTransform.anchoredPosition = spot;
                ting.gameObject.SetActive(false);
                _tings.Add(ting);
            }

            BuildWindow(font);
            _mascot = SystemMascotView.Create(transform, mascotArt);
            BuildThought(font);
            // DL-569: no "Bỏ qua" button any more; its place holds the gameplay "Bỏ qua ngày" button (SkipDayButtonView).
        }

        // DL-564: the window in the game's UI kit (UI skin v1): the navy panel, an amber title chip with the lotus, cream text,
        // an outlined pill bar with an amber fill, amber result line and the mouse hint.
        private void BuildWindow(TMP_FontAsset font)
        {
            const float width = 1000f;
            const float height = WindowHeight;
            const float pad = 70f;
            _window = Rect("Window", transform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(width, height));
            _window.anchoredPosition = new Vector2(0f, WindowY);
            _windowGroup = _window.gameObject.AddComponent<CanvasGroup>();
            _windowGroup.blocksRaycasts = false;

            // A solid navy backing inside the rounded corners: the kit panel alone lets the busy carriage show through.
            RectTransform backing = Rect("Backing", _window, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            Stretch(backing, 24f);
            Image backingImage = backing.gameObject.AddComponent<Image>();
            backingImage.color = new Color32(0x2E, 0x34, 0x6C, 0xE6);
            backingImage.raycastTarget = false;
            Skinned("Panel", _window, _skin?.Panel, PanelNavy, PanelShadow);

            // Title chip sitting on the top edge, like the HUD chips.
            const float chipHeight = 66f;
            RectTransform chip = Rect("TitleChip", _window, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), Vector2.zero, new Vector2(560f, chipHeight));
            Skinned("Back", chip, _skin?.PillAmber, Amber, PillShadow);
            if (_skin?.Lotus != null)
            {
                RectTransform lotus = Rect("Lotus", chip, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(52f, 0f), new Vector2(50f, 50f));
                Image icon = lotus.gameObject.AddComponent<Image>();
                icon.sprite = _skin.Lotus;
                icon.preserveAspect = true;
                icon.raycastTarget = false;
            }

            TMP_Text title = Label("Title", chip, font, 32f, InkNavy, TextAlignmentOptions.Center);
            title.text = OpeningSystemFlow.Title.ToUpperInvariant();
            title.fontStyle = FontStyles.Bold;
            title.characterSpacing = 4f;
            title.textWrappingMode = TextWrappingModes.NoWrap;
            Stretch(title.rectTransform, 0f);
            title.rectTransform.offsetMin = new Vector2(_skin?.Lotus != null ? 70f : 20f, 0f);
            title.rectTransform.offsetMax = new Vector2(-24f, 0f);

            // Body.
            _body = Label("Body", _window, font, 36f, Cream, TextAlignmentOptions.TopLeft);
            Stretch(_body.rectTransform, 0f);
            _body.rectTransform.offsetMin = new Vector2(pad, 150f);
            _body.rectTransform.offsetMax = new Vector2(-pad, -70f);
            _body.lineSpacing = 14f;

            _after = Label("After", _window, font, 38f, Amber, TextAlignmentOptions.Center);
            _after.fontStyle = FontStyles.Bold;
            _after.rectTransform.anchorMin = new Vector2(0f, 0f);
            _after.rectTransform.anchorMax = new Vector2(1f, 0f);
            _after.rectTransform.offsetMin = new Vector2(pad, 52f);
            _after.rectTransform.offsetMax = new Vector2(-pad, 110f);

            // Activation bar: outlined pill track, amber pill fill that grows from a dot, percent on the right.
            const float barHeight = 46f;
            _barRoot = Rect("Bar", _window, new Vector2(0f, 0f), new Vector2(1f, 0f), Vector2.zero, Vector2.zero);
            _barRoot.offsetMin = new Vector2(pad, 122f);
            _barRoot.offsetMax = new Vector2(-pad - 120f, 122f + barHeight);
            Skinned("Track", _barRoot, _skin?.PillOutline, new Color(Cream.r, Cream.g, Cream.b, 0.25f), PillShadow);
            _barFill = Rect("Fill", _barRoot, Vector2.zero, new Vector2(0f, 1f), Vector2.zero, Vector2.zero);
            _barFill.offsetMin = new Vector2(6f, 6f);
            _barFill.offsetMax = new Vector2(0f, -6f);
            Skinned("Back", _barFill, _skin?.PillAmber, Amber, PillShadow);
            _barPercent = Label("Percent", _barRoot, font, 32f, Amber, TextAlignmentOptions.Left);
            _barPercent.fontStyle = FontStyles.Bold;
            _barPercent.rectTransform.anchorMin = new Vector2(1f, 0f);
            _barPercent.rectTransform.anchorMax = new Vector2(1f, 1f);
            _barPercent.rectTransform.offsetMin = new Vector2(20f, -12f);
            _barPercent.rectTransform.offsetMax = new Vector2(130f, 12f);
            _barRoot.gameObject.SetActive(false);

            // "Click to go on": mouse icon + cream text, bottom right, breathing.
            RectTransform hint = Rect("Hint", _window, new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(-190f, 34f), new Vector2(330f, 44f));
            _hintGroup = hint.gameObject.AddComponent<CanvasGroup>();
            _hintGroup.blocksRaycasts = false;
            _hintGroup.alpha = 0f;
            TMP_Text hintText = Label("Text", hint, font, 24f, new Color(Cream.r, Cream.g, Cream.b, 0.8f), TextAlignmentOptions.Right);
            hintText.text = "Nhấn chuột để tiếp tục";
            hintText.textWrappingMode = TextWrappingModes.NoWrap;
            Stretch(hintText.rectTransform, 0f);
            if (_skin?.Mouse != null)
            {
                // Just left of the (right-aligned) text: 10 units gap + half the icon width.
                float textWidth = hintText.GetPreferredValues(hintText.text).x;
                RectTransform mouse = Rect("Mouse", hint, new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(-(textWidth + 10f + 12f), 0f),
                    new Vector2(24f, 32f));
                Image icon = mouse.gameObject.AddComponent<Image>();
                icon.sprite = _skin.Mouse;
                icon.preserveAspect = true;
                icon.raycastTarget = false;
            }

            _window.gameObject.SetActive(false);
        }

        private void BuildThought(TMP_FontAsset font)
        {
            // The protagonist's thoughts, in the game's thought panel colours (DL-555).
            RectTransform root = Rect("Thought", transform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), Vector2.zero, new Vector2(1200f, 130f));
            root.anchoredPosition = new Vector2(0f, 110f);
            Skinned("Back", root, _skin?.ThoughtPanel, new Color32(0x6B, 0x5C, 0x95, 0xF0), PanelShadow);
            _thought = Label("Text", root, font, 38f, Cream, TextAlignmentOptions.Center);
            _thought.fontStyle = FontStyles.Italic;
            Stretch(_thought.rectTransform, 24f);
            _thoughtRoot = root.gameObject;
            _thoughtRoot.SetActive(false);
        }

        // Shadow margins baked into the kit sprites, in canvas units (fe-ui: 28 for panels, 18 for pills).
        private const float PanelShadow = 28f;
        private const float PillShadow = 18f;

        /// <summary>A kit sprite (9-slice) filling the parent; its baked shadow margin hangs outside. Without the sprite: a flat colour.</summary>
        internal static Image Skinned(string name, Transform parent, Sprite sprite, Color fallback, float shadow)
        {
            RectTransform rect = Rect(name, parent, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            Image image = rect.gameObject.AddComponent<Image>();
            image.raycastTarget = false;
            if (sprite != null)
            {
                Stretch(rect, -shadow);
                image.sprite = sprite;
                image.type = Image.Type.Sliced;
                image.color = Color.white;
            }
            else
            {
                Stretch(rect, 0f);
                image.color = fallback;
            }

            return image;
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
