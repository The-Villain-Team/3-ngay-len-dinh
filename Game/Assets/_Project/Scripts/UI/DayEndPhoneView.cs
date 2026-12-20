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
        [Tooltip("UI_DayEnd_Certificate: the blank 'Người tốt việc tốt' certificate paper, landscape (the words are written by code). Empty: a plain paper.")]
        public Sprite PhotoCertificate;
        [Tooltip("UI_DayEnd_NewsArrest: the news photo of Nguyên taken away by the police (day 2). Empty: a navy block.")]
        public Sprite PhotoNewsArrest;
        [Tooltip("UI_DayEnd_LotteryTicket: the lottery ticket the gamer kid gave the player (day 3). Empty: a navy block.")]
        public Sprite PhotoLotteryTicket;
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
        [Tooltip("UI_DayEnd_React_CrushTaken_1..3: comic strip after 'crush có bồ' (reads → shock → face-plant), Investigate ink style. Empty: no reaction.")]
        public Sprite[] CrushTakenPanels = new Sprite[0];
        [Tooltip("UI_DayEnd_React_CrushYes_1..3: comic strip after the crush says yes. Empty: no reaction.")]
        public Sprite[] CrushYesPanels = new Sprite[0];
        [Tooltip("UI_DayEnd_React_QuynhAnh_1..3: comic strip after Quỳnh Anh's thanks. Empty: no reaction.")]
        public Sprite[] QuynhAnhPanels = new Sprite[0];
        [Tooltip("UI_DayEnd_React_Score_1..3: day 2, high test score (peeks → disbelief → smug). Empty: no reaction.")]
        public Sprite[] ScorePanels = new Sprite[0];
        [Tooltip("UI_DayEnd_React_Certificate_1..3: day 2, Thư's certificate (twist → touched → pretend ceremony). Empty: no reaction.")]
        public Sprite[] CertificatePanels = new Sprite[0];
        [Tooltip("UI_DayEnd_React_News_1..3: day 2, news of Nguyên's arrest (reads → 'that's me' → detective). Empty: no reaction.")]
        public Sprite[] NewsPanels = new Sprite[0];
        [Tooltip("UI_DayEnd_React_WalletLost_1..3: day 3, not enough Merit, the lost wallet. Empty: no reaction.")]
        public Sprite[] WalletLostPanels = new Sprite[0];
        [Tooltip("UI_DayEnd_React_Scholarship_1..3: day 3, the 5-million scholarship. Empty: no reaction.")]
        public Sprite[] ScholarshipPanels = new Sprite[0];
        [Tooltip("UI_DayEnd_React_Lottery_1..3: day 3, the kid's lottery ticket wins 10 million. Empty: no reaction.")]
        public Sprite[] LotteryPanels = new Sprite[0];
        [Tooltip("UI_DayEnd_React_Job_1..3: day 3, Thiên Ân's IT job referral. Empty: no reaction.")]
        public Sprite[] JobPanels = new Sprite[0];

        /// <summary>The reaction's comic panels in order, at most 3, empty slots skipped.</summary>
        public List<Sprite> Reaction(DayEndReaction reaction)
        {
            Sprite[] panels;
            switch (reaction)
            {
                case DayEndReaction.CrushTaken:
                    panels = CrushTakenPanels;
                    break;
                case DayEndReaction.CrushYes:
                    panels = CrushYesPanels;
                    break;
                case DayEndReaction.QuynhAnh:
                    panels = QuynhAnhPanels;
                    break;
                case DayEndReaction.Score:
                    panels = ScorePanels;
                    break;
                case DayEndReaction.FailedCourse:
                    // Both grade reveals start with Nam peeking at his phone in disbelief.
                    panels = ScorePanels != null && ScorePanels.Length >= 2
                        ? new[] { ScorePanels[0], ScorePanels[1], Resources.Load<Sprite>("UI_DayEnd_React_FailedCourse_3") }
                        : null;
                    break;
                case DayEndReaction.Certificate:
                    panels = CertificatePanels;
                    break;
                case DayEndReaction.News:
                    panels = NewsPanels;
                    break;
                case DayEndReaction.WalletLost:
                    panels = WalletLostPanels;
                    break;
                case DayEndReaction.Scholarship:
                    panels = ScholarshipPanels;
                    break;
                case DayEndReaction.Lottery:
                    panels = LotteryPanels;
                    break;
                case DayEndReaction.Job:
                    panels = JobPanels;
                    break;
                default:
                    panels = null;
                    break;
            }

            var list = new List<Sprite>();
            if (panels != null)
            {
                foreach (Sprite panel in panels)
                {
                    if (panel != null && list.Count < 3)
                    {
                        list.Add(panel);
                    }
                }
            }

            return list;
        }

        public bool IsComplete => Hand != null && ScreenMask != null && Round != null && Circle != null;
    }

    /// <summary>
    /// End-of-day result as a phone in the player's hand (user 2026-12-12/13, team picked mockup B: Investigate ink style; approved
    /// pictures <c>fe-experiment/work/end_screen/FINAL_B*.png</c>). Step 1: the "Hệ thống Tích Đức" chat with the Merit summary;
    /// a click: step 2, the day's outcome chat (<see cref="DayEndChatScript"/>; only when the day has one); a click closes it.
    /// Messages pop in one by one (a click shows the rest at once). Motion PROPOSED (user deferred the animation talk).
    /// User 2026-12-13 (slower day end): first the game fades to black with <see cref="DayEndChatScript.IntroLine"/>, then the phone
    /// rises; after the outcome chat the phone drops, the screen goes black and a framed picture of the player's reaction
    /// (<see cref="DayEndPhoneArt.Reaction"/>, Investigate ink style) shows with his thought; a click fades to black and closes.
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
        // User 2026-12-13: slower than the first version (open 0.6, first 0.35, interval 0.55, close 0.4).
        private const float OpenSeconds = 1.0f;
        private const float CloseSeconds = 0.9f;    // phone drops while the screen goes black (never the game behind)
        private const float SwitchSeconds = 0.8f;   // old messages leave one by one, then the new chat's frame fades in
        private const float HoldoverSeconds = 1.4f; // stays black after closing so the "Ngày N" screen fades in over black, not over the game
        private const float FirstMessageDelay = 0.6f;
        private const float MessageInterval = 0.9f;
        private const float PopSeconds = 0.36f;
        private const float PopRise = 26f;          // a message slides up this far while it appears
        private const float SwitchOutRise = 18f;    // ...and drifts up this far while it leaves
        private const float RigDrop = 900f;

        // Black screen before the phone and around the reaction (PROPOSED).
        private const float DarkenSeconds = 1.2f;   // game → black
        private const float IntroTextIn = 0.6f;
        private const float IntroTextHold = 1.6f;
        private const float IntroTextOut = 0.5f;
        private const float RevealSeconds = 0.8f;   // black → phone / reaction
        private const float EndSeconds = 1.0f;      // reaction → black, then closed

        // Reaction comic strip (DL-614, PROPOSED): panels slam in one by one, then the gag FX, the typed thought, the mascot.
        private const float FirstPanelAt = 0.5f;
        private const float PanelInterval = 1.4f;
        private const float PanelPopSeconds = 0.45f;
        private const float PanelDrop = 40f;        // a panel falls in from this far above its place
        private const float ShakeSeconds = 0.3f;
        private const float ShakeSize = 10f;
        private const float StripMargin = 48f;      // the strip (frames, shadow, thought bubble) always stays this far inside the screen
        private const float PanelsOutSeconds = 0.45f;
        private const float ThoughtAfterPanels = 0.8f;
        private const float TypeSecondsPerChar = 0.04f;
        private const float MascotAfterThought = 0.5f;
        private const float MascotSayDelay = 0.6f;
        private const float HintAfterMascot = 0.8f;
        private static readonly Vector2 MascotSpot = new Vector2(-640f, -330f);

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
        private static readonly Color CertPaper = Hex(0xFAEED6);
        private static readonly Color Faded = new Color(0.137f, 0.118f, 0.282f, 0.55f);

        private enum Phase
        {
            Hidden,
            Capturing,
            Intro,
            Opening,
            Step1,
            Switching,
            Step2,
            Closing,
            Leaving,
            Reaction,
            Ending,
            Holdover, // closed already, still black until the next screen covers it
        }

        private sealed class Pop
        {
            public RectTransform Rect;
            public Vector2 Home;
            public CanvasGroup Group;
            public float At;
            public bool Shown;
            public SystemSound Sound;
            public bool ScholarshipNotice;
        }

        private readonly List<Pop> _pops = new List<Pop>();
        private readonly List<Image> _typingDots = new List<Image>();

        private DayEndPhoneArt _art;
        private SystemWindowSkin _skin;
        private TMP_FontAsset _font;
        private AudioSource _audio;
        private CanvasGroup _root;
        private RectTransform _stageRect;
        private CanvasGroup _stage;
        private CanvasGroup _curtain;
        private CanvasGroup _introText;
        private CanvasGroup _reaction;
        private RectTransform _strip;             // the panels' parent (shakes)
        private readonly List<RectTransform> _panels = new List<RectTransform>();
        private readonly List<Image> _panelArt = new List<Image>();
        private readonly List<Vector2> _panelHome = new List<Vector2>();
        private Vector2 _thoughtHome;
        private Vector2 _mascotSayHome;
        private readonly List<FxBit> _fx = new List<FxBit>();
        private DayEndReaction _reactionOutcome;
        private ApprovedRemarks.Line[] _replies;
        private int _replyIndex;
        private int _soundedPanels;
        private bool _gagSounded;
        private int _typedChars;
        private bool _mascotCalled;
        private CanvasGroup _thought;
        private TMP_Text _thoughtText;
        private string _thoughtFull = string.Empty;
        private SystemMascotArt _mascotArt;
        private SystemMascotView _mascot;
        private CanvasGroup _mascotSay;
        private TMP_Text _mascotText;

        /// <summary>One gag effect bit on the last panel (gloom line, sparkle, heart), animated from the reaction time.</summary>
        private sealed class FxBit
        {
            public RectTransform Rect;
            public Image Image;
            public Vector2 Home;
            public float Phase;
            public float Size;
        }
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

        public bool IsOpen => _phase != Phase.Hidden && _phase != Phase.Holdover;

        /// <summary>1 = the Merit summary, 2+ = the follow-up chats (<see cref="DayEndChatScript.FollowUpChats"/>); 0 when hidden.</summary>
        public int Step => _phase == Phase.Hidden ? 0 : _step;

        /// <summary>True once every message of the current step has popped in (the hint shows).</summary>
        public bool AllShown => _pops.TrueForAll(p => p.Shown);

        /// <summary>True while the player's reaction picture is on screen (after the outcome chat).</summary>
        public bool ShowingReaction => _phase == Phase.Reaction;

        /// <summary>The full thought under the reaction strip (tests).</summary>
        public string ReactionText => _replyIndex > 0 ? _thoughtText.text : _thoughtFull;

        /// <summary>Comic panels in the current reaction strip.</summary>
        public int ReactionPanelCount => _panels.Count;

        /// <summary>The mascot's line on screen (empty until it speaks).</summary>
        public string MascotText => _mascotText != null && _mascotSay.alpha > 0f ? _mascotText.text : string.Empty;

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
        private List<DayEndChat> _followUps = new List<DayEndChat>();

        /// <summary>Called when the school reveals Thư's updated score and scholarship eligibility.</summary>
        public Action ThuScoreUpdateSeen { get; set; }

        public static DayEndPhoneView Create(Transform parent, TMP_FontAsset font, DayEndPhoneArt art, SystemWindowSkin skin, SystemMascotArt mascotArt = null)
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
            view._mascotArt = mascotArt;
            view.Build();
            go.SetActive(false);
            return view;
        }

        public void Show(DaySummary summary, Action closed) => ShowFromStep(summary, closed, 1);

        internal void ShowFromStep(DaySummary summary, Action closed, int firstStep)
        {
            _summary = summary ?? throw new ArgumentNullException(nameof(summary));
            _closed = closed;
            _followUps = DayEndChatScript.FollowUpChats(summary);
            _step = Mathf.Clamp(firstStep, 1, _followUps.Count + 1);
            _pendingChat = null;
            _phase = Phase.Intro;
            gameObject.SetActive(true); // active first: TMP measures text only once it is awake
            _time = 0f;
            SetOpenPose(0f);
            _root.alpha = 1f;
            _curtain.alpha = 0f;
            _introText.alpha = 0f;
            _reaction.alpha = 0f;
            _thought.alpha = 0f;
            _mascotSay.alpha = 0f;
            _mascot.Hide();
            _hint.alpha = 0f;
            _contentGroup.alpha = 1f;
            _dayChip.text = "NGÀY " + summary.Day;
            _place.text = string.IsNullOrEmpty(summary.Place) ? "Ga cuối" : "Ga cuối · " + summary.Place;
            FitChip();
            BuildChat(_step == 1 ? DayEndChatScript.SystemChat(summary) : _followUps[_step - 2]);
            _backdrop.enabled = false;
            if (_art.Background != null)
            {
                // User 2026-12-13: the player is home by now, so his room is behind the phone (not the carriage).
                ReleaseBackdrop();
                _backdrop.texture = _art.Background.texture;
                _backdrop.uvRect = new Rect(0f, 0f, 1f, 1f);
                _backdrop.enabled = true;
            }
            else if (Application.isPlaying)
            {
                _phase = Phase.Capturing;
                StartCoroutine(CaptureBackdrop());
            }
            else
            {
                _phase = Phase.Intro;
            }

            if (firstStep > 1 && _phase == Phase.Intro)
            {
                Advance();
                Advance();
            }
        }

        private float IntroSeconds => DarkenSeconds + IntroTextIn + IntroTextHold + IntroTextOut;

        /// <summary>From the black screen: the phone starts rising while the black lifts.</summary>
        private void StartOpening()
        {
            if (_pendingChat != null)
            {
                SwitchChat();
            }

            _phase = Phase.Opening;
            _time = 0f;
            _introText.alpha = 0f;
            _curtain.alpha = 1f;
            SetOpenPose(0f); // the room (stage) is fully there behind the black: the curtain alone lifts, the game never shows
        }

        /// <summary>After the last chat: the reaction picture when this outcome has one, else the phone just drops.</summary>
        private void LeavePhone()
        {
            _hint.alpha = 0f;
            _time = 0f;
            DayEndReaction outcome = DayEndChatScript.ReactionOf(_summary);
            List<Sprite> panels = _art.Reaction(outcome);
            string thought = DayEndChatScript.ReactionThought(outcome);
            if (panels.Count == 0 || thought == null)
            {
                _phase = Phase.Closing;
                return;
            }

            _reactionOutcome = outcome;
            _replyIndex = 0;
            _replies = outcome == DayEndReaction.CrushTaken ? ApprovedRemarks.Lines(7)
                : outcome == DayEndReaction.Job ? ApprovedRemarks.Lines(25) : null;
            BuildStrip(panels);
            _thoughtFull = thought;
            _thoughtText.text = thought;
            FitThought();
            _thoughtText.maxVisibleCharacters = 0;
            string line = DayEndChatScript.MascotLine(outcome) ?? string.Empty;
            _mascotText.text = line;
            FitMascotSay();
            KeepThoughtClearOfMascot();
            _phase = Phase.Leaving;
        }

        /// <summary>The thought bubble sits under the last panel; when it would run into the mascot's line (bottom left), slide it right.</summary>
        private void KeepThoughtClearOfMascot()
        {
            var thought = (RectTransform)_thought.transform;
            var say = (RectTransform)_mascotSay.transform;
            Rect canvasRect = ((RectTransform)transform).rect;
            float canvasW = canvasRect.width > 100f ? canvasRect.width : 1920f;
            float tw = thought.sizeDelta.x;
            float sayRight = _mascotSayHome.x + say.sizeDelta.x;
            bool sameRow = Mathf.Abs(_thoughtHome.y - _mascotSayHome.y) < (thought.sizeDelta.y + say.sizeDelta.y) * 0.5f + 8f;
            if (!sameRow || _mascotText.text.Length == 0 || _thoughtHome.x - tw * 0.5f >= sayRight + 24f)
            {
                return;
            }

            float x = sayRight + 24f + tw * 0.5f;
            x = Mathf.Min(x, canvasW * 0.5f - StripMargin * 0.5f - tw * 0.5f);
            _thoughtHome = new Vector2(Mathf.Max(x, _thoughtHome.x), _thoughtHome.y);
            thought.anchoredPosition = _thoughtHome;
        }

        private void StartReaction()
        {
            _phase = Phase.Reaction;
            _time = 0f;
            _stage.alpha = 0f;
            _reaction.alpha = 1f;
            _curtain.alpha = 1f;
            _thought.alpha = 0f;
            _mascotSay.alpha = 0f;
            _soundedPanels = 0;
            _gagSounded = false;
            _typedChars = 0;
            _mascotCalled = false;
            TickReaction(0f);
        }

        // ----- reaction timeline (all from _time, so a click can jump to the end) -----

        private float LastPanelAt => FirstPanelAt + PanelInterval * (_panels.Count - 1);
        private float ThoughtAt => LastPanelAt + ThoughtAfterPanels;
        private float ThoughtDoneAt => ThoughtAt + TypeSecondsPerChar * _thoughtFull.Length;
        private float MascotAt => ThoughtDoneAt + MascotAfterThought;
        private float MascotSayAt => MascotAt + MascotSayDelay;
        private float ReactionDoneAt => MascotSayAt + HintAfterMascot;

        // Once the original strip is complete, each click advances exactly one approved reply.
        private bool NextReply()
        {
            if (_replies == null || _replyIndex >= _replies.Length) return false;
            var line = _replies[_replyIndex++];
            _thought.alpha = line.Mascot ? 0f : 1f;
            _mascotSay.alpha = line.Mascot ? 1f : 0f;
            if (line.Mascot)
            {
                _mascotText.text = line.text;
                FitMascotSay();
            }
            else
            {
                _thoughtText.text = line.text;
                _thoughtText.maxVisibleCharacters = int.MaxValue;
                FitThought();
            }
            _hint.alpha = 1f;
            return true;
        }

        private void TickReaction(float dt)
        {
            if (_replyIndex > 0) return;
            _curtain.alpha = 1f - Mathf.Clamp01(_time / RevealSeconds);

            // Panels slam in (scale down from big with a little overshoot), later ones shake the strip.
            Vector2 shake = Vector2.zero;
            for (int i = 0; i < _panels.Count; i++)
            {
                float t = _time - (FirstPanelAt + PanelInterval * i);
                var group = _panels[i].GetComponent<CanvasGroup>();
                if (t < 0f)
                {
                    group.alpha = 0f;
                    continue;
                }

                if (i >= _soundedPanels)
                {
                    _soundedPanels = i + 1;
                    Play(SystemSound.Slam);
                }

                float k = Mathf.Clamp01(t / PanelPopSeconds);
                group.alpha = Mathf.Clamp01(k * 3f);
                float s = Mathf.LerpUnclamped(1.14f, 1f, BackOut(k));
                _panels[i].localScale = new Vector3(s, s, 1f);
                _panels[i].anchoredPosition = _panelHome[i] + new Vector2(0f, PanelDrop * (1f - EaseOut(k)));
                if (i > 0 && t < ShakeSeconds)
                {
                    float amp = ShakeSize * (1f - t / ShakeSeconds);
                    shake += new Vector2(Mathf.Sin(t * 97f), Mathf.Cos(t * 83f)) * amp;
                }
            }

            _strip.anchoredPosition = shake;

            // Gag effects on the last panel, with the outcome's sound.
            float fxTime = _time - LastPanelAt - PanelPopSeconds;
            if (fxTime >= 0f && !_gagSounded)
            {
                _gagSounded = true;
                if (_audio != null && Application.isPlaying)
                {
                    _audio.PlayOneShot(SystemSounds.Clip(IsSadReaction ? GagSound.SadTrombone : GagSound.HappyJingle));
                }
            }

            AnimateFx(fxTime);

            // Last panel breathes a little once it is in.
            if (_panelArt.Count > 0)
            {
                float breath = fxTime > 0f ? 1f + 0.008f * Mathf.Sin(fxTime * 1.8f) : 1f;
                _panelArt[_panelArt.Count - 1].rectTransform.localScale = new Vector3(breath, breath, 1f);
            }

            // The thought pops in and types out.
            float tt = _time - ThoughtAt;
            float tk = Mathf.Clamp01(tt / 0.35f);
            _thought.alpha = tt < 0f ? 0f : Mathf.Clamp01(tk * 2.5f);
            float ts = tt < 0f ? 0.85f : Mathf.LerpUnclamped(0.85f, 1f, BackOut(tk));
            _thought.transform.localScale = new Vector3(ts, ts, 1f);
            ((RectTransform)_thought.transform).anchoredPosition = _thoughtHome + new Vector2(0f, -18f * (1f - EaseOut(tk)));
            int chars = tt < 0f ? 0 : Mathf.Min(_thoughtFull.Length, Mathf.FloorToInt(tt / TypeSecondsPerChar));
            if (chars > _typedChars)
            {
                if (chars / 2 != _typedChars / 2 && chars < _thoughtFull.Length)
                {
                    Play(SystemSound.Type);
                }

                _typedChars = chars;
            }

            _thoughtText.maxVisibleCharacters = chars;

            // The mascot flies in and teases.
            if (_time >= MascotAt && !_mascotCalled && _mascotText.text.Length > 0)
            {
                _mascotCalled = true;
                _mascot.Appear(MascotSpot, SystemMascotView.RestSwing);
                Play(SystemSound.Ting);
            }

            float st = _time - MascotSayAt;
            // The line pops out of the mascot's mouth: grows from its left tip, sliding a little to the right.
            float sk = Mathf.Clamp01(st / 0.4f);
            _mascotSay.alpha = _mascotText.text.Length == 0 || st < 0f ? 0f : Mathf.Clamp01(sk * 3f);
            float ss = st < 0f ? 0.6f : Mathf.LerpUnclamped(0.6f, 1f, BackOut(sk));
            _mascotSay.transform.localScale = new Vector3(ss, ss, 1f);
            ((RectTransform)_mascotSay.transform).anchoredPosition = _mascotSayHome + new Vector2(-28f * (1f - EaseOut(sk)), 0f);

            _hint.alpha = _time >= ReactionDoneAt ? Mathf.Clamp01(_hint.alpha + dt * 3f) : 0f;
        }

        public void Hide()
        {
            StopAllCoroutines();
            if (_mascot != null)
            {
                _mascot.Hide();
            }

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
                case Phase.Intro:
                    StartOpening(); // a click cuts the black screen short
                    break;
                case Phase.Opening:
                    _time = OpenSeconds;
                    SetOpenPose(1f);
                    _curtain.alpha = 0f;
                    _phase = _step == 1 ? Phase.Step1 : Phase.Step2;
                    _stepTime = 0f;
                    ShowAll();
                    break;
                case Phase.Switching:
                    // A click mid-switch lands on the outcome chat with every message shown.
                    if (_pendingChat != null)
                    {
                        SwitchChat();
                    }

                    _contentGroup.alpha = 1f;
                    _phase = Phase.Step2;
                    _stepTime = 0f;
                    ShowAll();
                    break;
                case Phase.Leaving:
                    StartReaction(); // skip the drop; the strip fades in from black as usual
                    break;
                case Phase.Reaction:
                    if (_time < ReactionDoneAt)
                    {
                        // Show the whole strip at once, without replaying every sound.
                        _soundedPanels = _panels.Count;
                        _typedChars = _thoughtFull.Length;
                        _time = ReactionDoneAt;
                        TickReaction(0f);
                        return;
                    }

                    Play(SystemSound.Next);
                    if (NextReply()) return;
                    _hint.alpha = 0f;
                    _mascot.Disappear();
                    _phase = Phase.Ending;
                    _time = 0f;
                    break;
                case Phase.Step1:
                case Phase.Step2:
                    if (!AllShown)
                    {
                        ShowAll();
                        return;
                    }

                    Play(SystemSound.Next);
                    DayEndChat outcome = _step - 1 < _followUps.Count ? _followUps[_step - 1] : null;
                    if (outcome != null)
                    {
                        _phase = Phase.Switching; // the black "Tối hôm đó..." screen always opens the chain, never sits between chats
                        _time = 0f;
                        _pendingChat = outcome;
                    }
                    else
                    {
                        LeavePhone();
                    }

                    _hint.alpha = 0f;
                    break;
            }
        }

        private DayEndChat _pendingChat;

        private void SwitchChat()
        {
            BuildChat(_pendingChat);
            _pendingChat = null;
            _step++;
        }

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
                case Phase.Intro:
                {
                    _time += dt;
                    _curtain.alpha = Mathf.Clamp01(_time / DarkenSeconds);
                    float t = _time - DarkenSeconds;
                    _introText.alpha = t < 0f ? 0f
                        : t < IntroTextIn ? t / IntroTextIn
                        : t < IntroTextIn + IntroTextHold ? 1f
                        : 1f - Mathf.Clamp01((t - IntroTextIn - IntroTextHold) / IntroTextOut);
                    if (_time >= IntroSeconds)
                    {
                        StartOpening();
                    }

                    break;
                }

                case Phase.Leaving:
                    // The phone drops while the screen goes black, then the reaction picture.
                    _time += dt;
                    SetOpenPose(1f - Mathf.Clamp01(_time / CloseSeconds));
                    _curtain.alpha = Mathf.Clamp01(_time / RevealSeconds);
                    if (_time >= Mathf.Max(CloseSeconds, RevealSeconds) + 0.3f)
                    {
                        StartReaction();
                    }

                    break;
                case Phase.Reaction:
                    _time += dt;
                    TickReaction(dt);
                    break;
                case Phase.Ending:
                    _time += dt;
                    AnimateFx(ReactionDoneAt - LastPanelAt - PanelPopSeconds + _time);
                    TickEnding(_time);
                    if (_time >= EndSeconds + 0.2f)
                    {
                        FinishToBlack();
                    }

                    break;
                case Phase.Holdover:
                    _time += dt;
                    _curtain.alpha = 1f;
                    if (_time >= HoldoverSeconds)
                    {
                        Hide();
                    }

                    break;
                case Phase.Opening:
                    _time += dt;
                    SetOpenPose(Mathf.Clamp01(_time / OpenSeconds));
                    _curtain.alpha = 1f - EaseOut(Mathf.Clamp01(_time / RevealSeconds));
                    if (_time >= OpenSeconds)
                    {
                        _phase = _step == 1 ? Phase.Step1 : Phase.Step2;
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
                        SwitchChat();
                    }

                    // First half: the old messages leave one by one (newest first), then the whole screen dims. Second half: the new frame fades in.
                    if (_pendingChat != null)
                    {
                        SwitchOut(Mathf.Clamp01(_time / half));
                    }

                    _contentGroup.alpha = _time < half
                        ? 1f - EaseOut(Mathf.Clamp01((_time / half - 0.55f) / 0.45f))
                        : Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((_time - half) / half));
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
                    _curtain.alpha = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((_time - 0.2f) / (CloseSeconds - 0.2f)));
                    if (_time >= CloseSeconds)
                    {
                        FinishToBlack();
                    }

                    break;
            }

            AnimateTyping();
        }

        // ----- motion -----

        private void SetOpenPose(float k)
        {
            bool closing = _phase == Phase.Closing || _phase == Phase.Leaving;
            float eased = closing ? k * k : 1f - Mathf.Pow(1f - k, 3f);
            // Only the intro shows the game (it darkens). From the first black frame on, the room is fully opaque: every fade is the black
            // curtain's, so the game never shows through behind the phone.
            _stage.alpha = _phase == Phase.Intro ? 0f : 1f;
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
                    Reveal(pop);
                    Play(pop.Sound);
                }

                // Slides up into place while fading in, with a small settle (bubbles grow from their bottom corner).
                float k = Mathf.Clamp01(t / PopSeconds);
                pop.Group.alpha = Mathf.Clamp01(k * 2.2f);
                float s = Mathf.LerpUnclamped(0.9f, 1f, BackOut(k));
                pop.Rect.localScale = new Vector3(s, s, 1f);
                pop.Rect.anchoredPosition = pop.Home + new Vector2(0f, -PopRise * (1f - EaseOut(k)));
            }

            _hint.alpha = AllShown ? Mathf.Clamp01(_hint.alpha + Time.unscaledDeltaTime * 3f) : 0f;
        }

        private void ShowAll()
        {
            foreach (Pop pop in _pops)
            {
                Reveal(pop);
                pop.Group.alpha = 1f;
                pop.Rect.localScale = Vector3.one;
                pop.Rect.anchoredPosition = pop.Home;
                pop.At = Mathf.Min(pop.At, _stepTime - PopSeconds);
            }
        }

        private void Reveal(Pop pop)
        {
            if (pop.Shown)
            {
                return;
            }

            pop.Shown = true;
            if (pop.ScholarshipNotice)
            {
                ThuScoreUpdateSeen?.Invoke();
            }
        }

        /// <summary>The old chat leaving: each message fades and drifts up, newest first (<paramref name="k"/> 0 → 1).</summary>
        private void SwitchOut(float k)
        {
            const float span = 0.5f; // share of the time over which the starts are spread
            int n = _pops.Count;
            for (int i = 0; i < n; i++)
            {
                Pop pop = _pops[i];
                if (!pop.Shown)
                {
                    continue;
                }

                float delay = n > 1 ? span * (n - 1 - i) / (n - 1) : 0f;
                float lk = Mathf.Clamp01((k - delay) / (1f - span));
                pop.Group.alpha = 1f - EaseOut(lk);
                float s = Mathf.Lerp(1f, 0.96f, lk);
                pop.Rect.localScale = new Vector3(s, s, 1f);
                pop.Rect.anchoredPosition = pop.Home + new Vector2(0f, SwitchOutRise * lk * lk);
            }
        }

        /// <summary>Closing the reaction: panels, thought and mascot line leave in turn (last panel first), then the screen goes black.</summary>
        private void TickEnding(float t)
        {
            // Everything leaves at the same time (user 2026-12-13): panels, thought and mascot line share one timing.
            for (int i = 0; i < _panels.Count; i++)
            {
                float k = Mathf.Clamp01(t / PanelsOutSeconds);
                _panels[i].GetComponent<CanvasGroup>().alpha = 1f - k * k;
                float s = Mathf.Lerp(1f, 0.94f, k);
                _panels[i].localScale = new Vector3(s, s, 1f);
                _panels[i].anchoredPosition = _panelHome[i] + new Vector2(0f, -22f * k * k);
            }

            _strip.anchoredPosition = Vector2.zero;
            float sayK = Mathf.Clamp01(t / PanelsOutSeconds);
            _mascotSay.alpha = Mathf.Min(_mascotSay.alpha, 1f - sayK);
            float sayS = Mathf.Lerp(1f, 0.7f, sayK);
            _mascotSay.transform.localScale = new Vector3(sayS, sayS, 1f);
            ((RectTransform)_mascotSay.transform).anchoredPosition = _mascotSayHome + new Vector2(-24f * sayK, 0f);
            float thoughtK = Mathf.Clamp01(t / PanelsOutSeconds);
            _thought.alpha = Mathf.Min(_thought.alpha, 1f - thoughtK);
            ((RectTransform)_thought.transform).anchoredPosition = _thoughtHome + new Vector2(0f, -16f * thoughtK * thoughtK);
            _curtain.alpha = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((t - 0.3f) / (EndSeconds - 0.3f)));
        }

        /// <summary>Done: tells the caller, but stays black for a moment so the next screen fades in over black, not over the game.</summary>
        private void FinishToBlack()
        {
            Action done = _closed;
            _closed = null;
            _phase = Phase.Holdover;
            _time = 0f;
            _curtain.alpha = 1f;
            done?.Invoke();
        }

        private static float EaseOut(float k)
        {
            float x = 1f - Mathf.Clamp01(k);
            return 1f - x * x * x;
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
            _phase = Phase.Intro;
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
            // The phone scene sits on its own stage; the reaction picture, hint, paper grain and black curtain lie over it.
            _stageRect = Stretch("Stage", transform);
            _stage = _stageRect.gameObject.AddComponent<CanvasGroup>();
            Transform stage = _stageRect;
            RectTransform back = Stretch("Backdrop", stage);
            Image under = back.gameObject.AddComponent<Image>();
            under.color = Hex(0x262A55);
            under.raycastTarget = true; // swallows every click behind the window and forwards it here
            RectTransform snap = Stretch("Snapshot", stage);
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

            Image dim = Stretch("Dim", stage).gameObject.AddComponent<Image>();
            dim.color = new Color(0.11f, 0.12f, 0.29f, 0.58f);
            dim.raycastTarget = false;
            Tiled("Halftone", stage, _art.Halftone, 1f, new Color(1f, 1f, 1f, 0.75f));

            BuildSide();

            _rig = Box("Rig", stage, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(1920f, 1080f));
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

            BuildReaction();
            BuildHint();
            Tiled("PaperGrain", transform, _art.Paper, 1f, new Color(1f, 1f, 1f, 0.55f));
            BuildCurtain();
        }

        /// <summary>
        /// The player's reaction (DL-614): a comic strip of 1–3 ink-framed panels on a dark ground, gag effects on the last one,
        /// his typed thought in a bubble under it and the system mascot teasing him (bottom left). Panels are built per show.
        /// </summary>
        private void BuildReaction()
        {
            RectTransform layer = Stretch("Reaction", transform);
            _reaction = layer.gameObject.AddComponent<CanvasGroup>();
            _reaction.alpha = 0f;
            _reaction.blocksRaycasts = false;
            Image ground = Stretch("Ground", layer).gameObject.AddComponent<Image>();
            ground.color = Hex(0x15132E);
            ground.raycastTarget = false;
            Tiled("Halftone", layer, _art.Halftone, 1f, new Color(1f, 1f, 1f, 0.35f));

            _strip = Stretch("Strip", layer);

            RectTransform thought = Box("Thought", layer, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(800f, 76f));
            _thought = thought.gameObject.AddComponent<CanvasGroup>();
            _thought.alpha = 0f;
            _thought.blocksRaycasts = false;
            _thoughtText = Label("Text", thought, 30f, InkText, true, 0f, 0f, 800f, 76f, TextAlignmentOptions.Center);
            _thoughtText.fontStyle |= FontStyles.Italic;

            // The mascot lives in a centred full-screen rect (its spots are centre-origin canvas units).
            RectTransform mascotLayer = Stretch("MascotLayer", layer);
            _mascot = SystemMascotView.Create(mascotLayer, _mascotArt);
            _mascot.Hide();
            // Fixed home (read once here): re-reading it from the live position after the slide-out made it drift left on every day end.
            _mascotSayHome = MascotSpot + new Vector2(125f, 10f);
            RectTransform say = Box("MascotSay", layer, new Vector2(0.5f, 0.5f), _mascotSayHome, new Vector2(500f, 70f));
            say.pivot = new Vector2(0f, 0.5f);
            _mascotSay = say.gameObject.AddComponent<CanvasGroup>();
            _mascotSay.alpha = 0f;
            _mascotSay.blocksRaycasts = false;
            _mascotText = Label("Text", say, 25f, InkText, false, 0f, 0f, 500f, 70f, TextAlignmentOptions.Center);
        }

        /// <summary>Panel centres, heights and tilts for 1, 2 or 3 panels (canvas units, centre origin; PROPOSED).</summary>
        private static (Vector2 center, float height, float angle)[] StripLayout(int count)
        {
            switch (count)
            {
                case 1:
                    return new[] { (new Vector2(0f, 60f), 720f, -1.2f) };
                case 2:
                    return new[] { (new Vector2(-380f, 90f), 560f, -2f), (new Vector2(330f, 50f), 640f, 1.2f) };
                default:
                    return new[]
                    {
                        (new Vector2(-610f, 110f), 480f, -2.5f),
                        (new Vector2(-90f, 150f), 420f, 2f),
                        (new Vector2(480f, 50f), 620f, -1.2f),
                    };
            }
        }

        private void BuildStrip(List<Sprite> pictures)
        {
            for (int i = _strip.childCount - 1; i >= 0; i--)
            {
                DestroyNow(_strip.GetChild(i).gameObject);
            }

            _panels.Clear();
            _panelArt.Clear();
            _panelHome.Clear();
            _fx.Clear();
            (Vector2 center, float height, float angle)[] layout = StripLayout(pictures.Count);

            // Fit: shrink the whole strip (frames + shadow + thought bubble under the last one) until it lies inside the real canvas
            // with a margin, whatever the window's aspect ratio (the canvas is 1920 x 1080 only at 16:9).
            Rect canvasRect = ((RectTransform)transform).rect;
            float canvasW = canvasRect.width > 100f ? canvasRect.width : 1920f;
            float canvasH = canvasRect.height > 100f ? canvasRect.height : 1080f;
            const float pad = 16f;                 // shadow + tilt
            const float thoughtBelow = 60f + 38f;  // gap + half the thought bubble
            const float thoughtHalfW = 400f;
            float extX = 0f;
            float extTop = 0f;
            float extBottom = 0f;
            for (int i = 0; i < pictures.Count; i++)
            {
                float ph = layout[i].height;
                float pw = pictures[i].rect.height > 0f ? ph * pictures[i].rect.width / pictures[i].rect.height : ph;
                extX = Mathf.Max(extX, Mathf.Abs(layout[i].center.x) + pw * 0.5f + pad);
                extTop = Mathf.Max(extTop, layout[i].center.y + ph * 0.5f + pad);
                extBottom = Mathf.Max(extBottom, -(layout[i].center.y - ph * 0.5f - pad));
                if (i == pictures.Count - 1)
                {
                    extX = Mathf.Max(extX, Mathf.Abs(layout[i].center.x) + thoughtHalfW);
                    extBottom = Mathf.Max(extBottom, -(layout[i].center.y - ph * 0.5f - thoughtBelow));
                }
            }

            float fit = Mathf.Min(1f,
                (canvasW * 0.5f - StripMargin) / Mathf.Max(1f, extX),
                (canvasH * 0.5f - StripMargin) / Mathf.Max(1f, extTop),
                (canvasH * 0.5f - StripMargin) / Mathf.Max(1f, extBottom));

            for (int i = 0; i < pictures.Count; i++)
            {
                Sprite sprite = pictures[i];
                float h = layout[i].height * fit;
                float w = sprite.rect.height > 0f ? h * sprite.rect.width / sprite.rect.height : h;
                RectTransform panel = Box("Panel" + (i + 1), _strip, new Vector2(0.5f, 0.5f), layout[i].center * fit, new Vector2(w, h));
                _panelHome.Add(panel.anchoredPosition);
                panel.localEulerAngles = new Vector3(0f, 0f, layout[i].angle);
                panel.gameObject.AddComponent<CanvasGroup>().alpha = 0f;
                Img("Shadow", panel, null, Ink, 12f, 12f, w, h);
                Img("Border", panel, null, Cream, 0f, 0f, w, h);
                Img("Ink", panel, null, Ink, 6f, 6f, w - 12f, h - 12f);
                RectTransform window = TopLeft("Window", panel, 10f, 10f, w - 20f, h - 20f);
                // A stencil Mask, not RectMask2D: the panel is tilted, and RectMask2D clips to an upright box, so the picture's corners
                // used to poke out of the white frame.
                Image windowShape = window.gameObject.AddComponent<Image>();
                windowShape.color = Color.white;
                windowShape.raycastTarget = false;
                window.gameObject.AddComponent<Mask>().showMaskGraphic = false;
                Image art = Img("Picture", window, sprite, Color.white, 0f, 0f, w - 20f, h - 20f);
                art.rectTransform.pivot = new Vector2(0.5f, 0.5f);
                art.rectTransform.anchoredPosition = new Vector2((w - 20f) * 0.5f, -(h - 20f) * 0.5f);
                _panels.Add(panel);
                _panelArt.Add(art);
            }

            RectTransform last = _panels[_panels.Count - 1];
            BuildFx((RectTransform)last.Find("Window"), last.sizeDelta - new Vector2(20f, 20f));

            // Thought bubble under the last panel.
            var thought = (RectTransform)_thought.transform;
            _thoughtHome = last.anchoredPosition + new Vector2(0f, -last.sizeDelta.y * 0.5f - 60f);
            thought.anchoredPosition = _thoughtHome;
            ((RectTransform)_mascotSay.transform).anchoredPosition = _mascotSayHome;
        }

        /// <summary>The sad endings (crush taken, day-3 lost wallet): gloom lines and the "wah wah" trombone instead of sparkles and the jingle.</summary>
        private bool IsSadReaction => _reactionOutcome == DayEndReaction.CrushTaken
            || _reactionOutcome == DayEndReaction.WalletLost || _reactionOutcome == DayEndReaction.FailedCourse;

        /// <summary>Gag effects inside the last panel: gloom lines (sad endings) or sparkles / hearts (happy outcomes).</summary>
        private void BuildFx(RectTransform window, Vector2 size)
        {
            var random = new System.Random(7);
            float R(float a, float b) => a + (float)random.NextDouble() * (b - a);
            if (IsSadReaction)
            {
                // Manga "gloom" lines hanging over the top of the panel.
                for (int i = 0; i < 11; i++)
                {
                    float x = size.x * (0.08f + 0.84f * i / 10f) + R(-10f, 10f);
                    float len = R(90f, 190f);
                    Image bar = Img("Gloom" + i, window, null, new Color(Ink.r, Ink.g, Ink.b, 0f), x, 0f, R(4f, 7f), len);
                    _fx.Add(new FxBit { Rect = bar.rectTransform, Image = bar, Home = new Vector2(x, 0f), Phase = R(0f, 1f), Size = len });
                }

                return;
            }

            bool hearts = _reactionOutcome == DayEndReaction.QuynhAnh;
            for (int i = 0; i < 8; i++)
            {
                bool heart = hearts && i % 2 == 0;
                Sprite sprite = heart ? _art.Heart : (_art.Burst != null ? _art.Burst : _art.Circle);
                float s = heart ? R(34f, 52f) : R(30f, 58f);
                var home = new Vector2(R(0.06f, 0.94f) * size.x, -R(0.06f, 0.5f) * size.y);
                Image bit = Img(heart ? "Heart" + i : "Sparkle" + i, window, sprite, heart ? Hex(0xE592A6) : Amber, home.x, -home.y, s, s);
                bit.rectTransform.pivot = new Vector2(0.5f, 0.5f);
                bit.preserveAspect = true;
                _fx.Add(new FxBit { Rect = bit.rectTransform, Image = bit, Home = home, Phase = R(0f, 1f), Size = s });
            }
        }

        /// <summary>Moves the gag effects; <paramref name="t"/> = seconds since they started (negative: hidden).</summary>
        private void AnimateFx(float t)
        {
            float fadeIn = Mathf.Clamp01(t / 0.6f);
            foreach (FxBit bit in _fx)
            {
                if (bit.Rect == null)
                {
                    continue;
                }

                Color c = bit.Image.color;
                if (bit.Rect.name.StartsWith("Gloom", StringComparison.Ordinal))
                {
                    // Slow downward drift, each line breathing in and out.
                    float cycle = Mathf.Repeat(t * 0.35f + bit.Phase, 1f);
                    bit.Rect.anchoredPosition = new Vector2(bit.Home.x, -cycle * 40f);
                    c.a = 0.7f * fadeIn * Mathf.Sin(cycle * Mathf.PI);
                }
                else if (bit.Rect.name.StartsWith("Heart", StringComparison.Ordinal))
                {
                    // Hearts float up and fade, again and again.
                    float cycle = Mathf.Repeat(t * 0.4f + bit.Phase, 1f);
                    bit.Rect.anchoredPosition = new Vector2(bit.Home.x + 10f * Mathf.Sin(cycle * 6f), bit.Home.y + 60f * cycle);
                    c.a = fadeIn * Mathf.Sin(cycle * Mathf.PI);
                }
                else
                {
                    // Sparkles twinkle in place.
                    float tw = 0.5f + 0.5f * Mathf.Sin((t + bit.Phase * 3f) * 5f);
                    bit.Rect.anchoredPosition = bit.Home;
                    bit.Rect.localScale = Vector3.one * Mathf.Lerp(0.5f, 1.1f, tw);
                    bit.Rect.localEulerAngles = new Vector3(0f, 0f, t * 40f + bit.Phase * 90f);
                    c.a = fadeIn * Mathf.Lerp(0.3f, 1f, tw);
                }

                if (t < 0f)
                {
                    c.a = 0f;
                }

                bit.Image.color = c;
            }
        }

        /// <summary>Sizes the mascot's speech bubble (amber like the system's chips) to its line.</summary>
        private void FitMascotSay()
        {
            var bubble = (RectTransform)_mascotSay.transform;
            for (int i = bubble.childCount - 1; i >= 0; i--)
            {
                Transform child = bubble.GetChild(i);
                if (child != _mascotText.transform)
                {
                    DestroyNow(child.gameObject);
                }
            }

            float w = Mathf.Min(560f, Mathf.Ceil(_mascotText.GetPreferredValues(_mascotText.text).x) + 2f * 26f);
            float textH = Mathf.Ceil(_mascotText.GetPreferredValues(_mascotText.text, w - 52f, 0f).y);
            float h = Mathf.Max(64f, textH + 28f);
            bubble.sizeDelta = new Vector2(w, h);
            Bubble(bubble, 0f, 0f, w, h, Amber, 20f, 3.5f, 6f, 1);
            Place(_mascotText.rectTransform, 26f, 0f, w - 52f, h);
            _mascotText.transform.SetAsLastSibling();
        }

        /// <summary>Sizes the thought bubble to its text (the bubble layers are rebuilt each time).</summary>
        private void FitThought()
        {
            var bubble = (RectTransform)_thought.transform;
            for (int i = bubble.childCount - 1; i >= 0; i--)
            {
                Transform child = bubble.GetChild(i);
                if (child != _thoughtText.transform)
                {
                    DestroyNow(child.gameObject);
                }
            }

            // Long thoughts (day 3) wrap instead of running off screen: width capped, the bubble grows to two lines.
            const float maxW = 820f;
            float w = Mathf.Min(maxW, Mathf.Ceil(_thoughtText.GetPreferredValues(_thoughtText.text).x) + 2f * 34f);
            float textH = Mathf.Ceil(_thoughtText.GetPreferredValues(_thoughtText.text, w - 68f, 0f).y);
            float h = Mathf.Max(76f, textH + 30f);
            bubble.sizeDelta = new Vector2(w, h);
            Bubble(bubble, 0f, 0f, w, h, Cream, 22f, 4f, 7f, 0);
            Place(_thoughtText.rectTransform, 34f, 0f, w - 68f, h);
            _thoughtText.transform.SetAsLastSibling();
        }

        private static void DestroyNow(GameObject go)
        {
            if (Application.isPlaying)
            {
                go.transform.SetParent(null, false);
                Destroy(go);
            }
            else
            {
                DestroyImmediate(go);
            }
        }

        /// <summary>Full-screen black over everything (the slower day end), with the evening line in the middle.</summary>
        private void BuildCurtain()
        {
            RectTransform layer = Stretch("Curtain", transform);
            _curtain = layer.gameObject.AddComponent<CanvasGroup>();
            _curtain.alpha = 0f;
            _curtain.blocksRaycasts = false;
            Image black = layer.gameObject.AddComponent<Image>();
            black.color = Color.black;
            black.raycastTarget = false;
            RectTransform line = Box("IntroLine", layer, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(1400f, 80f));
            _introText = line.gameObject.AddComponent<CanvasGroup>();
            _introText.alpha = 0f;
            TMP_Text text = Label("Text", line, 34f, Cream, false, 0f, 0f, 1400f, 80f, TextAlignmentOptions.Center);
            text.fontStyle = FontStyles.Italic;
            text.text = DayEndChatScript.IntroLine;
        }

        private void BuildSide()
        {
            _side = Box("Side", _stageRect, new Vector2(0f, 1f), new Vector2(210f, -380f), new Vector2(600f, 300f));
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
                bool scholarship = message.name == "ScholarshipNotice";
                bool article = message.name == "Article";
                AddPop(message, at, result || scholarship || article ? SystemSound.Ting : SystemSound.Type, scholarship);
                at += MessageInterval;
            }
        }

        private void AddPop(RectTransform rect, float at, SystemSound sound, bool scholarshipNotice = false)
        {
            if (!rect.TryGetComponent(out CanvasGroup group))
            {
                group = rect.gameObject.AddComponent<CanvasGroup>();
            }

            group.alpha = 0f;
            _pops.Add(new Pop { Rect = rect, Group = group, At = at, Sound = sound, Home = rect.anchoredPosition, ScholarshipNotice = scholarshipNotice });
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
                case DayEndMessageKind.JournalReward:
                    return TextBubble("JournalReward", message.Text, Amber, true, 0f, 0, out height);
                case DayEndMessageKind.Score:
                    return TextBubble("Score", message.Label + "\n<b>" + message.Text + "</b>",
                        BubbleIn, false, 0f, 1, out height);
                case DayEndMessageKind.ScholarshipNotice:
                    return TextBubble("ScholarshipNotice", message.Text, BubbleIn, false, 0f, 1, out height);
                case DayEndMessageKind.Thought:
                    return TextBubble("Thought", "<i>" + message.Text + "</i>", ScreenPaper, false, 0f, 0, out height);
                case DayEndMessageKind.Article:
                    return ArticleCard(message, out height);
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
            label.richText = true; // the script writes <b> (score, speaker names) and <i> (thoughts); set before measuring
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
            Sprite sprite = PhotoSprite(photo);
            // The certificate is wider than the chat photos: its box follows its picture.
            float ph = photo == DayEndPhoto.Certificate && sprite != null ? Mathf.Round(pw * sprite.rect.height / sprite.rect.width) : 190f;
            float w = pw + 2f * pad;
            height = ph + 2f * pad;
            RectTransform root = TopLeft("Photo", _content, 0f, 0f, w, height);
            Bubble(root, 0f, 0f, w, height, BubbleIn, 18f, 3f, 4f, 1);
            Color empty = photo == DayEndPhoto.Certificate ? CertPaper : Navy;
            Img("Picture", root, sprite, sprite != null ? Color.white : empty, pad, pad, pw, ph);
            if (photo == DayEndPhoto.Certificate)
            {
                // Blank paper art: the words are always written by code (ChatGPT cannot spell Vietnamese reliably).
                RectTransform words = TopLeft("Words", root, pad, pad, pw, ph);
                ThuJournalView.CertificateText(words, _font, pw, ph, pw / 760f);
            }
            else if (photo == DayEndPhoto.Selfie)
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

        private Sprite PhotoSprite(DayEndPhoto photo)
        {
            switch (photo)
            {
                case DayEndPhoto.Selfie:
                    return _art.PhotoSelfie;
                case DayEndPhoto.Couple:
                    return _art.PhotoCouple;
                case DayEndPhoto.Certificate:
                    return _art.PhotoCertificate;
                case DayEndPhoto.NewsArrest:
                    return _art.PhotoNewsArrest;
                case DayEndPhoto.LotteryTicket:
                    return _art.PhotoLotteryTicket;
                default:
                    return null;
            }
        }

        /// <summary>A news article card (day 2, Nguyên): source line, bold headline, photo, excerpt; full chat width.</summary>
        private RectTransform ArticleCard(DayEndMessage message, out float height)
        {
            const float w = ScreenW - 2f * ChatSide;
            const float padX = 15f + 3f;
            const float innerW = w - 2f * padX;
            RectTransform root = TopLeft("Article", _content, 0f, 0f, w, 10f);
            var body = TopLeft("Body", root, 0f, 0f, w, 10f);
            float y = 12f + 3f;


            TMP_Text headline = Label("Headline", body, 19.5f, InkText, true, padX, y, innerW, 10f, TextAlignmentOptions.TopLeft);
            headline.lineSpacing = -6f;
            headline.text = message.Text;
            float hh = Mathf.Ceil(headline.GetPreferredValues(message.Text, innerW, 0f).y);
            headline.rectTransform.sizeDelta = new Vector2(innerW, hh);
            y += hh + 8f;

            Sprite sprite = PhotoSprite(message.Photo);
            // The news photo keeps its own shape (3:2) instead of being squashed into a strip.
            float ph = sprite != null ? Mathf.Round((innerW - 5f) * sprite.rect.height / sprite.rect.width) + 5f : 170f;
            Img("PictureBorder", body, null, Ink, padX, y, innerW, ph);
            Img("Picture", body, sprite, sprite != null ? Color.white : Navy, padX + 2.5f, y + 2.5f, innerW - 5f, ph - 5f);
            y += ph + 15f;
            height = y;
            root.sizeDelta = new Vector2(w, height);
            Bubble(root, 0f, 0f, w, height, BubbleIn, 18f, 3f, 4f, 1);
            body.SetAsLastSibling();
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
                case DayEndContact.School:
                    Img("SchoolAvatar", _content, _art.Circle, Hex(0x426F78), ax + 5f, ay + 5f, 48f, 48f);
                    Label("SchoolInitial", _content, 26f, Cream, true, ax + 5f, ay + 5f, 48f, 48f, TextAlignmentOptions.Center).text = "S";
                    break;
                case DayEndContact.News:
                    Img("NewsAvatar", _content, _art.Circle, Minus, ax + 5f, ay + 5f, 48f, 48f);
                    Label("NewsInitial", _content, 20f, Cream, true, ax + 5f, ay + 5f, 48f, 48f, TextAlignmentOptions.Center).text = "TN";
                    break;
                // Day 3: initial avatars like the school / news (PROPOSED; pictures later if wanted).
                case DayEndContact.Bank:
                    Img("BankAvatar", _content, _art.Circle, Hex(0x426F78), ax + 5f, ay + 5f, 48f, 48f);
                    Label("BankInitial", _content, 20f, Cream, true, ax + 5f, ay + 5f, 48f, 48f, TextAlignmentOptions.Center).text = "NH";
                    break;
                case DayEndContact.Lottery:
                    Img("LotteryAvatar", _content, _art.Circle, Minus, ax + 5f, ay + 5f, 48f, 48f);
                    Label("LotteryInitial", _content, 20f, Cream, true, ax + 5f, ay + 5f, 48f, 48f, TextAlignmentOptions.Center).text = "XS";
                    break;
                case DayEndContact.ThienAn:
                    Img("ThienAnAvatar", _content, _art.Circle, Hex(0x6C5C94), ax + 5f, ay + 5f, 48f, 48f);
                    Label("ThienAnInitial", _content, 26f, Cream, true, ax + 5f, ay + 5f, 48f, 48f, TextAlignmentOptions.Center).text = "Â";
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
