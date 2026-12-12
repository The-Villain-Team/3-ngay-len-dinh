using System;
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
    /// Báo's first seat request, event <c>D1-E01</c> (P1-33; GDD §8.1). Plain C#; built and ticked by the <see cref="StorySystemsHost"/>.
    /// Rules: DL-209 (trigger at station index 1), DL-473 / DL-476 (transitions after <c>DialogueEnded</c>, discarded on Aborted),
    /// DL-475 (two dialogue files; after Investigate the request starts again), DL-479 / DL-484 (safety steps, timeouts, recovery),
    /// DL-482 (staging), DL-483 (Branch A flag and Merit only after <c>CompleteTransfer</c> = Accepted).
    /// <list type="number">
    /// <item><b>Trigger:</b> station 1 arrival; the event waits (NotRun) until the player is seated, the mode is Gameplay and nothing is
    /// locked, no dialogue runs and Investigate is closed.</item>
    /// <item><b>Approach</b> (Cutscene mode): Báo appears at the nearest door of the player's car and walks to the stop point (seat anchor
    /// + configured offset). Arrival timeout: snap to the stop point.</item>
    /// <item><b>Dialogue:</b> <c>D1_BAO_INTRO</c>, then <c>D1_BAO_REQUEST</c> (with the choices). A dialogue is started on the next Tick
    /// and only when no other dialogue runs (DL-482 (4)).</item>
    /// <item><b>Commands</b> (recorded during the choice, run by the EventDirector after <c>DialogueEnded</c> = Completed):
    /// <c>BAO_GIVE_SEAT</c> (step table of SHARED_INTERFACES §12), <c>BAO_LEAVE</c>, <c>OPEN_INVESTIGATE</c> (on exit the request starts
    /// again), <c>SHOW_THOUGHT</c> (each text at most once; during a transfer it waits until the transfer has finished).</item>
    /// <item><b>Recovery</b> (Aborted dialogue or failure): discard requests, cancel or release the transfer, close Investigate and the
    /// event's thought, release the event's own mode handles, hide Báo, event Done (no retry). No StoryState / Merit rollback is needed.</item>
    /// </list>
    /// </summary>
    public sealed class BaoEventFlow : IDisposable
    {
        public static readonly NpcId Bao = new NpcId(NpcIds.Bao);
        public static readonly DialogueId IntroDialogue = new DialogueId("D1_BAO_INTRO");
        public static readonly DialogueId RequestDialogue = new DialogueId("D1_BAO_REQUEST");
        private static readonly SeatOccupant BaoOccupant = SeatOccupant.ForNpc(Bao);

        private readonly EventDirector _director;
        private readonly IDialogueRunner _runner;
        private readonly IStoryState _story;
        private readonly IMeritLedger _merit;
        private readonly SeatRegistry _seats;
        private readonly IPlayer _player;
        private readonly INpcMover _mover;
        private readonly IInvestigateSession _investigate;
        private readonly IThoughtView _thought;
        private readonly IGameState _gameState;
        private readonly EventConfig _config;
        private readonly Func<SeatId, float?> _nearestDoorX;
        private readonly Func<SeatId, float?> _nearestConnectorX;
        private readonly float _floorY;
        private readonly TrainJourney _journey;
        private readonly HashSet<string> _shownThoughts = new HashSet<string>(StringComparer.Ordinal);

        private SeatId _seat;
        private Vector2 _anchor;
        private GameModeHandle _cutscene;
        private DialogueId? _nextDialogue;
        private DialogueId? _ourDialogue;
        private string _queuedThought;
        private bool _thoughtShownByEvent;
        private float _timer;

        /// <param name="nearestDoorX">x of the door of the seat's car nearest to the seat (DL-482 (2)); null = the seat anchor.</param>
        /// <param name="nearestConnectorX">x of the connector of the seat's car nearest to the seat (DL-482 (5)); null = remove at once.</param>
        /// <param name="floorY">The NPC floor line (y of Báo's feet).</param>
        /// <param name="journey">Station time (DL-488): a completed refusal or Expose charges its configured cost once. Null = no time.</param>
        public BaoEventFlow(EventDirector director, IDialogueRunner runner, IStoryState story, IMeritLedger merit, SeatRegistry seats,
            IPlayer player, INpcMover mover, IInvestigateSession investigate, IThoughtView thought, IGameState gameState, EventConfig config,
            Func<SeatId, float?> nearestDoorX, Func<SeatId, float?> nearestConnectorX, float floorY, TrainJourney journey = null)
        {
            _director = director ?? throw new ArgumentNullException(nameof(director));
            _runner = runner ?? throw new ArgumentNullException(nameof(runner));
            _story = story ?? throw new ArgumentNullException(nameof(story));
            _merit = merit ?? throw new ArgumentNullException(nameof(merit));
            _seats = seats ?? throw new ArgumentNullException(nameof(seats));
            _player = player ?? throw new ArgumentNullException(nameof(player));
            _mover = mover ?? throw new ArgumentNullException(nameof(mover));
            _investigate = investigate ?? throw new ArgumentNullException(nameof(investigate));
            _thought = thought;
            _gameState = gameState ?? throw new ArgumentNullException(nameof(gameState));
            _config = config;
            _nearestDoorX = nearestDoorX ?? (_ => null);
            _nearestConnectorX = nearestConnectorX ?? (_ => null);
            _floorY = floorY;
            _journey = journey;

            _director.Register(new EventDefinition(EventIds.BaoSeatRequest, Begin, EventIds.BaoTriggerStation, canStart: CanStart));
            _director.RegisterDeferredCommand(new CommandId(CommandIds.BaoGiveSeat), _ => GiveSeat(), true);
            _director.RegisterDeferredCommand(new CommandId(CommandIds.BaoLeave), _ => StartLeave("left"), true);
            _director.RegisterDeferredCommand(new CommandId(CommandIds.OpenInvestigate), OpenInvestigate, false);
            _director.RegisterDeferredCommand(new CommandId(CommandIds.ShowThought), ShowThought, false);

            _runner.DialogueEnded += OnDialogueEnded;
            _mover.Arrived += OnArrived;
            _seats.SeatChanged += OnSeatChanged;
            _investigate.Exited += OnInvestigateExited;
        }

        /// <summary>The step the event is in (debug view and tests).</summary>
        public BaoEventStep Step { get; private set; } = BaoEventStep.Waiting;

        /// <summary>How the event ended ("seat given", "left", "aborted: …"); empty while it runs.</summary>
        public string Outcome { get; private set; } = string.Empty;

        public EventRunState State => _director.GetState(EventIds.BaoSeatRequest);

        /// <summary>Advances timers and starts a pending dialogue. Call every frame after the EventDirector's Tick.</summary>
        public void Tick(float deltaTime)
        {
            if (_nextDialogue.HasValue && !_runner.IsRunning && !_investigate.IsActive)
            {
                DialogueId dialogue = _nextDialogue.Value;
                _nextDialogue = null;
                StartDialogue(dialogue);
            }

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
            _seats.SeatChanged -= OnSeatChanged;
            _investigate.Exited -= OnInvestigateExited;
            ReleaseOwnHandles();
        }

        /// <summary>One line for the debug view.</summary>
        public string Describe() =>
            $"Báo event: {State}, step {Step}{(Outcome.Length > 0 ? ", outcome " + Outcome : string.Empty)}" +
            (_timer > 0f ? $", timeout in {_timer:0.0}s" : string.Empty);

        // ---------- Start and approach ----------

        /// <summary>Extra start condition set by the host (Day 1 events start only on day 1, Phase B). Null = always allowed.</summary>
        public Func<bool> StartAllowed { get; set; }

        private bool DayAllows() => StartAllowed == null || StartAllowed();

        /// <summary>Set by the host (user 2026-12-10): moves Báo's stop x to the nearest hand strap, so he stands holding one. Null = no snap.</summary>
        public Func<float, float> SnapStopX { get; set; }

        /// <summary>
        /// Set by the host (user 2026-12-10): called when the intro ends; returns true when it started something (the Investigate unlock
        /// window) that calls the given action once it ends, so the request waits for it. Null or false = the request starts at once.
        /// </summary>
        public Func<Action, bool> AfterIntro { get; set; }

        /// <summary>
        /// Boarding gate (user 2026-12-13): Báo enters through a door, so the event starts only while this holds (the host: not while
        /// the train brakes or stands with the doors still shut). The train waits at station 1 with open doors while the opening scene
        /// plays (<c>OutsideViewScroller.HoldAtStation</c>), so he still walks in through the door after it. Null = always.
        /// </summary>
        public Func<bool> DoorsReady { get; set; }

        private bool CanStart() => DayAllows() && (DoorsReady == null || DoorsReady()) &&
            _seats.TryGetPlayerSeat(out _) && _player.CurrentSeat.HasValue && _gameState.CurrentMode == GameMode.Gameplay
            && !_gameState.InputLock.IsLocked && !_runner.IsRunning && !_investigate.IsActive
            && SeatRequestRule.PlayerCarIsFull(_seats); // DL-505: no request while the car still has a free seat

        private void Begin()
        {
            if (!_seats.TryGetPlayerSeat(out _seat) || !_seats.TryGetAnchorPosition(_seat, out _anchor))
            {
                Recover("the player's seat is unknown");
                return;
            }

            _cutscene = _gameState.EnterMode(GameMode.Cutscene, this);
            float doorX = _nearestDoorX(_seat) ?? _anchor.x;
            float stopX = _anchor.x + Offset();
            if (SnapStopX != null)
            {
                stopX = SnapStopX(stopX);
            }

            Debug.Log($"[BaoEvent] Started: player on {_seat}; Báo enters at x {doorX:0.00} and walks to x {stopX:0.00}.");
            if (!_mover.Place(Bao, new Vector2(doorX, _floorY)) || !_mover.MoveTo(Bao, stopX))
            {
                Recover("Báo could not be placed");
                return;
            }

            Step = BaoEventStep.Approaching;
            _timer = ArrivalTimeout();
        }

        private void ArrivedAtStop()
        {
            _timer = 0f;
            ReleaseCutscene();
            Step = BaoEventStep.Intro;
            _nextDialogue = IntroDialogue;
        }

        // ---------- Dialogue ----------

        private void StartDialogue(DialogueId dialogue)
        {
            DialogueStartResult result = _runner.StartDialogue(dialogue, new DialogueContext(Bao, DialogueStartSource.EventDirector));
            switch (result)
            {
                case DialogueStartResult.Started:
                    _ourDialogue = dialogue;
                    Step = dialogue == IntroDialogue ? BaoEventStep.Intro : BaoEventStep.Request;
                    break;
                case DialogueStartResult.RejectedAlreadyRunning:
                    _nextDialogue = dialogue; // DL-482 (4): wait for DialogueEnded, then try again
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
                Step = BaoEventStep.SkillUnlock;
                if (AfterIntro == null || !AfterIntro(OnAfterIntroDone))
                {
                    OnAfterIntroDone();
                }
            }
            else
            {
                Step = BaoEventStep.AfterChoice; // the recorded command runs on the director's next Tick
            }
        }

        private void OnAfterIntroDone()
        {
            if (Step == BaoEventStep.SkillUnlock) // not after a recovery
            {
                Step = BaoEventStep.Intro;
                _nextDialogue = RequestDialogue;
            }
        }

        // ---------- Commands ----------

        private void OpenInvestigate(string argument)
        {
            var npc = new NpcId(argument);
            bool started = _investigate.Start(npc);
            if (npc != Bao)
            {
                // Another NPC's Investigate (Quân, the girl; DL-490, DL-491): its own flow reacts to Started / Exited. Báo is untouched.
                if (!started)
                {
                    Debug.LogWarning($"[BaoEvent] OPEN_INVESTIGATE '{argument}': Investigate did not start.");
                }

                return;
            }

            if (started)
            {
                Step = BaoEventStep.Investigating;
                return;
            }

            Debug.LogWarning($"[BaoEvent] OPEN_INVESTIGATE '{argument}': Investigate did not start; Báo's choices start again.");
            _nextDialogue = RequestDialogue;
        }

        private void OnInvestigateExited(NpcId npc)
        {
            if (npc == Bao && Step == BaoEventStep.Investigating)
            {
                Step = BaoEventStep.Request;
                _nextDialogue = RequestDialogue; // DL-475: after Investigate the request starts again
            }
        }

        private void ShowThought(string text)
        {
            if (string.IsNullOrEmpty(text) || !_shownThoughts.Add(text))
            {
                Debug.LogWarning($"[BaoEvent] SHOW_THOUGHT ignored: empty or already shown in this run ('{text}').");
                return;
            }

            if (Step == BaoEventStep.Transfer)
            {
                _queuedThought = text; // shown when the transfer has finished (SHARED_INTERFACES §12 step 6)
                return;
            }

            Show(text);
        }

        private void Show(string text)
        {
            if (_thought == null)
            {
                Debug.LogWarning("[BaoEvent] No thought view; thought skipped: " + text);
                return;
            }

            _thought.ShowThought(text);
            _thoughtShownByEvent = true;
        }

        // ---------- BAO_GIVE_SEAT (SHARED_INTERFACES §12 step table; DL-483) ----------

        private void GiveSeat()
        {
            // Step 1: nothing changed yet; on failure the player keeps the seat.
            if (!_seats.TryGetPlayerSeat(out SeatId current) || current != _seat || _seats.GetState(_seat) != SeatState.OccupiedByPlayer
                || !_seats.GetPendingTransfer(_seat).IsNone || !_mover.TryGetPosition(Bao, out _))
            {
                Recover("seat check failed before the transfer");
                return;
            }

            Step = BaoEventStep.Transfer;
            _cutscene = _gameState.EnterMode(GameMode.Cutscene, this);

            // Step 2.
            SeatRequestResult begin = _seats.BeginTransfer(_seat, BaoOccupant);
            if (begin != SeatRequestResult.Accepted)
            {
                Recover($"BeginTransfer {begin}");
                return;
            }

            // Step 3: the player stands up; its Release leaves the seat Reserved for Báo (DL-208).
            _player.RequestStandUp();
            _timer = Mathf.Max(0.1f, _config != null ? _config.StandUpTimeoutSeconds.Value : 5f);
            Debug.Log($"[BaoEvent] Transfer of {_seat} to Báo begun; waiting for the player to stand up.");
        }

        private void OnSeatChanged(SeatChangedArgs args)
        {
            if (Step != BaoEventStep.Transfer || _timer <= 0f || args.Seat != _seat || args.NewState != SeatState.Reserved
                || args.NewOccupant != BaoOccupant)
            {
                return;
            }

            WalkToSeat();
        }

        private void WalkToSeat()
        {
            // Step 4.
            _timer = 0f;
            if (_mover.MoveTo(Bao, _anchor.x))
            {
                Step = BaoEventStep.TransferWalk;
                _timer = ArrivalTimeout();
            }
            else
            {
                _mover.Place(Bao, new Vector2(_anchor.x, _floorY));
                CompleteTransfer();
            }
        }

        private void CompleteTransfer()
        {
            // Step 5: only an Accepted transfer counts as done (DL-479 (1)); then, and only then, the outcome is written (DL-483).
            _timer = 0f;
            SeatRequestResult result = _seats.CompleteTransfer(_seat, BaoOccupant);
            if (result != SeatRequestResult.Accepted)
            {
                Debug.LogWarning($"[BaoEvent] CompleteTransfer {result}: the seat is released and Báo leaves.");
                if (_seats.GetState(_seat) == SeatState.Reserved && _seats.GetOccupant(_seat) == BaoOccupant)
                {
                    _seats.Release(_seat, BaoOccupant);
                }

                ReleaseCutscene();
                _queuedThought = null;
                StartLeave("failed: transfer rejected");
                return;
            }

            _mover.Place(Bao, new Vector2(_anchor.x, _floorY));
            if (!_story.Set(StoryFlags.BaoSeatGiven, true))
            {
                Debug.LogError("[BaoEvent] D1_BAO_SEAT_GIVEN could not be set (configuration error); the transfer stays done.");
            }

            MeritAwardResult award = _merit.Award(MeritAwards.BaoSeatGiven);
            if (award == MeritAwardResult.UnknownAward)
            {
                Debug.LogError("[BaoEvent] D1_MERIT_BAO_SEAT_GIVEN is not configured; the transfer stays done.");
            }

            // Step 6.
            ReleaseCutscene();
            Finish("seat given");
            if (_queuedThought != null)
            {
                string thought = _queuedThought;
                _queuedThought = null;
                Show(thought);
            }
        }

        // ---------- BAO_LEAVE ----------

        private void StartLeave(string outcome)
        {
            Outcome = outcome;
            float? connector = _nearestConnectorX(_seat);
            Step = BaoEventStep.Leaving;
            if (connector.HasValue && _mover.MoveTo(Bao, connector.Value))
            {
                _timer = ArrivalTimeout();
                return;
            }

            _mover.Remove(Bao);
            Finish(outcome);
        }

        // ---------- Arrivals, timeouts ----------

        private void OnArrived(NpcId npc)
        {
            if (npc != Bao)
            {
                return;
            }

            switch (Step)
            {
                case BaoEventStep.Approaching:
                    ArrivedAtStop();
                    break;
                case BaoEventStep.TransferWalk:
                    CompleteTransfer();
                    break;
                case BaoEventStep.Leaving:
                    _timer = 0f;
                    _mover.Remove(Bao);
                    Finish(Outcome.Length > 0 ? Outcome : "left");
                    break;
            }
        }

        private void OnTimeout()
        {
            switch (Step)
            {
                case BaoEventStep.Approaching:
                    Debug.LogWarning("[BaoEvent] Approach timed out; Báo is placed at the stop point.");
                    _mover.Place(Bao, new Vector2(SnapStopX != null ? SnapStopX(_anchor.x + Offset()) : _anchor.x + Offset(), _floorY));
                    ArrivedAtStop();
                    break;
                case BaoEventStep.Transfer:
                    if (_seats.GetState(_seat) == SeatState.Reserved && _seats.GetOccupant(_seat) == BaoOccupant)
                    {
                        WalkToSeat(); // the Release arrived without a SeatChanged we could see
                        break;
                    }

                    Debug.LogWarning("[BaoEvent] The player did not stand up in time; the transfer is cancelled.");
                    _seats.CancelTransfer(_seat, BaoOccupant);
                    Recover("stand-up timeout");
                    break;
                case BaoEventStep.TransferWalk:
                    Debug.LogWarning("[BaoEvent] Walk to the seat timed out; Báo is placed at the seat anchor.");
                    _mover.Place(Bao, new Vector2(_anchor.x, _floorY));
                    CompleteTransfer();
                    break;
                case BaoEventStep.Leaving:
                    _mover.Remove(Bao);
                    Finish(Outcome.Length > 0 ? Outcome : "left");
                    break;
            }
        }

        // ---------- End, recovery ----------

        private void Finish(string outcome)
        {
            _timer = 0f;
            Outcome = outcome;
            Step = BaoEventStep.Done;
            ReleaseOwnHandles();
            if (State == EventRunState.Running)
            {
                _director.Complete(EventIds.BaoSeatRequest, outcome);
            }

            ChargeStationTime(outcome);
        }

        /// <summary>
        /// Station time for Báo's completed outcomes (DL-488): refusal and Expose charge their configured cost once, after Báo has left and
        /// the event is Done (so the next station's events see Báo finished). Giving the seat, a failed transfer and recovery charge nothing.
        /// </summary>
        private void ChargeStationTime(string outcome)
        {
            if (_journey == null || outcome != "left")
            {
                return;
            }

            bool exposed = _story.Get(StoryFlags.BaoExposed);
            if (!exposed && !_story.Get(StoryFlags.BaoSeatRefused))
            {
                return;
            }

            int cost = exposed
                ? EventConfig.Stations(_config, c => c.BaoExposeStationCost, 1)
                : EventConfig.Stations(_config, c => c.BaoRefuseStationCost, 1);
            if (cost > 0)
            {
                _journey.Spend(cost, exposed ? "Báo: vạch trần" : "Báo: từ chối nhường ghế", EventIds.BaoSeatRequest);
            }
        }

        /// <summary>Safe state after an abort or a failure (DL-476, SHARED_INTERFACES §12 recovery list). No retry.</summary>
        private void Recover(string reason)
        {
            Debug.LogWarning("[BaoEvent] Recovery: " + reason);
            _timer = 0f;
            _nextDialogue = null;
            _queuedThought = null;
            _director.DiscardRequests("Báo event recovery: " + reason);
            if (_seat.IsValid)
            {
                if (_seats.GetPendingTransfer(_seat) == BaoOccupant)
                {
                    _seats.CancelTransfer(_seat, BaoOccupant);
                }

                if (_seats.GetState(_seat) == SeatState.Reserved && _seats.GetOccupant(_seat) == BaoOccupant)
                {
                    _seats.Release(_seat, BaoOccupant);
                }
            }

            if (_investigate.IsActive)
            {
                _investigate.Exit();
            }

            if (_thoughtShownByEvent && _thought != null && _thought.IsShowing)
            {
                _thought.Hide();
            }

            _mover.Stop(Bao);
            _mover.Remove(Bao);
            Finish("aborted: " + reason);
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

        private float Offset() => _config != null ? _config.BaoStopOffsetX.Value : 0f;

        private float ArrivalTimeout() => Mathf.Max(0.1f, _config != null ? _config.ArrivalTimeoutSeconds.Value : 10f);
    }
}
