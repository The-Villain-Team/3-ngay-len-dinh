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
    /// <summary>
    /// Quân's conditional seat request, event <c>D1-E02</c> (GDD §6.1, §6.4, §8.2; integrated slice DL-490). Plain C#; built and ticked
    /// by the <see cref="StorySystemsHost"/>. Same rules as Báo's event (DL-473 / DL-476 transitions after <c>DialogueEnded</c>, recovery
    /// without retry, outcome written only after an accepted transfer).
    /// <list type="number">
    /// <item><b>Trigger:</b> arrival at <see cref="EventIds.QuanTriggerStation"/> (the station after Báo's). It starts once Báo's event is
    /// Done and the train has reached a new station since (DL-581: <see cref="SeatRequestGap"/>; the station clock restarts when Báo's event ends), the mode is Gameplay, nothing is locked, no dialogue runs and Investigate is closed.</item>
    /// <item><b>Condition check at start</b> (GDD §6.4): Quân asks for the seat only if the player refused or exposed Báo, did not give
    /// Báo the seat, and still sits on the original seat next to the girl. Otherwise he becomes a <b>cameo</b>: he stands in car 1 at
    /// his standing point and does not follow the player (GDD "Quân không đuổi theo người chơi sang toa khác").</item>
    /// <item><b>Request:</b> enters at the nearest door, walks to the stop point (right of the player; the girl sits on the left), then <c>D1_QUAN_INTRO</c> and
    /// <c>D1_QUAN_REQUEST</c> (choices A "Được, nhường bạn.", B "Không", C "Tại sao?", D "Investigate").</item>
    /// <item><b>A</b> (<c>QUAN_GIVE_SEAT</c>): seat transfer (<see cref="NpcSeatTransfer"/>). Only after <c>CompleteTransfer</c> =
    /// Accepted: <c>D1_QUAN_SEAT_GIVEN</c>, <c>D1_QUAN_INTERVENTION_BLOCKED</c>, Merit <c>D1_MERIT_QUAN_SEAT_GIVEN</c> (−2). No station
    /// time (like Báo's give-seat). A failed transfer: Quân steps aside instead, nothing written, no time.</item>
    /// <item><b>B</b> (<c>QUAN_STEP_ASIDE</c>): Quân walks to his standing point and stays there (the girl's confrontation needs him,
    /// DL-491). Once he is there the refusal is complete and costs its configured station time once (PROPOSED, DL-490).</item>
    /// <item><b>Seat beside the girl free</b> (user 2026-12-12): when the request conditions fail because the player left the original
    /// seat and it is Free while the girl is seated, Quân enters at the nearest door and silently takes that seat instead of the cameo
    /// (<c>D1_QUAN_SAT_BESIDE_GIRL</c>; no dialogue, Merit or time). The girl's warning stays possible.</item>
    /// <item><b>D</b>: Investigate (opened by the shared <c>OPEN_INVESTIGATE</c> handler); on exit the request starts again. Investigate
    /// itself never costs time.</item>
    /// </list>
    /// </summary>
    public sealed class QuanEventFlow : IDisposable
    {
        public static readonly NpcId Quan = new NpcId(NpcIds.Quan);
        public static readonly NpcId Girl = new NpcId(NpcIds.PinkHairGirl);
        public static readonly DialogueId IntroDialogue = new DialogueId("D1_QUAN_INTRO");
        public static readonly DialogueId RequestDialogue = new DialogueId("D1_QUAN_REQUEST");

        /// <summary>Click dialogue while Quân sits beside the girl (user 2026-12-12).</summary>
        public static readonly DialogueId SeatedDialogue = new DialogueId("D1_QUAN_SEATED");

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
        private readonly SeatId _originalSeat;
        private readonly Func<SeatId, float?> _nearestDoorX;
        private readonly float _floorY;
        private readonly NpcSeatTransfer _transfer;
        private readonly SeatRequestGap _gap;

        private Vector2 _anchor;
        private GameModeHandle _cutscene;
        private DialogueId? _nextDialogue;
        private DialogueId? _ourDialogue;
        private float _timer;

        /// <param name="originalSeat">The seat the player started the day on ("ghế ban đầu bên cạnh cô gái", GDD §6.4).</param>
        /// <param name="nearestDoorX">x of the door of the seat's car nearest to the seat; null = the seat anchor.</param>
        /// <param name="floorY">The NPC floor line.</param>
        public QuanEventFlow(EventDirector director, IDialogueRunner runner, IStoryState story, IMeritLedger merit, SeatRegistry seats,
            IPlayer player, INpcMover mover, IInvestigateSession investigate, IGameState gameState, EventConfig config, TrainJourney journey,
            SeatId originalSeat, Func<SeatId, float?> nearestDoorX, float floorY)
        {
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
            _originalSeat = originalSeat;
            _nearestDoorX = nearestDoorX ?? (_ => null);
            _floorY = floorY;
            _transfer = new NpcSeatTransfer(seats, player, mover, Quan, floorY,
                () => _config != null ? _config.StandUpTimeoutSeconds.Value : 5f, ArrivalTimeout);

            // DL-581: after Báo's event Quân comes with the next station.
            _gap = new SeatRequestGap(director, journey, EventIds.BaoSeatRequest);
            _director.Register(new EventDefinition(EventIds.QuanSeatRequest, Begin, EventIds.QuanTriggerStation, canStart: CanStart));
            _director.RegisterDeferredCommand(new CommandId(CommandIds.QuanGiveSeat), _ => GiveSeat(), true);
            _director.RegisterDeferredCommand(new CommandId(CommandIds.QuanStepAside), _ => StartStepAside("refused"), true);

            _runner.DialogueEnded += OnDialogueEnded;
            _mover.Arrived += OnArrived;
            _investigate.Started += OnInvestigateStarted;
            _investigate.Exited += OnInvestigateExited;
            _transfer.Finished += OnTransferFinished;
        }

        public QuanEventStep Step { get; private set; } = QuanEventStep.Waiting;

        /// <summary>How the event ended ("cameo", "refused", "seat given", "failed: …", "aborted: …"); empty while it runs.</summary>
        public string Outcome { get; private set; } = string.Empty;

        /// <summary>True when Quân appeared as a cameo instead of asking for the seat.</summary>
        public bool IsCameo { get; private set; }

        public EventRunState State => _director.GetState(EventIds.QuanSeatRequest);

        public void Tick(float deltaTime)
        {
            _gap.Tick(deltaTime);
            if (_nextDialogue.HasValue && !_runner.IsRunning && !_investigate.IsActive)
            {
                DialogueId dialogue = _nextDialogue.Value;
                _nextDialogue = null;
                StartDialogue(dialogue);
            }

            // A choice whose command did not lead anywhere (Investigate could not open): the choices start again.
            if (Step == QuanEventStep.AfterChoice && !_runner.IsRunning && !_investigate.IsActive && !_nextDialogue.HasValue
                && _director.PendingRequestCount == 0 && _director.ReadyRequestCount == 0)
            {
                Debug.LogWarning("[QuanEvent] The choice led nowhere (Investigate did not open); Quân's choices start again.");
                Step = QuanEventStep.Request;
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

        public string Describe() =>
            $"Quân event: {State}, step {Step}{(Outcome.Length > 0 ? ", outcome " + Outcome : string.Empty)}";

        // ---------- Start ----------

        /// <summary>Extra start condition set by the host (Day 1 events start only on day 1, Phase B). Null = always allowed.</summary>
        public Func<bool> StartAllowed { get; set; }

        private bool DayAllows() => StartAllowed == null || StartAllowed();

        /// <summary>
        /// Boarding gate (user 2026-12-13): the requester enters through a door, so the event starts only while this holds (the host:
        /// not while the train brakes or stands with the doors still shut). Null = always.
        /// </summary>
        public Func<bool> DoorsReady { get; set; }

        private bool CanStart() => DayAllows() && (DoorsReady == null || DoorsReady()) &&
            (!_director.IsRegistered(EventIds.BaoSeatRequest) || _director.GetState(EventIds.BaoSeatRequest) == EventRunState.Done)
            && _gap.Passed && FreePlay();

        private bool FreePlay() =>
            _gameState.CurrentMode == GameMode.Gameplay && !_gameState.InputLock.IsLocked && !_runner.IsRunning && !_investigate.IsActive;

        /// <summary>True while Quân waits for the next station after Báo's event (debug / tests).</summary>
        public bool WaitsForStation => _gap.WaitingForStation;

        /// <summary>GDD §6.4: refused or exposed Báo, did not give him the seat, still on the original seat next to the girl.</summary>
        private bool ShouldRequest() =>
            (_story.Get(StoryFlags.BaoSeatRefused) || _story.Get(StoryFlags.BaoExposed)) && !_story.Get(StoryFlags.BaoSeatGiven)
            && _originalSeat.IsValid && _seats.TryGetPlayerSeat(out SeatId seat) && seat == _originalSeat && _player.CurrentSeat == _originalSeat
            && _seats.TryGetSeatOf(SeatOccupant.ForNpc(Girl), out _)
            && SeatRequestRule.PlayerCarIsFull(_seats); // DL-505: with a free seat in the car he would not ask (cameo instead)

        private void Begin()
        {
            if (!ShouldRequest())
            {
                if (!TryTakeFreeSeat())
                {
                    BecomeCameo();
                }

                return;
            }

            if (!_seats.TryGetAnchorPosition(_originalSeat, out _anchor))
            {
                Recover("the player's seat is unknown");
                return;
            }

            _cutscene = _gameState.EnterMode(GameMode.Cutscene, this);
            float doorX = _nearestDoorX(_originalSeat) ?? _anchor.x;
            float stopX = _anchor.x + (_config != null ? _config.QuanStopOffsetX.Value : 1.85f);
            Debug.Log($"[QuanEvent] Seat request: Quân enters at x {doorX:0.00} and walks to x {stopX:0.00}.");
            if (!_mover.Place(Quan, new Vector2(doorX, _floorY)) || !_mover.MoveTo(Quan, stopX))
            {
                Recover("Quân could not be placed");
                return;
            }

            Step = QuanEventStep.Approaching;
            _timer = ArrivalTimeout();
        }

        /// <summary>True while Quân sits on the original seat (beside the girl), taken by himself or given by the protagonist.</summary>
        public bool HoldsOriginalSeat => _originalSeat.IsValid && _seats.GetOccupant(_originalSeat) == SeatOccupant.ForNpc(Quan);

        /// <summary>True while Quân sits on the seat beside the girl that he took by himself.</summary>
        public bool IsSeatedBesideGirl =>
            _story.Get(StoryFlags.QuanSatBesideGirl) && _originalSeat.IsValid && _seats.GetOccupant(_originalSeat) == SeatOccupant.ForNpc(Quan);

        private bool TryTakeFreeSeat()
        {
            if (!_originalSeat.IsValid || _seats.GetState(_originalSeat) != SeatState.Free || !_seats.TryGetSeatOf(SeatOccupant.ForNpc(Girl), out _)
                || !_seats.TryGetAnchorPosition(_originalSeat, out _anchor)
                || _seats.PlaceInitial(_originalSeat, SeatOccupant.ForNpc(Quan), false) != SeatRequestResult.Accepted)
            {
                return false;
            }

            float doorX = _nearestDoorX(_originalSeat) ?? _anchor.x;
            Debug.Log($"[QuanEvent] The seat beside the girl is free: Quân enters at x {doorX:0.00} and takes {_originalSeat}.");
            Step = QuanEventStep.TakingSeat;
            if (_mover.Place(Quan, new Vector2(doorX, _floorY)) && _mover.MoveTo(Quan, _anchor.x))
            {
                _timer = ArrivalTimeout();
                return true;
            }

            SeatedBesideGirl();
            return true;
        }

        private void SeatedBesideGirl()
        {
            _timer = 0f;
            _mover.Place(Quan, new Vector2(_anchor.x, _floorY));
            if (!_story.Set(StoryFlags.QuanSatBesideGirl, true))
            {
                Debug.LogError("[QuanEvent] D1_QUAN_SAT_BESIDE_GIRL could not be set.");
            }

            Finish("seated beside the girl");
        }

        private void BecomeCameo()
        {
            IsCameo = true;
            float? standX = StandX();
            if (standX.HasValue)
            {
                _mover.Place(Quan, new Vector2(standX.Value, _floorY));
            }

            Debug.Log("[QuanEvent] Conditions not met (GDD §6.4): Quân appears as a cameo in car 1.");
            Finish("cameo");
        }

        private void ArrivedAtStop()
        {
            _timer = 0f;
            ReleaseCutscene();
            Step = QuanEventStep.Intro;
            _nextDialogue = IntroDialogue;
        }

        // ---------- Dialogue ----------

        private void StartDialogue(DialogueId dialogue)
        {
            DialogueStartResult result = _runner.StartDialogue(dialogue, new DialogueContext(Quan, DialogueStartSource.EventDirector));
            switch (result)
            {
                case DialogueStartResult.Started:
                    _ourDialogue = dialogue;
                    Step = dialogue == IntroDialogue ? QuanEventStep.Intro : QuanEventStep.Request;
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

            if (args.Dialogue == IntroDialogue)
            {
                _nextDialogue = RequestDialogue;
            }
            else
            {
                Step = QuanEventStep.AfterChoice;
            }
        }

        private void OnInvestigateStarted(NpcId npc)
        {
            if (npc == Quan && Step == QuanEventStep.AfterChoice)
            {
                Step = QuanEventStep.Investigating;
            }
        }

        private void OnInvestigateExited(NpcId npc)
        {
            if (npc == Quan && Step == QuanEventStep.Investigating)
            {
                Step = QuanEventStep.Request;
                _nextDialogue = RequestDialogue;
            }
        }

        // ---------- A: give the seat ----------

        private void GiveSeat()
        {
            Step = QuanEventStep.Transfer;
            _cutscene = _gameState.EnterMode(GameMode.Cutscene, this);
            if (!_transfer.Begin(_originalSeat, out string failure))
            {
                Recover(failure);
            }
        }

        private void OnTransferFinished(bool success, string reason)
        {
            ReleaseCutscene();
            if (!success)
            {
                StartStepAside("failed: " + reason);
                return;
            }

            if (!_story.Set(StoryFlags.QuanSeatGiven, true) || !_story.Set(StoryFlags.QuanInterventionBlocked, true))
            {
                Debug.LogError("[QuanEvent] Quân's outcome flags could not be set (configuration error); the transfer stays done.");
            }

            if (_merit.Award(MeritAwards.QuanSeatGiven) == MeritAwardResult.UnknownAward)
            {
                Debug.LogError("[QuanEvent] D1_MERIT_QUAN_SEAT_GIVEN is not configured; the transfer stays done.");
            }

            Finish("seat given");
        }

        // ---------- B: step aside ----------

        private void StartStepAside(string outcome)
        {
            Outcome = outcome;
            Step = QuanEventStep.SteppingAside;
            float? standX = StandX();
            if (standX.HasValue && _mover.MoveTo(Quan, standX.Value))
            {
                _timer = ArrivalTimeout();
                return;
            }

            Finish(outcome);
        }

        // ---------- Arrivals, timeouts ----------

        private void OnArrived(NpcId npc)
        {
            if (npc != Quan)
            {
                return;
            }

            if (Step == QuanEventStep.Approaching)
            {
                ArrivedAtStop();
            }
            else if (Step == QuanEventStep.SteppingAside)
            {
                Finish(Outcome);
            }
            else if (Step == QuanEventStep.TakingSeat)
            {
                SeatedBesideGirl();
            }
        }

        private void OnTimeout()
        {
            if (Step == QuanEventStep.Approaching)
            {
                Debug.LogWarning("[QuanEvent] Approach timed out; Quân is placed at the stop point.");
                _mover.Place(Quan, new Vector2(_anchor.x + (_config != null ? _config.QuanStopOffsetX.Value : 1.85f), _floorY));
                ArrivedAtStop();
            }
            else if (Step == QuanEventStep.TakingSeat)
            {
                Debug.LogWarning("[QuanEvent] Walk to the free seat timed out; Quân is placed on it.");
                SeatedBesideGirl();
            }
            else if (Step == QuanEventStep.SteppingAside)
            {
                float? standX = StandX();
                if (standX.HasValue)
                {
                    _mover.Place(Quan, new Vector2(standX.Value, _floorY));
                }

                Finish(Outcome);
            }
        }

        // ---------- End, recovery ----------

        private void Finish(string outcome)
        {
            _timer = 0f;
            Outcome = outcome;
            Step = QuanEventStep.Done;
            ReleaseOwnHandles();
            if (State == EventRunState.Running)
            {
                _director.Complete(EventIds.QuanSeatRequest, outcome);
            }

            if (_journey != null && outcome == "refused")
            {
                int cost = EventConfig.Stations(_config, c => c.QuanRefuseStationCost, 1);
                if (cost > 0)
                {
                    _journey.Spend(cost, "Quân: từ chối nhường ghế", EventIds.QuanSeatRequest);
                }
            }
        }

        private void Recover(string reason)
        {
            Debug.LogWarning("[QuanEvent] Recovery: " + reason);
            _timer = 0f;
            _nextDialogue = null;
            _director.DiscardRequests("Quân event recovery: " + reason);
            _transfer.Cancel();
            if (_investigate.IsActive && _investigate.Npc == Quan)
            {
                _investigate.Exit();
            }

            _mover.Stop(Quan);
            _mover.Remove(Quan);
            Finish("aborted: " + reason);
        }

        /// <summary>
        /// Quân's place at Nhi's talk spot (user 2026-12-13: after a refusal, and as a cameo, he walks to one fixed open spot of car 1,
        /// the one where Nhi later talks to him, so he does not walk again or cover other passengers). Set by the host; null or a null
        /// result = the configured stand seat.
        /// </summary>
        public Func<float?> TalkStandX { get; set; }

        /// <summary>Quân's standing point: his place at the talk spot, else beside the configured stand seat (EventConfig, DL-490).</summary>
        private float? StandX()
        {
            float? talk = TalkStandX?.Invoke();
            if (talk.HasValue)
            {
                return talk;
            }

            string seatName = _config != null ? _config.QuanStandSeat : string.Empty;
            if (string.IsNullOrWhiteSpace(seatName) || !_seats.TryGetAnchorPosition(new SeatId(seatName), out Vector2 seat))
            {
                return null;
            }

            return seat.x + (_config != null ? _config.QuanStandOffsetX.Value : 0f);
        }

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
