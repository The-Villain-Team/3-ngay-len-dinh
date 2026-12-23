using System.Collections.Generic;
using CongQuaExpress.Core;
using CongQuaExpress.Dialogue;
using CongQuaExpress.Interaction;
using CongQuaExpress.NPC;
using CongQuaExpress.Player;
using CongQuaExpress.Train;
using CongQuaExpress.UI;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace CongQuaExpress.Systems
{
    /// <summary>
    /// Production story systems host (DL-477; P1-33; integrated slice DL-488 – DL-492). Builds, once per run, the story systems from the
    /// scene's real components and data: StoryState, MeritLedger (shared config), EventDirector with its CommandRegistry, the
    /// <see cref="TrainJourney"/> (station time), the DialogueLibrary and DialogueRunner (dialogue box view), the Investigate session (spot
    /// files) bound to the Focus View and the Thought UI, Báo's event (<see cref="BaoEventFlow"/>), Quân's event
    /// (<see cref="QuanEventFlow"/>), the girl's seat change (<see cref="GirlSeatChangeFlow"/>) and the seat-change confirmation
    /// (<see cref="SeatChangeConfirmation"/>), each when the scene has what it needs. Ticks them every frame.
    /// <para>Every station arrival goes through the journey, which reports it to the EventDirector. The opening departure (Bến Thành →
    /// Nhà hát Thành phố) is reported by a DevTools stub through <see cref="NotifyStationArrived"/> until P1-40 exists (DL-474); every
    /// later station is reached only by spending time on completed actions (<c>SPEND_STATIONS</c> commands and the flows' own charges).</para>
    /// </summary>
    [DisallowMultipleComponent]
    [DefaultExecutionOrder(-50)]
    public sealed class StorySystemsHost : MonoBehaviour
    {
        [SerializeField] private TuningConfig _tuning;
        [SerializeField] private GameStateHost _gameStateHost;
        [SerializeField] private SeatSystemHost _seatSystem;
        [SerializeField] private PlayerController _player;
        [SerializeField] private NpcMoverHost _npcs;
        [SerializeField] private CameraRig _camera;
        [SerializeField] private TrainLayout _train;
        [SerializeField] private DialogueBoxView _dialogueView;
        [SerializeField] private FocusView _focusView;
        [SerializeField] private InvestigateStage _investigateStage;
        [SerializeField] private ThoughtView _thoughtView;
        [Tooltip("Yes/no prompt for the seat-change confirmation (DL-492). Without it the player sits without being asked.")]
        [SerializeField] private ConfirmPromptView _confirmPrompt;
        [SerializeField] private TextAsset[] _dialogueFiles = new TextAsset[0];
        [SerializeField] private TextAsset[] _spotFiles = new TextAsset[0];
        [SerializeField] private InteractionRouterHost _router;
        [Tooltip("Which dialogue a click on an NPC starts (Khánh, his girlfriend, the girl with the pink hair clip, Chương). Báo, Quân " +
                 "and the worker are started by their events, not by a click.")]
        [SerializeField] private NpcDialogueEntry[] _npcDialogues = new NpcDialogueEntry[0];
        [Tooltip("Optional screen of the photo mini game (DL-507). Empty: it is created at run time on the dialogue box's canvas.")]
        [SerializeField] private PhotoMinigameView _photoView;
        [Tooltip("Background passenger art (sole pivot), used in turn for the seats filled after the station change (DL-502). " +
                 "Empty: the passengers copy the pink-haired girl's sprite, greyed.")]
        [SerializeField] private Sprite[] _crowdSprites = new Sprite[0];
        [Tooltip("DL-598: talk expression sprites (Data/TalkExpressions). Empty: no expressions (the talk facing still works).")]
        [SerializeField] private TalkExpressionSet _talkExpressions;

        [Tooltip("DL-566: font of the controls line at the bottom (Quicksand Bold). Empty = the scene's UI font.")]
        [SerializeField] private TMP_FontAsset _controlsHintFont;

        [Tooltip("DL-530: play the opening \"Hệ thống Tích Đức\" scene at the start of day 1.")]
        [SerializeField] private bool _playOpeningSystem = true;

        [Tooltip("DL-563: art of the system mascot (tyre body + two wings). Empty: the code greybox.")]
        [SerializeField] private SystemMascotArt _systemMascotArt = new SystemMascotArt();

        [Tooltip("DL-564: UI kit sprites for the system window (panel, amber pill, outline pill, lotus, mouse, thought panel). Empty: flat colours.")]
        [SerializeField] private SystemWindowSkin _systemWindowSkin = new SystemWindowSkin();

        [Tooltip("User 2026-12-13: art of the end-of-day phone (Frontend/UI/DayEnd). Incomplete: the old system-window summary shows.")]
        [SerializeField] private DayEndPhoneArt _dayEndPhoneArt = new DayEndPhoneArt();
        [SerializeField] private Sprite _thuPhoneDown;

        [Tooltip("User 2026-12-13: sprites of the shared minigame frame (Frontend/UI/Kit + Frontend/UI/Minigame). Empty slots: flat colours.")]
        [SerializeField] private MinigameFrameArt _minigameFrameArt = new MinigameFrameArt();

        [Tooltip("User 2026-12-13: art of the photo minigame (Frontend/UI/PhotoMinigame + DayEnd avatar / selfie). Empty slots: code placeholders.")]
        [SerializeField] private PhotoMinigameArt _photoMinigameArt = new PhotoMinigameArt();

        [Tooltip("User 2026-12-13: Anh Hưng's wooden clock for the clock repair (Frontend/UI/ClockMinigame) + his stand sprite (face). Empty: round greybox clock.")]
        [SerializeField] private ClockMinigameArt _clockMinigameArt = new ClockMinigameArt();

        [Tooltip("User 2026-12-13: Cô Hạnh's bag + falling items for her catch game (Frontend/UI/HanhCatchMinigame) + her stand sprite (face). Empty: flat shapes.")]
        [SerializeField] private HanhCatchMinigameArt _hanhCatchMinigameArt = new HanhCatchMinigameArt();
        [SerializeField] private PhoneGameMinigameArt _phoneGameMinigameArt = new PhoneGameMinigameArt();

        [Tooltip("User 2026-12-14: Mướp's four poses (world) + the chase HUD icons and bubbles. Empty poses: greybox cat.")]
        [SerializeField] private CatChaseMinigameArt _catChaseMinigameArt = new CatChaseMinigameArt();

        private bool _built;
        private NpcDialogueHandler _npcHandler;
        private PropDialogueHandler _propHandler;
        private NpcActor _quanActor;
        private bool _quanInteractable;
        private NpcWalkAnimator _girlWalk;
        private NpcWalkAnimator _quanWalk;
        private bool _pairFacing;

        /// <summary>
        /// Nhi / Quân talk spot (user 2026-12-13, PROPOSED): x from the left end of car 1 (door 2 area, x 18.7). Open floor between the
        /// player's bench (seats to 14.55, Báo / worker stop 15.4) and the market woman (22.85): Nhi stands at 19.4, Quân at 20.6, so
        /// they cover no seated passenger.
        /// </summary>
        public const float TalkSpotLocalX = 20f;
        private NpcActor _khangActor;
        private bool _khangInteractable;
        private NpcActor _hoaMaiActor;
        private NpcActor _gamerKidActor;
        private bool _gamerKidInteractable;
        private bool _hoaMaiInteractable;
        private SpriteRenderer _crowdTemplate;
        private readonly List<GameObject> _crowd = new List<GameObject>();

        public StoryState StoryState { get; private set; }

        public MeritLedger Merit { get; private set; }

        public EventDirector Director { get; private set; }

        public TrainJourney Journey { get; private set; }

        public DialogueRunner Runner { get; private set; }

        public InvestigateSession Investigate { get; private set; }

        /// <summary>The day's Investigate budget, shared by every NPC (DL-495).</summary>
        public InvestigateBudget InvestigateBudget { get; private set; }

        /// <summary>Null when the scene has no Báo NPC.</summary>
        public BaoEventFlow BaoEvent { get; private set; }

        /// <summary>Null when the scene has no Quân NPC.</summary>
        public QuanEventFlow QuanEvent { get; private set; }

        /// <summary>Null when the scene has no girl with the pink hair clip.</summary>
        public GirlSeatChangeFlow GirlSeatChange { get; private set; }

        /// <summary>Null when the scene has no worker NPC (DL-501).</summary>
        public WorkerEventFlow WorkerEvent { get; private set; }

        /// <summary>Null when the scene has no long-haired girl who asks for a photo (DL-507).</summary>
        public PhotoMinigameFlow PhotoMinigame { get; private set; }

        /// <summary>Talking costs time (DL-505).</summary>
        public TalkTimeRule TalkTime { get; private set; }

        /// <summary>Day 3 derived clue flags (DL-512).</summary>
        public Day3StoryRules Day3Rules { get; private set; }

        /// <summary>Null when no confirmation prompt is assigned.</summary>
        public SeatChangeConfirmation SeatChange { get; private set; }

        /// <summary>The Day 2 seat requests in order (DL-517); only those whose NPC is in the scene.</summary>
        public IReadOnlyList<Day2SeatRequestFlow> Day2Requests => _day2Requests;

        /// <summary>The Day 3 seat requests in order (DL-528: Gia Huy, then Chị Xuân with Bé Bi); only those whose NPC is in the scene.</summary>
        public IReadOnlyList<Day2SeatRequestFlow> Day3Requests => _day3Requests;

        /// <summary>Null when the scene has no Thiên Bảo (DL-528).</summary>
        public Day3ThiefFlow Day3Thief { get; private set; }

        /// <summary>Khánh's proposal scene (GDD §9.1, user 2026-12-12); null when the scene has no Khánh.</summary>
        public KhanhProposalFlow KhanhProposal { get; private set; }

        /// <summary>Null when the scene has no Thiên Ân. Day 3: he walks back and forth near Thiên Bảo (user 2026-12-05).</summary>
        public Day3AnWander Day3AnWander { get; private set; }

        /// <summary>Day 3: Ánh Dương gets off at the second-to-last station and drops her sketchbook (DL-623, greybox).</summary>
        public Day3NotebookFlow Day3Notebook { get; private set; }

        /// <summary>The greybox sketchbook on the floor (tests, debug).</summary>
        public NotebookPropView Day3NotebookProp { get; private set; }

        /// <summary>Day 3: Anh Dũng goes to find Chị Xuân and Bé Bi after the "END hòa giải" or "BAD END" of his talk (user 2026-12-07, DL-533).</summary>
        public Day3DungFindsFamily DungFindsFamily { get; private set; }

        /// <summary>Day End (DL-519, DL-534): the final station opens the Merit summary, then the next day (or the end screen).</summary>
        public DayEndFlow DayEnd { get; private set; }

        /// <summary>DL-569: new passengers fill every free seat at the station after the day's last seat request.</summary>
        public LateBoardingFlow LateBoarding { get; private set; }

        /// <summary>"No more seat requests" system notice (user 2026-12-13).</summary>
        public NoMoreSeatRequestsNotice NoMoreSeatRequests { get; private set; }

        /// <summary>Anh Hưng's "+1 ga" (DAY2_PLAN §3.4): a station hold on day 2, day 3 from Tân Cảng.</summary>
        public ClockStationReward ClockReward { get; private set; }

        /// <summary>Day 2 opening system window by yesterday's Merit (DAY2_PLAN §3.1).</summary>
        public DayGreeting Greeting { get; private set; }
        private JourneyRemarks _remarks;

        /// <summary>DL-569: the "Bỏ qua ngày" button (top right, free play only).</summary>
        public SkipDayButtonView SkipDayButton { get; private set; }

        private GameModeHandle _skipDayMode;
        private GameSettingsView _settings;

        /// <summary>DL-571: about 10 s seated in free play = the next station.</summary>
        public SeatedStationClock SeatedClock { get; private set; }

        /// <summary>Title of the black screen after the last day's summary (user 2026-12-09, DL-534; wording PROPOSED).</summary>
        public const string JourneyEndTitle = "Kết thúc hành trình";

        /// <summary>True once the end screen after the last day is shown.</summary>
        public bool JourneyEnded { get; private set; }

        /// <summary>Null when the scene has no Khang (DL-517).</summary>
        public KhangScamFlow KhangScam { get; private set; }

        /// <summary>Null when the scene has no Anh Hưng (DL-517).</summary>
        public ClockMinigameFlow ClockMinigame { get; private set; }
        private ThuShipperFlow _thuShipper;
        private bool _recordThuScoreUpdate;

        /// <summary>Null when the scene has no gamer kid (DL-527).</summary>
        public GamerKidFlow GamerKid { get; private set; }

        /// <summary>Day 3, Mướp the cat (red light / green light in car 4, user 2026-12-14); null when the scene has no old woman or cat.</summary>
        public CatChaseFlow CatChase { get; private set; }

        /// <summary>Cô Hạnh's spilled bag + clean-up game (DAY2_PLAN §3.2); null when the scene has no Cô Hạnh.</summary>
        public HanhSpillFlow HanhSpill { get; private set; }

        /// <summary>The opening "Hệ thống Tích Đức" scene (DL-530); null unless it was started this run (day 1, no day change).</summary>
        public OpeningSystemFlow OpeningSystem { get; private set; }

        /// <summary>The Investigate skill unlock (user 2026-12-10): locked on day 1 until the system window after Báo's first line.</summary>
        public InvestigateUnlock InvestigateUnlock { get; private set; }

        /// <summary>DL-559: the "Hệ thống" guide window the first time the Investigate screen opens on day 1.</summary>
        public InvestigateGuide InvestigateGuide { get; private set; }

        /// <summary>DL-566: the faint controls line at the bottom of the screen; null when the scene has no player.</summary>
        public MovementHintView ControlsHint { get; private set; }

        private SystemWindowView _systemWindow;
        private MascotGuideView _mascotGuide;

        /// <summary>Merit today needs for the reward result (configuration: day 1 = 5, user 2026-12-13; other days 7).</summary>
        public int RewardThreshold => _tuning.Merit.RewardThresholdFor(CurrentDay);

        /// <summary>The end-of-day Merit summary window (UI only, opened from the dev panel for now); null until first shown.</summary>
        public DaySummaryFlow DaySummaryWindow { get; private set; }

        /// <summary>True from the start of a day change until the new scene has loaded.</summary>
        public bool IsChangingDay { get; private set; }

        private readonly List<Day2SeatRequestFlow> _day2Requests = new List<Day2SeatRequestFlow>();
        private readonly List<Day2SeatRequestFlow> _day3Requests = new List<Day2SeatRequestFlow>();
        // Opens the aisle encounter even if the player got up before Xuân arrived.
        // Walking straight past the seats during this opening interval leaves Huy's encounter optional.
        public const float HuyAisleOpeningSeconds = 20f;
        [SerializeField] private float _day3ChuongPostX = 121.5f;
        [SerializeField] private float _day3DepartureX = 31.5f;
        private float _day3OpeningPlaySeconds;
        private DayTransitionView _dayView;
        private InputLockHandle _transitionLock;

        /// <summary>
        /// A scripted station arrival that is not a player action (DL-209): the opening departure reported by the temporary stub
        /// (DL-474). The journey moves there (never backwards) and reports every station it passes to the EventDirector.
        /// </summary>
        public void NotifyStationArrived(int stationIndex)
        {
            if (_built)
            {
                Journey.AdvanceTo(stationIndex, "station-arrival stub (DL-474)");
            }
        }

        /// <summary>Highest day of the game: the secret day 4 (user 2026-11-28; it opens only under <see cref="DayRules"/>).
        /// Flags and Merit carry over the scene reload through <see cref="DayCarryOver"/> (DL-517).</summary>
        public const int LastDay = DayRules.SecretDay;

        /// <summary>The current in-game day, 1 – <see cref="LastDay"/> (PROPOSED, Phase B B1). Story flags persist across days.</summary>
        public int CurrentDay { get; private set; } = 1;

        /// <summary>Raised after <see cref="CurrentDay"/> changed.</summary>
        public event System.Action<int> DayChanged;

        /// <summary>
        /// In-place day hook (DL-495; tests): restores the daily Investigate budget and moves to the next day by <see cref="DayRules"/>
        /// (day 3 → 4 only when the secret day is unlocked). Seats, stations and the player stay as they are; a real day change uses
        /// <see cref="TransitionToDay"/>.
        /// </summary>
        public void BeginNewDay()
        {
            if (_built)
            {
                InvestigateBudget.StartNewDay();
            }

            SetDay(DayRules.NextDay(CurrentDay, StoryState));
        }

        /// <summary>Changes to the next day by <see cref="DayRules"/>; false (nothing happens) when there is none.</summary>
        public bool GoToNextDay()
        {
            int next = DayRules.NextDay(CurrentDay, StoryState);
            return next != CurrentDay && TransitionToDay(next);
        }

        /// <summary>
        /// A real day change (user 2026-11-28, option A, DL-517): the "Ngày N" screen fades in, the set flags, the Merit totals and the
        /// new day are stored in <see cref="DayCarryOver"/>, and the scene reloads, so the day starts fresh at the first station with
        /// that day's seats and NPCs. Does not check the day 4 rule (the dev panel may jump anywhere); false while a change runs.
        /// </summary>
        public bool TransitionToDay(int day)
        {
            if (!_built || IsChangingDay)
            {
                return false;
            }

            int target = Mathf.Clamp(day, 1, LastDay);
            IsChangingDay = true;
            ReleaseTransitionLock();
            _transitionLock = _gameStateHost.GameState.InputLock.Acquire(InputLockReason.Transition, this);
            var flags = new List<string>();
            foreach (StoryFlagDefinition definition in StoryState.Definitions)
            {
                if (!definition.IsComposite && StoryState.Get(definition.Id))
                {
                    flags.Add(definition.Id.Value);
                }
            }

            DayCarryOver.Store(target, flags, Merit.TotalEarned, Merit.TotalLost, DayMerit, _remarks?.Heard);
            Debug.Log($"[StorySystemsHost] Day {CurrentDay} -> day {target}: {flags.Count} flags and Merit {Merit.DailyMerit} carried over.");
            DayView().FadeIn(DayRules.Title(target),
                DayRules.Subtitle(target, ClockStationReward.BonusStationOn(target, StoryState.Get(StoryFlags.HungClockFixed))), ReloadScene);
            return true;
        }

        private static void ReloadScene()
        {
            Time.timeScale = 1f;
            Scene scene = SceneManager.GetActiveScene();
#if UNITY_EDITOR
            UnityEditor.SceneManagement.EditorSceneManager.LoadSceneInPlayMode(scene.path, new LoadSceneParameters(LoadSceneMode.Single));
#else
            SceneManager.LoadScene(scene.buildIndex);
#endif
        }

        /// <summary>DL-530: plays the opening system scene (also the dev panel). False while it is already playing.</summary>
        public bool StartOpeningSystem()
        {
            if (!_built)
            {
                return false;
            }

            if (OpeningSystem == null)
            {
                OpeningSystem = new OpeningSystemFlow(_gameStateHost.GameState, SystemWindow());
                SystemWindow().StepStarted += OnSystemWindowStep;
                OpeningSystem.Finished += () => OpeningEnded?.Invoke();
            }

            DoorsReadyForBoarding(); // wires the station hold (finds the outside view once)
            return OpeningSystem.Start();
        }

        /// <summary>A step of the opening scene begins (not raised for the Investigate windows that share the view).</summary>
        public event System.Action<OpeningSystemStep> OpeningStepStarted;

        /// <summary>The opening scene ended (finished or skipped).</summary>
        public event System.Action OpeningEnded;

        private void OnSystemWindowStep(OpeningSystemStep step)
        {
            if (OpeningSystem != null && OpeningSystem.IsPlaying)
            {
                OpeningStepStarted?.Invoke(step);
            }
        }

        /// <summary>The one "Hệ thống Tích Đức" window view, shared by the opening scene and the Investigate unlock.</summary>
        private SystemWindowView SystemWindow()
        {
            if (_systemWindow == null)
            {
                // The game UI font (Nunito, DL-555) from the dialogue box; any text as a fallback.
                TMP_Text any = _dialogueView != null ? _dialogueView.GetComponentInChildren<TMP_Text>(true) : null;
                if (any == null)
                {
                    any = FindAnyObjectByType<TMP_Text>(FindObjectsInactive.Include);
                }

                _systemWindow = SystemWindowView.Create(transform, any != null ? any.font : null, _systemMascotArt, _systemWindowSkin);
            }

            return _systemWindow;
        }

        /// <summary>DL-579: the mascot with a speech bubble (Investigate guide), same font, art and kit as the system window.</summary>
        private MascotGuideView MascotGuide()
        {
            if (_mascotGuide == null)
            {
                TMP_Text any = _dialogueView != null ? _dialogueView.GetComponentInChildren<TMP_Text>(true) : null;
                if (any == null)
                {
                    any = FindAnyObjectByType<TMP_Text>(FindObjectsInactive.Include);
                }

                _mascotGuide = MascotGuideView.Create(transform, any != null ? any.font : null, _systemMascotArt, _systemWindowSkin);
            }

            return _mascotGuide;
        }

        /// <summary>
        /// Shows today's end-of-day Merit summary (real ledger and threshold from <see cref="MeritConfig"/>). Also opened by <see cref="DayEnd"/> at the
        /// final station (DL-534). False while a summary is already open.
        /// </summary>
        public bool ShowDaySummary() => ShowDaySummary(CurrentDaySummary());

        /// <summary>Day 1: sharp photos taken for Quỳnh Anh (flags <c>D1_PHOTO_SHARP_1..3</c>).</summary>
        public int SharpPhotoCount()
        {
            if (StoryState == null)
            {
                return 0;
            }

            int count = 0;
            foreach (StoryFlagId flag in new[] { StoryFlags.PhotoSharp1, StoryFlags.PhotoSharp2, StoryFlags.PhotoSharp3 })
            {
                if (StoryState.Get(flag))
                {
                    count++;
                }
            }

            return count;
        }

        /// <summary>Name of the day's last station ("Bến xe Suối Tiên" on day 1), shown on the day-end phone.</summary>
        public string FinalStationName => Journey != null ? Journey.GetStationName(Journey.FinalStationIndex) : string.Empty;

        private DaySummary CurrentDaySummary()
        {
            bool helpedThu = CurrentDay == 2 && StoryState.Get(StoryFlags.ThuShipperCompleted);
            bool nguyenExposed = CurrentDay == 2 && StoryState.Get(StoryFlags.NguyenExposed);
            // Day 3 (user 2026-12-14): the kid's game won → lottery ticket; Thiên Ân's wallet returned → job referral (both need enough Merit).
            bool gamerKidWon = CurrentDay == 3 && StoryState.Get(StoryFlags.GamerKidWon);
            bool anHelped = CurrentDay == 3 && StoryState.Get(StoryFlags.AnHelped);
            return DaySummary.FromLedger(CurrentDay, Merit, RewardThreshold, SharpPhotoCount(), FinalStationName, helpedThu,
                nguyenExposed, gamerKidWon, anHelped, StoryState.Get(StoryFlags.ThuScoreUpdateSeen));
        }

        private bool ShowDayEndSummary(System.Action closed)
        {
            if (!ShowDaySummary(CurrentDaySummary(), recordThuScoreUpdate: true))
            {
                return false;
            }

            System.Action handler = null;
            handler = () =>
            {
                DaySummaryWindow.Closed -= handler;
                closed();
            };
            DaySummaryWindow.Closed += handler;
            return true;
        }

        /// <summary>DL-534: after the summary, the next day (DayRules); after the last day a black end screen that stays.</summary>
        private void FinishDay()
        {
            if (GoToNextDay())
            {
                return;
            }

            JourneyEnded = true;
            ReleaseTransitionLock();
            _transitionLock = _gameStateHost.GameState.InputLock.Acquire(InputLockReason.Transition, this);
            Debug.Log($"[StorySystemsHost] Day {CurrentDay} was the last day: end screen.");
            // DL-623 (option A): day 4 is not built yet; meeting its conditions only adds a hint under the end title.
            bool hint = !DayRules.SecretDayPlayable && CurrentDay == DayRules.LastRegularDay && DayRules.SecretDayUnlocked(StoryState);
            DayView().FadeIn(JourneyEndTitle, hint ? DayRules.SecretDayHint : string.Empty, null);
        }

        /// <summary>Shows a given summary (dev panel samples, tests).</summary>
        public bool ShowDaySummary(DaySummary summary) => ShowDaySummary(summary, recordThuScoreUpdate: false);

        private bool ShowDaySummary(DaySummary summary, bool recordThuScoreUpdate)
        {
            if (!_built || DaySummaryWindow?.IsShowing == true)
            {
                return false;
            }

            if (DaySummaryWindow == null)
            {
                // The game UI font (Nunito, DL-555) from the dialogue box; any text as a fallback.
                TMP_Text any = _dialogueView != null ? _dialogueView.GetComponentInChildren<TMP_Text>(true) : null;
                if (any == null)
                {
                    any = FindAnyObjectByType<TMP_Text>(FindObjectsInactive.Include);
                }

                TMP_FontAsset font = any != null ? any.font : null;
                // User 2026-12-13: the phone in the player's hand; the old window only while its art is missing.
                IDaySummaryView view;
                if (_dayEndPhoneArt != null && _dayEndPhoneArt.IsComplete)
                {
                    DayEndPhoneView phone = CreateDayEndPhone(transform, font);
                    phone.ThuScoreUpdateSeen = () =>
                    {
                        if (_recordThuScoreUpdate)
                        {
                            StoryState.Set(StoryFlags.ThuScoreUpdateSeen, true);
                        }
                    };
                    view = phone;
                }
                else
                {
                    view = DaySummaryView.Create(transform, font);
                }
                DaySummaryWindow = new DaySummaryFlow(_gameStateHost.GameState, view);
            }

            _recordThuScoreUpdate = recordThuScoreUpdate;
            return DaySummaryWindow.Show(summary);
        }

        internal DayEndPhoneView CreateDayEndPhone(Transform parent, TMP_FontAsset font) =>
            DayEndPhoneView.Create(parent, font, _dayEndPhoneArt, _systemWindowSkin, _systemMascotArt);

        internal ShipperMapView CreateShipperMap(Transform parent, TMP_FontAsset font) =>
            ShipperMapView.Create(parent, font, _dayEndPhoneArt?.Heart);

        internal NguyenComparisonView CreateNguyenComparisonPreview(Transform parent) =>
            _focusView != null ? _focusView.CreateNguyenComparison(parent, _minigameFrameArt, () => { }) : null;

        /// <summary>
        /// Scene side of <see cref="KhanhProposalFlow"/>: black screen, player placement, Khánh's kneel art and the girlfriend's moved
        /// reaction (team feedback 2026-12-13; both sprites from the talk expression set).
        /// </summary>
        private sealed class ProposalStage : IKhanhProposalStage
        {
            /// <summary>Expression keys in the talk expression set: <c>NPC_KHANH_Stand_Kneel</c>, <c>NPC_KHANH_GIRLFRIEND_Stand_Moved</c>.</summary>
            public const string KneelKey = "Kneel";
            public const string MovedKey = "Moved";

            /// <summary>Key of the seated couple picture: <c>NPC_KHANH_Sit_Couple</c> (user 2026-12-13).</summary>
            public const string CoupleKey = "Couple";

            private readonly StorySystemsHost _host;
            private CoupleSeatPose _couple;
            private readonly SpriteRenderer _khanh;
            private readonly NpcSeatPose _khanhPose;
            private readonly SpriteRenderer _girl;
            private readonly NpcSeatPose _girlPose;
            private Sprite _kneelShown;
            private Sprite _movedShown;

            public ProposalStage(StorySystemsHost host, NpcActor khanh, NpcActor girl)
            {
                _host = host;
                _khanh = BodyOf(khanh);
                _khanhPose = khanh.GetComponent<NpcSeatPose>();
                _girl = girl != null ? BodyOf(girl) : null;
                _girlPose = girl != null ? girl.GetComponent<NpcSeatPose>() : null;
            }

            private static SpriteRenderer BodyOf(NpcActor actor)
            {
                Transform body = actor.transform.Find("Body");
                return body != null ? body.GetComponent<SpriteRenderer>() : null;
            }

            public void FadeToBlack(System.Action done) => _host.DayView().FadeIn(string.Empty, string.Empty, done);

            public void FadeFromBlack(System.Action done) => _host.DayView().FadeFromBlack(0.8f, done);

            public void PlacePlayerStanding(float x)
            {
                if (_host._player != null)
                {
                    _host._player.PlaceStandingAt(x);
                }
            }

            public void WalkPlayerTo(float x)
            {
                if (_host._player != null)
                {
                    _host._player.WalkToX(x);
                }
            }

            public void SetKhanhKneeling(bool kneeling)
            {
                _kneelShown = Swap(_khanh, _khanhPose, KneelKey, kneeling, _kneelShown);
                _movedShown = Swap(_girl, _girlPose, MovedKey, kneeling, _movedShown);
            }

            public void SeatCouple()
            {
                if (_couple != null)
                {
                    return;
                }

                Sprite sit = _khanhPose != null ? _khanhPose.SitSprite : null;
                Sprite art = sit != null && _host._talkExpressions != null ? _host._talkExpressions.Find(sit, CoupleKey) : null;
                if (art == null || _khanh == null || _girl == null || _girlPose == null)
                {
                    Debug.LogWarning("[KhanhProposal] No seated couple picture (NPC_KHANH_Sit_Couple) or a body is missing; both sit apart.");
                    return;
                }

                _couple = CoupleSeatPose.Create(_host.gameObject, _khanh, _khanhPose, art, _girl.gameObject, _girlPose);
            }

            /// <summary>On: shows the standing sprite's <paramref name="key"/> variant. Off: the standing sprite again, if ours still shows.</summary>
            private Sprite Swap(SpriteRenderer body, NpcSeatPose pose, string key, bool on, Sprite shown)
            {
                Sprite stand = pose != null ? pose.StandSprite : null;
                if (body == null || stand == null)
                {
                    return null;
                }

                if (on)
                {
                    Sprite art = _host._talkExpressions != null ? _host._talkExpressions.Find(stand, key) : null;
                    if (art == null)
                    {
                        Debug.LogWarning($"[KhanhProposal] No sprite {TalkExpressionSet.SpriteName(stand.name, key)} in the talk expression set.");
                        return null;
                    }

                    body.sprite = art;
                    return art;
                }

                if (shown != null && body.sprite == shown)
                {
                    body.sprite = stand;
                }

                return null;
            }
        }

        private DayTransitionView DayView()
        {
            if (_dayView == null)
            {
                // Same font as the dialogue box (UI skin, DL-556); any text's font otherwise.
                var dialogue = FindAnyObjectByType<DialogueBoxView>(FindObjectsInactive.Include);
                TMP_Text any = dialogue != null ? dialogue.GetComponentInChildren<TMP_Text>(true) : null;
                if (any == null) any = FindAnyObjectByType<TMP_Text>(FindObjectsInactive.Include);
                _dayView = DayTransitionView.Create(transform, any != null ? any.font : null);
            }

            return _dayView;
        }

        private void ReleaseTransitionLock()
        {
            if (_transitionLock != null)
            {
                _gameStateHost.GameState.InputLock.Release(_transitionLock);
                _transitionLock = null;
            }
        }

        /// <summary>Sets the day directly (clamped to 1 – <see cref="LastDay"/>); does not reset the Investigate budget or any flag.</summary>
        public void SetDay(int day)
        {
            int clamped = Mathf.Clamp(day, 1, LastDay);
            if (clamped == CurrentDay)
            {
                return;
            }

            CurrentDay = clamped;
            if (_built)
            {
                _meritAtDayStart = Merit.DailyMerit;
                ApplyDayRoster();
                Day3Rules.Evaluate();
            }

            DayChanged?.Invoke(CurrentDay);
        }

        private int _meritAtDayStart;

        /// <summary>Merit earned since the current day started (D4, DL-513; <c>IMeritLedger</c> unchanged).</summary>
        public int DayMerit => Merit == null ? 0 : Merit.DailyMerit - _meritAtDayStart;

        /// <summary>The Day 1 story events (Báo, Quân, the girl, the worker) start only on day 1.</summary>
        /// <summary>
        /// User 2026-12-18: every day opens with its first seat request (Báo, Cô Hạnh, Chị Xuân + Bé Bi); the player cannot stand up until
        /// it is over. Days without a registered first request (day 4, test fixtures) never block.
        /// </summary>
        private bool FirstSeatRequestPending()
        {
            string first = FirstSeatRequestOf(CurrentDay);
            return first != null && Director != null && Director.IsRegistered(first) && Director.GetState(first) != EventRunState.Done;
        }

        private static string FirstSeatRequestOf(int day)
        {
            switch (day)
            {
                case 1: return EventIds.BaoSeatRequest;
                case 2: return EventIds.HanhSeatRequest;
                case 3: return EventIds.XuanSeatRequest;
                default: return null;
            }
        }

        private bool IsDayOne() => CurrentDay == 1;

        private bool IsDayTwo() => CurrentDay == 2;

        private bool IsDayThree() => CurrentDay == 3;

        /// <summary>
        /// A seat requester who is leaving (Day 2 after a refusal; Day 3 Gia Huy after "Hình xăm..." / "Từ chối", Chị Xuân and Bé Bi
        /// after "Không để tâm") cannot be clicked into its click dialogue (user 2026-12-05).
        /// </summary>
        private bool SeatRequestBlocksClick(NpcId npc)
        {
            foreach (Day2SeatRequestFlow flow in _day2Requests)
            {
                if (flow.BlocksClickOn(npc))
                {
                    return true;
                }
            }

            foreach (Day2SeatRequestFlow flow in _day3Requests)
            {
                if (flow.BlocksClickOn(npc))
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>A running seat request re-opens its own dialogue after Investigate; the click handler must not open it too.</summary>
        private bool SeatRequestReopensAfterInvestigate(NpcId npc)
        {
            foreach (Day2SeatRequestFlow flow in _day2Requests)
            {
                if (flow.ReopensAfterInvestigate(npc))
                {
                    return true;
                }
            }

            foreach (Day2SeatRequestFlow flow in _day3Requests)
            {
                if (flow.ReopensAfterInvestigate(npc))
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>
        /// Shows only the NPCs of the current day (<see cref="DayRoster"/>, DL-517), through the mover, and the day-only scene passengers
        /// (<see cref="DayProp"/>).
        /// </summary>
        private void ApplyDayRoster()
        {
            // Hidden props first, then shown ones: two props can share a seat (the football kid on days 1, 2 and 3), and a hidden
            // prop applied last would show that seat's background passenger again over the shown one.
            DayProp[] props = FindObjectsByType<DayProp>(FindObjectsInactive.Include);
            foreach (DayProp prop in props)
            {
                if (!prop.IsShownOn(CurrentDay))
                {
                    prop.Apply(CurrentDay);
                }
            }

            foreach (DayProp prop in props)
            {
                if (prop.IsShownOn(CurrentDay))
                {
                    prop.Apply(CurrentDay);
                }
            }

            if (_npcs == null)
            {
                return;
            }

            foreach (NpcActor actor in FindObjectsByType<NpcActor>(FindObjectsInactive.Include))
            {
                string id = actor.Npc.ToString();
                if (!DayRoster.Managed(id))
                {
                    continue;
                }

                if (DayRoster.IsVisibleAtStart(CurrentDay, id))
                {
                    Vector2 position = actor.transform.position;
                    if (IsDayThree() && actor.Npc == Day3ThiefFlow.Chuong) position.x = _day3ChuongPostX;
                    SeatRegistry seats = _seatSystem.Registry;
                    if (seats.TryGetSeatOf(SeatOccupant.ForNpc(actor.Npc), out SeatId seat)
                        && seats.GetState(seat) == SeatState.OccupiedByNpc && seats.TryGetAnchorPosition(seat, out Vector2 anchor))
                    {
                        position.x = anchor.x;
                    }

                    _npcs.Mover.Place(actor.Npc, position);
                }
                else
                {
                    _npcs.Mover.Remove(actor.Npc);
                }
            }
        }

        private void Start()
        {
            // Start, not Awake: the Seat System and the player have finished their own set-up by now.
            StoryState = new StoryState();
            Merit = new MeritLedger(_tuning.Merit);
            DayCarryOver.Snapshot carried = DayCarryOver.Take();
            if (carried != null)
            {
                foreach (string flag in carried.SetFlags)
                {
                    StoryState.Set(new StoryFlagId(flag), true);
                }

                Merit.RestoreTotals(carried.MeritEarned, carried.MeritLost);
                CurrentDay = Mathf.Clamp(carried.Day, 1, LastDay);
            }

            _meritAtDayStart = Merit.DailyMerit;
            Day3Rules = new Day3StoryRules(StoryState);
            Director = new EventDirector(new ConditionEvaluator(StoryState));
            // DAY2_PLAN §3.4: day 3 starts one station earlier (Tân Cảng) once Anh Hưng's clock was fixed on day 2.
            Journey = new TrainJourney(TrainJourney.StationsFor(
                ClockStationReward.BonusStationOn(CurrentDay, StoryState.Get(StoryFlags.HungClockFixed))));
            Journey.StationArrived += Director.NotifyStationArrived;
            Journey.RegisterSpendCommand(Director.Commands); // DL-580: the station passes during the talk, at the choice

            DialogueLibrary library = DialogueLibrary.Build(DialogueLoader.CreateDefault(_tuning.Merit), _dialogueFiles,
                out IReadOnlyList<DialogueIssue> dialogueIssues);
            Report(dialogueIssues);
            Runner = new DialogueRunner(library, _gameStateHost.GameState, _dialogueView, StoryState, new ConditionEvaluator(StoryState),
                Merit, Director.Commands);
            Director.BindDialogueRunner(Runner);
            // The seat requests have their own outcome costs, so they are not counted (DL-505, PROPOSED).
            TalkTime = new TalkTimeRule(Runner, library, Journey, new[]
            {
                BaoEventFlow.RequestDialogue, QuanEventFlow.RequestDialogue, WorkerEventFlow.RequestDialogue,
                PhotoMinigameFlow.RequestDialogue, // talking to her is free; each photo game costs 1 station via its choice (user 2026-12-11)
                new DialogueId("D2_HANH_REQUEST"), new DialogueId("D2_NGUYEN_REQUEST"),
                new DialogueId("D2_LAN_REQUEST"), // Day 2 seat requests (DL-517)
                new DialogueId("D2_ANH_HUNG"), // like Quỳnh Anh: talking is free, each clock game costs 1 station (user 2026-12-13, DL-602)
                ThuShipperFlow.Intro,
                new DialogueId("D3_GIA_HUY"), new DialogueId("D3_CHI_XUAN"), new DialogueId("D3_BE_BI"), // Day 3 seat requests and family conversation
            });

            IReadOnlyList<InvestigateSet> sets = SpotSetLoader.CreateDefault().LoadAll(_spotFiles, out IReadOnlyList<DialogueIssue> spotIssues);
            Report(spotIssues);
            float dailyBudget = _tuning.Investigate.DailyInvestigateBudget.Value;
            InvestigateBudget = new InvestigateBudget(float.IsNaN(dailyBudget) || dailyBudget < 0f ? -1 : Mathf.RoundToInt(dailyBudget));
            Investigate = new InvestigateSession(sets, _gameStateHost.GameState, StoryState, _camera.Overrides, _npcs.Mover, _tuning.Investigate,
                InvestigateBudget);
            if (_focusView != null)
            {
                _focusView.Bind(Investigate, sets, _investigateStage, _thoughtView);
                _focusView.BindNguyenComparison(StoryState, _minigameFrameArt);
            }

            BuildPictures(sets);
            DialogueActing.Create(gameObject, Runner, _talkExpressions, _player,
                () => IsDayThree() && CatChase != null && CatChase.IsCarryingCat); // DL-598: talk expressions + facing
            IdleGestures.Create(gameObject, Runner, _talkExpressions); // team feedback 2026-12-13: idle gestures (PROPOSED)

            var npcDialogueMap = new Dictionary<NpcId, DialogueId>();
            if (_router != null)
            {
                foreach (NpcDialogueEntry entry in _npcDialogues)
                {
                    if (!string.IsNullOrWhiteSpace(entry.NpcId) && !string.IsNullOrWhiteSpace(entry.DialogueId))
                    {
                        npcDialogueMap[new NpcId(entry.NpcId)] = new DialogueId(entry.DialogueId);
                    }
                }

                // Quân's click dialogue while he sits beside the girl (user 2026-12-12); he is clickable only then.
                if (!npcDialogueMap.ContainsKey(QuanEventFlow.Quan))
                {
                    npcDialogueMap[QuanEventFlow.Quan] = QuanEventFlow.SeatedDialogue;
                }

                _npcHandler = new NpcDialogueHandler(_router.Router, Runner, npcDialogueMap, Investigate);
                _propHandler = new PropDialogueHandler(_router.Router, Runner, StoryState); // clickable props such as the metro rules sign
            }

            // The seat the player starts the day on ("ghế ban đầu", GDD §6.4).
            _seatSystem.Registry.TryGetPlayerSeat(out SeatId originalSeat);

            NpcActor bao = FindActor(BaoEventFlow.Bao);
            if (bao != null)
            {
                BaoEvent = new BaoEventFlow(Director, Runner, StoryState, Merit, _seatSystem.Registry, _player, _npcs.Mover, Investigate,
                    _thoughtView, _gameStateHost.GameState, _tuning.Events, NearestDoorX, NearestConnectorX, bao.transform.position.y, Journey);
            }

            NpcActor quan = FindActor(QuanEventFlow.Quan);
            if (quan != null)
            {
                QuanEvent = new QuanEventFlow(Director, Runner, StoryState, Merit, _seatSystem.Registry, _player, _npcs.Mover, Investigate,
                    _gameStateHost.GameState, _tuning.Events, Journey, originalSeat, NearestDoorX, quan.transform.position.y)
                {
                    TalkStandX = () => QuanTalkStandX(originalSeat),
                };
            }

            NpcActor girl = FindActor(GirlSeatChangeFlow.Girl);
            if (girl != null)
            {
                GirlSeatChange = new GirlSeatChangeFlow(Director, Runner, _seatSystem.Registry, _npcs.Mover, Investigate, _thoughtView,
                    _gameStateHost.GameState, _tuning.Events, Journey, girl.transform.position.y, _camera.Overrides,
                    _tuning.Camera != null ? _tuning.Camera.ViewCenterY.Value : 0f, _player.RequestStandUp) { TalkSpotX = NhiTalkSpotX };
                _crowdTemplate = girl.GetComponentInChildren<SpriteRenderer>(true);
                GirlSeatChange.CarriageFilled += SpawnCrowd;
                if (_npcHandler != null)
                {
                    _npcHandler.Intercept = GirlSeatChange.TryListen;
                }

                _quanActor = FindActor(QuanEventFlow.Quan);
                _quanInteractable = _quanActor != null && _quanActor.IsInteractable;
                _girlWalk = girl.GetComponent<NpcWalkAnimator>();
                _quanWalk = _quanActor != null ? _quanActor.GetComponent<NpcWalkAnimator>() : null;
            }

            NpcActor worker = FindActor(WorkerEventFlow.Worker);
            if (worker != null)
            {
                WorkerEvent = new WorkerEventFlow(Director, Runner, StoryState, Merit, _seatSystem.Registry, _player, _npcs.Mover, Investigate,
                    _gameStateHost.GameState, _tuning.Events, Journey, NearestDoorX, NearestConnectorX, worker.transform.position.y);
            }

            if (FindActor(PhotoMinigameFlow.Girl) != null)
            {
                PhotoMinigameView view = _photoView;
                if (view == null && _dialogueView != null)
                {
                    Canvas canvas = _dialogueView.GetComponentInParent<Canvas>(true);
                    view = PhotoMinigameView.Create(canvas != null ? canvas.rootCanvas.transform : _dialogueView.transform.parent, _minigameFrameArt,
                        _photoMinigameArt);
                }

                if (view != null)
                {
                    PhotoMinigame = new PhotoMinigameFlow(Director, Runner, StoryState, _gameStateHost.GameState, view, merit: Merit);
                }
            }

            if (_confirmPrompt != null)
            {
                // DL-565: every seat click asks first; confirming walks the player to the seat, then sits. DL-566: the S key asks
                // only when sitting costs time (DL-492).
                SeatChange = new SeatChangeConfirmation(StoryState, _gameStateHost.GameState, _seatSystem.Seats, Journey, _player.TrySit,
                    _confirmPrompt, _tuning.Events, _player.ApproachAndSit);
                _player.SitConfirmation = SeatChange.Intercept;
                _player.PointerSitConfirmation = seat => SeatChange.Intercept(seat, true);
            }

            BuildDayTwo();
            BuildDayThree();
            _player.StandInputBlocked = FirstSeatRequestPending;
            foreach (Day2SeatRequestFlow flow in _day3Requests)
            {
                if (flow.Spec.AfterSeatDialogue.HasValue)
                {
                    npcDialogueMap[flow.Spec.Npc] = flow.Spec.AfterSeatDialogue.Value;
                }
            }

            if (_npcHandler != null && (_day2Requests.Count > 0 || _day3Requests.Count > 0))
            {
                System.Func<NpcId, bool> previous = _npcHandler.Intercept;
                _npcHandler.Intercept = npc => (previous != null && previous(npc)) || SeatRequestBlocksClick(npc);
                _npcHandler.SkipReopenAfterInvestigate = SeatRequestReopensAfterInvestigate;
            }

            if (_npcHandler != null && HanhSpill != null)
            {
                System.Func<NpcId, bool> previous = _npcHandler.Intercept;
                _npcHandler.Intercept = npc => (previous != null && previous(npc)) || HanhSpill.TryHandleClick(npc);
            }

            if (BaoEvent != null) { BaoEvent.StartAllowed = IsDayOne; }
            if (QuanEvent != null) { QuanEvent.StartAllowed = IsDayOne; }
            if (GirlSeatChange != null) { GirlSeatChange.StartAllowed = IsDayOne; }
            if (WorkerEvent != null) { WorkerEvent.StartAllowed = IsDayOne; }
            // User 2026-12-13: requesters enter through a door, so they wait for the doors to open at a station stop.
            if (BaoEvent != null) { BaoEvent.DoorsReady = DoorsReadyForBoarding; }
            if (QuanEvent != null) { QuanEvent.DoorsReady = DoorsReadyForBoarding; }
            if (WorkerEvent != null) { WorkerEvent.DoorsReady = DoorsReadyForBoarding; }

            // Investigate unlock (user 2026-12-10): on day 1 the Investigate choices stay hidden until the system window that follows
            // Báo's first line. Unlocked anyway from day 2, in scenes without Báo, and once Báo's event is over.
            InvestigateUnlock = new InvestigateUnlock(_gameStateHost.GameState, SystemWindow(), InvestigateBudget.Limit,
                () => CurrentDay >= 2 || BaoEvent == null || BaoEvent.State == EventRunState.Done, Investigate);
            Runner.ChoiceFilter = InvestigateUnlock.IsChoiceAvailable;
            // "-1 ga" mark (user 2026-12-11); also the talk-time rule's charge on the next topic (user 2026-12-13).
            Runner.ChoiceStationCost = choice => ChoiceTimeCost.Of(choice, Journey, _tuning.Events) + (TalkTime != null ? TalkTime.CostOf(choice) : 0);
            if (_dialogueView != null) { _dialogueView.InvestigateHintWanted = () => InvestigateUnlock.HintWanted; } // DL-558
            if (_dialogueView != null && _focusView != null)
            {
                // Smooth opening (user 2026-12-12): the NPC's Investigate video is prepared while the icon is on screen.
                _dialogueView.InvestigateIconShown = () => _focusView.Prewarm(Runner.CurrentContext.Npc);
            }
            if (BaoEvent != null)
            {
                BaoEvent.AfterIntro = InvestigateUnlock.TryPlay;
                // Báo stops so that his raised fist (strap pose, user 2026-12-11) is under the strap; the straps never move.
                NpcActor baoActor = FindActor(BaoEventFlow.Bao);
                CongQuaExpress.NPC.NpcStrapPose baoStrap = baoActor != null ? baoActor.GetComponent<CongQuaExpress.NPC.NpcStrapPose>() : null;
                float fistOffset = baoStrap != null ? baoStrap.GripOffsetX : 0f;
                BaoEvent.SnapStopX = x => NearestHandStrapX(x + fistOffset) - fistOffset;
            }

            if (WorkerEvent != null)
            {
                // The worker holds a strap too (user 2026-12-12, like his Investigate art): same snap, his own fist offset.
                NpcActor workerActor = FindActor(WorkerEventFlow.Worker);
                CongQuaExpress.NPC.NpcStrapPose workerStrap = workerActor != null ? workerActor.GetComponent<CongQuaExpress.NPC.NpcStrapPose>() : null;
                if (workerStrap != null)
                {
                    float workerFist = workerStrap.GripOffsetX;
                    WorkerEvent.SnapStopX = x => NearestHandStrapX(x + workerFist) - workerFist;
                }
            }

            // DL-559: the system window explains the Investigate screen (first time, day 1) instead of the Focus View banner.
            // DL-579: said by the mascot in a speech bubble at the bottom right, clear of the portrait panel.
            InvestigateGuide = new InvestigateGuide(_gameStateHost.GameState, MascotGuide(), Investigate, IsDayOne);
            if (_focusView != null)
            {
                _focusView.ShowTutorialBanner = false;
                _focusView.InputBlocked = () => InvestigateGuide.IsPlaying;
            }

            BuildControlsHint();
            _built = true;
            DayEnd = new DayEndFlow(Journey, _gameStateHost.GameState, ShowDayEndSummary, FinishDay);
            LateBoarding = new LateBoardingFlow(Director, Journey, _seatSystem.Registry, () => CurrentDay);
            LateBoarding.Boarded += SpawnCrowd;
            NoMoreSeatRequests = new NoMoreSeatRequestsNotice(Director, _gameStateHost.GameState, SystemWindow(), () => CurrentDay,
                () => _player != null && _player.CurrentSeat.HasValue && _player.Pose == PlayerPose.Sitting,
                () => _gameStateHost.GameState.CurrentMode == GameMode.Gameplay && !_gameStateHost.GameState.InputLock.IsLocked
                    && !Runner.IsRunning && (Investigate == null || !Investigate.IsActive)
                    && (DayEnd == null || DayEnd.State == DayEndState.Travelling) && !IsChangingDay);
            System.Func<bool> systemWindowFree = () => _gameStateHost.GameState.CurrentMode == GameMode.Gameplay
                && !_gameStateHost.GameState.InputLock.IsLocked && !Runner.IsRunning && (Investigate == null || !Investigate.IsActive)
                && (DayEnd == null || DayEnd.State == DayEndState.Travelling) && !IsChangingDay;
            ClockReward = new ClockStationReward(StoryState, Journey, () => CurrentDay, _gameStateHost.GameState, SystemWindow(), systemWindowFree);
            Greeting = new DayGreeting(CurrentDay, carried != null, carried != null ? carried.YesterdayMerit : 0, _gameStateHost.GameState,
                SystemWindow(), systemWindowFree);
            // DL-581: time on the train counts seated or standing (also in a dialogue / Investigate); the train moves on only while seated in
            // free play; while a seat request runs the clock stands still, and its end restarts the count.
            SeatedClock = new SeatedStationClock(Journey, OnTheTrain,
                () => _tuning.Events != null ? _tuning.Events.SeatedStationSeconds.Value : EventConfig.DefaultSeatedStationSeconds,
                () => SeatedFreePlay() && !SeatRequestRunning());
            Director.EventStateChanged += RestartClockAfterSeatRequest;
            if (_dialogueView != null)
            {
                Canvas ui = _dialogueView.GetComponentInParent<Canvas>(true);
                TMP_Text sample = _dialogueView.GetComponentInChildren<TMP_Text>(true);
                if (ui != null)
                    _remarks = new JourneyRemarks(this, carried?.HeardRemarks,
                        () => systemWindowFree() && !IsIntroFading && !Journey.IsAtFinalStation &&
                              (_thoughtView == null || (!_thoughtView.IsShowing && !_thoughtView.IsFadingOut)),
                        ui.rootCanvas.transform, sample != null ? sample.font : null, _systemMascotArt);
            }
            BuildSkipDayButton(new DayCheckpoint(carried));
            ApplyDayRoster();
            if (carried != null)
            {
                _transitionLock = _gameStateHost.GameState.InputLock.Acquire(InputLockReason.Transition, this);
                DayView().ShowThenFadeOut(DayRules.Title(CurrentDay),
                    DayRules.Subtitle(CurrentDay, ClockStationReward.BonusStationOn(CurrentDay, StoryState.Get(StoryFlags.HungClockFixed))),
                    ReleaseTransitionLock);
            }
            else if (_playOpeningSystem && OpeningSystemFlow.ShouldPlay(CurrentDay, false))
            {
                // DL-560: the game opens on a black screen that slowly fades to the seated scene; the opening system follows.
                _transitionLock = _gameStateHost.GameState.InputLock.Acquire(InputLockReason.Transition, this);
                IsIntroFading = true;
                DayView().FadeFromBlack(IntroFadeSeconds, () =>
                {
                    IsIntroFading = false;
                    ReleaseTransitionLock();
                    TrainAmbience.Instance?.SettleMusic(); // user: the music eases down as the system is about to appear
                    StartOpeningSystem();
                });
            }

            // DL-560: train music + rumble for the whole game, and the camera sway. Without the opening the music settles at once.
            TrainAmbience ambience = TrainAmbience.Ensure();
            if (ambience != null && !IsIntroFading)
            {
                ambience.SettleMusic();
            }

            if (_camera != null && _camera.GetComponent<TrainCameraShake>() == null)
            {
                _camera.gameObject.AddComponent<TrainCameraShake>();
            }
        }

        /// <summary>Seconds of the black-to-game fade when the game starts (DL-560, PROPOSED).</summary>
        public const float IntroFadeSeconds = 2.5f;

        /// <summary>True while the game-start fade from black runs (the opening system starts after it).</summary>
        public bool IsIntroFading { get; private set; }

        /// <summary>Ends the game-start fade at once; the opening system then starts (tests, dev panel).</summary>
        public void SkipIntroFade()
        {
            if (IsIntroFading && _dayView != null)
            {
                _dayView.FinishFadeOut();
            }
        }

        /// <summary>
        /// DL-526: pictures above the dialogue box: the running dialogue node's <c>image</c>, else the <c>image</c> of the Investigate spot
        /// just completed while its thought is on screen (e.g. Chú Trần's notebook, Cô Hạnh's bag).
        /// </summary>
        private void BuildPictures(IReadOnlyList<InvestigateSet> sets)
        {
            if (_dialogueView == null)
            {
                return;
            }

            var spotImages = new Dictionary<string, string>();
            foreach (InvestigateSet set in sets)
            {
                foreach (SpotDefinition spot in set.Spots)
                {
                    if (spot.Image != null)
                    {
                        spotImages[set.Npc + "/" + spot.Id] = spot.Image;
                    }
                }
            }

            string spotImage = null;
            NpcId? investigated = null;
            Investigate.Started += npc => investigated = npc;
            Investigate.SpotCompleted += result =>
                spotImage = investigated.HasValue && spotImages.TryGetValue(investigated.Value + "/" + result.SpotId, out string key) ? key : null;
            Investigate.Exited += _ => spotImage = null;
            if (_thoughtView != null)
            {
                _thoughtView.Closed += () => spotImage = null;
            }

            Canvas canvas = _dialogueView.GetComponentInParent<Canvas>(true);
            DialogueImageView.Create(canvas != null ? canvas.rootCanvas.transform : _dialogueView.transform.parent, () =>
            {
                if (Runner != null && Runner.IsRunning)
                {
                    return Runner.CurrentNode != null ? Runner.CurrentNode.Image : null;
                }

                return spotImage != null && _thoughtView != null && _thoughtView.IsShowing ? spotImage : null;
            });
        }

        /// <summary>Day 2 (DL-517): the four seat requests, Khang's scene and Anh Hưng's clock game, each when its NPC is in the scene.</summary>
        private void BuildDayTwo()
        {
            foreach (SeatRequestSpec spec in SeatRequestSpec.Day2())
            {
                NpcActor actor = FindActor(spec.Npc);
                if (actor == null)
                {
                    continue;
                }

                var flow = new Day2SeatRequestFlow(spec, Director, Runner, StoryState, Merit, _seatSystem.Registry, _player, _npcs.Mover,
                    Investigate, _gameStateHost.GameState, _tuning.Events, Journey, NearestDoorX, NearestConnectorX, actor.transform.position.y);
                flow.StartAllowed = IsDayTwo;
                flow.DoorsReady = DoorsReadyForBoarding;
                _day2Requests.Add(flow);
            }

            _khangActor = FindActor(KhangScamFlow.Khang);
            if (_khangActor != null)
            {
                // The argument plays on its own when the player walks up (user 2026-11-29); until then neither NPC can be clicked.
                KhangScam = new KhangScamFlow(Director, _npcs.Mover, NearestConnectorToX, Runner,
                    () => IsDayTwo() && !IsChangingDay && !Investigate.IsActive && _gameStateHost.GameState.CurrentMode == GameMode.Gameplay
                          && !_gameStateHost.GameState.InputLock.IsLocked,
                    () => _player != null ? (Vector2?)_player.transform.position : null,
                    _tuning.Events != null ? _tuning.Events.KhangSceneRangeX.Value : EventConfig.DefaultKhangSceneRangeX,
                    _seatSystem.Registry); // DL-602: after the argument Hoa Mai sits down
                _khangInteractable = _khangActor.InteractableSetting; // Khang is still hidden here
                _hoaMaiActor = FindActor(KhangScamFlow.HoaMai);
                _hoaMaiInteractable = _hoaMaiActor != null && _hoaMaiActor.InteractableSetting;
            }

            BuildHanhSpill();
            BuildThuShipper();

            if (FindActor(ClockMinigameFlow.Hung) != null && _dialogueView != null)
            {
                Canvas canvas = _dialogueView.GetComponentInParent<Canvas>(true);
                ClockMinigameView view = ClockMinigameView.Create(canvas != null ? canvas.rootCanvas.transform : _dialogueView.transform.parent,
                    _minigameFrameArt, _clockMinigameArt);
                ClockMinigame = new ClockMinigameFlow(Director, Runner, StoryState, _gameStateHost.GameState, view);
            }
        }

        private void BuildThuShipper()
        {
            NpcActor thu = FindActor(ThuShipperFlow.Thu);
            if (thu == null || _dialogueView == null || _npcHandler == null)
            {
                return;
            }

            TMP_Text text = _dialogueView.GetComponentInChildren<TMP_Text>(true);
            TMP_FontAsset font = text != null ? text.font : null;
            ThuJournalView.Create(transform, font, StoryState, _gameStateHost.GameState, _dayEndPhoneArt?.PhotoCertificate);
            ThuPhonePose pose = thu.gameObject.AddComponent<ThuPhonePose>();
            pose.Bind(Runner, StoryState, _thuPhoneDown);
            var view = CreateShipperMap(transform, font);
            _thuShipper = new ThuShipperFlow(Director, Runner, StoryState, Merit, _gameStateHost.GameState, view);
            System.Func<NpcId, bool> previous = _npcHandler.Intercept;
            _npcHandler.Intercept = npc => (previous != null && previous(npc)) || (IsDayTwo() && _thuShipper.TryHandleClick(npc));
        }

        /// <summary>
        /// DAY2_PLAN §3.2 / DL-610: after a refusal Cô Hạnh walks to a free spot out of view; a moment later her things spill there (sound
        /// + two thoughts) and the catch game is offered when the player goes over and clicks her.
        /// </summary>
        private void BuildHanhSpill()
        {
            NpcActor hanh = FindActor(HanhSpillFlow.Hanh);
            Day2SeatRequestFlow hanhRequest = _day2Requests.Find(f => f.Spec.Npc == HanhSpillFlow.Hanh);
            if (hanh == null || hanhRequest == null || _dialogueView == null)
            {
                return;
            }

            Canvas canvas = _dialogueView.GetComponentInParent<Canvas>(true);
            HanhCatchView view = HanhCatchView.Create(canvas != null ? canvas.rootCanvas.transform : _dialogueView.transform.parent,
                _minigameFrameArt, _hanhCatchMinigameArt);
            hanhRequest.RefusalStandX = HanhStandX;
            HanhSpill = new HanhSpillFlow(Director, Runner, StoryState, Merit, _gameStateHost.GameState, view,
                new HanhSpillStage(this, hanh), Journey,
                () => hanhRequest.StandsAfterRefusal && _npcs.Mover.TryGetPosition(HanhSpillFlow.Hanh, out _),
                () => IsDayTwo() && !IsChangingDay && !Investigate.IsActive && _gameStateHost.GameState.CurrentMode == GameMode.Gameplay
                      && !_gameStateHost.GameState.InputLock.IsLocked);
        }

        /// <summary>How far before car 4's far wall Mướp stops running (PROPOSED).</summary>
        private const float CatEndMargin = 2.5f;

        /// <summary>
        /// Day 3 (user 2026-12-14): the old woman in car 3 asks the player to catch Mướp, who ran off to car 4; the chase is red light /
        /// green light in the world, with the normal controls (<see cref="CatChaseFlow"/>).
        /// </summary>
        private void BuildCatChase()
        {
            NpcActor granny = FindActor(CatChaseFlow.Granny);
            NpcActor cat = FindActor(CatChaseFlow.Cat);
            if (granny == null || cat == null || _dialogueView == null || _train == null || _train.Carriages.Count < 4)
            {
                return;
            }

            Carriage car4 = _train.Carriages[3];
            Canvas canvas = _dialogueView.GetComponentInParent<Canvas>(true);
            CatChaseHudView view = CatChaseHudView.Create(canvas != null ? canvas.rootCanvas.transform : _dialogueView.transform.parent,
                _minigameFrameArt, _catChaseMinigameArt);
            float catStartX = Mathf.Clamp(cat.transform.position.x, car4.InnerLeft + 4f, car4.InnerRight - CatEndMargin);
            CatChase = new CatChaseFlow(Director, Runner, StoryState, view, new CatChaseStage(this, granny, cat, _catChaseMinigameArt),
                () => _player != null ? (float?)_player.transform.position.x : null,
                () => IsDayThree() && !IsChangingDay && !Investigate.IsActive && _gameStateHost.GameState.CurrentMode == GameMode.Gameplay
                      && !_gameStateHost.GameState.InputLock.IsLocked,
                car4.InnerLeft, catStartX, car4.InnerRight - CatEndMargin);
        }

        /// <summary>
        /// Mướp in the world, moved through the mover. With art (user 2026-12-14, INPUT_05_cat): the "Body" sprite swaps to the pose of the
        /// phase and a bubble above the cat warns ("!" while it turns, an eye while it watches). Without art: the greybox, whose "Head"
        /// child shows which way it looks and whose label shows "!" marks.
        /// </summary>
        private sealed class CatChaseStage : ICatChaseStage
        {
            private const float HeadOffsetX = 0.42f;
            private const float BesideGrannyX = 0.8f;

            /// <summary>Bubble above the cat: size factor of the kit sprite, offset toward the head (it looks left in both warning poses).</summary>
            private const float AlertScale = 0.45f;
            private const float AlertOffsetX = -0.12f;
            private const float AlertGap = 0.2f;

            private readonly StorySystemsHost _host;
            private readonly NpcActor _granny;
            private readonly NpcActor _cat;
            private readonly Transform _head;
            private readonly TMP_Text _label;
            private readonly string _name;
            private readonly float _floorY;
            private readonly CatChaseMinigameArt _art;
            private readonly SpriteRenderer _body;
            private readonly SpriteRenderer _alert;
            private System.IDisposable _frame;

            public CatChaseStage(StorySystemsHost host, NpcActor granny, NpcActor cat, CatChaseMinigameArt art)
            {
                _host = host;
                _granny = granny;
                _cat = cat;
                _head = cat.transform.Find("Head");
                Transform label = cat.transform.Find("Label");
                _label = label != null ? label.GetComponent<TMP_Text>() : null;
                _name = _label != null ? _label.text : "";
                _floorY = cat.transform.position.y;
                Transform body = cat.transform.Find("Body");
                if (art != null && art.HasPoses && body != null && body.TryGetComponent(out SpriteRenderer bodyRenderer))
                {
                    _art = art;
                    _body = bodyRenderer;
                    if (_head != null)
                    {
                        _head.gameObject.SetActive(false);
                    }

                    var alert = new GameObject("Alert");
                    alert.layer = cat.gameObject.layer;
                    alert.transform.SetParent(cat.transform, false);
                    alert.transform.localScale = Vector3.one * AlertScale;
                    _alert = alert.AddComponent<SpriteRenderer>();
                    _alert.sortingLayerID = bodyRenderer.sortingLayerID;
                    _alert.sortingOrder = bodyRenderer.sortingOrder + 2;
                    _alert.enabled = false;
                    SetPose(art.Away, null);
                }
            }

            /// <summary>Art only: the pose and the bubble above it (null = none).</summary>
            private void SetPose(Sprite pose, Sprite bubble)
            {
                _body.sprite = pose;
                _alert.sprite = bubble;
                _alert.enabled = bubble != null;
                if (bubble != null)
                {
                    float top = _body.transform.localPosition.y + pose.bounds.max.y * _body.transform.localScale.y;
                    _alert.transform.localPosition = new Vector3(AlertOffsetX, top + AlertGap + bubble.bounds.extents.y * AlertScale, 0f);
                }
            }

            public void ShowCat(float x, CatLight phase)
            {
                _host._npcs?.Mover.Place(CatChaseFlow.Cat, new Vector2(x, _floorY));
                if (_art != null)
                {
                    switch (phase)
                    {
                        case CatLight.Turning:
                            SetPose(_art.Turn, _art.AlertTurn);
                            break;
                        case CatLight.Red:
                            SetPose(_art.Watch, _art.AlertWatch);
                            break;
                        case CatLight.Fleeing:
                            SetPose(_art.Run, null);
                            break;
                        default:
                            SetPose(_art.Away, null);
                            break;
                    }

                    return;
                }

                bool faces = phase == CatLight.Turning || phase == CatLight.Red;
                if (_head != null)
                {
                    Vector3 local = _head.localPosition;
                    local.x = faces ? -HeadOffsetX : HeadOffsetX; // the player comes from the left
                    _head.localPosition = local;
                }

                if (_label != null)
                {
                    _label.text = phase == CatLight.Turning ? "!" : phase == CatLight.Red ? "! !" : phase == CatLight.Fleeing ? "?!" : _name;
                }
            }

            public void HideCat()
            {
                _host._npcs?.Mover.Remove(CatChaseFlow.Cat);
            }

            /// <summary>Margin kept between the screen edge and the player / the cat (world units, PROPOSED).</summary>
            private const float FrameMargin = 1.6f;

            public void FrameChase(float playerX, float catX)
            {
                CameraRig rig = _host._camera;
                CameraConfig config = _host._tuning != null ? _host._tuning.Camera : null;
                Camera camera = rig != null ? rig.GetComponent<Camera>() : null;
                if (rig == null || config == null || camera == null)
                {
                    return;
                }

                // Midpoint of the two; zoom out only when they do not both fit at the normal size.
                float baseSize = config.OrthographicSize.Value;
                float aspect = Mathf.Max(0.1f, camera.aspect);
                float halfWidth = Mathf.Abs(catX - playerX) / 2f + FrameMargin;
                float size = Mathf.Max(baseSize, halfWidth / aspect);
                var view = new CameraView(new Vector2((playerX + catX) / 2f, config.ViewCenterY.Value), size);
                System.IDisposable previous = _frame;
                _frame = rig.Overrides.Push(view, this);
                previous?.Dispose();
            }

            public void ReleaseFrame()
            {
                System.IDisposable frame = _frame;
                _frame = null;
                frame?.Dispose();
            }

            public void PlaceCatWithGranny()
            {
                if (_art != null && _art.GrannyWithCat != null &&
                    _granny.transform.Find("Body") is Transform body && body.TryGetComponent(out SpriteRenderer renderer))
                {
                    // The separate chase actor was hidden when the player caught Mướp.
                    renderer.sprite = _art.GrannyWithCat;
                    return;
                }

                Vector2 at = _granny.transform.position;
                if (_host._npcs != null && _host._npcs.Mover.TryGetPosition(CatChaseFlow.Granny, out Vector2 position))
                {
                    at = position;
                }

                ShowCat(at.x + BesideGrannyX, CatLight.Red); // looks at the player, calm now
                if (_art != null)
                {
                    SetPose(_art.Watch, null); // no warning bubble: the game is over
                }

                if (_label != null)
                {
                    _label.text = _name;
                }
            }
        }

        /// <summary>Extra distance beyond the camera's half width so Cô Hạnh stands fully out of view (PROPOSED).</summary>
        private const float HanhOutOfViewMargin = 1.5f;

        /// <summary>No other NPC within this distance of Cô Hạnh's stand spot (PROPOSED).</summary>
        private const float HanhStandClearance = 1.2f;

        /// <summary>
        /// DL-610 (user 2026-12-13): where Cô Hạnh stands after a refusal: a door area (open floor) of the player's car that is out of view
        /// from the player's seat and has no other NPC nearby; the farthest such door first, then one that is out of view only. Null = the
        /// flow's connector fallback.
        /// </summary>
        private float? HanhStandX(SeatId seat)
        {
            if (_train == null || !_seatSystem.TryGetSeat(seat, out Seat component) || !_seatSystem.Seats.TryGetAnchorPosition(seat, out Vector2 at))
            {
                return null;
            }

            Camera view = Camera.main;
            float halfWidth = view != null && view.orthographic ? view.orthographicSize * view.aspect : 6.2f;
            float? best = null;
            int bestRank = int.MaxValue;
            foreach (Carriage carriage in _train.Carriages)
            {
                if (carriage == null || carriage.CarIndex != component.CarIndex)
                {
                    continue;
                }

                foreach (CarriageAnchor anchor in carriage.GetAnchors())
                {
                    float x = anchor.Position.x;
                    if (anchor.Kind != CarriageAnchorKind.Door || Mathf.Abs(x - at.x) < halfWidth + HanhOutOfViewMargin)
                    {
                        continue;
                    }

                    int rank = IsFloorClearOf(x, HanhStandClearance, HanhSpillFlow.Hanh) ? 0 : 1;
                    if (rank < bestRank || (rank == bestRank && Mathf.Abs(x - at.x) > Mathf.Abs(best.Value - at.x)))
                    {
                        best = x;
                        bestRank = rank;
                    }
                }
            }

            return best;
        }

        /// <summary>True when no visible NPC other than <paramref name="except"/> stands within <paramref name="clearance"/> of x.</summary>
        private bool IsFloorClearOf(float x, float clearance, NpcId except)
        {
            foreach (NpcActor actor in FindObjectsByType<NpcActor>(FindObjectsInactive.Exclude))
            {
                if (actor.Npc != except && Mathf.Abs(actor.transform.position.x - x) < clearance)
                {
                    return false;
                }
            }

            return true;
        }

        /// <summary>Greybox mess on the floor beside Cô Hạnh: a small puddle and her things (look PROPOSED).</summary>
        private sealed class HanhSpillStage : IHanhSpillStage
        {
            private readonly StorySystemsHost _host;
            private readonly NpcActor _hanh;
            private GameObject _mess;

            public HanhSpillStage(StorySystemsHost host, NpcActor hanh)
            {
                _host = host;
                _hanh = hanh;
            }

            /// <summary>Within this distance of the player she is heard when out of view (PROPOSED; about half a carriage).</summary>
            private const float HearRange = 24f;

            /// <summary>Her x counts as in view up to this far beyond the camera edge (part of her sprite shows).</summary>
            private const float InViewMargin = 0.3f;

            private float _pan;

            private Vector2 HanhPosition()
            {
                Vector2 at = _hanh.transform.position;
                if (_host._npcs != null && _host._npcs.Mover.TryGetPosition(HanhSpillFlow.Hanh, out Vector2 position))
                {
                    at = position;
                }

                return at;
            }

            /// <summary>User 2026-12-13: in the camera view = seen; out of view within <see cref="HearRange"/> = heard (sound from her side); else none.</summary>
            public HanhSpillNotice Notice()
            {
                float hanh = HanhPosition().x;
                float player = _host._player != null ? _host._player.transform.position.x : hanh;
                Camera view = Camera.main;
                if (view != null && view.orthographic)
                {
                    float halfWidth = view.orthographicSize * view.aspect;
                    if (Mathf.Abs(hanh - view.transform.position.x) <= halfWidth + InViewMargin)
                    {
                        _pan = 0f;
                        return HanhSpillNotice.Seen;
                    }
                }

                float offset = hanh - player;
                if (Mathf.Abs(offset) > HearRange)
                {
                    return HanhSpillNotice.None;
                }

                _pan = Mathf.Sign(offset) * Mathf.Lerp(0.55f, 0.9f, Mathf.Abs(offset) / HearRange);
                return HanhSpillNotice.Heard;
            }

            public void ShowSpill()
            {
                HideSpill();
                Vector2 at = HanhPosition();

                SpriteRenderer reference = _hanh.GetComponentInChildren<SpriteRenderer>(true);
                _mess = new GameObject("HanhSpill_Mess");
                _mess.transform.position = new Vector3(at.x + 0.9f, at.y, 0f);
                Sprite circle = SpillCircle();
                Add("Puddle", circle, new Vector2(-0.2f, 0.04f), new Vector2(1.2f, 0.22f), new Color(0.62f, 0.42f, 0.16f, 0.8f), reference, -2);
                Sprite square = Sprite.Create(Texture2D.whiteTexture, new Rect(0f, 0f, 4f, 4f), new Vector2(0.5f, 0f), 4f);
                Add("RiceBox", square, new Vector2(-0.6f, 0f), new Vector2(0.38f, 0.22f), new Color(0.97f, 0.95f, 0.86f), reference, -1);
                Add("Orange", circle, new Vector2(0.25f, 0.1f), new Vector2(0.2f, 0.2f), new Color(1f, 0.55f, 0.15f), reference, -1);
                Add("Orange2", circle, new Vector2(1.3f, 0.1f), new Vector2(0.2f, 0.2f), new Color(1f, 0.55f, 0.15f), reference, -1);
                Add("Bottle", square, new Vector2(0.75f, 0f), new Vector2(0.4f, 0.13f), new Color(0.45f, 0.75f, 1f), reference, -1);
            }

            /// <summary>Synthesised "things falling" clatter (stand-in until a real sound file exists, user 2026-12-13).</summary>
            public void PlaySpillSound()
            {
                if (_clip == null)
                {
                    _clip = SpillClip();
                }

                var go = new GameObject("HanhSpill_Sound");
                AudioSource source = go.AddComponent<AudioSource>();
                source.spatialBlend = 0f;
                source.panStereo = _pan; // from her side (user 2026-12-13)
                source.volume = 0.8f;
                source.PlayOneShot(_clip);
                UnityEngine.Object.Destroy(go, _clip.length + 0.2f);
            }

            private static AudioClip _clip;

            /// <summary>A plastic thud, a few bouncing knocks and something rolling: short noise bursts with falling pitch.</summary>
            private static AudioClip SpillClip()
            {
                const int rate = 44100;
                float[] hits = { 0f, 0.09f, 0.21f, 0.3f, 0.44f, 0.6f };
                float length = 1.3f;
                var samples = new float[(int)(rate * length)];
                var random = new System.Random(11);
                for (int h = 0; h < hits.Length; h++)
                {
                    int start = (int)(hits[h] * rate);
                    float gain = h == 0 ? 1f : 0.65f - h * 0.08f;
                    float tone = 180f + random.Next(0, 160);
                    int count = (int)(0.12f * rate);
                    for (int i = 0; i < count && start + i < samples.Length; i++)
                    {
                        float t = i / (float)rate;
                        float envelope = Mathf.Exp(-t * 38f);
                        float noise = (float)(random.NextDouble() * 2.0 - 1.0);
                        samples[start + i] += gain * envelope * (0.6f * noise + 0.5f * Mathf.Sin(2f * Mathf.PI * tone * t));
                    }
                }

                // The fruit rolling away: soft rumble fading out.
                int rollStart = (int)(0.65f * rate);
                for (int i = rollStart; i < samples.Length; i++)
                {
                    float t = (i - rollStart) / (float)rate;
                    float wobble = 0.5f + 0.5f * Mathf.Sin(2f * Mathf.PI * 9f * t);
                    samples[i] += 0.12f * Mathf.Exp(-t * 4f) * wobble * (float)(random.NextDouble() * 2.0 - 1.0);
                }

                for (int i = 0; i < samples.Length; i++)
                {
                    samples[i] = Mathf.Clamp(samples[i] * 0.7f, -1f, 1f);
                }

                AudioClip clip = AudioClip.Create("HanhSpill", samples.Length, 1, rate, false);
                clip.SetData(samples, 0);
                return clip;
            }

            public void HideSpill()
            {
                if (_mess != null)
                {
                    UnityEngine.Object.Destroy(_mess);
                    _mess = null;
                }
            }

            private void Add(string name, Sprite sprite, Vector2 offset, Vector2 size, Color color, SpriteRenderer reference, int orderOffset)
            {
                var go = new GameObject(name);
                go.transform.SetParent(_mess.transform, false);
                go.transform.localPosition = offset;
                go.transform.localScale = new Vector3(size.x, size.y, 1f);
                SpriteRenderer renderer = go.AddComponent<SpriteRenderer>();
                renderer.sprite = sprite;
                renderer.color = color;
                if (reference != null)
                {
                    renderer.sortingLayerID = reference.sortingLayerID;
                    renderer.sortingOrder = reference.sortingOrder + orderOffset;
                }
            }

            private static Sprite _circle;

            private static Sprite SpillCircle()
            {
                if (_circle != null)
                {
                    return _circle;
                }

                const int size = 64;
                var texture = new Texture2D(size, size, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
                var pixels = new Color32[size * size];
                float r = size / 2f;
                for (int y = 0; y < size; y++)
                {
                    for (int x = 0; x < size; x++)
                    {
                        float d = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), new Vector2(r, r));
                        pixels[y * size + x] = new Color32(255, 255, 255, (byte)(Mathf.Clamp01(r - d) * 255f));
                    }
                }

                texture.SetPixels32(pixels);
                texture.Apply();
                _circle = Sprite.Create(texture, new Rect(0f, 0f, size, size), new Vector2(0.5f, 0.5f), size);
                return _circle;
            }
        }

        private void SeatCompanionOnLap(NpcId npc)
        {
            FindActor(npc)?.GetComponent<NpcSeatPose>()?.SitOnLap();
        }

        /// <summary>
        /// Day 3: the seat requests of Gia Huy and Chị Xuân with Bé Bi and Chú Chương's arrest (DL-528), the kid with the phone game
        /// (DL-527), each when its NPC is in the scene.
        /// </summary>
        private void BuildDayThree()
        {
            foreach (SeatRequestSpec spec in SeatRequestSpec.Day3())
            {
                NpcActor actor = FindActor(spec.Npc);
                if (actor == null)
                {
                    continue;
                }

                var flow = new Day2SeatRequestFlow(spec, Director, Runner, StoryState, Merit, _seatSystem.Registry, _player, _npcs.Mover,
                    Investigate, _gameStateHost.GameState, _tuning.Events, Journey,
                    spec.CompanionLeads ? FarthestDoorX : NearestDoorX, NearestConnectorX, actor.transform.position.y);
                flow.StartAllowed = IsDayThree;
                flow.DoorsReady = DoorsReadyForBoarding;
                flow.CompanionSeated += SeatCompanionOnLap;
                flow.StepPlayerAside = x => _player.WalkToX(x);
                _day3Requests.Add(flow);
                if (spec.Npc == Day3ThiefFlow.Huy && FindActor(new NpcId(NpcIds.D3HuyGuest)) != null)
                {
                    flow.HuyWalkingSeat = HuyGuestSeatInReach;
                    flow.HuyGuestStandX = NearestHandStrapX;
                    flow.HuyFocus = x => FocusDay3Scene(x, flow);
                    flow.HuyEntranceX = HuyEntranceFromRight;
                    flow.HuyWaitingX = actor.transform.position.x;
                }
            }


            NpcActor khanh = FindActor(KhanhProposalFlow.Khanh);
            if (khanh != null)
            {
                KhanhProposal = new KhanhProposalFlow(Director, Runner, _npcs.Mover, _seatSystem.Registry, _gameStateHost.GameState,
                    new ProposalStage(this, khanh, FindActor(KhanhProposalFlow.Girlfriend)), _camera != null ? _camera.Overrides : null,
                    () => Runner.CurrentDialogueId == KhanhProposalFlow.ProposalDialogue ? Runner.CurrentNode?.Id : null,
                    khanh.transform.position.y, _tuning.Camera != null ? _tuning.Camera.ViewCenterY.Value : 0f);
                KhanhProposal.IsBackgroundPassenger = _seatSystem.IsBackgroundPassenger; // the neighbour gives Khánh the seat (user 2026-12-13)
            }

            if (FindActor(Day3ThiefFlow.Bao) != null)
            {
                Day2SeatRequestFlow huyRequest = _day3Requests.Find(flow => flow.Spec.Npc == Day3ThiefFlow.Huy);
                Day3Thief = new Day3ThiefFlow(Director, Runner, StoryState, _npcs.Implementation, _seatSystem.Registry, _gameStateHost.GameState,
                    NearestConnectorToX, Merit, () => huyRequest?.EndRequestForArrest(),
                    () => _day3DepartureX, x => FocusDay3Scene(x, this))
                {
                    StageStruggle = StageWalletStruggle,
                    CanQuestionHuy = () => huyRequest == null || huyRequest.State != EventRunState.Running,
                };
                Day3Thief.CustodyStaged += FaceDay3CustodyGroup;
                if (_npcHandler != null)
                {
                    System.Func<NpcId, bool> previous = _npcHandler.Intercept;
                    _npcHandler.Intercept = npc => (IsDayThree() && Day3Thief.TryHandleClick(npc))
                        || (previous != null && previous(npc));
                }
            }

            NpcActor dung = FindActor(Day3DungFindsFamily.Dung);
            if (dung != null)
            {
                DungFindsFamily = new Day3DungFindsFamily(Runner, StoryState, _npcs.Mover,
                    x => NearestAnchorToX(x, CarriageAnchorKind.Connector), _seatSystem.Registry);
                if (_npcHandler != null)
                {
                    System.Func<NpcId, bool> previous = _npcHandler.Intercept;
                    _npcHandler.Intercept = npc => (npc == dung.Npc && DungFindsFamily.IsTravelling) || (previous != null && previous(npc));
                }

                NpcActor xuan = FindActor(Day3DungFindsFamily.Xuan);
                NpcActor bi = FindActor(NpcIds.Of(NpcIds.BeBi));
                DungFindsFamily.BadEndingReached += () =>
                {
                    dung.SetInteractable(false);
                    if (xuan != null) { xuan.SetInteractable(false); }
                    if (bi != null) { bi.SetInteractable(false); }
                };
                if (xuan != null && bi != null)
                {
                    bool FamilyIsTogether() => isActiveAndEnabled && IsDayThree() && StoryState.Get(StoryFlags.DungWithFamily)
                        && dung.isActiveAndEnabled && xuan.isActiveAndEnabled && bi.isActiveAndEnabled;
                    Day3FamilyActing.Create(gameObject, dung, xuan, bi, FamilyIsTogether, () => StoryState.Get(StoryFlags.DungConvinced));
                    AmbientChatter.Create(xuan.transform, _controlsHintFont, new[]
                    {
                        "Bi: Ba coi nè, con vẽ cái huy hiệu của ba!",
                        "Dũng: Ba thấy rồi. Bi kể tiếp đi con.",
                        "Xuân: Bi vẽ bức này cả buổi đó anh."
                    }, () => FamilyIsTogether() && StoryState.Get(StoryFlags.DungConvinced) && !Runner.IsRunning && !Investigate.IsActive);
                }
            }

            if (FindActor(Day3AnWander.An) != null)
            {
                Day3AnWander = new Day3AnWander(_npcs.Mover, _gameStateHost.GameState,
                    () => IsDayThree() && !IsChangingDay && !StoryState.Get(StoryFlags.AnHelped));
            }

            BuildCatChase();

            NpcActor anhDuongActor = FindActor(Day3NotebookFlow.AnhDuong);
            if (anhDuongActor != null)
            {
                Day3NotebookProp = new NotebookPropView(transform, anhDuongActor.GetComponentInChildren<SpriteRenderer>());
                Day3Notebook = new Day3NotebookFlow(Director, Journey, _npcs.Mover, StoryState, () => IsDayThree() && !IsChangingDay,
                    x => NearestAnchorToX(x, CarriageAnchorKind.Door), Day3NotebookProp);
            }

            _gamerKidActor = FindActor(GamerKidFlow.Kid);
            if (_gamerKidActor == null || _dialogueView == null)
            {
                return;
            }

            Canvas canvas = _dialogueView.GetComponentInParent<Canvas>(true);
            if (!_gamerKidActor.TryGetComponent<GamerKidPose>(out _))
                _gamerKidActor.gameObject.AddComponent<GamerKidPose>();

            PhoneGameView view = PhoneGameView.Create(canvas != null ? canvas.rootCanvas.transform : _dialogueView.transform.parent,
                _minigameFrameArt, _phoneGameMinigameArt);
            // Walking past him plays the bump once (user 2026-11-30); until it ended he cannot be clicked.
            GamerKid = new GamerKidFlow(Director, Runner, StoryState, _gameStateHost.GameState, view, _npcs.Mover,
                () => IsDayThree() && !IsChangingDay && !Investigate.IsActive && _gameStateHost.GameState.CurrentMode == GameMode.Gameplay
                      && !_gameStateHost.GameState.InputLock.IsLocked,
                () => _player != null ? (Vector2?)_player.transform.position : null,
                _tuning.Events != null ? _tuning.Events.GamerKidRangeX.Value : EventConfig.DefaultGamerKidRangeX);
            _gamerKidInteractable = _gamerKidActor.InteractableSetting;
        }

        /// <summary>True when "Bỏ qua ngày" may be used: free play, no lock, the day end not begun, no day change running.</summary>
        public bool CanSkipDay =>
            _built && DayEnd != null && DayEnd.State == DayEndState.Travelling && !IsChangingDay && _skipDayMode == null
            && _gameStateHost.GameState.CurrentMode == GameMode.Gameplay && !_gameStateHost.GameState.InputLock.IsLocked;

        /// <summary>
        /// DL-569 "Bỏ qua ngày": asks first (confirm prompt), then ends the day like the final station (Merit summary, then the next day
        /// or the end screen). Without a confirm prompt in the scene the day ends at once. False when skipping is not possible now.
        /// </summary>
        public bool AskSkipDay()
        {
            if (!CanSkipDay)
            {
                return false;
            }

            if (_confirmPrompt == null)
            {
                return SkipDay();
            }

            _skipDayMode = _gameStateHost.GameState.EnterMode(GameMode.Dialogue, this);
            _confirmPrompt.ShowSkipDay(
                () =>
                {
                    CloseSkipDayPrompt();
                    SkipDay();
                },
                CloseSkipDayPrompt, _systemWindowSkin);
            return true;
        }

        /// <summary>Ends the day now without asking (the confirmed "Bỏ qua ngày", tests).</summary>
        public bool SkipDay()
        {
            if (DayEnd == null || !DayEnd.SkipToEnd())
            {
                return false;
            }

            Debug.Log($"[StorySystemsHost] Day {CurrentDay} skipped by the player (Bỏ qua ngày).");
            return true;
        }

        private void CloseSkipDayPrompt()
        {
            if (_skipDayMode == null)
            {
                return;
            }

            if (_confirmPrompt != null && _confirmPrompt.IsShowing)
            {
                _confirmPrompt.Hide();
            }

            _skipDayMode.Dispose();
            _skipDayMode = null;
        }

        private void OnSkipDayClicked() => AskSkipDay();

        private void BuildSkipDayButton(DayCheckpoint checkpoint)
        {
            TMP_Text any = _dialogueView != null ? _dialogueView.GetComponentInChildren<TMP_Text>(true) : null;
            if (any == null)
            {
                any = FindAnyObjectByType<TMP_Text>(FindObjectsInactive.Include);
            }

            SkipDayButton = SkipDayButtonView.Create(transform, any != null ? any.font : null, _systemWindowSkin);
            SkipDayButton.Clicked += OnSkipDayClicked;
            _settings = SkipDayButton.gameObject.AddComponent<GameSettingsView>();
            _settings.Build(this, _gameStateHost, checkpoint, any != null ? any.font : null, _systemWindowSkin);
        }

        /// <summary>DL-566: "W/S đứng lên ngồi xuống | A/D di chuyển | (mouse) tương tác", shown while gameplay input is free.</summary>
        private void BuildControlsHint()
        {
            if (_player == null)
            {
                return;
            }

            TMP_FontAsset font = _controlsHintFont;
            if (font == null)
            {
                TMP_Text any = FindAnyObjectByType<TMP_Text>(FindObjectsInactive.Include);
                font = any != null ? any.font : null;
            }

            ControlsHint = MovementHintView.Create(transform, font);
        }

        private void Update()
        {
            if (!_built || (_settings != null && _settings.IsOpen))
            {
                return;
            }

            if (IsDayThree() && _day3OpeningPlaySeconds < HuyAisleOpeningSeconds
                && _gameStateHost.GameState.CurrentMode == GameMode.Gameplay && !_gameStateHost.GameState.InputLock.IsLocked)
            {
                _day3OpeningPlaySeconds += Time.deltaTime;
            }

            Director.Tick();
            // DL-579: the W/S, A/D keys do nothing on the Investigate screen, so the line hides there.
            ControlsHint?.SetVisible(!_gameStateHost.GameState.InputLock.IsLocked && (Investigate == null || !Investigate.IsActive));
            SkipDayButton?.SetVisible(CanSkipDay);
            InvestigateGuide?.Tick(Time.deltaTime);
            NoMoreSeatRequests?.Tick(Time.deltaTime);
            Greeting?.Tick();
            ClockReward?.Tick();
            BaoEvent?.Tick(Time.deltaTime);
            QuanEvent?.Tick(Time.deltaTime);
            GirlSeatChange?.Tick(Time.deltaTime);
            if (_quanActor != null && GirlSeatChange != null)
            {
                // User 2026-12-13: also after the protagonist gave him the seat, so the photos can still be found (late warning).
                bool seatedQuan = QuanEvent != null && GirlSeatChange.Step == GirlSeatChangeStep.Idle
                    && (QuanEvent.IsSeatedBesideGirl || (StoryState.Get(StoryFlags.QuanSeatGiven) && QuanEvent.HoldsOriginalSeat));
                _quanActor.SetInteractable(_quanInteractable || GirlSeatChange.IsAwaitingPlayer || seatedQuan);
            }

            UpdatePairFacing();

            WorkerEvent?.Tick(Time.deltaTime);
            if (KhangScam != null)
            {
                KhangScam.Tick();
                _khangActor.SetInteractable(_khangInteractable && KhangScam.IntroDone);
                if (_hoaMaiActor != null)
                {
                    _hoaMaiActor.SetInteractable(_hoaMaiInteractable && KhangScam.IntroDone);
                }
            }

            foreach (Day2SeatRequestFlow request in _day2Requests)
            {
                request.Tick(Time.deltaTime);
            }

            foreach (Day2SeatRequestFlow request in _day3Requests)
            {
                request.Tick(Time.deltaTime);
            }

            HanhSpill?.Tick(Time.deltaTime);
            CatChase?.Tick(Time.deltaTime);
            Day3Thief?.Tick(Time.deltaTime);
            KhanhProposal?.Tick(Time.deltaTime);
            Day3AnWander?.Tick(Time.deltaTime);

            if (GamerKid != null)
            {
                GamerKid.Tick();
                _gamerKidActor.SetInteractable(_gamerKidInteractable && GamerKid.IntroDone);
            }

            Investigate.Tick(Time.deltaTime);
            DayEnd?.Tick(Time.deltaTime);
            SeatedClock?.Tick(Time.deltaTime);
            if (_remarks != null && _player != null)
            {
                int carIndex = 0;
                if (_train != null)
                {
                    float x = _player.transform.position.x;
                    foreach (Carriage car in _train.Carriages)
                    {
                        if (car == null || x < car.InnerLeft || x > car.InnerRight) continue;
                        carIndex = car.CarIndex;
                        break;
                    }
                }
                _remarks.Tick(Time.deltaTime, _player.Pose == PlayerPose.Standing,
                    _player.Pose == PlayerPose.Sitting, carIndex);
            }
        }

        /// <summary>DL-571: the player is seated and in free play (no dialogue, Investigate, mini game, system window or day change).</summary>
        /// <summary>DL-581: time on the train counts (seated or standing, also during a dialogue or Investigate), not while the day changes or ends.</summary>
        private bool OnTheTrain() => !IsChangingDay && (DayEnd == null || DayEnd.State == DayEndState.Travelling) && !SeatRequestRunning();

        /// <summary>DL-581: a seat request is under way (from the requester's entrance until they leave or sit): the station clock stands still.</summary>
        private bool SeatRequestRunning()
        {
            foreach (string id in SeatRequestEvents)
            {
                if (Director.IsRegistered(id) && Director.GetState(id) == EventRunState.Running)
                {
                    return true;
                }
            }

            return false;
        }

        private static readonly string[] SeatRequestEvents =
        {
            EventIds.BaoSeatRequest, EventIds.QuanSeatRequest, EventIds.GirlSeatChange, EventIds.WorkerSeatRequest,
            EventIds.HanhSeatRequest, EventIds.NguyenSeatRequest, EventIds.LanSeatRequest,
            EventIds.GiaHuySeatRequest, EventIds.XuanSeatRequest,
        };

        /// <summary>DL-581: "after Báo is dealt with, start counting": the end of a seat request restarts the station clock.</summary>
        private void RestartClockAfterSeatRequest(string eventId, EventRunState previous, EventRunState next)
        {
            if (next == EventRunState.Done && System.Array.IndexOf(SeatRequestEvents, eventId) >= 0)
            {
                SeatedClock?.Restart();
                _remarks?.SeatResolved(eventId, Director.OutcomeOf(eventId));
            }
        }

        private bool SeatedFreePlay() =>
            _seatSystem.Registry.TryGetPlayerSeat(out _) && !IsChangingDay && !Investigate.IsActive
            && (DayEnd == null || DayEnd.State == DayEndState.Travelling)
            && _gameStateHost.GameState.CurrentMode == GameMode.Gameplay && !_gameStateHost.GameState.InputLock.IsLocked;

        private void OnDisable()
        {
            if (!_built)
            {
                return;
            }

            if (_player != null)
            {
                _player.StandInputBlocked = null;
                _player.SitConfirmation = null;
                _player.PointerSitConfirmation = null;
            }

            _remarks?.Dispose();
            SeatChange?.Dispose();
            ReleaseTransitionLock();
            ClockMinigame?.Dispose();
            _thuShipper?.Dispose();
            HanhSpill?.Dispose();
            CatChase?.Dispose();
            GamerKid?.Dispose();
            OpeningSystem?.Dispose();
            if (_systemWindow != null)
            {
                _systemWindow.StepStarted -= OnSystemWindowStep;
            }

            InvestigateUnlock?.Dispose();
            InvestigateGuide?.Dispose();
            NoMoreSeatRequests?.Dispose();
            Day3Notebook?.Dispose();
            Greeting?.Dispose();
            ClockReward?.Dispose();
            DayEnd?.Dispose();
            SeatedClock?.Dispose();
            if (Director != null)
            {
                Director.EventStateChanged -= RestartClockAfterSeatRequest;
            }
            if (LateBoarding != null)
            {
                LateBoarding.Boarded -= SpawnCrowd;
                LateBoarding.Dispose();
            }

            CloseSkipDayPrompt();
            if (SkipDayButton != null)
            {
                SkipDayButton.Clicked -= OnSkipDayClicked;
            }

            DaySummaryWindow?.Dispose();
            KhangScam?.Dispose();
            foreach (Day2SeatRequestFlow request in _day2Requests)
            {
                request.Dispose();
            }

            _day2Requests.Clear();
            foreach (Day2SeatRequestFlow request in _day3Requests)
            {
                request.Dispose();
            }

            _day3Requests.Clear();
            Day3Thief?.Dispose();
            KhanhProposal?.Dispose();
            DungFindsFamily?.Dispose();
            PhotoMinigame?.Dispose();
            Investigate.Exit();
            _npcHandler?.Dispose();
            _propHandler?.Dispose();
            WorkerEvent?.Dispose();
            if (GirlSeatChange != null)
            {
                GirlSeatChange.CarriageFilled -= SpawnCrowd;
            }

            GirlSeatChange?.Dispose();
            QuanEvent?.Dispose();
            BaoEvent?.Dispose();
            Journey.StationArrived -= Director.NotifyStationArrived;
            TalkTime.Dispose();
            Day3Rules.Dispose();
            Runner.Dispose();
            Director.Dispose();
            _built = false;
        }

        /// <summary>X of the hand strap (TRN_HandStrap* sprite) nearest to <paramref name="x"/>; <paramref name="x"/> when the scene has none.</summary>
        private static float NearestHandStrapX(float x)
        {
            float best = x;
            float bestDistance = float.PositiveInfinity;
            foreach (SpriteRenderer strap in FindObjectsByType<SpriteRenderer>(FindObjectsInactive.Exclude))
            {
                if (strap.sprite == null || !strap.sprite.name.StartsWith("TRN_HandStrap", System.StringComparison.Ordinal)
                    || Mathf.Abs(strap.transform.lossyScale.y - 1f) > 0.01f) // near row only (the far row is drawn smaller)
                {
                    continue;
                }

                float distance = Mathf.Abs(strap.bounds.center.x - x);
                if (distance < bestDistance)
                {
                    bestDistance = distance;
                    best = strap.bounds.center.x;
                }
            }

            return best;
        }

        private float? NearestDoorX(SeatId seat) => NearestAnchorX(seat, CarriageAnchorKind.Door);

        private float? FarthestDoorX(SeatId seat) => NearestAnchorX(seat, CarriageAnchorKind.Door, farthest: true);

        /// <summary>
        /// Where Nhi and Quân talk (user 2026-12-13, PROPOSED): one fixed open floor spot of Nhi's carriage, <see cref="TalkSpotLocalX"/>
        /// from its left end. Quân also waits there after a refusal (<see cref="QuanEventFlow.TalkStandX"/>), so he walks to one place
        /// only. Null (no train / seat) = the flows' old positions.
        /// </summary>
        private float? NhiTalkSpotX(SeatId seat)
        {
            if (_train == null || !_seatSystem.TryGetSeat(seat, out Seat component))
            {
                return null;
            }

            foreach (Carriage carriage in _train.Carriages)
            {
                if (carriage != null && carriage.CarIndex == component.CarIndex)
                {
                    return carriage.transform.position.x + TalkSpotLocalX;
                }
            }

            return null;
        }

        /// <summary>Quân's place at the talk spot of the player's start seat's carriage (Nhi sits in the same car).</summary>
        private float? QuanTalkStandX(SeatId originalSeat)
        {
            float? spot = originalSeat.IsValid ? NhiTalkSpotX(originalSeat) : null;
            return spot.HasValue ? GirlSeatChangeFlow.QuanXAtTalkSpot(spot.Value, _tuning.Events) : (float?)null;
        }

        /// <summary>Doors count as open for boarding from this openness (0 = shut, 1 = open).</summary>
        public const float BoardingDoorOpenness = 0.6f;

        private CarriageDoors[] _doors;
        private OutsideViewScroller _scroller;

        /// <summary>
        /// Boarding gate (user 2026-12-13: Quân and the worker walked in before the doors opened): false while the train brakes for a
        /// station or stands there with the doors not yet open; true once the doors are open, and while the train runs (no stop under
        /// way: the event keeps its old timing). Scenes without doors or outside view: always true.
        /// </summary>
        public bool DoorsReadyForBoarding()
        {
            if (_scroller == null)
            {
                _scroller = FindAnyObjectByType<OutsideViewScroller>();
                _doors = FindObjectsByType<CarriageDoors>(FindObjectsInactive.Exclude);
                if (_scroller != null)
                {
                    // User 2026-12-13: the train waits at the station, doors open, while the opening scene plays, so Báo can board.
                    _scroller.HoldAtStation = () => OpeningSystem != null && OpeningSystem.IsPlaying;
                }
            }

            if (_scroller == null || _doors == null || _doors.Length == 0)
            {
                return true;
            }

            OutsideViewScroller.Phase phase = _scroller.CurrentPhase;
            if (phase == OutsideViewScroller.Phase.Braking)
            {
                return false;
            }

            if (phase != OutsideViewScroller.Phase.Stopped)
            {
                return true;
            }

            foreach (CarriageDoors doors in _doors)
            {
                if (doors != null && doors.Openness >= BoardingDoorOpenness)
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>While Nhi and Quân stand at their talk spot they face each other (user 2026-12-13).</summary>
        private void UpdatePairFacing()
        {
            bool talking = GirlSeatChange != null && GirlSeatChange.IsPairTalking && _girlWalk != null && _quanActor != null;
            if (talking)
            {
                float girlX = _girlWalk.transform.position.x;
                float quanX = _quanActor.transform.position.x;
                _girlWalk.FaceTowardX = quanX;
                if (_quanWalk != null)
                {
                    _quanWalk.FaceTowardX = girlX;
                }
            }
            else if (_pairFacing)
            {
                // They keep facing each other; the override only stops.
                if (_girlWalk != null) { _girlWalk.FaceTowardX = null; }
                if (_quanWalk != null) { _quanWalk.FaceTowardX = null; }
            }

            _pairFacing = talking;
        }

        private float HuyEntranceFromRight(float frameX)
        {
            Camera view = Camera.main;
            float halfWidth = view != null ? view.orthographicSize * view.aspect : 7f;
            float rightEdge = view != null ? Mathf.Max(frameX, view.transform.position.x) + halfWidth : frameX + halfWidth;
            return rightEdge + 1.25f;
        }

        private float StageWalletStruggle(float baoX)
        {
            float playerX = _player.transform.position.x;
            float side = playerX < baoX ? -1f : 1f;
            if (_player.Pose == PlayerPose.Standing)
            {
                _player.WalkToX(playerX + side * 0.45f);
            }

            return baoX + side * Mathf.Clamp(Mathf.Abs(playerX - baoX) - 0.5f, 0f, 0.65f);
        }

        private void FaceDay3CustodyGroup()
        {
            NpcActor chuong = FindActor(Day3ThiefFlow.Chuong);
            NpcActor bao = FindActor(Day3ThiefFlow.Bao);
            NpcActor huy = FindActor(Day3ThiefFlow.Huy);
            NpcWalkAnimator guard = chuong != null ? chuong.GetComponent<NpcWalkAnimator>() : null;
            NpcWalkAnimator suspectBao = bao != null ? bao.GetComponent<NpcWalkAnimator>() : null;
            NpcWalkAnimator suspectHuy = huy != null ? huy.GetComponent<NpcWalkAnimator>() : null;
            if (guard != null && bao != null) guard.FaceTowardX = bao.transform.position.x;
            if (suspectBao != null && chuong != null) suspectBao.FaceTowardX = chuong.transform.position.x;
            if (suspectHuy != null && chuong != null) suspectHuy.FaceTowardX = chuong.transform.position.x;
        }

        private System.IDisposable FocusDay3Scene(float x, object owner) => _camera != null
            ? _camera.Overrides.Push(Day3SceneView(x), owner) : null;

        private CameraView Day3SceneView(float x)
        {
            float y = _tuning.Camera != null ? _tuning.Camera.ViewCenterY.Value : 0f;
            return new CameraView(new Vector2(x, y));
        }

        private SeatId? HuyGuestSeatInReach()
        {
            float x = _player.transform.position.x;
            var guest = new NpcId(NpcIds.D3HuyGuest);
            bool huyHasTurn = Director.GetState(EventIds.XuanSeatRequest) == EventRunState.Done
                || _day3OpeningPlaySeconds >= HuyAisleOpeningSeconds;
            if (!huyHasTurn || IsChangingDay || Journey.IsAtFinalStation || _train == null
                || !_seatSystem.Registry.TryGetSeatOf(SeatOccupant.ForNpc(guest), out SeatId seat)
                || !_npcs.Mover.TryGetPosition(guest, out Vector2 position) || Mathf.Abs(x - position.x) > 4.5f)
            {
                return null;
            }

            foreach (Carriage car in _train.Carriages)
            {
                if (car != null && car.CarIndex == 2 && x >= car.InnerLeft && x <= car.InnerRight)
                {
                    return seat;
                }
            }

            return null;
        }

        private float? NearestConnectorX(SeatId seat) => NearestAnchorX(seat, CarriageAnchorKind.Connector);

        /// <summary>The car connector nearest to <paramref name="x"/> in any car (Khang's way out, DL-517).</summary>
        private float? NearestConnectorToX(float x) => NearestAnchorToX(x, CarriageAnchorKind.Connector);

        /// <summary>The anchor of that kind nearest to <paramref name="x"/> in any car (Chú Chương's way in and out on day 3).</summary>
        private float? NearestAnchorToX(float x, CarriageAnchorKind kind)
        {
            if (_train == null)
            {
                return null;
            }

            float? best = null;
            foreach (Carriage carriage in _train.Carriages)
            {
                if (carriage == null)
                {
                    continue;
                }

                foreach (CarriageAnchor anchor in carriage.GetAnchors())
                {
                    if (anchor.Kind == kind && (!best.HasValue || Mathf.Abs(anchor.Position.x - x) < Mathf.Abs(best.Value - x)))
                    {
                        best = anchor.Position.x;
                    }
                }
            }

            return best;
        }

        /// <summary>The anchor of that kind in the seat's car that is nearest to the seat (DL-482 (2), (5)).</summary>
        private float? NearestAnchorX(SeatId seat, CarriageAnchorKind kind, bool farthest = false)
        {
            if (_train == null || !_seatSystem.TryGetSeat(seat, out Seat component) || !_seatSystem.Seats.TryGetAnchorPosition(seat, out Vector2 at))
            {
                return null;
            }

            float? best = null;
            foreach (Carriage carriage in _train.Carriages)
            {
                if (carriage == null || carriage.CarIndex != component.CarIndex)
                {
                    continue;
                }

                foreach (CarriageAnchor anchor in carriage.GetAnchors())
                {
                    if (anchor.Kind != kind)
                    {
                        continue;
                    }

                    float distance = Mathf.Abs(anchor.Position.x - at.x);
                    if (!best.HasValue || (farthest ? distance > Mathf.Abs(best.Value - at.x) : distance < Mathf.Abs(best.Value - at.x)))
                    {
                        best = anchor.Position.x;
                    }
                }
            }

            return best;
        }

        /// <summary>Background passengers on the seats freed by the station change (DL-502), not clickable: the crowd sprites in
        /// turn, or (none assigned) plain sprites copied from the girl's look, greyed.</summary>
        private void SpawnCrowd(IReadOnlyList<KeyValuePair<SeatId, SeatOccupant>> seats)
        {
            NpcActor girl = FindActor(GirlSeatChangeFlow.Girl);
            int next = 0;
            foreach (KeyValuePair<SeatId, SeatOccupant> entry in seats)
            {
                if (!_seatSystem.Registry.TryGetAnchorPosition(entry.Key, out Vector2 anchor))
                {
                    continue;
                }

                var passenger = new GameObject(entry.Value.ToString());
                passenger.transform.SetParent(transform, false);
                Sprite art = _crowdSprites.Length > 0 ? _crowdSprites[next++ % _crowdSprites.Length] : null;
                if (art != null && _crowdTemplate != null && girl != null)
                {
                    passenger.transform.position = new Vector3(anchor.x, girl.transform.position.y, girl.transform.position.z);
                    passenger.transform.localScale = girl.transform.lossyScale;
                    SpriteRenderer renderer = passenger.AddComponent<SpriteRenderer>();
                    renderer.sprite = art;
                    renderer.sortingLayerID = _crowdTemplate.sortingLayerID;
                    renderer.sortingOrder = _crowdTemplate.sortingOrder - 1;
                }
                else if (_crowdTemplate != null && girl != null)
                {
                    Vector3 offset = _crowdTemplate.transform.position - girl.transform.position;
                    passenger.transform.position = new Vector3(anchor.x, girl.transform.position.y, girl.transform.position.z) + offset;
                    passenger.transform.localScale = _crowdTemplate.transform.lossyScale;
                    SpriteRenderer renderer = passenger.AddComponent<SpriteRenderer>();
                    renderer.sprite = _crowdTemplate.sprite;
                    renderer.drawMode = _crowdTemplate.drawMode;
                    renderer.size = _crowdTemplate.size;
                    renderer.sortingLayerID = _crowdTemplate.sortingLayerID;
                    renderer.sortingOrder = _crowdTemplate.sortingOrder - 1;
                    renderer.color = new Color(0.55f, 0.55f, 0.6f);
                }

                _crowd.Add(passenger);
            }
        }

        private static NpcActor FindActor(NpcId npc)
        {
            foreach (NpcActor actor in FindObjectsByType<NpcActor>(FindObjectsInactive.Include))
            {
                if (actor.Npc == npc)
                {
                    return actor;
                }
            }

            return null;
        }

        [System.Serializable]
        private struct NpcDialogueEntry
        {
#pragma warning disable 0649 // assigned by Unity serialization
            [SerializeField] private string _npcId;
            [SerializeField] private string _dialogueId;
#pragma warning restore 0649

            public string NpcId => _npcId;

            public string DialogueId => _dialogueId;
        }

        private void Report(IReadOnlyList<DialogueIssue> issues)
        {
            foreach (DialogueIssue issue in issues)
            {
                if (issue.IsError)
                {
                    Debug.LogError("[StorySystemsHost] " + issue, this);
                }
                else
                {
                    Debug.LogWarning("[StorySystemsHost] " + issue, this);
                }
            }
        }
    }
}
