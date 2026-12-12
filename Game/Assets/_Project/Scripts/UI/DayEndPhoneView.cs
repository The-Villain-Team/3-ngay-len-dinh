using System;
using System.Collections;
using System.Collections.Generic;
using CongQuaExpress.Systems;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace CongQuaExpress.UI
{
    /// <summary>Sprites of the day-end phone (Frontend/UI/DayEnd, user 2026-12-13). Without the hand, mask and round sprites the old window shows.</summary>
    [Serializable]
    public sealed class DayEndPhoneArt
    {
        [Tooltip("UI_DayEnd_PhoneHand: the left hand holding the phone (screen keyed out).")]
        public Sprite Hand;
        [Tooltip("UI_DayEnd_PhoneScreenMask: the screen's shape in the hand picture (same size).")]
        public Sprite ScreenMask;
        [Tooltip("UI_DayEnd_Round: white rounded square, 9-slice (corner radius 40 px).")]
        public Sprite Round;
        [Tooltip("UI_DayEnd_Circle: white disc.")]
        public Sprite Circle;
        [Tooltip("UI_DayEnd_Burst: the \"TING!\" star.")]
        public Sprite Burst;
        public Sprite Heart;
        public Sprite AvatarQuynhAnh;
        public Sprite AvatarCrush;
        public Sprite PhotoSelfie;
        public Sprite PhotoCouple;
        [Tooltip("UI_DayEnd_Hatch: faint ink hatching of the screen (tiled).")]
        public Sprite Hatch;
        [Tooltip("UI_DayEnd_Halftone: halftone dots over the backdrop (tiled).")]
        public Sprite Halftone;
        [Tooltip("UI_DayEnd_Paper: paper grain over everything (tiled).")]
        public Sprite Paper;
        [Tooltip("UI_Hud_IconStation.")]
        public Sprite Station;
        [Tooltip("UI_DayEnd_BgHome: the player's room in the evening (already blurred, 16:9). Empty: a blurred snapshot of the game.")]
        public Sprite Background;

        public bool IsComplete => Hand != null && ScreenMask != null && Round != null && Circle != null;
    }

    /// <summary>
    /// End-of-day result as a phone in the player's hand (user 2026-12-12/13, team picked mockup B: Investigate ink style; approved
    /// pictures <c>fe-experiment/work/end_screen/FINAL_B*.png</c>). Step 1: the "Hệ thống Tích Đức" chat with the Merit summary;
    /// a click: step 2, the day's outcome chat (<see cref="DayEndChatScript"/>; only when the day has one); a click closes it.
    /// Messages pop in one by one (a click shows the rest at once). Motion PROPOSED (user deferred the animation talk).
    /// Behind it: the player's room (<see cref="DayEndPhoneArt.Background"/>; without it a blurred snapshot of the game), navy dim,
    /// halftone and paper grain. Built in code; numbers in canvas units of the
    /// 1920 × 1080 mockup. Mouse only, unscaled time, own overlay canvas (order 940, like the old window).
    /// </summary>
    public sealed class DayEndPhoneView : MonoBehaviour, IDaySummaryView, IPointerClickHandler
    {
        // --- mockup numbers (1920 x 1080) ---
        private const float HandSize = 1280f;                         // 1024 px picture x 1.25
        private static readonly Vector2 HandCenter = new Vector2(-31f, 15f);          // from the screen centre
        private static readonly Vector2 ScreenOffset = new Vector2(71.125f, -14.875f); // phone screen centre from the hand's centre
        private const float ScreenAngle = -9.4f;                      // 9.4° clockwise
        private const float ScreenW = 432.5f;
        private const float ScreenH = 893.75f;
        private const float StatusH = 66f;
        private const float HeadH = 80.5f;
        private const float InputH = 92f;
        private const float ChatSide = 40f;
        private const float ChatPad = 14f;
        private const float BannerSpace = 84f;
        private const float Gap = 10f;
        private const float BubbleMax = 300f;
        private const int MaxCardRows = 7;

        // --- motion (PROPOSED) ---
        private const float OpenSeconds = 0.6f;
        private const float CloseSeconds = 0.4f;
        private const float SwitchSeconds = 0.3f;
        private const float FirstMessageDelay = 0.35f;
        private const float MessageInterval = 0.55f;
        private const float PopSeconds = 0.24f;
        private const float RigDrop = 900f;

        private static readonly Color Ink = Hex(0x1E1A3E);
        private static readonly Color InkText = Hex(0x231E48);
        private static readonly Color Navy = Hex(0x2D346C);
        private static readonly Color Cream = Hex(0xFFF1E6);
        private static readonly Color ScreenPaper = Hex(0xF7EDE0);
        private static readonly Color BubbleIn = Hex(0xFFFBF4);
        private static readonly Color BubbleOut = Hex(0xF6C38F);
        private static readonly Color Amber = Hex(0xF8CD9E);
        private static readonly Color AmberDeep = Hex(0xF2BC84);
        private static readonly Color Plus = Hex(0xB06A1E);
        private static readonly Color Minus = Hex(0x9C3C5C);
        private static readonly Color BadChip = Hex(0xE592A6);
        private static readonly Color DayChipColor = Hex(0xE8D7C2);
        private static readonly Color Faded = new Color(0.137f, 0.118f, 0.282f, 0.55f);

        private enum Phase
        {
            Hidden,
            Capturing,
            Opening,
            Step1,
            Switching,
            Step2,
            Closing,
        }

        private sealed class Pop
        {
            public RectTransform Rect;
            public CanvasGroup Group;
            public float At;
            public bool Shown;
            public SystemSound Sound;
        }

        private readonly List<Pop> _pops = new List<Pop>();
        private readonly List<Image> _typingDots = new List<Image>();

        private DayEndPhoneArt _art;
        private SystemWindowSkin _skin;
        private TMP_FontAsset _font;
        private AudioSource _audio;
        private CanvasGroup _root;
        private RawImage _backdrop;
        private RenderTexture _backdropTexture;
        private RectTransform _side;
        private CanvasGroup _sideGroup;
        private TMP_Text _dayChip;
        private TMP_Text _place;
        private RectTransform _rig;
        private RectTransform _screen;
        private RectTransform _content;
        private CanvasGroup _contentGroup;
        private CanvasGroup _hint;
        private DaySummary _summary;
        private Action _closed;
        private Phase _phase = Phase.Hidden;
        private float _time;
        private float _stepTime;

        public bool IsOpen => _phase != Phase.Hidden;

        /// <summary>1 = the Merit summary, 2 = the outcome chat; 0 when hidden.</summary>
        public int Step => _phase == Phase.Hidden ? 0 : _step;

        /// <summary>True once every message of the current step has popped in (the hint shows).</summary>
        public bool AllShown => _pops.TrueForAll(p => p.Shown);

        /// <summary>Texts on the phone right now (tests, debugging).</summary>
        public IReadOnlyList<string> VisibleTexts
        {
            get
            {
                var texts = new List<string>();
                if (_content != null)
                {
                    foreach (TMP_Text label in _content.GetComponentsInChildren<TMP_Text>(true))
                    {
                        texts.Add(label.text);
                    }
                }

                return texts;
            }
        }

        private int _step;

        public static DayEndPhoneView Create(Transform parent, TMP_FontAsset font, DayEndPhoneArt art, SystemWindowSkin skin)
        {
            var go = new GameObject("DayEndPhoneCanvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            go.transform.SetParent(parent, false);
            var canvas = go.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 940; // like the old summary window: above the game UI and dev panel, below the day screen (950)
            var scaler = go.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;
            DayEndPhoneView view = go.AddComponent<DayEndPhoneView>();
            view._art = art ?? new DayEndPhoneArt();
            view._skin = skin ?? new SystemWindowSkin();
            view._font = font;
            view.Build();
            go.SetActive(false);
            return view;
        }

        public void Show(DaySummary summary, Action closed)
        {
            _summary = summary ?? throw new ArgumentNullException(nameof(summary));
            _closed = closed;
            _step = 1;
            _pendingChat = null;
            _phase = Phase.Opening;
            gameObject.SetActive(true); // active first: TMP measures text only once it is awake
            _time = 0f;
            SetOpenPose(0f);
            _root.alpha = 0f;
            _hint.alpha = 0f;
            _contentGroup.alpha = 1f;
            _dayChip.text = "NGÀY " + summary.Day;
            _place.text = string.IsNullOrEmpty(summary.Place) ? "Ga cuối" : "Ga cuối · " + summary.Place;
            FitChip();
            BuildChat(DayEndChatScript.SystemChat(summary));
            _backdrop.enabled = false;
            if (_art.Background != null)
            {
                // User 2026-12-13: the player is home by now, so his room is behind the phone (not the carriage).
                ReleaseBackdrop();
                _backdrop.texture = _art.Background.texture;
                _backdrop.uvRect = new Rect(0f, 0f, 1f, 1f);
                _backdrop.enabled = true;
                _phase = Phase.Opening;
            }
            else if (Application.isPlaying)
            {
                _phase = Phase.Capturing;
                StartCoroutine(CaptureBackdrop());
            }
            else
            {
                _phase = Phase.Opening;
            }
        }

        public void Hide()
        {
            StopAllCoroutines();
            _phase = Phase.Hidden;
            _closed = null;
            ReleaseBackdrop();
            gameObject.SetActive(false);
        }

        /// <summary>One click: show every message at once, else go to the next step, else close (also called by the click handler).</summary>
        public void Advance()
        {
            switch (_phase)
            {
                case Phase.Opening:
                    _time = OpenSeconds;
                    SetOpenPose(1f);
                    _phase = Phase.Step1;
                    _stepTime = 0f;
                    ShowAll();
                    break;
                case Phase.Step1:
                case Phase.Step2:
                    if (!AllShown)
                    {
                        ShowAll();
                        return;
                    }

                    Play(SystemSound.Next);
                    DayEndChat outcome = _phase == Phase.Step1 ? DayEndChatScript.OutcomeChat(_summary) : null;
                    if (outcome != null)
                    {
                        _phase = Phase.Switching;
                        _time = 0f;
                        _pendingChat = outcome;
                    }
                    else
                    {
                        _phase = Phase.Closing;
                        _time = 0f;
                    }

                    _hint.alpha = 0f;
                    break;
            }
        }

        private DayEndChat _pendingChat;

        public void OnPointerClick(PointerEventData eventData)
        {
            if (eventData.button == PointerEventData.InputButton.Left)
            {
                Advance();
            }
        }

        private void Update()
        {
            float dt = Time.unscaledDeltaTime;
            switch (_phase)
            {
                case Phase.Opening:
                    _time += dt;
                    SetOpenPose(Mathf.Clamp01(_time / OpenSeconds));
                    if (_time >= OpenSeconds)
                    {
                        _phase = Phase.Step1;
                        _stepTime = 0f;
                    }

                    break;
                case Phase.Step1:
                case Phase.Step2:
                    _stepTime += dt;
                    TickPops();
                    break;
                case Phase.Switching:
                    _time += dt;
                    float half = SwitchSeconds * 0.5f;
                    if (_pendingChat != null && _time >= half)
                    {
                        BuildChat(_pendingChat);
                        _pendingChat = null;
                        _step = 2;
                    }

                    _contentGroup.alpha = _time < half ? 1f - _time / half : Mathf.Clamp01((_time - half) / half);
                    if (_time >= SwitchSeconds)
                    {
                        _contentGroup.alpha = 1f;
                        _phase = Phase.Step2;
                        _stepTime = 0f;
                    }

                    break;
                case Phase.Closing:
                    _time += dt;
                    SetOpenPose(1f - Mathf.Clamp01(_time / CloseSeconds));
                    if (_time >= CloseSeconds)
                    {
                        Action closed = _closed;
                        Hide();
                        closed?.Invoke();
                    }

                    break;
            }

            AnimateTyping();
        }

        // ----- motion -----

        private void SetOpenPose(float k)
        {
            bool closing = _phase == Phase.Closing;
            float eased = closing ? k * k : 1f - Mathf.Pow(1f - k, 3f);
            _root.alpha = Mathf.Clamp01(k * 1.6f);
            _rig.anchoredPosition = new Vector2(0f, -RigDrop * (1f - eased));
            _rig.localEulerAngles = new Vector3(0f, 0f, -7f * (1f - eased));
            _sideGroup.alpha = Mathf.Clamp01((k - 0.25f) / 0.75f);
            _side.anchoredPosition = new Vector2(210f - 40f * (1f - eased), -380f);
        }

        private void TickPops()
        {
            foreach (Pop pop in _pops)
            {
                float t = _stepTime - pop.At;
                if (t < 0f)
                {
                    continue;
                }

                if (!pop.Shown)
                {
                    pop.Shown = true;
                    Play(pop.Sound);
                }

                float k = Mathf.Clamp01(t / PopSeconds);
                pop.Group.alpha = Mathf.Clamp01(k * 2f);
                float s = BackOut(k);
                pop.Rect.localScale = new Vector3(Mathf.LerpUnclamped(0.82f, 1f, s), Mathf.LerpUnclamped(0.82f, 1f, s), 1f);
            }

            _hint.alpha = AllShown ? Mathf.Clamp01(_hint.alpha + Time.unscaledDeltaTime * 3f) : 0f;
        }

        private void ShowAll()
        {
            foreach (Pop pop in _pops)
            {
                pop.Shown = true;
                pop.Group.alpha = 1f;
                pop.Rect.localScale = Vector3.one;
                pop.At = Mathf.Min(pop.At, _stepTime - PopSeconds);
            }
        }

        private void AnimateTyping()
        {
            for (int i = 0; i < _typingDots.Count; i++)
            {
                if (_typingDots[i] == null)
                {
                    continue;
                }

                float wave = 0.5f + 0.5f * Mathf.Sin(Time.unscaledTime * 6f - (i % 3) * 1.1f);
                Color c = _typingDots[i].color;
                c.a = Mathf.Lerp(0.3f, 1f, wave);
                _typingDots[i].color = c;
            }
        }

        private static float BackOut(float k)
        {
            const float c1 = 1.70158f;
            const float c3 = c1 + 1f;
            float x = k - 1f;
            return 1f + c3 * x * x * x + c1 * x * x;
        }

        private void Play(SystemSound sound)
        {
            if (_audio != null && Application.isPlaying)
            {
                _audio.PlayOneShot(SystemSounds.Clip(sound));
            }
        }

        // ----- backdrop: a blurred snapshot of the game (like Focus View) -----

        private IEnumerator CaptureBackdrop()
        {
            yield return new WaitForEndOfFrame();
            RenderTexture screen = RenderTexture.GetTemporary(Screen.width, Screen.height, 0);
            ScreenCapture.CaptureScreenshotIntoRenderTexture(screen);
            ReleaseBackdrop();
            _backdropTexture = FocusView.Blur(screen);
            RenderTexture.ReleaseTemporary(screen);
            _backdrop.texture = _backdropTexture;
            _backdrop.uvRect = SystemInfo.graphicsUVStartsAtTop ? new Rect(0f, 1f, 1f, -1f) : new Rect(0f, 0f, 1f, 1f);
            _backdrop.enabled = true;
            _time = 0f;
            _phase = Phase.Opening;
        }

        private void ReleaseBackdrop()
        {
            if (_backdropTexture == null)
            {
                return;
            }

            if (_backdrop != null)
            {
                _backdrop.texture = null;
            }

            _backdropTexture.Release();
            Destroy(_backdropTexture);
            _backdropTexture = null;
        }

        private void OnDestroy() => ReleaseBackdrop();

        // ----- building: the frame -----

        private void Build()
        {
            _audio = gameObject.AddComponent<AudioSource>();
            _audio.playOnAwake = false;
            _audio.ignoreListenerPause = true;
            _root = gameObject.AddComponent<CanvasGroup>();

            // Back to front, like the mockup: snapshot, navy dim, halftone, side text, phone (screen under the hand), hint, paper.
            RectTransform back = Stretch("Backdrop", transform);
            Image under = back.gameObject.AddComponent<Image>();
            under.color = Hex(0x262A55);
            under.raycastTarget = true; // swallows every click behind the window and forwards it here
            RectTransform snap = Stretch("Snapshot", transform);
            _backdrop = snap.gameObject.AddComponent<RawImage>();
            _backdrop.raycastTarget = false;
            _backdrop.enabled = false;
            if (_art.Background != null)
            {
                // Cover the screen at any aspect, like CSS "cover" in the mockup.
                var fitter = snap.gameObject.AddComponent<AspectRatioFitter>();
                fitter.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent;
                fitter.aspectRatio = _art.Background.rect.width / _art.Background.rect.height;
            }

            Image dim = Stretch("Dim", transform).gameObject.AddComponent<Image>();
            dim.color = new Color(0.11f, 0.12f, 0.29f, 0.58f);
            dim.raycastTarget = false;
            Tiled("Halftone", transform, _art.Halftone, 1f, new Color(1f, 1f, 1f, 0.75f));

            BuildSide();

            _rig = Box("Rig", transform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(1920f, 1080f));
            RectTransform maskRect = Box("ScreenMask", _rig, new Vector2(0.5f, 0.5f), HandCenter, new Vector2(HandSize, HandSize));
            Image mask = maskRect.gameObject.AddComponent<Image>();
            mask.sprite = _art.ScreenMask;
            mask.raycastTarget = false;
            maskRect.gameObject.AddComponent<Mask>().showMaskGraphic = false;
            _screen = Box("Screen", maskRect, new Vector2(0.5f, 0.5f), ScreenOffset, new Vector2(ScreenW, ScreenH));
            _screen.localEulerAngles = new Vector3(0f, 0f, ScreenAngle);
            Img("Paper", _screen, null, ScreenPaper, 0f, 0f, ScreenW, ScreenH);
            Tiled("Hatch", _screen, _art.Hatch, 2f, Color.white);
            _content = TopLeft("Content", _screen, 0f, 0f, ScreenW, ScreenH);
            _contentGroup = _content.gameObject.AddComponent<CanvasGroup>();

            Image shadow = Img("HandShadow", _rig, _art.Hand, new Color(0.078f, 0.063f, 0.172f, 0.45f), 0f, 0f, HandSize, HandSize);
            Center(shadow.rectTransform, HandCenter + new Vector2(9f, -11f), HandSize);
            Image hand = Img("Hand", _rig, _art.Hand, Color.white, 0f, 0f, HandSize, HandSize);
            Center(hand.rectTransform, HandCenter, HandSize);

            BuildHint();
            Tiled("PaperGrain", transform, _art.Paper, 1f, new Color(1f, 1f, 1f, 0.55f));
        }

        private void BuildSide()
        {
            _side = Box("Side", transform, new Vector2(0f, 1f), new Vector2(210f, -380f), new Vector2(600f, 300f));
            _side.pivot = new Vector2(0f, 1f);
            _sideGroup = _side.gameObject.AddComponent<CanvasGroup>();

            RectTransform chip = TopLeft("DayChip", _side, 0f, 0f, 160f, 56f);
            chip.localEulerAngles = new Vector3(0f, 0f, 2f);
            Img("Shadow", chip, null, Ink, 6f, 6f, 160f, 56f);
            Img("Border", chip, null, Ink, 0f, 0f, 160f, 56f);
            Img("Fill", chip, null, Amber, 4f, 4f, 152f, 48f);
            _dayChip = Label("Text", chip, 26f, Ink, true, 0f, 0f, 160f, 56f, TextAlignmentOptions.Center);

            // Title with the mockup's 4 px hard ink shadow (a second label: TMP underlay would edit the shared font material).
            const string title = "Kết thúc\nhành trình";
            TMP_Text shade = Label("TitleShadow", _side, 54f, Ink, true, 4f, 78f, 600f, 130f, TextAlignmentOptions.TopLeft);
            shade.text = title;
            shade.lineSpacing = -14f;
            TMP_Text h1 = Label("Title", _side, 54f, Cream, true, 0f, 74f, 600f, 130f, TextAlignmentOptions.TopLeft);
            h1.text = title;
            h1.lineSpacing = -14f;

            Image icon = Img("StationIcon", _side, _art.Station, new Color(1f, 1f, 1f, 0.85f), 0f, 212f, 26f, 26f);
            icon.enabled = _art.Station != null;
            _place = Label("Place", _side, 24f, new Color(1f, 0.945f, 0.9f, 0.85f), false, 34f, 206f, 560f, 36f, TextAlignmentOptions.Left);
        }

        private void FitChip()
        {
            float w = Mathf.Ceil(_dayChip.GetPreferredValues(_dayChip.text).x) + 52f + 8f;
            var chip = (RectTransform)_dayChip.transform.parent;
            chip.sizeDelta = new Vector2(w, 56f);
            foreach (RectTransform child in chip)
            {
                float inset = child.name == "Fill" ? 4f : 0f;
                child.sizeDelta = new Vector2(w - 2f * inset, child.name == "Fill" ? 48f : 56f);
            }
        }

        private void BuildHint()
        {
            var hint = Box("Hint", transform, new Vector2(1f, 0f), new Vector2(-200f, 90f), new Vector2(300f, 56f));
            hint.pivot = new Vector2(1f, 0f);
            _hint = hint.gameObject.AddComponent<CanvasGroup>();
            _hint.alpha = 0f;
            _hint.blocksRaycasts = false;
            TMP_Text text = Label("Text", hint, 22f, Cream, false, 0f, 0f, 300f, 56f, TextAlignmentOptions.Left);
            text.text = "Nhấn để xem tiếp";
            float w = 16f + 28f + 12f + Mathf.Ceil(text.GetPreferredValues(text.text).x) + 24f + 7f;
            hint.sizeDelta = new Vector2(w, 56f);
            Bubble(hint, 0f, 0f, w, 56f, Navy, 14f, 3.5f, 5f, 0);
            text.transform.SetAsLastSibling();
            ((RectTransform)text.transform).anchoredPosition = new Vector2(16f + 28f + 12f + 3.5f, 0f);
            ((RectTransform)text.transform).sizeDelta = new Vector2(w, 56f);
            Image mouse = Img("Mouse", hint, _skin.Mouse, Cream, 19.5f, 14f, 28f, 28f);
            mouse.enabled = _skin.Mouse != null;
        }

        // ----- building: one chat screen -----

        private void BuildChat(DayEndChat chat)
        {
            for (int i = _content.childCount - 1; i >= 0; i--)
            {
                GameObject child = _content.GetChild(i).gameObject;
                child.SetActive(false);
                child.transform.SetParent(null, false);
                if (Application.isPlaying)
                {
                    Destroy(child);
                }
                else
                {
                    DestroyImmediate(child);
                }
            }

            _pops.Clear();
            _typingDots.Clear();

            float top = StatusH + HeadH + ChatPad + (chat.Banner ? BannerSpace : 0f);
            float bottom = ScreenH - InputH - ChatPad;
            var messages = new List<RectTransform>();
            float y = bottom;
            for (int i = chat.Messages.Count - 1; i >= 0; i--)
            {
                RectTransform message = BuildMessage(chat.Messages[i], out float height, out bool outgoing);
                y -= height;
                float width = message.sizeDelta.x;
                float x = outgoing ? ScreenW - ChatSide - width : ChatSide;
                if (chat.Messages[i].Kind == DayEndMessageKind.DayChip)
                {
                    x = (ScreenW - width) * 0.5f;
                }

                message.pivot = new Vector2(outgoing ? 1f : 0f, 0f);
                message.anchoredPosition = new Vector2(x + message.pivot.x * width, -(y + height));
                message.gameObject.SetActive(y + height > top - 40f); // older lines scroll away under the header
                messages.Insert(0, message);
                y -= Gap;
            }

            // The status bar and the header sit above the chat (anything that scrolled up hides under them).
            BuildStatus();
            BuildHeader(chat);
            BuildInput();

            float at = FirstMessageDelay;
            if (chat.Banner)
            {
                RectTransform banner = BuildBanner();
                AddPop(banner, at, SystemSound.Ting);
                at += MessageInterval;
            }

            foreach (RectTransform message in messages)
            {
                if (!message.gameObject.activeSelf)
                {
                    continue;
                }

                bool result = message.name == "Result";
                AddPop(message, at, result ? SystemSound.Ting : SystemSound.Type);
                at += MessageInterval;
            }
        }

        private void AddPop(RectTransform rect, float at, SystemSound sound)
        {
            if (!rect.TryGetComponent(out CanvasGroup group))
            {
                group = rect.gameObject.AddComponent<CanvasGroup>();
            }

            group.alpha = 0f;
            _pops.Add(new Pop { Rect = rect, Group = group, At = at, Sound = sound });
        }

        private RectTransform BuildMessage(DayEndMessage message, out float height, out bool outgoing)
        {
            outgoing = message.Outgoing;
            switch (message.Kind)
            {
                case DayEndMessageKind.Header:
                    return TextBubble("Header", message.Text, Amber, true, 2.5f, 0, out height);
                case DayEndMessageKind.MeritCard:
                    return MeritCard(out height);
                case DayEndMessageKind.Result:
                    return ResultChip(out height);
                case DayEndMessageKind.Photo:
                    return PhotoBubble(message.Photo, out height);
                case DayEndMessageKind.DayChip:
                    return DayChip(message.Text, out height);
                case DayEndMessageKind.Typing:
                    return TypingBubble(out height);
                default:
                {
                    RectTransform bubble = TextBubble(outgoing ? "Out" : "In", message.Text, outgoing ? BubbleOut : BubbleIn, outgoing, 0f,
                        outgoing ? 2 : 1, out height);
                    if (message.Seen)
                    {
                        TMP_Text seen = Label("Seen", bubble, 13f, Faded, false, 0f, height + 4f, bubble.sizeDelta.x, 18f, TextAlignmentOptions.TopRight);
                        seen.text = "Đã xem";
                        height += 22f;
                        bubble.sizeDelta = new Vector2(bubble.sizeDelta.x, height);
                    }

                    return bubble;
                }
            }
        }

        /// <summary>A text bubble: 15 / 10 padding, 19.5 px text, 300 px max, ink border and hard shadow. Corner 1 = bottom-left square, 2 = bottom-right.</summary>
        private RectTransform TextBubble(string name, string text, Color fill, bool bold, float spacing, int corner, out float height)
        {
            RectTransform root = TopLeft(name, _content, 0f, 0f, 10f, 10f);
            TMP_Text label = Label("Text", root, 19.5f, InkText, bold, 0f, 0f, 10f, 10f, TextAlignmentOptions.TopLeft);
            label.characterSpacing = spacing;
            label.lineSpacing = -6f;
            label.text = text;
            const float padX = 15f + 3f;
            const float padY = 10f + 3f;
            float textW = Mathf.Min(Mathf.Ceil(label.GetPreferredValues(text).x) + 1f, BubbleMax - 2f * padX);
            float textH = Mathf.Ceil(label.GetPreferredValues(text, textW, 0f).y);
            float w = textW + 2f * padX;
            height = textH + 2f * padY;
            root.sizeDelta = new Vector2(w, height);
            Bubble(root, 0f, 0f, w, height, fill, 18f, 3f, 4f, corner);
            label.transform.SetAsLastSibling();
            Place(label.rectTransform, padX, padY, textW, textH);
            return root;
        }

        private RectTransform MeritCard(out float height)
        {
            const float w = BubbleMax;
            const float padX = 15f + 3f;
            const float valueW = 34f;
            RectTransform root = TopLeft("MeritCard", _content, 0f, 0f, w, 10f);
            var body = TopLeft("Body", root, 0f, 0f, w, 10f);
            float y = 12f + 3f;
            int shown = Math.Min(MaxCardRows, _summary.Rows.Count);
            for (int i = 0; i < shown; i++)
            {
                DaySummaryRow row = _summary.Rows[i];
                TMP_Text label = Label("Row", body, 16.5f, InkText, false, padX, y, w - 2f * padX - valueW - 10f, 10f, TextAlignmentOptions.TopLeft);
                label.lineSpacing = -6f;
                label.text = row.Label;
                float h = Mathf.Ceil(label.GetPreferredValues(row.Label, label.rectTransform.sizeDelta.x, 0f).y);
                label.rectTransform.sizeDelta = new Vector2(label.rectTransform.sizeDelta.x, h);
                TMP_Text value = Label("Value", body, 16.5f, row.Value > 0 ? Plus : Minus, true, w - padX - valueW, y + h - 23f, valueW, 23f,
                    TextAlignmentOptions.BottomRight);
                value.text = (row.Value > 0 ? "+" : string.Empty) + row.Value;
                y += h + 6f;
            }

            if (_summary.Rows.Count == 0)
            {
                TMP_Text none = Label("Row", body, 16.5f, InkText, false, padX, y, w - 2f * padX, 46f, TextAlignmentOptions.TopLeft);
                none.text = "Hôm nay Ký chủ chưa tích được Công đức nào.";
                y += Mathf.Ceil(none.GetPreferredValues(none.text, w - 2f * padX, 0f).y) + 6f;
            }
            else if (_summary.Rows.Count > shown)
            {
                TMP_Text more = Label("More", body, 15f, Faded, false, padX, y, w - 2f * padX, 22f, TextAlignmentOptions.TopLeft);
                more.text = "… và " + (_summary.Rows.Count - shown) + " mục khác";
                y += 26f;
            }

            y += 2f;
            // Dashed rule (2.5 px), then the total.
            for (float x = padX; x < w - padX; x += 13f)
            {
                Img("Dash", body, null, Ink, x, y, Mathf.Min(8f, w - padX - x), 2.5f);
            }

            y += 2.5f + 8f;
            TMP_Text sum = Label("Sum", body, 18f, InkText, true, padX, y, w - 2f * padX, 26f, TextAlignmentOptions.TopLeft);
            sum.text = "Công đức hôm nay";
            TMP_Text total = Label("Total", body, 18f, InkText, true, padX, y, w - 2f * padX, 26f, TextAlignmentOptions.TopRight);
            total.text = _summary.Total + " / " + _summary.Threshold;
            y += 26f + 12f + 3f;
            height = y;
            root.sizeDelta = new Vector2(w, height);
            Bubble(root, 0f, 0f, w, height, BubbleIn, 18f, 3f, 4f, 1);
            body.SetAsLastSibling();
            return root;
        }

        private RectTransform ResultChip(out float height)
        {
            const float w = BubbleMax;
            height = 102f;
            RectTransform root = TopLeft("Result", _content, 0f, 0f, w, height);
            Bubble(root, 0f, 0f, w, height, _summary.Eligible ? BubbleOut : BadChip, 18f, 3f, 4f, 1);
            TMP_Text small = Label("Label", root, 12f, new Color(InkText.r, InkText.g, InkText.b, 0.7f), true, 0f, 12f, w, 17f, TextAlignmentOptions.Center);
            small.characterSpacing = 16f;
            small.text = "KẾT QUẢ";
            TMP_Text word = Label("Word", root, 30f, InkText, true, 0f, 27f, w, 40f, TextAlignmentOptions.Center);
            word.characterSpacing = 3f;
            word.text = DayEndChatScript.ResultWord(_summary);
            TMP_Text note = Label("Note", root, 15f, new Color(InkText.r, InkText.g, InkText.b, 0.85f), false, 0f, 68f, w, 22f, TextAlignmentOptions.Center);
            note.fontStyle = FontStyles.Italic;
            note.text = "đang được gửi tới Ký chủ...";
            return root;
        }

        private RectTransform PhotoBubble(DayEndPhoto photo, out float height)
        {
            const float pad = 6f + 3f;
            const float pw = 276f;
            const float ph = 190f;
            float w = pw + 2f * pad;
            height = ph + 2f * pad;
            RectTransform root = TopLeft("Photo", _content, 0f, 0f, w, height);
            Bubble(root, 0f, 0f, w, height, BubbleIn, 18f, 3f, 4f, 1);
            Sprite sprite = photo == DayEndPhoto.Selfie ? _art.PhotoSelfie : _art.PhotoCouple;
            Img("Picture", root, sprite, sprite != null ? Color.white : Navy, pad, pad, pw, ph);
            if (photo == DayEndPhoto.Selfie)
            {
                TMP_Text caption = Label("Caption", root, 15f, Navy, true, 0f, 0f, 10f, 22f, TextAlignmentOptions.Center);
                caption.text = DayEndChatScript.SelfieCaption;
                float cw = Mathf.Ceil(caption.GetPreferredValues(caption.text).x) + 24f;
                float cx = (w - cw) * 0.5f;
                float cy = pad + ph - 12f - 28f;
                RoundRect("CaptionBack", root, cx, cy, cw, 28f, 12f, new Color(1f, 0.945f, 0.9f, 0.92f));
                caption.transform.SetAsLastSibling();
                Place(caption.rectTransform, cx, cy + 2f, cw, 24f);
            }

            return root;
        }

        private RectTransform DayChip(string text, out float height)
        {
            RectTransform root = TopLeft("DayChip", _content, 0f, 0f, 10f, 10f);
            TMP_Text label = Label("Text", root, 13f, InkText, true, 0f, 0f, 10f, 10f, TextAlignmentOptions.Center);
            label.text = text;
            float w = Mathf.Ceil(label.GetPreferredValues(text).x) + 24f + 4f;
            float h = 26f;
            height = h + 8f; // 4 px margin above and below
            root.sizeDelta = new Vector2(w, height);
            RoundRect("Border", root, 0f, 4f, w, h, 10f, Ink);
            RoundRect("Fill", root, 2f, 6f, w - 4f, h - 4f, 8f, DayChipColor);
            label.transform.SetAsLastSibling();
            Place(label.rectTransform, 0f, 4f, w, h);
            return root;
        }

        private RectTransform TypingBubble(out float height)
        {
            const float w = 16f * 2f + 9f * 3f + 6f * 2f + 6f;
            height = 14f * 2f + 9f + 6f;
            RectTransform root = TopLeft("Typing", _content, 0f, 0f, w, height);
            Bubble(root, 0f, 0f, w, height, BubbleIn, 18f, 3f, 4f, 1);
            for (int i = 0; i < 3; i++)
            {
                Image dot = Img("Dot", root, _art.Circle, InkText, 3f + 16f + i * 15f, 3f + 14f, 9f, 9f);
                _typingDots.Add(dot);
            }

            return root;
        }

        private void BuildStatus()
        {
            Img("StatusBack", _content, null, ScreenPaper, 0f, 0f, ScreenW, StatusH);
            Tiled("StatusHatch", TopLeft("StatusHatchArea", _content, 0f, 0f, ScreenW, StatusH), _art.Hatch, 2f, Color.white);
            const float baseY = StatusH - 4f;
            Image icon = Img("Station", _content, _art.Station, new Color(0.35f, 0.35f, 0.35f, 1f), 40f, baseY - 19f, 18f, 18f);
            icon.enabled = _art.Station != null;
            TMP_Text place = Label("Place", _content, 15f, InkText, true, 40f + (_art.Station != null ? 24f : 0f), baseY - 22f, 220f, 22f, TextAlignmentOptions.BottomLeft);
            place.text = string.IsNullOrEmpty(_summary.Place) ? "Ga cuối" : _summary.Place;

            float right = ScreenW - 40f;
            // battery 24 x 12, border 2, 60 % full
            Img("Battery", _content, null, InkText, right - 24f, baseY - 14f, 24f, 12f);
            Img("BatteryInside", _content, null, ScreenPaper, right - 22f, baseY - 12f, 20f, 8f);
            Img("BatteryLevel", _content, null, InkText, right - 21f, baseY - 11f, 10.8f, 6f);
            float sx = right - 24f - 8f - (3f * 4f + 2f * 3f);
            for (int i = 0; i < 4; i++)
            {
                float h = 4f + 3f * i;
                Img("Signal", _content, null, InkText, sx + i * 5f, baseY - 1f - h, 3f, h);
            }
        }

        private void BuildHeader(DayEndChat chat)
        {
            float top = StatusH;
            Img("HeadTop", _content, null, Ink, 0f, top, ScreenW, 3f);
            Img("Head", _content, null, Navy, 0f, top + 3f, ScreenW, HeadH - 6.5f);
            Img("HeadBottom", _content, null, Ink, 0f, top + HeadH - 3.5f, ScreenW, 3.5f);

            // "<" back chevron, two short bars
            float cy = top + 3f + 12f + 25f;
            RectTransform a = Img("Back1", _content, null, Amber, 30f, cy - 7.5f, 3f, 12f).rectTransform;
            a.pivot = new Vector2(0.5f, 0f);
            a.anchoredPosition = new Vector2(30f + 1.5f, -cy);
            a.localEulerAngles = new Vector3(0f, 0f, -45f);
            RectTransform b = Img("Back2", _content, null, Amber, 30f, cy, 3f, 12f).rectTransform;
            b.pivot = new Vector2(0.5f, 1f);
            b.anchoredPosition = new Vector2(30f + 1.5f, -cy);
            b.localEulerAngles = new Vector3(0f, 0f, 45f);

            // avatar: amber ring, ink border, picture
            const float ax = 50f;
            float ay = cy - 29f;
            Img("AvatarRing", _content, _art.Circle, Amber, ax, ay, 58f, 58f);
            Img("AvatarBorder", _content, _art.Circle, Ink, ax + 2f, ay + 2f, 54f, 54f);
            switch (chat.Contact)
            {
                case DayEndContact.System:
                    Img("AvatarFill", _content, _art.Circle, AmberDeep, ax + 5f, ay + 5f, 48f, 48f);
                    Image lotus = Img("Lotus", _content, _skin.Lotus, Color.white, ax + 12f, ay + 12f, 34f, 34f);
                    lotus.enabled = _skin.Lotus != null;
                    break;
                default:
                    Sprite face = chat.Contact == DayEndContact.QuynhAnh ? _art.AvatarQuynhAnh : _art.AvatarCrush;
                    Img("Avatar", _content, face != null ? face : _art.Circle, face != null ? Color.white : Hex(0x6C5C94), ax + 5f, ay + 5f, 48f, 48f);
                    break;
            }

            const float tx = 50f + 58f + 12f;
            TMP_Text name = Label("Name", _content, 21f, Cream, true, tx, cy - 26f, 260f, 28f, TextAlignmentOptions.BottomLeft);
            name.text = chat.Name;
            if (chat.Heart)
            {
                float nw = Mathf.Ceil(name.GetPreferredValues(chat.Name).x);
                Image heart = Img("Heart", _content, _art.Heart, Hex(0xD77A91), tx + nw + 6f, cy - 18f, 17f, 15f);
                heart.enabled = _art.Heart != null;
            }

            float subX = tx;
            if (chat.OnlineDot)
            {
                Img("Dot", _content, _art.Circle, Amber, tx, cy + 7f, 8f, 8f);
                subX += 13f;
            }

            TMP_Text sub = Label("Status", _content, 14f, new Color(1f, 0.945f, 0.9f, 0.75f), false, subX, cy + 2f, 260f, 20f, TextAlignmentOptions.TopLeft);
            sub.text = chat.Status;
        }

        private void BuildInput()
        {
            float top = ScreenH - 38f - 44f;
            const float left = 44f;
            float fieldW = ScreenW - 36f - 44f - 10f - left;
            Img("InputBack", _content, null, ScreenPaper, 0f, ScreenH - InputH, ScreenW, InputH);
            Tiled("InputHatch", TopLeft("InputHatchArea", _content, 0f, ScreenH - InputH, ScreenW, InputH), _art.Hatch, 2f, Color.white);
            RoundRect("Field", _content, left, top, fieldW, 44f, 22f, Ink);
            RoundRect("FieldFill", _content, left + 3f, top + 3f, fieldW - 6f, 38f, 19f, BubbleIn);
            TMP_Text hint = Label("FieldHint", _content, 17f, new Color(InkText.r, InkText.g, InkText.b, 0.45f), false, left + 18f, top, fieldW - 30f, 44f, TextAlignmentOptions.Left);
            hint.text = "Nhắn tin...";
            float sendX = left + fieldW + 10f;
            Img("Send", _content, _art.Circle, Ink, sendX, top, 44f, 44f);
            Img("SendFill", _content, _art.Circle, BubbleOut, sendX + 3f, top + 3f, 38f, 38f);
            TMP_Text arrow = Label("Arrow", _content, 22f, Navy, true, sendX, top - 1f, 44f, 44f, TextAlignmentOptions.Center);
            arrow.text = "→";
        }

        private RectTransform BuildBanner()
        {
            const float left = 22f;
            const float w = ScreenW - 22f - 24f;
            const float h = 77f;
            RectTransform banner = TopLeft("Banner", _content, left, 150f, w, h);
            banner.pivot = new Vector2(0.5f, 0.5f);
            banner.anchoredPosition = new Vector2(left + w * 0.5f, -(150f + h * 0.5f));
            banner.localEulerAngles = new Vector3(0f, 0f, 1.5f);
            Bubble(banner, 0f, 0f, w, h, Cream, 14f, 3.5f, 6f, 0);

            const float ix = 3.5f + 14f;
            float iy = (h - 46f) * 0.5f;
            RoundRect("IconBorder", banner, ix, iy, 46f, 46f, 12f, Ink);
            RoundRect("IconFill", banner, ix + 3f, iy + 3f, 40f, 40f, 9f, AmberDeep);
            Image lotus = Img("Lotus", banner, _skin.Lotus, Color.white, ix + 7f, iy + 7f, 32f, 32f);
            lotus.enabled = _skin.Lotus != null;

            const float tx = ix + 46f + 12f;
            TMP_Text title = Label("Title", banner, 12.5f, Hex(0x9A5A1A), true, tx, 17f, w - tx - 10f, 18f, TextAlignmentOptions.TopLeft);
            title.characterSpacing = 9.6f;
            title.text = "HỆ THỐNG TÍCH ĐỨC";
            TMP_Text line = Label("Line", banner, 16.5f, InkText, false, tx, 37f, w - tx - 6f, 24f, TextAlignmentOptions.TopLeft);
            line.richText = true;
            line.textWrappingMode = TextWrappingModes.NoWrap;
            line.text = DayEndChatScript.BannerLine(_summary);

            if (_art.Burst != null)
            {
                Image burst = Img("Ting", banner, _art.Burst, Color.white, w - 124f + 9f, -53f, 124f, 86f);
                burst.rectTransform.localEulerAngles = new Vector3(0f, 0f, -1.5f);
                TMP_Text ting = Label("Text", burst.transform, 19f, Ink, true, 0f, 0f, 124f, 86f, TextAlignmentOptions.Center);
                ting.text = "TING!";
                ((RectTransform)ting.transform).anchoredPosition = new Vector2(0f, -3f);
            }

            return banner;
        }

        // ----- small helpers (top-left coordinates inside the parent, y down) -----

        /// <summary>Rounded box with ink border and hard shadow, like the mockup's CSS bubbles.</summary>
        private void Bubble(RectTransform parent, float x, float y, float w, float h, Color fill, float radius, float border, float shadow, int squareCorner)
        {
            // squareCorner: the mockup's 4 px corner on the speaker's side, a square patch on each layer.
            float r = radius;
            float cx = squareCorner == 1 ? x : x + w - r;
            float fx = squareCorner == 1 ? x + border : x + w - r;
            RoundRect("Shadow", parent, x + shadow, y + shadow, w, h, radius, Ink);
            if (squareCorner != 0)
            {
                Img("ShadowCorner", parent, null, Ink, cx + shadow, y + h - r + shadow, r, r);
            }

            RoundRect("Border", parent, x, y, w, h, radius, Ink);
            if (squareCorner != 0)
            {
                Img("BorderCorner", parent, null, Ink, cx, y + h - r, r, r);
            }

            RoundRect("Fill", parent, x + border, y + border, w - 2f * border, h - 2f * border, radius - border, fill);
            if (squareCorner != 0)
            {
                Img("FillCorner", parent, null, fill, fx, y + h - r, r - border, r - border);
            }
        }

        private Image RoundRect(string name, Transform parent, float x, float y, float w, float h, float radius, Color color)
        {
            Image image = Img(name, parent, _art.Round, color, x, y, w, h);
            if (_art.Round != null)
            {
                image.type = Image.Type.Sliced;
                image.pixelsPerUnitMultiplier = 40f / Mathf.Max(1f, radius);
            }

            return image;
        }

        private static Image Img(string name, Transform parent, Sprite sprite, Color color, float x, float y, float w, float h)
        {
            RectTransform rect = TopLeft(name, parent, x, y, w, h);
            Image image = rect.gameObject.AddComponent<Image>();
            image.sprite = sprite;
            image.color = color;
            image.raycastTarget = false;
            return image;
        }

        private void Tiled(string name, Transform parent, Sprite sprite, float multiplier, Color color)
        {
            if (sprite == null)
            {
                return;
            }

            Image image = Stretch(name, parent).gameObject.AddComponent<Image>();
            image.sprite = sprite;
            image.type = Image.Type.Tiled;
            image.pixelsPerUnitMultiplier = multiplier;
            image.color = color;
            image.raycastTarget = false;
        }

        private TMP_Text Label(string name, Transform parent, float size, Color color, bool bold, float x, float y, float w, float h, TextAlignmentOptions align)
        {
            TMP_Text label = SystemWindowView.Label(name, parent, _font, size, color, align);
            if (bold)
            {
                label.fontStyle = FontStyles.Bold;
            }

            Place(label.rectTransform, x, y, w, h);
            return label;
        }

        private static void Place(RectTransform rect, float x, float y, float w, float h)
        {
            rect.anchorMin = new Vector2(0f, 1f);
            rect.anchorMax = new Vector2(0f, 1f);
            rect.pivot = new Vector2(0f, 1f);
            rect.anchoredPosition = new Vector2(x, -y);
            rect.sizeDelta = new Vector2(w, h);
        }

        private static RectTransform TopLeft(string name, Transform parent, float x, float y, float w, float h)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            var rect = (RectTransform)go.transform;
            Place(rect, x, y, w, h);
            return rect;
        }

        private static RectTransform Box(string name, Transform parent, Vector2 anchor, Vector2 position, Vector2 size)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            var rect = (RectTransform)go.transform;
            rect.anchorMin = anchor;
            rect.anchorMax = anchor;
            rect.anchoredPosition = position;
            rect.sizeDelta = size;
            return rect;
        }

        private static void Center(RectTransform rect, Vector2 position, float size)
        {
            rect.anchorMin = new Vector2(0.5f, 0.5f);
            rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = position;
            rect.sizeDelta = new Vector2(size, size);
        }

        private static RectTransform Stretch(string name, Transform parent)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            var rect = (RectTransform)go.transform;
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
            return rect;
        }

        private static Color Hex(int rgb) => new Color32((byte)(rgb >> 16), (byte)(rgb >> 8), (byte)rgb, 0xFF);
    }
}
