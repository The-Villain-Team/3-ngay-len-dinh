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
    /// Anh công nhân's dynamic seat request, event <c>D1-E03</c> (GDD §6.1, §6.2, §8.4; DL-501). Plain C#; built and ticked by the
    /// <see cref="StorySystemsHost"/>. Same rules as Báo's and Quân's events (transitions only after <c>DialogueEnded</c> = Completed,
    /// recovery without retry, outcome written only after an accepted transfer).
    /// <list type="number">
    /// <item><b>Trigger (DL-526, user 2026-11-30; replaces DL-503's "later station" and DL-505's full car for him):</b> the chain is
    /// Báo → Quân → worker. He comes once Báo's and Quân's events are both Done, the pause after them has passed (DL-573, 20 s of seated
    /// free play) and the player is <b>seated</b> (any seat, any car),
    /// whatever the player chose, and not at the final station. While the player stands he does not appear (no cameo); he comes as soon
    /// as the player sits again.
    /// Also: the girl's seat change is not running, the mode is Gameplay, nothing is locked, no dialogue runs, Investigate is closed.</item>
    /// <item>He enters the player's car at the nearest door and walks up to the player's seat.</item>
    /// <item><b>Request:</b> <c>D1_WORKER_INTRO</c>, then <c>D1_WORKER_REQUEST</c> ("Được", "Không", "Vết thương", "Băng gạc..." after
    /// the bandage spot, "Investigate"). "Vết thương" and "Băng gạc..." return to the choices inside the dialogue.</item>
    /// <item><b>Được</b> (<c>WORKER_GIVE_SEAT</c>): seat transfer; after it is Accepted: <c>D1_WORKER_HELPED</c>, Merit +2. No station
    /// time (like Báo's give-seat). A failed transfer: he walks away instead, nothing written.</item>
    /// <item><b>Không</b> (<c>WORKER_LEAVE</c>; the flag and the −1 come from the dialogue data): he walks to the car connector and
    /// leaves; then the refusal costs the same station time as Báo's refusal.</item>
    /// <item><b>Investigate:</b> opened by the shared <c>OPEN_INVESTIGATE</c> handler; on exit the request starts again.</item>
    /// </list>
    /// </summary>
    public sealed class WorkerEventFlow : IDisposable
    {
        public static readonly NpcId Worker = new NpcId(NpcIds.Worker);
        public static readonly DialogueId IntroDialogue = new DialogueId("D1_WORKER_INTRO");
        public static readonly DialogueId RequestDialogue = new DialogueId("D1_WORKER_REQUEST");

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
        private float _afterExposeSeconds;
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

        public WorkerEventFlow(EventDirector director, IDialogueRunner runner, IStoryState story, IMeritLedger merit, SeatRegistry seats,
            IPlayer player, INpcMover mover, IInvestigateSession investigate, IGameState gameState, EventConfig config, TrainJourney journey,
            Func<SeatId, float?> nearestDoorX, Func<SeatId, float?> nearestConnectorX, float floorY)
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
            _nearestDoorX = nearestDoorX ?? (_ => null);
            _nearestConnectorX = nearestConnectorX ?? (_ => null);
            _floorY = floorY;
            _transfer = new NpcSeatTransfer(seats, player, mover, Worker, floorY,
                () => _config != null ? _config.StandUpTimeoutSeconds.Value : 5f, ArrivalTimeout);

            // DL-503: triggered at once; it waits in the director until CanStart (seated player, a station left) holds.
            _director.Register(new EventDefinition(EventIds.WorkerSeatRequest, Begin, canStart: CanStart));
            _director.EventStateChanged += OnEventStateChanged;
            _director.Trigger(EventIds.WorkerSeatRequest);
            _director.RegisterDeferredCommand(new CommandId(CommandIds.WorkerGiveSeat), _ => GiveSeat(), true);
            _director.RegisterDeferredCommand(new CommandId(CommandIds.WorkerLeave), _ => StartLeave("refused"), true);

            _runner.DialogueEnded += OnDialogueEnded;
            _mover.Arrived += OnArrived;
            _investigate.Started += OnInvestigateStarted;
            _investigate.Exited += OnInvestigateExited;
            _transfer.Finished += OnTransferFinished;
        }

        public WorkerEventStep Step { get; private set; } = WorkerEventStep.Waiting;

        /// <summary>How the event ended ("refused", "seat given", "failed: …", "aborted: …"); empty while it runs.</summary>
        public string Outcome { get; private set; } = string.Empty;

        public EventRunState State => _director.GetState(EventIds.WorkerSeatRequest);

        public void Tick(float deltaTime)
        {
            // DL-568 / DL-573: the pause after Quân's event (and again after exposing him) counts only free, seated gameplay.
            if (deltaTime > 0f && Done(EventIds.QuanSeatRequest) && _afterExposeSeconds < AfterExposePause && PlayerSeated()
                && _gameState.CurrentMode == GameMode.Gameplay && !_gameState.InputLock.IsLocked && !_runner.IsRunning && !_investigate.IsActive)
            {
                _afterExposeSeconds += deltaTime;
            }

            if (_nextDialogue.HasValue && !_runner.IsRunning && !_investigate.IsActive)
            {
                DialogueId dialogue = _nextDialogue.Value;
                _nextDialogue = null;
                StartDialogue(dialogue);
            }

            // A choice whose command did not lead anywhere (Investigate could not open): the choices start again.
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
            _director.EventStateChanged -= OnEventStateChanged;
            _runner.DialogueEnded -= OnDialogueEnded;
            _mover.Arrived -= OnArrived;
            _investigate.Started -= OnInvestigateStarted;
            _investigate.Exited -= OnInvestigateExited;
            _transfer.Finished -= OnTransferFinished;
            _transfer.Dispose();
            ReleaseOwnHandles();
        }

        public string Describe() =>
            $"Worker event: {State}, step {Step}{(Outcome.Length > 0 ? ", outcome " + Outcome : string.Empty)}";

        // ---------- Start ----------

        /// <summary>Extra start condition set by the host (Day 1 events start only on day 1, Phase B). Null = always allowed.</summary>
        public Func<bool> StartAllowed { get; set; }

        private bool DayAllows() => StartAllowed == null || StartAllowed();

        private bool CanStart() => DayAllows() &&
            Done(EventIds.QuanSeatRequest) && Done(EventIds.BaoSeatRequest) && StationLeft() && PlayerSeated()
            && (!_director.IsRegistered(EventIds.GirlSeatChange) || _director.GetState(EventIds.GirlSeatChange) != EventRunState.Running)
            && !ExposeUnderWay()
            && _afterExposeSeconds >= AfterExposePause
            && _gameState.CurrentMode == GameMode.Gameplay && !_gameState.InputLock.IsLocked && !_runner.IsRunning && !_investigate.IsActive;

        /// <summary>Never at the final station (no station left for his request).</summary>
        private bool StationLeft() => _journey == null || !_journey.IsAtFinalStation;

        // DL-526: any seat; the full-car rule (DL-505) no longer applies to him.
        private bool PlayerSeated() => _player.CurrentSeat.HasValue && _seats.TryGetPlayerSeat(out _);

        /// <summary>
        /// DL-570 (bug fix, user 2026-12-11): Nhi has been warned but her seat change / the confrontation with Quân has not ended yet.
        /// Closes the gap between the end of the warning dialogue and the start of <see cref="EventIds.GirlSeatChange"/> (its trigger
        /// command still queued in the director), in which the worker used to slip in while Quân was being exposed. A warning cut off
        /// before the trigger (nothing queued, event never triggered) does not hold the worker back.
        /// </summary>
        private bool ExposeUnderWay() =>
            _director.IsRegistered(EventIds.GirlSeatChange) && !GirlEventDone()
            && (_director.IsTriggered(EventIds.GirlSeatChange)
                || (_story.Get(StoryFlags.GirlWarned) && (_director.PendingRequestCount > 0 || _director.ReadyRequestCount > 0)));

        /// <summary>
        /// The girl's seat change (exposing Quân) has ended. DL-568: the worker then waits <see cref="AfterExposePause"/>; DL-573 (user
        /// 2026-12-11: he came at once after refusing Quân): the same pause also follows the end of Quân's own event, whatever the outcome,
        /// and starts again when the exposure ends later.
        /// </summary>
        private bool GirlEventDone() =>
            _director.IsRegistered(EventIds.GirlSeatChange) && _director.GetState(EventIds.GirlSeatChange) == EventRunState.Done;

        private float AfterExposePause => _config != null
            ? Mathf.Max(0f, _config.WorkerAfterExposePauseSeconds.Value)
            : EventConfig.DefaultWorkerAfterExposePauseSeconds;

        /// <summary>Free seated seconds counted since the girl's event ended (debug / tests).</summary>
        public float SecondsSinceExpose => _afterExposeSeconds;

        // DL-573: the pause restarts when Quân's event or the exposure (the girl's seat change) ends.
        private void OnEventStateChanged(string eventId, EventRunState previous, EventRunState next)
        {
            if (next == EventRunState.Done && (eventId == EventIds.QuanSeatRequest || eventId == EventIds.GirlSeatChange))
            {
                _afterExposeSeconds = 0f;
            }
        }

        private bool Done(string eventId) => !_director.IsRegistered(eventId) || _director.GetState(eventId) == EventRunState.Done;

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
            Debug.Log($"[WorkerEvent] Seat request: player on {_seat}; the worker enters at x {doorX:0.00} and walks to x {stopX:0.00}.");
            if (!_mover.Place(Worker, new Vector2(doorX, _floorY)) || !_mover.MoveTo(Worker, stopX))
            {
                Recover("the worker could not be placed");
                return;
            }

            Step = WorkerEventStep.Approaching;
            _timer = ArrivalTimeout();
        }

        private void ArrivedAtStop()
        {
            _timer = 0f;
            ReleaseCutscene();
            Step = WorkerEventStep.Intro;
            _nextDialogue = IntroDialogue;
        }

        // ---------- Dialogue ----------

        private void StartDialogue(DialogueId dialogue)
        {
            DialogueStartResult result = _runner.StartDialogue(dialogue, new DialogueContext(Worker, DialogueStartSource.EventDirector));
            switch (result)
            {
                case DialogueStartResult.Started:
                    _ourDialogue = dialogue;
                    Step = dialogue == IntroDialogue ? WorkerEventStep.Intro : WorkerEventStep.Request;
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
                Step = WorkerEventStep.AfterChoice;
            }
        }

        private void OnInvestigateStarted(NpcId npc)
        {
            if (npc == Worker && Step == WorkerEventStep.AfterChoice)
            {
                Step = WorkerEventStep.Investigating;
            }
        }

        private void OnInvestigateExited(NpcId npc)
        {
            if (npc == Worker && Step == WorkerEventStep.Investigating)
            {
                Step = WorkerEventStep.Request;
                _nextDialogue = RequestDialogue;
            }
        }

        // ---------- Được: give the seat ----------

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

            if (!_story.Set(StoryFlags.WorkerHelped, true))
            {
                Debug.LogError("[WorkerEvent] D1_WORKER_HELPED could not be set (configuration error); the transfer stays done.");
            }

            if (_merit.Award(MeritAwards.WorkerSeatGiven) == MeritAwardResult.UnknownAward)
            {
                Debug.LogError("[WorkerEvent] D1_MERIT_WORKER_SEAT_GIVEN is not configured; the transfer stays done.");
            }

            Finish("seat given");
        }

        // ---------- Không: leave ----------

        private void StartLeave(string outcome)
        {
            Outcome = outcome;
            Step = WorkerEventStep.Leaving;
            float? connector = _nearestConnectorX(_seat);
            if (connector.HasValue && _mover.MoveTo(Worker, connector.Value))
            {
                _timer = ArrivalTimeout();
                return;
            }

            _mover.Remove(Worker);
            Finish(outcome);
        }

        // ---------- Arrivals, timeouts ----------

        private void OnArrived(NpcId npc)
        {
            if (npc != Worker)
            {
                return;
            }

            if (Step == WorkerEventStep.Approaching)
            {
                ArrivedAtStop();
            }
            else if (Step == WorkerEventStep.Leaving)
            {
                _mover.Remove(Worker);
                Finish(Outcome);
            }
        }

        private void OnTimeout()
        {
            if (Step == WorkerEventStep.Approaching)
            {
                Debug.LogWarning("[WorkerEvent] Approach timed out; the worker is placed at the stop point.");
                _mover.Place(Worker, new Vector2(StopX(), _floorY));
                ArrivedAtStop();
            }
            else if (Step == WorkerEventStep.Leaving)
            {
                _mover.Remove(Worker);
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
                _director.Complete(EventIds.WorkerSeatRequest, outcome);
            }

            if (_journey != null && outcome == "refused")
            {
                int cost = EventConfig.Stations(_config, c => c.BaoRefuseStationCost, 1);
                if (cost > 0)
                {
                    _journey.Spend(cost, "Anh công nhân: từ chối nhường ghế", EventIds.WorkerSeatRequest);
                }
            }
        }

        private void Recover(string reason)
        {
            Debug.LogWarning("[WorkerEvent] Recovery: " + reason);
            _timer = 0f;
            _nextDialogue = null;
            _director.DiscardRequests("Worker event recovery: " + reason);
            _transfer.Cancel();
            if (_investigate.IsActive && _investigate.Npc == Worker)
            {
                _investigate.Exit();
            }

            _mover.Stop(Worker);
            _mover.Remove(Worker);
            Finish("aborted: " + reason);
        }

        /// <summary>He stops beside the player's seat like Báo does (same configured offset, EventConfig).</summary>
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
