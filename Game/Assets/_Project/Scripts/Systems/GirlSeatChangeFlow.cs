using System;
using System.Collections.Generic;
using CongQuaExpress.Core;
using CongQuaExpress.Dialogue;
using CongQuaExpress.Interaction;
using CongQuaExpress.NPC;
using CongQuaExpress.Train;
using CongQuaExpress.UI;
using UnityEngine;

namespace CongQuaExpress.Systems
{
    /// <summary>
    /// The girl with the pink hair clip changes her seat after the warning (GDD §8.3 "Cô gái chủ động sang nói chuyện với Quân";
    /// event <c>D1-I04</c>; DL-491, corrected by DL-494). Plain C#; built and ticked by the <see cref="StorySystemsHost"/>.
    /// <list type="number">
    /// <item><b>Start:</b> the warning choice records <c>GIRL_CONFRONT_QUAN</c> (argument: the protagonist's closing thought). After the
    /// warning dialogue completed, the event is triggered; it starts when the mode is Gameplay, nothing is locked, no dialogue runs and
    /// Investigate is closed.</item>
    /// <item><b>Destination:</b> exactly the configured seat beside Quân (<see cref="EventConfig.QuanStandSeat"/>, T1-09). There is no
    /// other seat and no "stand beside him" substitute. If the girl is not seated, Quân is not in the train, or the destination is not
    /// Free, the event <b>fails</b> before anything changes: she keeps her seat, no confrontation, no time ("failed: …").</item>
    /// <item><b>Seat change</b> (Cutscene mode, camera framed on the destination): her old seat is released (Free), the destination is
    /// Reserved for her (nobody else can take it while she walks), she walks there (timeout: placed), then occupies it
    /// (<c>OccupiedByNpc</c>). If the destination cannot be occupied, she goes back to her old seat when it is still Free and the event
    /// fails. She never holds two seats and no seat is left Reserved.</item>
    /// <item><b>Listening (PROPOSED, DL-502):</b> once she sits, the protagonist stands up and thinks <see cref="ListenThought"/>; the
    /// confrontation starts only when the player clicks the girl or Quân (<see cref="TryListen"/>).</item>
    /// <item><b>Confrontation:</b> <c>D1_GIRL_CONFRONT</c>, then the closing thought; afterwards every free seat of her carriage is
    /// taken by background passengers (<see cref="CarriageFilled"/>, PROPOSED, DL-502). No Merit (GDD §11.2 "Xem cảnh đối thoại Quân: 0").</item>
    /// <item><b>Time:</b> once the confrontation completed, the configured station cost is charged once (PROPOSED, DL-491). A failure or
    /// an aborted confrontation charges nothing; a seat change that already happened stays.</item>
    /// </list>
    /// </summary>
    public sealed class GirlSeatChangeFlow : IDisposable
    {
        public static readonly NpcId Girl = new NpcId(NpcIds.PinkHairGirl);
        public static readonly DialogueId ConfrontDialogue = new DialogueId("D1_GIRL_CONFRONT");
        private static readonly SeatOccupant GirlOccupant = SeatOccupant.ForNpc(Girl);

        /// <summary>The protagonist's thought after she sat down (PROPOSED wording, DL-502).</summary>
        public const string ListenThought = "Mình cũng tò mò không biết cô ấy sẽ xử lý tên kia thế nào. Lại gần nghe thử xem.";

        /// <summary>Prefix of the background passengers' occupant IDs (<c>NPC_CROWD_T1-04</c>).</summary>
        public const string CrowdPrefix = "NPC_CROWD_";

        private readonly EventDirector _director;
        private readonly IDialogueRunner _runner;
        private readonly SeatRegistry _seats;
        private readonly INpcMover _mover;
        private readonly IInvestigateSession _investigate;
        private readonly IThoughtView _thought;
        private readonly IGameState _gameState;
        private readonly EventConfig _config;
        private readonly TrainJourney _journey;
        private readonly ICameraOverride _camera;
        private readonly float _viewCenterY;
        private readonly float _floorY;
        private readonly Action _standUp;

        private string _closingThought = string.Empty;
        private SeatId _oldSeat;
        private SeatId _target;
        private float _targetX;
        private GameModeHandle _cutscene;
        private IDisposable _cameraHandle;
        private bool _startDialogue;
        private bool _dialogueOurs;
        private float _timer;

        /// <param name="camera">Optional camera override (<c>CameraRig.Overrides</c>): frames the destination during the seat change and
        /// the confrontation, so the player sees her sit down. Null = the camera keeps following the player.</param>
        /// <param name="viewCenterY">Camera centre height for that framing (CameraConfig view centre).</param>
        public GirlSeatChangeFlow(EventDirector director, IDialogueRunner runner, SeatRegistry seats, INpcMover mover,
            IInvestigateSession investigate, IThoughtView thought, IGameState gameState, EventConfig config, TrainJourney journey, float floorY,
            ICameraOverride camera = null, float viewCenterY = 0f, Action standUp = null)
        {
            _standUp = standUp;
            _director = director ?? throw new ArgumentNullException(nameof(director));
            _runner = runner ?? throw new ArgumentNullException(nameof(runner));
            _seats = seats ?? throw new ArgumentNullException(nameof(seats));
            _mover = mover ?? throw new ArgumentNullException(nameof(mover));
            _investigate = investigate ?? throw new ArgumentNullException(nameof(investigate));
            _thought = thought;
            _gameState = gameState ?? throw new ArgumentNullException(nameof(gameState));
            _config = config;
            _journey = journey;
            _floorY = floorY;
            _camera = camera;
            _viewCenterY = viewCenterY;

            _director.Register(new EventDefinition(EventIds.GirlSeatChange, Begin, canStart: CanStart));
            _director.RegisterDeferredCommand(new CommandId(CommandIds.GirlConfrontQuan), OnConfrontCommand, true);
            _runner.DialogueEnded += OnDialogueEnded;
            _mover.Arrived += OnArrived;
        }

        public GirlSeatChangeStep Step { get; private set; } = GirlSeatChangeStep.Idle;

        public string Outcome { get; private set; } = string.Empty;

        /// <summary>The seat she moved to; invalid until she occupies the destination.</summary>
        public SeatId TargetSeat => _target;

        public EventRunState State => _director.GetState(EventIds.GirlSeatChange);

        /// <summary>True while the scene waits for the player to click the girl or Quân.</summary>
        public bool IsAwaitingPlayer => Step == GirlSeatChangeStep.AwaitingPlayer;

        /// <summary>Raised after the confrontation with the seats given to background passengers (seat, occupant).</summary>
        public event Action<IReadOnlyList<KeyValuePair<SeatId, SeatOccupant>>> CarriageFilled;

        /// <summary>
        /// A click on <paramref name="npc"/>. While the scene waits for the player, a click on the girl or Quân starts the confrontation
        /// and returns true (the click is consumed); otherwise false.
        /// </summary>
        public bool TryListen(NpcId npc)
        {
            if (Step != GirlSeatChangeStep.AwaitingPlayer || (npc != Girl && npc != QuanEventFlow.Quan) || _runner.IsRunning || _investigate.IsActive)
            {
                return false;
            }

            Step = GirlSeatChangeStep.Confrontation;
            FrameCamera(_targetX);
            StartConfrontation();
            return true;
        }

        /// <summary>The destination seat from the configuration (T1-09); invalid when not configured.</summary>
        public SeatId DestinationSeat
        {
            get
            {
                string name = _config != null ? _config.QuanStandSeat : string.Empty;
                return string.IsNullOrWhiteSpace(name) ? default : new SeatId(name);
            }
        }

        public void Tick(float deltaTime)
        {
            if (_startDialogue && !_runner.IsRunning && !_investigate.IsActive)
            {
                _startDialogue = false;
                StartConfrontation();
            }

            if (_timer <= 0f || !(deltaTime > 0f))
            {
                return;
            }

            _timer -= deltaTime;
            if (_timer <= 0f && Step == GirlSeatChangeStep.Walking)
            {
                _timer = 0f;
                Debug.LogWarning("[GirlSeatChange] Walk timed out; the girl is placed at the destination seat.");
                _mover.Place(Girl, new Vector2(_targetX, _floorY));
                Arrived();
            }
        }

        public void Dispose()
        {
            _runner.DialogueEnded -= OnDialogueEnded;
            _mover.Arrived -= OnArrived;
            ReleaseOwnHandles();
        }

        public string Describe() =>
            $"Girl seat change: {State}, step {Step}{(Outcome.Length > 0 ? ", outcome " + Outcome : string.Empty)}" +
            (_target.IsValid ? $", seat {_target}" : string.Empty);

        private void OnConfrontCommand(string closingThought)
        {
            _closingThought = closingThought ?? string.Empty;
            Step = GirlSeatChangeStep.Waiting;
            _director.Trigger(EventIds.GirlSeatChange);
        }

        private bool CanStart() =>
            _gameState.CurrentMode == GameMode.Gameplay && !_gameState.InputLock.IsLocked && !_runner.IsRunning && !_investigate.IsActive;

        private void Begin()
        {
            SeatId destination = DestinationSeat;
            if (!destination.IsValid || !_seats.IsRegistered(destination) || !_seats.TryGetAnchorPosition(destination, out Vector2 anchor))
            {
                Fail("the destination seat is not configured");
                return;
            }

            if (!_seats.TryGetSeatOf(GirlOccupant, out _oldSeat) || _seats.GetOccupant(_oldSeat) != GirlOccupant
                || _seats.GetState(_oldSeat) != SeatState.OccupiedByNpc)
            {
                Fail("the girl is not seated");
                return;
            }

            if (!_mover.TryGetPosition(QuanEventFlow.Quan, out _) || !_mover.TryGetPosition(Girl, out _))
            {
                Fail("Quân or the girl is not in the train");
                return;
            }

            if (_seats.GetState(destination) != SeatState.Free)
            {
                // Checked before anything changes: she keeps her seat, nothing is pretended.
                Fail($"{destination} is not free ({_seats.GetState(destination)}, {_seats.GetOccupant(destination)})");
                return;
            }

            // Old seat first (she may hold only one seat), then the reservation of the destination.
            _seats.Release(_oldSeat, GirlOccupant);
            if (_seats.Reserve(destination, GirlOccupant) != SeatRequestResult.Accepted)
            {
                _seats.TryOccupy(_oldSeat, GirlOccupant);
                Fail($"{destination} could not be reserved");
                return;
            }

            _targetX = anchor.x;
            _cutscene = _gameState.EnterMode(GameMode.Cutscene, this);
            FrameCamera(anchor.x);
            Debug.Log($"[GirlSeatChange] The girl leaves {_oldSeat} and goes to {destination} at x {_targetX:0.00}.");
            if (_mover.MoveTo(Girl, _targetX))
            {
                Step = GirlSeatChangeStep.Walking;
                _timer = Mathf.Max(0.1f, _config != null ? _config.ArrivalTimeoutSeconds.Value : 10f);
                return;
            }

            _mover.Place(Girl, new Vector2(_targetX, _floorY));
            Arrived();
        }

        private void OnArrived(NpcId npc)
        {
            if (npc == Girl && Step == GirlSeatChangeStep.Walking)
            {
                Arrived();
            }
        }

        private void Arrived()
        {
            _timer = 0f;
            SeatId destination = DestinationSeat;
            SeatRequestResult result = _seats.TryOccupy(destination, GirlOccupant);
            if (result != SeatRequestResult.Accepted)
            {
                if (_seats.GetState(destination) == SeatState.Reserved && _seats.GetOccupant(destination) == GirlOccupant)
                {
                    _seats.Release(destination, GirlOccupant);
                }

                bool back = _seats.TryOccupy(_oldSeat, GirlOccupant) == SeatRequestResult.Accepted
                    && _seats.TryGetAnchorPosition(_oldSeat, out Vector2 oldAnchor) && _mover.Place(Girl, new Vector2(oldAnchor.x, _floorY));
                Fail($"{destination} could not be occupied ({result}); " + (back ? $"she is back on {_oldSeat}" : "her old seat is taken, she stands"));
                return;
            }

            _target = destination;
            _mover.Place(Girl, new Vector2(_targetX, _floorY));
            ReleaseCutscene();
            _cameraHandle?.Dispose();
            _cameraHandle = null;
            Step = GirlSeatChangeStep.AwaitingPlayer;
            _standUp?.Invoke();
            _thought?.ShowThought(ListenThought);
            Debug.Log("[GirlSeatChange] She sits beside Quân; waiting for the player to click her or Quân.");
        }

        private void StartConfrontation()
        {
            DialogueStartResult result = _runner.StartDialogue(ConfrontDialogue, new DialogueContext(Girl, DialogueStartSource.EventDirector));
            if (result == DialogueStartResult.Started)
            {
                _dialogueOurs = true;
            }
            else if (result == DialogueStartResult.RejectedAlreadyRunning)
            {
                _startDialogue = true;
            }
            else
            {
                Fail($"confrontation could not start ({result})");
            }
        }

        private void OnDialogueEnded(DialogueEndedArgs args)
        {
            if (!_dialogueOurs || args.Dialogue != ConfrontDialogue)
            {
                return;
            }

            _dialogueOurs = false;
            if (args.Reason == DialogueEndReason.Aborted)
            {
                Fail("confrontation aborted");
                return;
            }

            if (_closingThought.Length > 0 && _thought != null)
            {
                _thought.ShowThought(_closingThought);
            }

            Finish("seat changed");
            FillCarriage();
            int cost = EventConfig.Stations(_config, c => c.GirlSeatChangeStationCost, 1);
            if (_journey != null && cost > 0)
            {
                _journey.Spend(cost, "Cô gái đổi chỗ sang ngồi cạnh Quân", EventIds.GirlSeatChange);
            }
        }

        private void FillCarriage()
        {
            string name = _target.Value;
            int dash = name.IndexOf('-');
            string carriage = dash > 0 ? name.Substring(0, dash + 1) : string.Empty;
            var filled = new List<KeyValuePair<SeatId, SeatOccupant>>();
            foreach (SeatId seat in _seats.Seats)
            {
                if (carriage.Length == 0 || !seat.Value.StartsWith(carriage, StringComparison.Ordinal) || _seats.GetState(seat) != SeatState.Free)
                {
                    continue;
                }

                SeatOccupant passenger = SeatOccupant.ForNpc(new NpcId(CrowdPrefix + seat.Value));
                if (_seats.PlaceInitial(seat, passenger, false) == SeatRequestResult.Accepted)
                {
                    filled.Add(new KeyValuePair<SeatId, SeatOccupant>(seat, passenger));
                }
            }

            Debug.Log($"[GirlSeatChange] Station change: {filled.Count} passengers take the free seats of carriage {carriage.TrimEnd('-')}.");
            if (filled.Count > 0)
            {
                CarriageFilled?.Invoke(filled);
            }
        }

        private void FrameCamera(float seatX)
        {
            if (_camera == null || _cameraHandle != null)
            {
                return;
            }

            float centerX = _mover.TryGetPosition(QuanEventFlow.Quan, out Vector2 quan) ? (quan.x + seatX) * 0.5f : seatX;
            try
            {
                _cameraHandle = _camera.Push(new CameraView(new Vector2(centerX, _viewCenterY)), this);
            }
            catch (Exception exception)
            {
                Debug.LogException(exception);
            }
        }

        private void Fail(string reason)
        {
            Debug.LogWarning("[GirlSeatChange] Failed: " + reason + "; no time is charged.");
            Finish("failed: " + reason);
        }

        private void Finish(string outcome)
        {
            _timer = 0f;
            _startDialogue = false;
            Outcome = outcome;
            Step = GirlSeatChangeStep.Done;
            ReleaseOwnHandles();
            if (State == EventRunState.Running)
            {
                _director.Complete(EventIds.GirlSeatChange, outcome);
            }
        }

        private void ReleaseCutscene()
        {
            _cutscene?.Dispose();
            _cutscene = null;
        }

        private void ReleaseOwnHandles()
        {
            ReleaseCutscene();
            _cameraHandle?.Dispose();
            _cameraHandle = null;
            _gameState.ExitAllOwnedBy(this);
            _gameState.InputLock.ReleaseAllOwnedBy(this);
        }
    }
}
