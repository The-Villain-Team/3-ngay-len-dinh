using System;
using CongQuaExpress.Core;
using CongQuaExpress.Dialogue;
using CongQuaExpress.Interaction;
using CongQuaExpress.NPC;
using CongQuaExpress.Player;
using CongQuaExpress.Train;
using UnityEngine;

namespace CongQuaExpress.Systems
{
    /// <summary>What differs between the Day 2 and Day 3 seat requesters (DL-517, DL-528). See <see cref="Day2SeatRequestFlow"/>.</summary>
    public sealed class SeatRequestSpec
    {
        public SeatRequestSpec(string eventId, string npcId, string introDialogue, string requestDialogue, string giveCommand,
            string leaveCommand, StoryFlagId? givenFlag, MeritAwardId? givenAward, int triggerStation, string previousEventId,
            bool leaveIsRefusal, string label, string companionNpc = null, float seatedFallbackSeconds = 0f,
            string afterSeatDialogue = null, Vector2? companionLapOffset = null, float? playerStepAsideOffsetX = null,
            string exposedLeaveCommand = null, float? standAfterRefusalInsideX = null)
        {
            StandAfterRefusalInsideX = standAfterRefusalInsideX;
            ExposedLeaveCommand = string.IsNullOrEmpty(exposedLeaveCommand) ? null : exposedLeaveCommand;
            PlayerStepAsideOffsetX = playerStepAsideOffsetX;
            SeatedFallbackSeconds = Mathf.Max(0f, seatedFallbackSeconds);
            AfterSeatDialogue = string.IsNullOrEmpty(afterSeatDialogue) ? (DialogueId?)null : new DialogueId(afterSeatDialogue);
            CompanionLapOffset = companionLapOffset;
            EventId = eventId;
            Npc = new NpcId(npcId);
            IntroDialogue = string.IsNullOrEmpty(introDialogue) ? (DialogueId?)null : new DialogueId(introDialogue);
            RequestDialogue = new DialogueId(requestDialogue);
            GiveCommand = giveCommand;
            LeaveCommand = leaveCommand;
            GivenFlag = givenFlag;
            GivenAward = givenAward;
            TriggerStation = triggerStation;
            PreviousEventId = previousEventId;
            LeaveIsRefusal = leaveIsRefusal;
            Label = label;
            Companion = string.IsNullOrEmpty(companionNpc) ? (NpcId?)null : new NpcId(companionNpc);
        }

        public string EventId { get; }
        public NpcId Npc { get; }
        public DialogueId? IntroDialogue { get; }
        public DialogueId RequestDialogue { get; }

        /// <summary>Null: this NPC never takes the seat.</summary>
        public string GiveCommand { get; }

        public string LeaveCommand { get; }

        /// <summary>
        /// Optional: a command that sends the requester away because the player exposed him (outcome "exposed", no station cost, unlike a
        /// refusal). Nguyên (user 2026-12-13, DAY2_PLAN §3.3). Null = none.
        /// </summary>
        public string ExposedLeaveCommand { get; }

        /// <summary>
        /// Null = a refused requester leaves the car. Otherwise she stays standing in the car (Cô Hạnh, DAY2_PLAN §3.2 / DL-609: "cô ra
        /// đứng", out of view, then her bag spills): at <see cref="Day2SeatRequestFlow.RefusalStandX"/> when the host gives a spot, else
        /// this far inside the car from the nearest connector.
        /// </summary>
        public float? StandAfterRefusalInsideX { get; }

        /// <summary>Cô Hạnh stands this far inside the car from the connector after a refusal (PROPOSED).</summary>
        public const float HanhStandInsideX = 2.2f;
        public StoryFlagId? GivenFlag { get; }
        public MeritAwardId? GivenAward { get; }

        /// <summary>Station index whose arrival triggers the request; −1 = after <see cref="PreviousEventId"/> is Done.</summary>
        public int TriggerStation { get; }

        public string PreviousEventId { get; }

        /// <summary>True: leaving means the player refused (costs the same station time as Báo's refusal).</summary>
        public bool LeaveIsRefusal { get; }

        /// <summary>Name used in logs and journey reasons.</summary>
        public string Label { get; }

        /// <summary>
        /// Optional NPC who walks in and out with the requester and stays standing beside the seat (DL-528: Bé Bi with Chị Xuân;
        /// Bi asks, her mother takes the seat). Null = none.
        /// </summary>
        public NpcId? Companion { get; }

        /// <summary>The companion approaches and delivers the introduction before the requester enters.</summary>
        public bool CompanionLeads => Companion.HasValue && IntroDialogue.HasValue;

        /// <summary>
        /// 0 = off. Otherwise a chained request also comes after this many seconds of the player waiting seated in a full car, even if no
        /// station passed (like the worker, DL-526: time passes only on player actions, so a player who just sits would wait forever).
        /// Day 3 Chị Xuân (user 2026-12-07: "ngồi đợi mãi mà vẫn không thấy").
        /// </summary>
        public float SeatedFallbackSeconds { get; }

        /// <summary>
        /// Seconds of seated waiting after which the day 3 second requester comes without a station passing (user 2026-12-07: 10 s, for
        /// Chị Xuân; Gia Huy since DL-623 made him the second requester).
        /// </summary>
        public const float Day3XuanSeatedFallbackSeconds = 10f;

        /// <summary>
        /// The dialogue that starts once the NPC sits. Null = the seat transfer ends the scene.
        /// </summary>
        public DialogueId? AfterSeatDialogue { get; }

        /// <summary>
        /// Where the companion sits once the requester has the seat: offset from the seat anchor (feet on the floor line). Null = the
        /// companion stays standing beside the seat. Chị Xuân: Bé Bi on her lap (user 2026-12-07).
        /// </summary>
        public Vector2? CompanionLapOffset { get; }

        /// <summary>
        /// Once the player has stood up from the given seat, they walk this far from the seat anchor so they do not hide the NPC who
        /// sits there (user 2026-12-07, Chị Xuân and Bé Bi). Null = the player stays where they stood up.
        /// </summary>
        public float? PlayerStepAsideOffsetX { get; }

        /// <summary>Chị Xuân: the player steps this far to the right of the seat (PROPOSED).</summary>
        public const float Day3XuanStepAsideOffsetX = 1.4f;

        /// <summary>Bé Bi on Chị Xuân's lap, from the seat anchor (the seated sprite already includes the foot clearance).</summary>
        public static readonly Vector2 Day3BiLapOffset = new Vector2(0.16f, 0.3f);

        /// <summary>The Day 2 requesters in order: Cô Hạnh opens the day, then Nguyên, then Cô Lan (Chú Bảy removed, user 2026-12-13, DL-603).</summary>
        public static SeatRequestSpec[] Day2() => new[]
        {
            new SeatRequestSpec(EventIds.HanhSeatRequest, NpcIds.CoHanh, null, "D2_HANH_REQUEST", CommandIds.HanhGiveSeat,
                CommandIds.HanhLeave, StoryFlags.HanhSeatGiven, MeritAwards.HanhSeatGiven, EventIds.BaoTriggerStation, null, true, "Cô Hạnh",
                standAfterRefusalInsideX: HanhStandInsideX),
            new SeatRequestSpec(EventIds.NguyenSeatRequest, NpcIds.Nguyen, null, "D2_NGUYEN_REQUEST", CommandIds.NguyenGiveSeat,
                CommandIds.NguyenLeave, StoryFlags.NguyenSeatGiven, MeritAwards.NguyenSeatGiven, -1, EventIds.HanhSeatRequest, true, "Nguyên",
                afterSeatDialogue: "D2_NGUYEN_REQUEST", exposedLeaveCommand: CommandIds.NguyenExposedLeave), // seated: he collects from the row (−1)
            new SeatRequestSpec(EventIds.LanSeatRequest, NpcIds.CoLan, "D2_LAN_INTRO", "D2_LAN_REQUEST", CommandIds.LanGiveSeat,
                CommandIds.LanLeave, StoryFlags.LanSeatGiven, MeritAwards.LanSeatGiven, -1, EventIds.NguyenSeatRequest, true, "Cô Lan"),
        };

        /// <summary>
        /// Day 3 (DL-528, user 2026-12-05: "như Ngày 2"). Order changed by the user 2026-12-13 (DL-623): Chị Xuân with Bé Bi opens the day
        /// at station index 1, so the family story can always be found; Gia Huy follows at a later station (and comes after
        /// <see cref="Day3XuanSeatedFallbackSeconds"/> of seated waiting, the fallback Chị Xuân had as the second requester). Xuân and Bi continue with a shared
        /// conversation once they are seated. Merit for Xuân's seat comes with the transfer; Huy's seat gives none (PROPOSED).
        /// </summary>
        public static SeatRequestSpec[] Day3() => new[]
        {
            new SeatRequestSpec(EventIds.XuanSeatRequest, NpcIds.ChiXuan, "D3_BE_BI_INTRO", "D3_CHI_XUAN", CommandIds.XuanGiveSeat, CommandIds.XuanLeave,
                StoryFlags.XuanSeatGiven, MeritAwards.XuanSeatGiven, EventIds.BaoTriggerStation, null, true, "Chị Xuân", NpcIds.BeBi,
                afterSeatDialogue: "D3_CHI_XUAN", companionLapOffset: Day3BiLapOffset, playerStepAsideOffsetX: Day3XuanStepAsideOffsetX),
            new SeatRequestSpec(EventIds.GiaHuySeatRequest, NpcIds.GiaHuy, null, "D3_GIA_HUY", CommandIds.HuyGiveSeat, CommandIds.HuyLeave,
                StoryFlags.HuySeatGiven, null, -1, EventIds.XuanSeatRequest, true, "Gia Huy", seatedFallbackSeconds: Day3XuanSeatedFallbackSeconds),
        };
    }

    /// <summary>
    /// One Day 2 seat request (DL-517; user 2026-11-28: every ordinary day opens with a seat request, and later requesters come only
    /// while the player has a seat). Same pattern and safety rules as <see cref="WorkerEventFlow"/> (DL-501, DL-503, DL-505); one
    /// instance per requester, chained by <see cref="SeatRequestSpec.PreviousEventId"/>.
    /// <list type="number">
    /// <item><b>Trigger:</b> the first (Cô Hạnh) at station index 1 like Báo; each next one at a later station than the one where the
    /// previous request ended, never at the final station. Always: day 2, the player seated in a full car (DL-505), Gameplay, no lock,
    /// no dialogue, Investigate closed.</item>
    /// <item>Enters at the nearest door, walks to the player's seat, intro dialogue, then the request dialogue (choices in data).</item>
    /// <item><b>Give command:</b> seat transfer; only after it is Accepted: the "given" flag and Merit. No station time.</item>
    /// <item><b>Leave command:</b> walks to the car connector and leaves (flags / Merit of a refusal come from the dialogue data); a
    /// refusal then costs the same station time as Báo's refusal.</item>
    /// </list>
    /// </summary>
    public sealed class Day2SeatRequestFlow : IDisposable
    {
        private readonly SeatRequestSpec _spec;
        private readonly EventDirector _director;
        private readonly IDialogueRunner _runner;
        private readonly IStoryState _story;
        private readonly IMeritLedger _merit;
        private readonly SeatRegistry _seats;
        private readonly IPlayer _player;
        private readonly INpcMover _mover;
        private readonly IInvestigateSession _investigate;
        private readonly IGameState _gameState;
        private readonly EventConfig _config;
        private readonly TrainJourney _journey;
        private readonly Func<SeatId, float?> _nearestDoorX;
        private readonly Func<SeatId, float?> _nearestConnectorX;
        private readonly float _floorY;
        private readonly NpcSeatTransfer _transfer;
        private readonly SeatRequestGap _gap;

        private SeatId _seat;
        private Vector2 _anchor;
        private GameModeHandle _cutscene;
        private DialogueId? _nextDialogue;
        private DialogueId? _ourDialogue;
        private float _timer;
        private int? _boardFromStation;
        private float _seatedWait;
        private bool _steppedAside;
        private bool _staysStanding;
        private float _standX;
        private bool _companionApproaching;
        private float _entryX;
        private bool _walkingHuy;
        internal static readonly DialogueId HuyWalkingDialogue = new DialogueId("D3_GIA_HUY_WALKING");
        private DialogueId RequestDialogue => _walkingHuy ? HuyWalkingDialogue : _spec.RequestDialogue;

        public Day2SeatRequestFlow(SeatRequestSpec spec, EventDirector director, IDialogueRunner runner, IStoryState story, IMeritLedger merit,
            SeatRegistry seats, IPlayer player, INpcMover mover, IInvestigateSession investigate, IGameState gameState, EventConfig config,
            TrainJourney journey, Func<SeatId, float?> nearestDoorX, Func<SeatId, float?> nearestConnectorX, float floorY)
        {
            _spec = spec ?? throw new ArgumentNullException(nameof(spec));
            _director = director ?? throw new ArgumentNullException(nameof(director));
            _runner = runner ?? throw new ArgumentNullException(nameof(runner));
            _story = story ?? throw new ArgumentNullException(nameof(story));
            _merit = merit ?? throw new ArgumentNullException(nameof(merit));
            _seats = seats ?? throw new ArgumentNullException(nameof(seats));
            _player = player ?? throw new ArgumentNullException(nameof(player));
            _mover = mover ?? throw new ArgumentNullException(nameof(mover));
            _investigate = investigate ?? throw new ArgumentNullException(nameof(investigate));
            _gameState = gameState ?? throw new ArgumentNullException(nameof(gameState));
            _config = config;
            _journey = journey;
            _nearestDoorX = nearestDoorX ?? (_ => null);
            _nearestConnectorX = nearestConnectorX ?? (_ => null);
            _floorY = floorY;
            _transfer = new NpcSeatTransfer(seats, player, mover, spec.Npc, floorY,
                () => _config != null ? _config.StandUpTimeoutSeconds.Value : 5f, ArrivalTimeout);

            // DL-581: after the previous requester's event this one comes with a new station (none for the day's first).
            _gap = new SeatRequestGap(director, journey,
                string.IsNullOrEmpty(spec.PreviousEventId) ? System.Array.Empty<string>() : new[] { spec.PreviousEventId });

            if (spec.TriggerStation >= 0)
            {
                _director.Register(new EventDefinition(spec.EventId, Begin, spec.TriggerStation, canStart: CanStart));
            }
            else
            {
                _director.Register(new EventDefinition(spec.EventId, Begin, canStart: CanStart));
                _director.Trigger(spec.EventId);
            }

            if (!string.IsNullOrEmpty(spec.GiveCommand))
            {
                _director.RegisterDeferredCommand(new CommandId(spec.GiveCommand), _ => GiveSeat(), true);
            }

            _director.RegisterDeferredCommand(new CommandId(spec.LeaveCommand), _ => StartLeave(spec.LeaveIsRefusal ? "refused" : "left"), true);
            if (spec.ExposedLeaveCommand != null)
            {
                _director.RegisterDeferredCommand(new CommandId(spec.ExposedLeaveCommand), _ =>
                {
                    if (!_story.Get(StoryFlags.NguyenExposed) && _story.Set(StoryFlags.NguyenExposed, true))
                    {
                        _merit.Award(MeritAwards.NguyenExposed);
                    }

                    StartLeave("exposed");
                }, true);
            }


            _runner.DialogueEnded += OnDialogueEnded;
            _mover.Arrived += OnArrived;
            _investigate.Started += OnInvestigateStarted;
            _investigate.Exited += OnInvestigateExited;
            _transfer.Finished += OnTransferFinished;
        }

        public SeatRequestSpec Spec => _spec;

        public WorkerEventStep Step { get; private set; } = WorkerEventStep.Waiting;

        /// <summary>"refused", "left", "exposed", "seat given", "failed: …", "aborted: …"; empty while it runs.</summary>
        public string Outcome { get; private set; } = string.Empty;

        /// <summary>True once a refused requester with <see cref="SeatRequestSpec.StandAfterRefusalInsideX"/> stands in the car.</summary>
        public bool StandsAfterRefusal => _staysStanding && Step == WorkerEventStep.Done;

        public EventRunState State => _director.GetState(_spec.EventId);

        /// <summary>
        /// Set by the host: makes the standing player walk to the given x (<see cref="SeatRequestSpec.PlayerStepAsideOffsetX"/>).
        /// Null = no step aside.
        /// </summary>
        public Action<float> StepPlayerAside { get; set; }

        /// <summary>
        /// Set by the host: where a refused requester with <see cref="SeatRequestSpec.StandAfterRefusalInsideX"/> stands (from the player's
        /// seat). Null or a null result = the connector fallback.
        /// </summary>
        public Func<SeatId, float?> RefusalStandX { get; set; }

        /// <summary>Extra start condition set by the host (day 2 only). Null = always allowed.</summary>
        public Func<bool> StartAllowed { get; set; }

        // Supplies the seated passenger only when the standing player can see the encounter.
        public Func<SeatId?> HuyWalkingSeat { get; set; }
        public Func<float, IDisposable> HuyFocus { get; set; }
        public Func<float, float> HuyEntranceX { get; set; }
        public float? HuyWaitingX { get; set; }
        private IDisposable _huyCamera;
        public Func<float, float> HuyGuestStandX { get; set; }

        public void Tick(float deltaTime)
        {
            if (!_boardFromStation.HasValue && _spec.TriggerStation < 0 && Done(_spec.PreviousEventId))
            {
                _boardFromStation = (_journey != null ? _journey.CurrentStationIndex : 0) + 1;
            }

            _gap.Tick(deltaTime);
            TickSeatedFallback(deltaTime);

            if (Step == WorkerEventStep.Transfer && !_steppedAside && _spec.PlayerStepAsideOffsetX.HasValue && !_player.CurrentSeat.HasValue)
            {
                _steppedAside = true;
                StepPlayerAside?.Invoke(_anchor.x + _spec.PlayerStepAsideOffsetX.Value);
            }

            // A queued re-open is stale once the request moved on (seat transfer, leaving, done): never ask again.
            if (_nextDialogue.HasValue && Step != WorkerEventStep.Intro && Step != WorkerEventStep.Request && Outcome != "seat given")
            {
                _nextDialogue = null;
            }

            if (_nextDialogue.HasValue && !_runner.IsRunning && !_investigate.IsActive)
            {
                DialogueId dialogue = _nextDialogue.Value;
                _nextDialogue = null;
                StartDialogue(dialogue);
            }

            // A choice whose command did not lead anywhere (e.g. Investigate could not open): the choices start again.
            if (Step == WorkerEventStep.AfterChoice && !_runner.IsRunning && !_investigate.IsActive && !_nextDialogue.HasValue
                && _director.PendingRequestCount == 0 && _director.ReadyRequestCount == 0)
            {
                Step = WorkerEventStep.Request;
                _nextDialogue = RequestDialogue;
            }

            _transfer.Tick(deltaTime);
            if (_timer <= 0f || !(deltaTime > 0f))
            {
                return;
            }

            _timer -= deltaTime;
            if (_timer > 0f)
            {
                return;
            }

            _timer = 0f;
            OnTimeout();
        }

        public void Dispose()
        {
            _runner.DialogueEnded -= OnDialogueEnded;
            _mover.Arrived -= OnArrived;
            _investigate.Started -= OnInvestigateStarted;
            _investigate.Exited -= OnInvestigateExited;
            _transfer.Finished -= OnTransferFinished;
            _transfer.Dispose();
            _gap.Dispose();
            ReleaseOwnHandles();
        }

        /// <summary>Sideways distance between the requester's stop point and the companion's (DL-528, PROPOSED).</summary>
        public const float CompanionOffsetX = 0.9f;

        /// <summary>How far behind the leading companion the requester waits during the intro (user 2026-12-18, PROPOSED).</summary>
        public const float RequesterWaitGapX = 1.1f;

        private bool _requesterWalkedIn;

        public string Describe() =>
            $"{_spec.Label} ({_spec.EventId}): {State}, step {Step}{(Outcome.Length > 0 ? ", outcome " + Outcome : string.Empty)}";

        /// <summary>
        /// True while a click on the requester (or the companion) must not open its click dialogue: after a choice until its command ran,
        /// during the seat transfer and while it walks away. Without this, clicking Gia Huy as he leaves after "Hình xăm..." / "Từ chối"
        /// opened his request choices again (user 2026-12-05: a branch that ends the talk does not come back to the choices).
        /// </summary>
        public bool BlocksClickOn(NpcId npc)
        {
            if (!IsOurs(npc))
            {
                return false;
            }

            return (_spec.Npc == Day3ThiefFlow.Huy && Step != WorkerEventStep.Request && Outcome != "seat given")
                   || (_walkingHuy && State == EventRunState.Running)
                   || Step == WorkerEventStep.Approaching || Step == WorkerEventStep.AfterChoice || Step == WorkerEventStep.Transfer
                   || Step == WorkerEventStep.Leaving
                   || (Step == WorkerEventStep.Done && _spec.Companion == npc && _mover.IsMoving(npc) && Outcome != "seat given");
        }

        /// <summary>
        /// True while this request re-opens its own dialogue after Investigate on the requester (or the companion), so the NPC click
        /// handler must not open it a second time (user 2026-12-05: Gia Huy's request came back after the seat was given).
        /// </summary>
        public bool ReopensAfterInvestigate(NpcId npc) => IsOurs(npc) && State == EventRunState.Running;

        private bool IsOurs(NpcId npc) => npc == _spec.Npc || (_spec.Companion.HasValue && npc == _spec.Companion.Value);

        // ---------- Start ----------

        /// <summary>
        /// Boarding gate (user 2026-12-13): the requester enters through a door, so the event starts only while this holds (the host:
        /// not while the train brakes or stands with the doors still shut). Null = always.
        /// </summary>
        public Func<bool> DoorsReady { get; set; }

        private bool CanStart()
        {
            if (StartAllowed?.Invoke() == false)
            {
                return false;
            }

            if (_spec.Npc == Day3ThiefFlow.Huy)
            {
                if (_story.Get(StoryFlags.WalletRecovered) || _story.Get(StoryFlags.WalletTheftReported))
                {
                    return true; // retire the pending request, including its late-boarding notification
                }

                if (_story.Get(StoryFlags.ThievesAccused) || _director.ReadyRequestCount > 0)
                {
                    return false;
                }

                if (!_player.CurrentSeat.HasValue && FreePlay() && HuyWalkingSeat?.Invoke() != null)
                {
                    return true;
                }
            }

            return (DoorsReady?.Invoke() ?? true) && BoardingAllowed() && PlayerSeatedForRequest() && _gap.Passed && FreePlay();
        }

        private bool FreePlay() =>
            _gameState.CurrentMode == GameMode.Gameplay && !_gameState.InputLock.IsLocked && !_runner.IsRunning && !_investigate.IsActive;

        /// <summary>True when a station has been reached since the previous requester's event ended, or there is none (debug / tests).</summary>
        public bool PauseOver => _gap.Passed;

        private bool BoardingAllowed()
        {
            if (_spec.TriggerStation >= 0)
            {
                return true; // the director triggers it on arrival at that station
            }

            return Done(_spec.PreviousEventId) && _boardFromStation.HasValue
                && (_journey == null || (_journey.CurrentStationIndex >= _boardFromStation.Value && !_journey.IsAtFinalStation));
        }

        /// <summary>
        /// <see cref="SeatRequestSpec.SeatedFallbackSeconds"/>: while the request waits only for a later station, seconds in which it could
        /// otherwise start are counted; when they reach the limit, the current station counts as the later one.
        /// </summary>
        private void TickSeatedFallback(float deltaTime)
        {
            if (_spec.SeatedFallbackSeconds <= 0f || !(deltaTime > 0f) || !_boardFromStation.HasValue || _journey == null
                || State != EventRunState.NotRun || _journey.CurrentStationIndex >= _boardFromStation.Value || _journey.IsAtFinalStation)
            {
                return;
            }

            if ((StartAllowed != null && !StartAllowed()) || !PlayerSeatedForRequest() || _gameState.CurrentMode != GameMode.Gameplay
                || _gameState.InputLock.IsLocked || _runner.IsRunning || _investigate.IsActive)
            {
                return;
            }

            _seatedWait += deltaTime;
            if (_seatedWait >= _spec.SeatedFallbackSeconds)
            {
                _boardFromStation = _journey.CurrentStationIndex;
                Debug.Log($"[Day2SeatRequest] {_spec.Label}: the player waited seated {_spec.SeatedFallbackSeconds:0.#} s; comes at this station.");
            }
        }

        private bool PlayerSeatedForRequest() =>
            _player.CurrentSeat.HasValue && _seats.TryGetPlayerSeat(out _)
            && (_spec.CompanionLeads || SeatRequestRule.PlayerCarIsFull(_seats));

        private bool Done(string eventId) =>
            string.IsNullOrEmpty(eventId) || !_director.IsRegistered(eventId) || _director.GetState(eventId) == EventRunState.Done;

        private void Begin()
        {
            if (_spec.Npc == Day3ThiefFlow.Huy)
            {
                if (_story.Get(StoryFlags.WalletRecovered) || _story.Get(StoryFlags.WalletTheftReported))
                {
                    Finish("wallet recovered");
                    return;
                }

                SeatId? walkingSeat = !_player.CurrentSeat.HasValue ? HuyWalkingSeat?.Invoke() : null;
                if (walkingSeat.HasValue && _seats.TryGetAnchorPosition(walkingSeat.Value, out _anchor))
                {
                    _seat = walkingSeat.Value;
                    _walkingHuy = true;
                    _entryX = _nearestDoorX(_seat) ?? _anchor.x - 4f;
                    StartApproach(false);
                    return;
                }
            }

            if (!_seats.TryGetPlayerSeat(out _seat) || !_player.CurrentSeat.HasValue || !_seats.TryGetAnchorPosition(_seat, out _anchor))
            {
                Recover("the player is not seated");
                return;
            }

            _entryX = _nearestDoorX(_seat) ?? _anchor.x;
            StartApproach(_spec.CompanionLeads);
        }

        private void StartApproach(bool companionFirst)
        {
            _cutscene = _gameState.EnterMode(GameMode.Cutscene, this);
            _companionApproaching = companionFirst;
            NpcId approaching = companionFirst ? _spec.Companion.Value : _spec.Npc;
            float stopX = companionFirst ? StopX() + CompanionOffsetX : StopX();
            bool huy = approaching == Day3ThiefFlow.Huy;
            if (huy)
            {
                _huyCamera = HuyFocus?.Invoke(_anchor.x);
            }

            Vector2 position = default;
            bool present = (huy || (!companionFirst && _requesterWalkedIn)) && _mover.TryGetPosition(approaching, out position);
            if (huy && HuyEntranceX != null)
            {
                float entrance = HuyEntranceX(Mathf.Max(_anchor.x, stopX - 1f));
                if (!present || position.x < entrance)
                {
                    present = _mover.Place(approaching, new Vector2(entrance, _floorY));
                }
            }
            else if (!present)
            {
                present = _mover.Place(approaching, new Vector2(_entryX, _floorY));
            }
            if (!present || !_mover.MoveTo(approaching, stopX))
            {
                Recover("the NPC could not be placed");
                return;
            }

            if (!_spec.CompanionLeads && _spec.Companion.HasValue
                && (!_mover.Place(_spec.Companion.Value, new Vector2(_entryX, _floorY))
                    || !_mover.MoveTo(_spec.Companion.Value, stopX + CompanionOffsetX)))
            {
                Debug.LogWarning($"[Day2SeatRequest] {_spec.Label}: the companion {_spec.Companion.Value} could not walk in; the request goes on.");
            }

            // User 2026-12-18 (Chị Xuân came too late after Bé Bi): the requester walks in behind the leading companion and waits a step
            // behind her, so after the intro she only has a short way to the stop point.
            if (companionFirst)
            {
                float side = _entryX >= stopX ? 1f : -1f;
                _requesterWalkedIn = _mover.Place(_spec.Npc, new Vector2(_entryX, _floorY))
                    && _mover.MoveTo(_spec.Npc, stopX + side * RequesterWaitGapX);
            }

            Step = WorkerEventStep.Approaching;
            _timer = huy ? HuyWalkTimeout(stopX) : ArrivalTimeout();
        }

        private void ArrivedAtStop()
        {
            _timer = 0f;
            ReleaseCutscene();
            bool intro = _spec.IntroDialogue.HasValue && (!_spec.CompanionLeads || _companionApproaching);
            Step = intro ? WorkerEventStep.Intro : WorkerEventStep.Request;
            _nextDialogue = intro ? _spec.IntroDialogue.Value : RequestDialogue;
        }

        // ---------- Dialogue ----------

        private void StartDialogue(DialogueId dialogue)
        {
            NpcId speaker = _companionApproaching ? _spec.Companion.Value : _spec.Npc;
            DialogueStartResult result = _runner.StartDialogue(dialogue, new DialogueContext(speaker, DialogueStartSource.EventDirector));
            switch (result)
            {
                case DialogueStartResult.Started:
                    _ourDialogue = dialogue;
                    Step = _spec.IntroDialogue.HasValue && dialogue == _spec.IntroDialogue.Value ? WorkerEventStep.Intro : WorkerEventStep.Request;
                    if (_walkingHuy)
                    {
                        _story.Set(StoryFlags.HuyWalkingIntroSeen, true);
                    }
                    break;
                case DialogueStartResult.RejectedAlreadyRunning:
                    _nextDialogue = dialogue;
                    break;
                default:
                    Recover($"dialogue '{dialogue}' could not start ({result})");
                    break;
            }
        }

        private void OnDialogueEnded(DialogueEndedArgs args)
        {
            if (!_ourDialogue.HasValue || args.Dialogue != _ourDialogue.Value)
            {
                return;
            }

            _ourDialogue = null;
            if (args.Reason == DialogueEndReason.Aborted)
            {
                Recover($"dialogue '{args.Dialogue}' aborted");
                return;
            }

            if (_spec.IntroDialogue.HasValue && args.Dialogue == _spec.IntroDialogue.Value)
            {
                if (_spec.CompanionLeads)
                {
                    StartApproach(false);
                }
                else
                {
                    _nextDialogue = RequestDialogue;
                }
            }
            else
            {
                Step = WorkerEventStep.AfterChoice;
            }
        }

        private void OnInvestigateStarted(NpcId npc)
        {
            if (npc == _spec.Npc && Step == WorkerEventStep.AfterChoice)
            {
                Step = WorkerEventStep.Investigating;
            }
        }

        private void OnInvestigateExited(NpcId npc)
        {
            if (npc == _spec.Npc && Step == WorkerEventStep.Investigating)
            {
                Step = WorkerEventStep.Request;
                _nextDialogue = RequestDialogue;
            }
        }

        // ---------- Give the seat ----------

        private void GiveSeat()
        {
            Step = WorkerEventStep.Transfer;
            if (_walkingHuy)
            {
                GivePassengerSeat();
                return;
            }

            _cutscene = _gameState.EnterMode(GameMode.Cutscene, this);
            if (!_transfer.Begin(_seat, out string failure))
            {
                Recover(failure);
            }
        }

        private void GivePassengerSeat()
        {
            var guest = new NpcId(NpcIds.D3HuyGuest);
            SeatOccupant passenger = SeatOccupant.ForNpc(guest);
            SeatOccupant huy = SeatOccupant.ForNpc(_spec.Npc);
            if (_seats.GetOccupant(_seat) != passenger || !_mover.TryGetPosition(guest, out Vector2 position))
            {
                Recover("the passenger's seat is unavailable");
                return;
            }

            _seats.Release(_seat, passenger);
            if (_seats.PlaceInitial(_seat, huy, false) != SeatRequestResult.Accepted
                || !_mover.Place(_spec.Npc, new Vector2(_anchor.x, _floorY)))
            {
                _seats.Release(_seat, huy);
                _seats.PlaceInitial(_seat, passenger, false);
                Recover("Gia Huy could not take the passenger's seat");
                return;
            }

            float standX = _anchor.x + 1.8f;
            _mover.Place(guest, new Vector2(HuyGuestStandX?.Invoke(standX) ?? standX, position.y));
            OnTransferFinished(true, null);
        }

        public void EndRequestForArrest()
        {
            if (_spec.Npc == Day3ThiefFlow.Huy && State == EventRunState.Running)
            {
                Finish("wallet confrontation");
            }
        }

        private void OnTransferFinished(bool success, string reason)
        {
            ReleaseCutscene();
            if (!success)
            {
                StartLeave("failed: " + reason);
                return;
            }

            if (_spec.GivenFlag.HasValue && !_story.Set(_spec.GivenFlag.Value, true))
            {
                Debug.LogError($"[Day2SeatRequest] {_spec.GivenFlag.Value} could not be set (configuration error); the transfer stays done.");
            }

            if (_spec.GivenAward.HasValue && _merit.Award(_spec.GivenAward.Value) == MeritAwardResult.UnknownAward)
            {
                Debug.LogError($"[Day2SeatRequest] {_spec.GivenAward.Value} is not configured; the transfer stays done.");
            }

            SeatCompanionOnLap();
            Finish("seat given");
            if (_spec.AfterSeatDialogue.HasValue)
            {
                DialogueStartResult result = _runner.StartDialogue(_spec.AfterSeatDialogue.Value, new DialogueContext(_spec.Npc, DialogueStartSource.EventDirector));
                if (result != DialogueStartResult.Started)
                {
                    Debug.LogWarning($"[Day2SeatRequest] {_spec.Label}: the talk after the seat could not start ({result}); a click opens it.");
                }
            }
        }

        /// <summary>Raised when the companion has been put on the requester's lap (the host draws it in front).</summary>
        public event Action<NpcId> CompanionSeated;

        private void SeatCompanionOnLap()
        {
            if (!_spec.Companion.HasValue || !_spec.CompanionLapOffset.HasValue || !_mover.TryGetPosition(_spec.Companion.Value, out _))
            {
                return;
            }

            Vector2 offset = _spec.CompanionLapOffset.Value;
            _mover.Stop(_spec.Companion.Value);
            if (_mover.Place(_spec.Companion.Value, new Vector2(_anchor.x + offset.x, _floorY + offset.y)))
            {
                CompanionSeated?.Invoke(_spec.Companion.Value);
            }
        }

        // ---------- Leave ----------

        private void StartLeave(string outcome)
        {
            Outcome = outcome;
            Step = WorkerEventStep.Leaving;
            float? connector = _nearestConnectorX(_seat);
            if (_spec.Npc == Day3ThiefFlow.Huy)
            {
                _standX = HuyWaitingX ?? connector ?? _anchor.x + 3f;
                _staysStanding = true;
                if (_mover.MoveTo(_spec.Npc, _standX))
                {
                    _timer = HuyWalkTimeout(_standX);
                    return;
                }

                Finish(outcome);
                return;
            }

            float? spot = outcome == "refused" && _spec.StandAfterRefusalInsideX.HasValue ? RefusalStandX?.Invoke(_seat) : null;
            if (outcome == "refused" && _spec.StandAfterRefusalInsideX.HasValue && (spot.HasValue || connector.HasValue) && !_spec.Companion.HasValue)
            {
                if (spot.HasValue)
                {
                    _standX = spot.Value;
                }
                else
                {
                    float inward = Mathf.Sign(_anchor.x - connector.Value);
                    _standX = connector.Value + (inward == 0f ? 1f : inward) * _spec.StandAfterRefusalInsideX.Value;
                }

                _staysStanding = true;
                if (_mover.MoveTo(_spec.Npc, _standX))
                {
                    _timer = ArrivalTimeout();
                    return;
                }

                _mover.Place(_spec.Npc, new Vector2(_standX, _floorY));
                Finish(outcome);
                return;
            }

            if (_spec.Companion.HasValue && (!connector.HasValue || !_mover.MoveTo(_spec.Companion.Value, connector.Value)))
            {
                _mover.Remove(_spec.Companion.Value);
            }

            if (connector.HasValue && _mover.MoveTo(_spec.Npc, connector.Value))
            {
                _timer = ArrivalTimeout();
                return;
            }

            _mover.Remove(_spec.Npc);
            Finish(outcome);
        }

        // ---------- Arrivals, timeouts ----------

        private void OnArrived(NpcId npc)
        {
            if (_spec.Companion.HasValue && npc == _spec.Companion.Value)
            {
                if (Step == WorkerEventStep.Approaching && _companionApproaching)
                {
                    ArrivedAtStop();
                }
                else if (Step == WorkerEventStep.Leaving || Step == WorkerEventStep.Done)
                {
                    _mover.Remove(npc); // the companion left with the requester
                }

                return;
            }

            if (npc != _spec.Npc)
            {
                return;
            }

            if (Step == WorkerEventStep.Approaching && !_companionApproaching) // the requester reaching her waiting spot is not the stop
            {
                ArrivedAtStop();
            }
            else if (Step == WorkerEventStep.Leaving)
            {
                if (!_staysStanding)
                {
                    _mover.Remove(_spec.Npc);
                }

                Finish(Outcome);
            }
        }

        private void OnTimeout()
        {
            if (Step == WorkerEventStep.Approaching)
            {
                if (_spec.Npc == Day3ThiefFlow.Huy)
                {
                    Recover("Gia Huy could not reach the request");
                    return;
                }

                Debug.LogWarning($"[Day2SeatRequest] {_spec.Label}: approach timed out; placed at the stop point.");
                NpcId approaching = _companionApproaching ? _spec.Companion.Value : _spec.Npc;
                _mover.Place(approaching, new Vector2(_companionApproaching ? StopX() + CompanionOffsetX : StopX(), _floorY));
                ArrivedAtStop();
            }
            else if (Step == WorkerEventStep.Leaving)
            {
                if (_staysStanding)
                {
                    _mover.Stop(_spec.Npc);
                    if (_spec.Npc != Day3ThiefFlow.Huy) _mover.Place(_spec.Npc, new Vector2(_standX, _floorY));
                }
                else
                {
                    _mover.Remove(_spec.Npc);
                }

                RemoveCompanion();
                Finish(Outcome);
            }
        }

        private void RemoveCompanion()
        {
            if (_spec.Companion.HasValue)
            {
                _mover.Stop(_spec.Companion.Value);
                _mover.Remove(_spec.Companion.Value);
            }
        }

        // ---------- End, recovery ----------

        private void Finish(string outcome)
        {
            _timer = 0f;
            Outcome = outcome;
            Step = WorkerEventStep.Done;
            ReleaseOwnHandles();
            if (State == EventRunState.Running)
            {
                _director.Complete(_spec.EventId, outcome);
            }

            if (_journey != null && outcome == "refused")
            {
                int cost = EventConfig.Stations(_config, c => c.BaoRefuseStationCost, 1);
                if (cost > 0)
                {
                    _journey.Spend(cost, _spec.Label + ": từ chối nhường ghế", _spec.EventId);
                }
            }
        }

        private void Recover(string reason)
        {
            Debug.LogWarning($"[Day2SeatRequest] {_spec.Label}: recovery: {reason}");
            _timer = 0f;
            _nextDialogue = null;
            _director.DiscardRequests($"{_spec.Label} recovery: {reason}");
            _transfer.Cancel();
            if (_investigate.IsActive && _investigate.Npc == _spec.Npc)
            {
                _investigate.Exit();
            }

            _mover.Stop(_spec.Npc);
            if (_spec.Npc != Day3ThiefFlow.Huy) _mover.Remove(_spec.Npc);
            RemoveCompanion();
            Finish("aborted: " + reason);
        }

        /// <summary>Stops beside the player's seat like Báo does (same configured offset, EventConfig).</summary>
        private float StopX() => _anchor.x + (_walkingHuy ? 1.2f : (_config != null ? _config.BaoStopOffsetX.Value : 2.85f));

        private void ReleaseCutscene()
        {
            _huyCamera?.Dispose();
            _huyCamera = null;
            _cutscene?.Dispose();
            _cutscene = null;
        }

        private void ReleaseOwnHandles()
        {
            ReleaseCutscene();
            _gameState.ExitAllOwnedBy(this);
            _gameState.InputLock.ReleaseAllOwnedBy(this);
        }

        private float HuyWalkTimeout(float x) => _mover.TryGetPosition(_spec.Npc, out Vector2 at)
            ? ArrivalTimeout() + Mathf.Abs(x - at.x) : ArrivalTimeout();

        private float ArrivalTimeout() => Mathf.Max(0.1f, _config != null ? _config.ArrivalTimeoutSeconds.Value : 10f);
    }
}
