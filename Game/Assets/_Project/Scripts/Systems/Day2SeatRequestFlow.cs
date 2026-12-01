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
    /// <summary>What differs between the Day 2 seat requesters (DL-517). See <see cref="Day2SeatRequestFlow"/>.</summary>
    public sealed class SeatRequestSpec
    {
        public SeatRequestSpec(string eventId, string npcId, string introDialogue, string requestDialogue, string giveCommand,
            string leaveCommand, StoryFlagId? givenFlag, MeritAwardId? givenAward, int triggerStation, string previousEventId,
            bool leaveIsRefusal, string label)
        {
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
        }

        public string EventId { get; }
        public NpcId Npc { get; }
        public DialogueId? IntroDialogue { get; }
        public DialogueId RequestDialogue { get; }

        /// <summary>Null: this NPC never takes the seat (Chú Bảy).</summary>
        public string GiveCommand { get; }

        public string LeaveCommand { get; }
        public StoryFlagId? GivenFlag { get; }
        public MeritAwardId? GivenAward { get; }

        /// <summary>Station index whose arrival triggers the request; −1 = after <see cref="PreviousEventId"/> is Done.</summary>
        public int TriggerStation { get; }

        public string PreviousEventId { get; }

        /// <summary>True: leaving means the player refused (costs the same station time as Báo's refusal).</summary>
        public bool LeaveIsRefusal { get; }

        /// <summary>Name used in logs and journey reasons.</summary>
        public string Label { get; }

        /// <summary>The four Day 2 requesters in order (user 2026-11-28): Cô Hạnh opens the day, then Nguyên, Chú Bảy, Cô Lan.</summary>
        public static SeatRequestSpec[] Day2() => new[]
        {
            new SeatRequestSpec(EventIds.HanhSeatRequest, NpcIds.CoHanh, "D2_HANH_INTRO", "D2_HANH_REQUEST", CommandIds.HanhGiveSeat,
                CommandIds.HanhLeave, StoryFlags.HanhSeatGiven, MeritAwards.HanhSeatGiven, EventIds.BaoTriggerStation, null, true, "Cô Hạnh"),
            new SeatRequestSpec(EventIds.NguyenSeatRequest, NpcIds.Nguyen, "D2_NGUYEN_INTRO", "D2_NGUYEN_REQUEST", CommandIds.NguyenGiveSeat,
                CommandIds.NguyenLeave, StoryFlags.NguyenSeatGiven, MeritAwards.NguyenSeatGiven, -1, EventIds.HanhSeatRequest, true, "Nguyên"),
            new SeatRequestSpec(EventIds.ChuBaySeatRequest, NpcIds.ChuBay, "D2_CHU_BAY_INTRO", "D2_CHU_BAY_REQUEST", null,
                CommandIds.ChuBayLeave, null, null, -1, EventIds.NguyenSeatRequest, false, "Chú Bảy"),
            new SeatRequestSpec(EventIds.LanSeatRequest, NpcIds.CoLan, "D2_LAN_INTRO", "D2_LAN_REQUEST", CommandIds.LanGiveSeat,
                CommandIds.LanLeave, StoryFlags.LanSeatGiven, MeritAwards.LanSeatGiven, -1, EventIds.ChuBaySeatRequest, true, "Cô Lan"),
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

        private SeatId _seat;
        private Vector2 _anchor;
        private GameModeHandle _cutscene;
        private DialogueId? _nextDialogue;
        private DialogueId? _ourDialogue;
        private float _timer;
        private int? _boardFromStation;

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

            _runner.DialogueEnded += OnDialogueEnded;
            _mover.Arrived += OnArrived;
            _investigate.Started += OnInvestigateStarted;
            _investigate.Exited += OnInvestigateExited;
            _transfer.Finished += OnTransferFinished;
        }

        public SeatRequestSpec Spec => _spec;

        public WorkerEventStep Step { get; private set; } = WorkerEventStep.Waiting;

        /// <summary>"refused", "left", "seat given", "failed: …", "aborted: …"; empty while it runs.</summary>
        public string Outcome { get; private set; } = string.Empty;

        public EventRunState State => _director.GetState(_spec.EventId);

        /// <summary>Extra start condition set by the host (day 2 only). Null = always allowed.</summary>
        public Func<bool> StartAllowed { get; set; }

        public void Tick(float deltaTime)
        {
            if (!_boardFromStation.HasValue && _spec.TriggerStation < 0 && Done(_spec.PreviousEventId))
            {
                _boardFromStation = (_journey != null ? _journey.CurrentStationIndex : 0) + 1;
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
                _nextDialogue = _spec.RequestDialogue;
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
            ReleaseOwnHandles();
        }

        public string Describe() =>
            $"{_spec.Label} ({_spec.EventId}): {State}, step {Step}{(Outcome.Length > 0 ? ", outcome " + Outcome : string.Empty)}";

        // ---------- Start ----------

        private bool CanStart() => (StartAllowed == null || StartAllowed()) && BoardingAllowed() && PlayerSeatedInFullCar()
            && _gameState.CurrentMode == GameMode.Gameplay && !_gameState.InputLock.IsLocked && !_runner.IsRunning && !_investigate.IsActive;

        private bool BoardingAllowed()
        {
            if (_spec.TriggerStation >= 0)
            {
                return true; // the director triggers it on arrival at that station
            }

            return Done(_spec.PreviousEventId) && _boardFromStation.HasValue
                && (_journey == null || (_journey.CurrentStationIndex >= _boardFromStation.Value && !_journey.IsAtFinalStation));
        }

        private bool PlayerSeatedInFullCar() =>
            _player.CurrentSeat.HasValue && _seats.TryGetPlayerSeat(out _) && SeatRequestRule.PlayerCarIsFull(_seats);

        private bool Done(string eventId) =>
            string.IsNullOrEmpty(eventId) || !_director.IsRegistered(eventId) || _director.GetState(eventId) == EventRunState.Done;

        private void Begin()
        {
            if (!_seats.TryGetPlayerSeat(out _seat) || !_player.CurrentSeat.HasValue || !_seats.TryGetAnchorPosition(_seat, out _anchor))
            {
                Recover("the player is not seated");
                return;
            }

            _cutscene = _gameState.EnterMode(GameMode.Cutscene, this);
            float doorX = _nearestDoorX(_seat) ?? _anchor.x;
            float stopX = StopX();
            Debug.Log($"[Day2SeatRequest] {_spec.Label}: player on {_seat}; enters at x {doorX:0.00}, walks to x {stopX:0.00}.");
            if (!_mover.Place(_spec.Npc, new Vector2(doorX, _floorY)) || !_mover.MoveTo(_spec.Npc, stopX))
            {
                Recover("the NPC could not be placed");
                return;
            }

            Step = WorkerEventStep.Approaching;
            _timer = ArrivalTimeout();
        }

        private void ArrivedAtStop()
        {
            _timer = 0f;
            ReleaseCutscene();
            Step = _spec.IntroDialogue.HasValue ? WorkerEventStep.Intro : WorkerEventStep.Request;
            _nextDialogue = _spec.IntroDialogue ?? _spec.RequestDialogue;
        }

        // ---------- Dialogue ----------

        private void StartDialogue(DialogueId dialogue)
        {
            DialogueStartResult result = _runner.StartDialogue(dialogue, new DialogueContext(_spec.Npc, DialogueStartSource.EventDirector));
            switch (result)
            {
                case DialogueStartResult.Started:
                    _ourDialogue = dialogue;
                    Step = _spec.IntroDialogue.HasValue && dialogue == _spec.IntroDialogue.Value ? WorkerEventStep.Intro : WorkerEventStep.Request;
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
                _nextDialogue = _spec.RequestDialogue;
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
                _nextDialogue = _spec.RequestDialogue;
            }
        }

        // ---------- Give the seat ----------

        private void GiveSeat()
        {
            Step = WorkerEventStep.Transfer;
            _cutscene = _gameState.EnterMode(GameMode.Cutscene, this);
            if (!_transfer.Begin(_seat, out string failure))
            {
                Recover(failure);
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

            Finish("seat given");
        }

        // ---------- Leave ----------

        private void StartLeave(string outcome)
        {
            Outcome = outcome;
            Step = WorkerEventStep.Leaving;
            float? connector = _nearestConnectorX(_seat);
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
            if (npc != _spec.Npc)
            {
                return;
            }

            if (Step == WorkerEventStep.Approaching)
            {
                ArrivedAtStop();
            }
            else if (Step == WorkerEventStep.Leaving)
            {
                _mover.Remove(_spec.Npc);
                Finish(Outcome);
            }
        }

        private void OnTimeout()
        {
            if (Step == WorkerEventStep.Approaching)
            {
                Debug.LogWarning($"[Day2SeatRequest] {_spec.Label}: approach timed out; placed at the stop point.");
                _mover.Place(_spec.Npc, new Vector2(StopX(), _floorY));
                ArrivedAtStop();
            }
            else if (Step == WorkerEventStep.Leaving)
            {
                _mover.Remove(_spec.Npc);
                Finish(Outcome);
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
            _mover.Remove(_spec.Npc);
            Finish("aborted: " + reason);
        }

        /// <summary>Stops beside the player's seat like Báo does (same configured offset, EventConfig).</summary>
        private float StopX() => _anchor.x + (_config != null ? _config.BaoStopOffsetX.Value : 2.85f);

        private void ReleaseCutscene()
        {
            _cutscene?.Dispose();
            _cutscene = null;
        }

        private void ReleaseOwnHandles()
        {
            ReleaseCutscene();
            _gameState.ExitAllOwnedBy(this);
            _gameState.InputLock.ReleaseAllOwnedBy(this);
        }

        private float ArrivalTimeout() => Mathf.Max(0.1f, _config != null ? _config.ArrivalTimeoutSeconds.Value : 10f);
    }
}
