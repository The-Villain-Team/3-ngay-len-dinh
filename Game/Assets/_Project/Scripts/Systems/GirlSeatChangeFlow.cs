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
    /// <item><b>Destination (user decision, DL-505; replaces DL-494):</b> Nhi <b>stands</b> beside the standing Quân, at Quân's position
    /// + <see cref="EventConfig.GirlStandOffsetX"/>; no seat is needed, so the car can be full. If she is not seated or Quân is not in the
    /// train, the event <b>fails</b> before anything changes: she keeps her seat, no confrontation, no time ("failed: …").</item>
    /// <item><b>Moving</b> (Cutscene mode, camera framed between them): her old seat is released (Free), she walks to the standing point
    /// (timeout: placed). She holds no seat afterwards.</item>
    /// <item><b>Listening (PROPOSED, DL-502):</b> once she stands beside him, the protagonist stands up and thinks <see cref="ListenThought"/>; the
    /// confrontation starts only when the player clicks the girl or Quân (<see cref="TryListen"/>).</item>
    /// <item><b>Quân seated beside her</b> (he took the free seat himself, user 2026-12-12): she first asks him to come and talk
    /// (<see cref="CallDialogue"/>); then both leave their seats, Quân walks to his stop point (seat + <see cref="EventConfig.QuanStopOffsetX"/>)
    /// and she stands beside him as above.</item>
    /// <item><b>Talk spot</b> (user 2026-12-13, PROPOSED): with a <see cref="TalkSpotX"/> provider (the host: an open floor spot of her carriage,
    /// away from her seat and from other NPCs), Quân and Nhi both walk there and stand <see cref="EventConfig.GirlStandOffsetX"/> apart,
    /// centred on it, instead of stopping in front of the seats; null = the positions above.</item>
    /// <item><b>Confrontation</b> (user 2026-12-12): <c>D1_GIRL_CONFRONT</c> (first part) → the configured station cost is charged once and
    /// every free seat of her carriage is taken by background passengers (<see cref="CarriageFilled"/>) while the player listens →
    /// <c>D1_GIRL_CONFRONT_END</c>, then the closing thought. No Merit (GDD §11.2 "Xem cảnh đối thoại Quân: 0"). A failure or an
    /// aborted first part charges nothing; a seat change that already happened stays.</item>
    /// </list>
    /// </summary>
    public sealed class GirlSeatChangeFlow : IDisposable
    {
        public static readonly NpcId Girl = new NpcId(NpcIds.PinkHairGirl);
        public static readonly DialogueId ConfrontDialogue = new DialogueId("D1_GIRL_CONFRONT");
        public static readonly DialogueId ConfrontEndDialogue = new DialogueId("D1_GIRL_CONFRONT_END");
        public static readonly DialogueId CallDialogue = new DialogueId("D1_GIRL_CALL_QUAN");
        private static readonly SeatOccupant QuanOccupant = SeatOccupant.ForNpc(QuanEventFlow.Quan);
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
        private float _targetX;
        private GameModeHandle _cutscene;
        private IDisposable _cameraHandle;
        private DialogueId? _startDialogue;
        private DialogueId? _dialogueOurs;
        private float? _quanTargetX;
        private float _timer;
        private bool _girlArrived;
        private bool _quanWalking;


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

        /// <summary>The seat she left; invalid until she leaves it.</summary>
        public SeatId OldSeat => _oldSeat;

        /// <summary>Her standing point beside Quân (x); valid once she started moving.</summary>
        public float StandX => _targetX;

        public EventRunState State => _director.GetState(EventIds.GirlSeatChange);

        /// <summary>
        /// Talk spot provider (user 2026-12-13): x of the spot where Nhi and Quân talk, for Nhi's seat; null result or no provider = the
        /// old positions (she stands beside Quân).
        /// </summary>
        public Func<SeatId, float?> TalkSpotX { get; set; }

        /// <summary>At a talk spot they stand this many times <see cref="EventConfig.GirlStandOffsetX"/> apart (user 2026-12-13: a bit
        /// farther apart). PROPOSED.</summary>
        public const float TalkSpotGapScale = 1.5f;

        /// <summary>
        /// Where Quân stands at a talk spot centred on <paramref name="spotX"/> (Nhi stands <see cref="EventConfig.GirlStandOffsetX"/> ×
        /// <see cref="TalkSpotGapScale"/> from him). <see cref="QuanEventFlow"/> sends him there when he steps aside (user 2026-12-13: one
        /// spot only), so the talk later starts without him walking again.
        /// </summary>
        public static float QuanXAtTalkSpot(float spotX, EventConfig config) =>
            spotX - (config != null ? config.GirlStandOffsetX.Value : EventConfig.DefaultGirlStandOffsetX) * TalkSpotGapScale * 0.5f;

        /// <summary>Quân's standing point for the talk (x); null until the pair starts moving.</summary>
        public float? QuanStandX => _quanTargetX;

        /// <summary>True while Nhi and Quân stand at their talk spot (waiting for the player, or talking): they face each other.</summary>
        public bool IsPairTalking => Step == GirlSeatChangeStep.AwaitingPlayer || Step == GirlSeatChangeStep.Confrontation;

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
            StartOwnDialogue(ConfrontDialogue);
            return true;
        }

        public void Tick(float deltaTime)
        {
            if (_startDialogue.HasValue && !_runner.IsRunning && !_investigate.IsActive)
            {
                DialogueId dialogue = _startDialogue.Value;
                _startDialogue = null;
                StartOwnDialogue(dialogue);
            }

            if (_timer <= 0f || !(deltaTime > 0f))
            {
                return;
            }

            _timer -= deltaTime;
            if (_timer <= 0f && Step == GirlSeatChangeStep.Walking)
            {
                _timer = 0f;
                Debug.LogWarning("[GirlSeatChange] Walk timed out; Nhi and Quân are placed at their talk spot.");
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
            (_oldSeat.IsValid ? $", left {_oldSeat}" : string.Empty);

        private void OnConfrontCommand(string closingThought)
        {
            _closingThought = closingThought ?? string.Empty;
            Step = GirlSeatChangeStep.Waiting;
            _director.Trigger(EventIds.GirlSeatChange);
        }

        /// <summary>Extra start condition set by the host (Day 1 events start only on day 1, Phase B). Null = always allowed.</summary>
        public Func<bool> StartAllowed { get; set; }

        private bool DayAllows() => StartAllowed == null || StartAllowed();

        private bool CanStart() => DayAllows() &&
            _gameState.CurrentMode == GameMode.Gameplay && !_gameState.InputLock.IsLocked && !_runner.IsRunning && !_investigate.IsActive;

        private void Begin()
        {
            if (!_seats.TryGetSeatOf(GirlOccupant, out _oldSeat) || _seats.GetOccupant(_oldSeat) != GirlOccupant
                || _seats.GetState(_oldSeat) != SeatState.OccupiedByNpc)
            {
                Fail("the girl is not seated");
                return;
            }

            if (!_mover.TryGetPosition(QuanEventFlow.Quan, out Vector2 quan) || !_mover.TryGetPosition(Girl, out _))
            {
                Fail("Quân or the girl is not in the train");
                return;
            }

            if (_seats.TryGetSeatOf(QuanOccupant, out _))
            {
                Step = GirlSeatChangeStep.CallingQuan;
                StartOwnDialogue(CallDialogue);
                return;
            }

            MovePair(quan.x);
        }

        /// <summary>After <see cref="CallDialogue"/>: Quân leaves his seat for his stop point, then she follows.</summary>
        private void CallQuanOut()
        {
            if (!_seats.TryGetSeatOf(QuanOccupant, out SeatId quanSeat) || !_seats.TryGetAnchorPosition(quanSeat, out Vector2 anchor)
                || !_mover.TryGetPosition(QuanEventFlow.Quan, out _))
            {
                Fail("Quân is no longer seated");
                return;
            }

            _seats.Release(quanSeat, QuanOccupant);
            Debug.Log($"[GirlSeatChange] Quân leaves {quanSeat}.");
            MovePair(anchor.x + (_config != null ? _config.QuanStopOffsetX.Value : 1.85f));
        }

        /// <summary>
        /// Nhi leaves her seat; she and Quân walk to the talk spot (<c>talkSpotX</c>), or, without one, she walks to stand beside Quân at
        /// <paramref name="quanX"/> (user 2026-12-13: they talk where they cover no other NPC, away from the seat).
        /// </summary>
        private void MovePair(float quanX)
        {
            float offset = _config != null ? _config.GirlStandOffsetX.Value : EventConfig.DefaultGirlStandOffsetX;
            float? spot = TalkSpotX?.Invoke(_oldSeat);
            if (spot.HasValue)
            {
                offset *= TalkSpotGapScale;
                quanX = QuanXAtTalkSpot(spot.Value, _config);
            }

            _quanTargetX = quanX;
            _targetX = quanX + offset;
            _girlArrived = false;
            _quanWalking = false;
            _seats.Release(_oldSeat, GirlOccupant);
            _cutscene = _gameState.EnterMode(GameMode.Cutscene, this);
            FrameCameraAt((quanX + _targetX) * 0.5f);
            Debug.Log($"[GirlSeatChange] Nhi leaves {_oldSeat}; she stands at x {_targetX:0.00}, Quân at x {quanX:0.00}" +
                (spot.HasValue ? " (talk spot)." : "."));
            if (_mover.TryGetPosition(QuanEventFlow.Quan, out Vector2 quan) && Mathf.Abs(quan.x - quanX) > 0.05f)
            {
                _quanWalking = _mover.MoveTo(QuanEventFlow.Quan, quanX);
                if (!_quanWalking)
                {
                    _mover.Place(QuanEventFlow.Quan, new Vector2(quanX, _floorY));
                }
            }

            Step = GirlSeatChangeStep.Walking;
            if (_mover.MoveTo(Girl, _targetX))
            {
                _timer = Mathf.Max(0.1f, _config != null ? _config.ArrivalTimeoutSeconds.Value : 10f);
                return;
            }

            _mover.Place(Girl, new Vector2(_targetX, _floorY));
            Arrived();
        }

        private void OnArrived(NpcId npc)
        {
            if (Step != GirlSeatChangeStep.Walking)
            {
                return;
            }

            if (npc == Girl)
            {
                _girlArrived = true;
            }
            else if (npc == QuanEventFlow.Quan)
            {
                _quanWalking = false;
            }
            else
            {
                return;
            }

            if (_girlArrived && !_quanWalking)
            {
                Arrived();
            }
        }

        private void Arrived()
        {
            _timer = 0f;
            _quanWalking = false;
            _mover.Place(Girl, new Vector2(_targetX, _floorY));
            if (_quanTargetX.HasValue)
            {
                _mover.Place(QuanEventFlow.Quan, new Vector2(_quanTargetX.Value, _floorY));
            }

            ReleaseCutscene();
            _cameraHandle?.Dispose();
            _cameraHandle = null;
            Step = GirlSeatChangeStep.AwaitingPlayer;
            _standUp?.Invoke();
            _thought?.ShowThought(ListenThought);
            Debug.Log("[GirlSeatChange] Nhi stands beside Quân; waiting for the player to click her or Quân.");
        }

        private void StartOwnDialogue(DialogueId dialogue)
        {
            DialogueStartResult result = _runner.StartDialogue(dialogue, new DialogueContext(Girl, DialogueStartSource.EventDirector));
            if (result == DialogueStartResult.Started)
            {
                _dialogueOurs = dialogue;
            }
            else if (result == DialogueStartResult.RejectedAlreadyRunning)
            {
                _startDialogue = dialogue;
            }
            else
            {
                Fail($"dialogue '{dialogue}' could not start ({result})");
            }
        }

        private void OnDialogueEnded(DialogueEndedArgs args)
        {
            if (!_dialogueOurs.HasValue || args.Dialogue != _dialogueOurs.Value)
            {
                return;
            }

            _dialogueOurs = null;
            if (args.Dialogue == CallDialogue)
            {
                if (args.Reason == DialogueEndReason.Aborted)
                {
                    Fail("the call to Quân was aborted");
                    return;
                }

                CallQuanOut();
                return;
            }

            if (args.Dialogue == ConfrontDialogue)
            {
                if (args.Reason == DialogueEndReason.Aborted)
                {
                    Fail("confrontation aborted");
                    return;
                }

                // User 2026-12-12: the train reaches the next station while the player listens.
                int cost = EventConfig.Stations(_config, c => c.GirlSeatChangeStationCost, 1);
                if (_journey != null && cost > 0)
                {
                    _journey.Spend(cost, "Nhi sang đứng cạnh Quân", EventIds.GirlSeatChange);
                }

                FillCarriage();
                StartOwnDialogue(ConfrontEndDialogue);
                return;
            }

            if (args.Reason != DialogueEndReason.Aborted && _closingThought.Length > 0 && _thought != null)
            {
                _thought.ShowThought(_closingThought);
            }

            Finish(args.Reason == DialogueEndReason.Aborted ? "seat changed (ending aborted)" : "seat changed");
        }

        private void FillCarriage()
        {
            string name = _oldSeat.Value;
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
            FrameCameraAt(_mover.TryGetPosition(QuanEventFlow.Quan, out Vector2 quan) ? (quan.x + seatX) * 0.5f : seatX);
        }

        private void FrameCameraAt(float centerX)
        {
            if (_camera == null || _cameraHandle != null)
            {
                return;
            }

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
            _startDialogue = null;
            _quanWalking = false;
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
