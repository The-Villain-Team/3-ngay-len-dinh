using System.Collections.Generic;
using CongQuaExpress.Core;
using CongQuaExpress.Dialogue;
using CongQuaExpress.Interaction;
using CongQuaExpress.NPC;
using CongQuaExpress.Player;
using CongQuaExpress.Train;
using CongQuaExpress.UI;
using UnityEngine;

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

        private bool _built;
        private NpcDialogueHandler _npcHandler;
        private NpcActor _quanActor;
        private bool _quanInteractable;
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

        /// <summary>Highest day of the game (3 days).</summary>
        public const int LastDay = 3;

        /// <summary>The current in-game day, 1 – <see cref="LastDay"/> (PROPOSED, Phase B B1). Story flags persist across days.</summary>
        public int CurrentDay { get; private set; } = 1;

        /// <summary>Raised after <see cref="CurrentDay"/> changed.</summary>
        public event System.Action<int> DayChanged;

        /// <summary>
        /// The day transition hook (DL-495): a new in-game day restores the daily Investigate budget and moves to the next day (at most
        /// <see cref="LastDay"/>). Day End (P1-41) does not exist yet; until then only the Dev Panel calls this. It changes nothing else.
        /// </summary>
        public void BeginNewDay()
        {
            if (_built)
            {
                InvestigateBudget.StartNewDay();
            }

            SetDay(Mathf.Min(CurrentDay + 1, LastDay));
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
                Day3Rules.Evaluate();
            }

            DayChanged?.Invoke(CurrentDay);
        }

        private int _meritAtDayStart;

        /// <summary>Merit earned since the current day started (D4, DL-513; <c>IMeritLedger</c> unchanged).</summary>
        public int DayMerit => Merit == null ? 0 : Merit.DailyMerit - _meritAtDayStart;

        private void OnMeritChangedForRules(int dailyMerit) => Day3Rules.Evaluate();

        /// <summary>The Day 1 story events (Báo, Quân, the girl, the worker) start only on day 1.</summary>
        private bool IsDayOne() => CurrentDay == 1;

        private void Start()
        {
            // Start, not Awake: the Seat System and the player have finished their own set-up by now.
            StoryState = new StoryState();
            Merit = new MeritLedger(_tuning.Merit);
            _meritAtDayStart = Merit.DailyMerit;
            Day3Rules = new Day3StoryRules(StoryState, () => DayMerit, _tuning.Merit.ThienAnReferralThreshold);
            Merit.DailyMeritChanged += OnMeritChangedForRules;
            Director = new EventDirector(new ConditionEvaluator(StoryState));
            Journey = new TrainJourney();
            Journey.StationArrived += Director.NotifyStationArrived;
            Director.RegisterDeferredCommand(new CommandId(CommandIds.SpendStations), argument => Journey.SpendCommand(argument), false);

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
                PhotoMinigameFlow.RequestDialogue, // the photo request costs no time (user, DL-507)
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
            }

            if (_router != null)
            {
                var map = new Dictionary<NpcId, DialogueId>();
                foreach (NpcDialogueEntry entry in _npcDialogues)
                {
                    if (!string.IsNullOrWhiteSpace(entry.NpcId) && !string.IsNullOrWhiteSpace(entry.DialogueId))
                    {
                        map[new NpcId(entry.NpcId)] = new DialogueId(entry.DialogueId);
                    }
                }

                _npcHandler = new NpcDialogueHandler(_router.Router, Runner, map, Investigate);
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
                    _gameStateHost.GameState, _tuning.Events, Journey, originalSeat, NearestDoorX, quan.transform.position.y);
            }

            NpcActor girl = FindActor(GirlSeatChangeFlow.Girl);
            if (girl != null)
            {
                GirlSeatChange = new GirlSeatChangeFlow(Director, Runner, _seatSystem.Registry, _npcs.Mover, Investigate, _thoughtView,
                    _gameStateHost.GameState, _tuning.Events, Journey, girl.transform.position.y, _camera.Overrides,
                    _tuning.Camera != null ? _tuning.Camera.ViewCenterY.Value : 0f, _player.RequestStandUp);
                _crowdTemplate = girl.GetComponentInChildren<SpriteRenderer>(true);
                GirlSeatChange.CarriageFilled += SpawnCrowd;
                if (_npcHandler != null)
                {
                    _npcHandler.Intercept = GirlSeatChange.TryListen;
                }

                _quanActor = FindActor(QuanEventFlow.Quan);
                _quanInteractable = _quanActor != null && _quanActor.IsInteractable;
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
                    view = PhotoMinigameView.Create(canvas != null ? canvas.rootCanvas.transform : _dialogueView.transform.parent);
                }

                if (view != null)
                {
                    PhotoMinigame = new PhotoMinigameFlow(Director, Runner, StoryState, _gameStateHost.GameState, view);
                }
            }

            if (_confirmPrompt != null)
            {
                SeatChange = new SeatChangeConfirmation(StoryState, _gameStateHost.GameState, _seatSystem.Seats, Journey, _player.TrySit,
                    _confirmPrompt, _tuning.Events);
                _player.SitConfirmation = SeatChange.Intercept;
            }

            if (BaoEvent != null) { BaoEvent.StartAllowed = IsDayOne; }
            if (QuanEvent != null) { QuanEvent.StartAllowed = IsDayOne; }
            if (GirlSeatChange != null) { GirlSeatChange.StartAllowed = IsDayOne; }
            if (WorkerEvent != null) { WorkerEvent.StartAllowed = IsDayOne; }

            _built = true;
        }

        private void Update()
        {
            if (!_built)
            {
                return;
            }

            Director.Tick();
            BaoEvent?.Tick(Time.deltaTime);
            QuanEvent?.Tick(Time.deltaTime);
            GirlSeatChange?.Tick(Time.deltaTime);
            if (_quanActor != null && GirlSeatChange != null)
            {
                _quanActor.SetInteractable(_quanInteractable || GirlSeatChange.IsAwaitingPlayer);
            }

            WorkerEvent?.Tick(Time.deltaTime);
            Investigate.Tick(Time.deltaTime);
        }

        private void OnDisable()
        {
            if (!_built)
            {
                return;
            }

            if (_player != null && SeatChange != null)
            {
                _player.SitConfirmation = null;
            }

            SeatChange?.Dispose();
            PhotoMinigame?.Dispose();
            Investigate.Exit();
            _npcHandler?.Dispose();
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
            Merit.DailyMeritChanged -= OnMeritChangedForRules;
            Day3Rules.Dispose();
            Runner.Dispose();
            Director.Dispose();
            _built = false;
        }

        private float? NearestDoorX(SeatId seat) => NearestAnchorX(seat, CarriageAnchorKind.Door);

        private float? NearestConnectorX(SeatId seat) => NearestAnchorX(seat, CarriageAnchorKind.Connector);

        /// <summary>The anchor of that kind in the seat's car that is nearest to the seat (DL-482 (2), (5)).</summary>
        private float? NearestAnchorX(SeatId seat, CarriageAnchorKind kind)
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
                    if (anchor.Kind == kind && (!best.HasValue || Mathf.Abs(anchor.Position.x - at.x) < Mathf.Abs(best.Value - at.x)))
                    {
                        best = anchor.Position.x;
                    }
                }
            }

            return best;
        }

        /// <summary>Background passengers on the seats freed by the station change (DL-502): plain sprites copied from the girl's look,
        /// greyed, not clickable.</summary>
        private void SpawnCrowd(IReadOnlyList<KeyValuePair<SeatId, SeatOccupant>> seats)
        {
            NpcActor girl = FindActor(GirlSeatChangeFlow.Girl);
            foreach (KeyValuePair<SeatId, SeatOccupant> entry in seats)
            {
                if (!_seatSystem.Registry.TryGetAnchorPosition(entry.Key, out Vector2 anchor))
                {
                    continue;
                }

                var passenger = new GameObject(entry.Value.ToString());
                passenger.transform.SetParent(transform, false);
                if (_crowdTemplate != null && girl != null)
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
