using System;
using CongQuaExpress.Core;
using CongQuaExpress.Train;
using UnityEngine;
using UnityEngine.InputSystem;

namespace CongQuaExpress.Player
{
    /// <summary>
    /// The protagonist (P1-12 movement and collision, P1-13 state and hold-to-stand, P1-14 sit/stand on seats), implementing
    /// <see cref="IPlayer"/>.
    /// <list type="bullet">
    /// <item>Keyboard movement (DL-566, user 2026-12-10, replaces DL-529 / DL-565 mouse walking): A/D (or arrows) held = walk, W pressed =
    /// stand up, S pressed = sit on the nearest Free seat within <c>SitReach</c> (through <see cref="RequestSit"/>, so the seat-change cost
    /// prompt still asks). Input Actions <c>Move</c> / <c>Stand</c> / <c>Sit</c>; without them the keys are read directly.</item>
    /// <item>The mouse is for interaction: <c>PointerPicker</c> calls <see cref="TryStandFromInput"/> (click on the seated player) and
    /// <see cref="RequestSitFromPointer"/> (click on a seat = prompt, then <see cref="ApproachAndSit"/>, DL-565).</item>
    /// <item>Moves horizontally only, while standing (DL-202, DL-203). No depth movement, so no diagonal.
    /// Speed = config speed (stamina removed, DL-505). A kinematic body casts against layer <c>World</c> (end walls), so the
    /// player cannot pass through the train ends; the floor height is fixed (TA-07 recommendation).</item>
    /// <item>The stand hold kept for the configured threshold while seated starts the stand-up (DL-203, DL-407); the StandingUp lock is
    /// held for the stand-up duration; on completion the player calls <c>ISeatSystem.Release</c>, which is the
    /// "stand-up completed" signal (SHARED_INTERFACES §1). Player never writes occupancy itself (DL-110).</item>
    /// <item>A completed hold on a free seat comes through <see cref="RequestSit"/> / <see cref="TrySit"/>. On acceptance the player snaps to the Seat Anchor and becomes Sitting.</item>
    /// <item>All gameplay input is ignored while <c>IInputLock.IsLocked</c>. Dialogue / Focus View do not touch the pose, so a
    /// seated player is still on the same seat afterwards (P1-14).</item>
    /// </list>
    /// </summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(Rigidbody2D), typeof(BoxCollider2D))]
    public sealed class PlayerController : MonoBehaviour, IPlayer
    {
        private const float CollisionSkin = 0.02f;

        /// <summary>A click-to-move walk ends within this distance (units) of its target. PROPOSED (DL-565).</summary>
        public const float ArriveTolerance = 0.04f;

        [SerializeField] private GameStateHost _gameStateHost;
        [SerializeField] private SeatSystemHost _seatSystem;
        [SerializeField] private TuningConfig _tuning;

        [Header("Keyboard (DL-566). Empty = A/D/arrows, W/Up, S/Down read directly.")]
        [SerializeField] private InputActionReference _move;
        [SerializeField] private InputActionReference _stand;
        [SerializeField] private InputActionReference _sit;

        [Header("Greybox pose (presentation only)")]
        [SerializeField] private Transform _body;
        [SerializeField] private SpriteRenderer _bodySprite;
        [SerializeField] private float _standingHeight = 3.3f;
        [SerializeField] private float _seatedHeight = 2.45f;

        [Header("Character art (presentation only, DL-548)")]
        [Tooltip("Stand sprite (pivot at the soles). When set, Standing / StandingUp show it at scale 1; empty = greybox.")]
        [SerializeField] private Sprite _standingSprite;
        [Tooltip("Sit sprite (pivot at the soles). Empty = the greybox block while seated (no sit art yet).")]
        [SerializeField] private Sprite _sittingSprite;

        private readonly RaycastHit2D[] _hits = new RaycastHit2D[4];
        private Rigidbody2D _rigidbody;
        private BoxCollider2D _collider;
        private PlayerPoseMachine _machine;
        private PlayerWalkAnimator _walk;
        private InputLockHandle _standingUpLock;
        private ISeatSystem _seats;
        private bool _greyboxCaptured;
        private Sprite _greyboxSprite;
        private float _greyboxWidth = 1f;
        private float _greyboxDepth = 1f;
        private float? _scriptedTargetX;
        private float? _walkTargetX;
        private SeatId? _approachSeat;
        private Action<SeatRequestResult> _approachDone;

        public SeatId? CurrentSeat { get; private set; }

        public PlayerPose Pose => _machine != null ? _machine.Pose : PlayerPose.Standing;

        public PlayerState State => PlayerStates.From(Pose, _gameStateHost != null ? _gameStateHost.GameState.CurrentMode : GameMode.Gameplay);

        public float HoldProgress => _machine == null || PlayerTuning == null ? 0f
            : Mathf.Clamp01(_machine.HoldSeconds / Mathf.Max(0.0001f, PlayerTuning.HoldToStandSeconds.Value));

        public Vector2 InteractionOrigin
        {
            get
            {
                if (CurrentSeat.HasValue && _seats != null && _seats.TryGetAnchorPosition(CurrentSeat.Value, out Vector2 anchor))
                {
                    return anchor;
                }

                return transform.position;
            }
        }

        /// <summary>
        /// Optional hook for a click on a seat (DL-565): returns true when it takes the request over (the "sit here?" prompt). Null = the
        /// <see cref="SitConfirmation"/> hook is used.
        /// </summary>
        public Func<SeatId, bool> PointerSitConfirmation { get; set; }

        /// <summary>
        /// Optional hook for player-initiated sit requests (S key, seat click): returns true when it takes the request over, for example
        /// to ask for confirmation first (seat change, DL-492). Direct <see cref="TrySit"/> calls are not affected.
        /// </summary>
        public Func<SeatId, bool> SitConfirmation { get; set; }

        /// <summary>Blocks voluntary stand-up while a story event needs the player to stay seated.</summary>
        public Func<bool> StandInputBlocked { get; set; }

        private PlayerConfig PlayerTuning => _tuning != null ? _tuning.Player : null;

        /// <summary>Config <c>HoldToStandSeconds</c>. Unused by the mouse since DL-565 (one click stands up); kept for the config.</summary>
        public float HoldToStandSeconds => PlayerTuning != null ? PlayerTuning.HoldToStandSeconds.Value : 0f;

        /// <summary>The x the player is walking to after a click (DL-565); null when not walking to a clicked point.</summary>
        public float? WalkTargetX => _walkTargetX;

        /// <summary>The seat the player is walking to in order to sit (DL-565); null otherwise.</summary>
        public SeatId? ApproachingSeat => _approachSeat;

        /// <summary>
        /// Click to move (DL-565): while standing, walk to <paramref name="x"/> at the normal walk (and walk animation), stopping there or at
        /// a wall. Gameplay input locks stop it. Replaces any earlier target, a scripted walk and a walk toward a seat.
        /// </summary>
        public void WalkToPoint(float x)
        {
            CancelApproach();
            _scriptedTargetX = null;
            _walkTargetX = x;
        }

        /// <summary>
        /// Walks to <paramref name="seat"/>'s anchor like <see cref="WalkToPoint"/>, then sits there through the Seat System
        /// (<see cref="TrySit"/>) and reports the result to <paramref name="done"/>. A new click, an input lock or a wall cancels it
        /// (then <paramref name="done"/> is not called). Returns false when the seat has no anchor or the player is not standing.
        /// </summary>
        public bool ApproachAndSit(SeatId seat, Action<SeatRequestResult> done = null)
        {
            if (_seats == null || !IsStandingFree() || !_seats.TryGetAnchorPosition(seat, out Vector2 anchor))
            {
                return false;
            }

            WalkToPoint(anchor.x);
            _approachSeat = seat;
            _approachDone = done;
            return true;
        }

        /// <summary>
        /// A click on a seat (DL-565): only while standing, unlocked, and for a Free seat. The <see cref="SitConfirmation"/> hook asks first
        /// (the story host's "sit here?" prompt, which then calls <see cref="ApproachAndSit"/>); without a hook the player walks there and sits.
        /// </summary>
        public void RequestSitFromPointer(SeatId seat)
        {
            if (_seats == null || !IsStandingFree() || _gameStateHost.InputLock.IsLocked || _seats.GetState(seat) != SeatState.Free)
            {
                return;
            }

            Func<SeatId, bool> hook = PointerSitConfirmation ?? SitConfirmation;
            if (hook != null && hook(seat))
            {
                return;
            }

            ApproachAndSit(seat);
        }

        private bool IsStandingFree() =>
            _machine != null && !CurrentSeat.HasValue && (Pose == PlayerPose.Standing || Pose == PlayerPose.Moving);

        /// <summary>
        /// Scripted walk (story steps, e.g. stepping aside after giving the seat, user 2026-12-07): while standing, the player walks to
        /// <paramref name="x"/> at the normal speed, also during a dialogue or cutscene, and stops there or at a wall. Pointer walking or
        /// sitting down cancels it.
        /// </summary>
        public void WalkToX(float x)
        {
            StopPointerWalk();
            _scriptedTargetX = x;
        }

        /// <summary>True while a <see cref="WalkToX"/> walk is under way.</summary>
        public bool IsScriptedWalking => _scriptedTargetX.HasValue;

        /// <summary>
        /// Scripted scene cut (Khánh's proposal, user 2026-12-12): the player stands at <paramref name="x"/> at once, behind a black
        /// screen. A seat the player holds is released (no stand-up time, no lock); every walk is cancelled. The height is kept.
        /// </summary>
        public void PlaceStandingAt(float x)
        {
            StopPointerWalk();
            _scriptedTargetX = null;
            ReleaseStandingUpLock();
            SeatId? seat = CurrentSeat;
            CurrentSeat = null;
            _machine?.ForceStanding();
            if (seat.HasValue && _seats != null)
            {
                SeatRequestResult result = _seats.Release(seat.Value, SeatOccupant.Player);
                if (result != SeatRequestResult.Accepted)
                {
                    Debug.LogError($"[PlayerController] Seat System rejected the release of {seat.Value}: {result}.", this);
                }
            }

            var position = new Vector2(x, _rigidbody != null ? _rigidbody.position.y : transform.position.y);
            if (_rigidbody != null)
            {
                _rigidbody.position = position;
            }

            transform.position = new Vector3(position.x, position.y, transform.position.z);
            ApplyPoseVisual();
        }

        public bool TryStandFromInput()
        {
            if (Pose != PlayerPose.Sitting || IsLockedByOthers() || StandInputBlocked?.Invoke() == true)
            {
                return false;
            }

            RequestStandUp();
            return Pose == PlayerPose.StandingUp;
        }

        public void RequestStandUp()
        {
            if (_machine != null && _machine.RequestStandUp(PlayerTuning.StandUpSeconds.Value))
            {
                AcquireStandingUpLock();
            }
        }

        /// <summary>
        /// Sit on <paramref name="seat"/> through the Seat System (seat hold). Only while standing and not locked.
        /// The Seat System decides; the player only follows its result.
        /// </summary>
        public SeatRequestResult TrySit(SeatId seat)
        {
            if (_seats == null || _machine == null)
            {
                return SeatRequestResult.RejectedUnknownSeat;
            }

            if (Pose == PlayerPose.Sitting || Pose == PlayerPose.StandingUp || CurrentSeat.HasValue)
            {
                return SeatRequestResult.RejectedAlreadySeated;
            }

            if (_gameStateHost.InputLock.IsLocked)
            {
                return SeatRequestResult.RejectedOccupied;
            }

            SeatRequestResult result = _seats.TryOccupy(seat, SeatOccupant.Player);
            if (result == SeatRequestResult.Accepted)
            {
                StopPointerWalk();
                SitOn(seat);
            }

            return result;
        }

        /// <summary>
        /// A player-initiated sit (seat hold). If the player could sit on that Free seat now and <see cref="SitConfirmation"/>
        /// takes the request over, returns null (the player is still standing; the hook decides later). Otherwise the same as
        /// <see cref="TrySit"/>.
        /// </summary>
        public SeatRequestResult? RequestSit(SeatId seat)
        {
            if (SitConfirmation != null && _seats != null && _machine != null && Pose == PlayerPose.Standing && !CurrentSeat.HasValue
                && !_gameStateHost.InputLock.IsLocked && _seats.GetState(seat) == SeatState.Free && SitConfirmation(seat))
            {
                return null;
            }

            return TrySit(seat);
        }

        private void Awake()
        {
            DebugVisuals.ApplyToChildLabel(transform); // hides the greybox "P" label in the game view
            _rigidbody = GetComponent<Rigidbody2D>();
            _walk = GetComponent<PlayerWalkAnimator>(); // optional: walk art with root motion
            _rigidbody.bodyType = RigidbodyType2D.Kinematic;
            _collider = GetComponent<BoxCollider2D>();
            if (_tuning == null || PlayerTuning == null)
            {
                Debug.LogError("[PlayerController] TuningConfig with a Player section is not assigned.", this);
            }
        }

        private void Start()
        {
            _seats = _seatSystem != null ? _seatSystem.Seats : null;
            if (_seats == null)
            {
                Debug.LogError("[PlayerController] SeatSystemHost is not assigned.", this);
                _machine = new PlayerPoseMachine(PlayerPose.Standing);
                return;
            }

            _seats.SeatChanged += OnSeatChanged;
            if (_seats.TryGetPlayerSeat(out SeatId start))
            {
                _machine = new PlayerPoseMachine(PlayerPose.Sitting);
                SitOn(start);
            }
            else
            {
                _machine = new PlayerPoseMachine(PlayerPose.Standing);
                ApplyPoseVisual();
            }
        }

        private void OnEnable()
        {
            Enable(_move);
            Enable(_stand);
            Enable(_sit);
        }

        private void OnDisable()
        {
            if (_gameStateHost != null)
            {
                _gameStateHost.InputLock.ReleaseAllOwnedBy(this);
            }

            _standingUpLock = null;
        }

        private void OnDestroy()
        {
            if (_seats != null)
            {
                _seats.SeatChanged -= OnSeatChanged;
            }
        }

        private void Update()
        {
            if (_machine == null || PlayerTuning == null || _gameStateHost == null)
            {
                return;
            }

            bool lockedByOthers = IsLockedByOthers();
            ReadKeyboard(out float keyAxis, out bool standPressed, out bool sitPressed);
            if (Mathf.Abs(keyAxis) > 0.1f && (_walkTargetX.HasValue || _scriptedTargetX.HasValue))
            {
                StopPointerWalk(); // A/D takes over from a walk toward a seat
                _scriptedTargetX = null;
            }

            float axis = Mathf.Abs(keyAxis) > 0.1f ? keyAxis : PointerWalkAxis(lockedByOthers);
            if (standPressed)
            {
                TryStandFromInput(); // W: one press stands up (DL-566)
            }

            PlayerPoseStep step = _machine.Tick(Time.deltaTime, axis, false, sitPressed, lockedByOthers,
                PlayerTuning.HoldToStandSeconds.Value, PlayerTuning.StandUpSeconds.Value);

            if (step.SitRequested && _seatSystem != null
                && _seatSystem.TryFindFreeSeatNear(transform.position.x, PlayerTuning.SitReach.Value, out SeatId near))
            {
                RequestSit(near); // S: nearest free seat in reach (DL-463 rule)
            }

            if (step.StandUpStarted)
            {
                AcquireStandingUpLock();
            }

            if (step.StandUpCompleted)
            {
                CompleteStandUp();
            }

            if (step.MoveAxis != 0)
            {
                _scriptedTargetX = null; // the player's own walking takes over
                // Root motion (user 2026-12-08): with walk art that carries per-frame distances the body moves by
                // what the planted foot covers, so it never glides; otherwise the constant PlayerConfig speed.
                float delta;
                if (_walk != null && _walk.HasRootMotion)
                {
                    delta = Mathf.Sign(step.MoveAxis) * _walk.Advance(Time.deltaTime);
                }
                else
                {
                    delta = step.MoveAxis * PlayerTuning.MoveSpeed.Value * Time.deltaTime;
                }

                if (_walkTargetX.HasValue)
                {
                    // never step past the clicked point
                    delta = Mathf.Sign(delta) * Mathf.Min(Mathf.Abs(delta), Mathf.Abs(_walkTargetX.Value - _rigidbody.position.x));
                }

                // a zero step (root motion between frame changes) is not a wall
                if (!Mathf.Approximately(delta, 0f) && !MoveHorizontally(delta))
                {
                    _machine.NotifyBlocked();
                    StopPointerWalk(); // a wall ends the walk (and a walk toward a seat)
                }
                else if (_walkTargetX.HasValue && Mathf.Abs(_walkTargetX.Value - _rigidbody.position.x) <= ArriveTolerance)
                {
                    Arrive();
                }
            }
            else
            {
                TickScriptedWalk(Time.deltaTime);
            }

            ApplyPoseVisual();
        }

        private void ReadKeyboard(out float axis, out bool standPressed, out bool sitPressed)
        {
            if (_move != null && _move.action != null)
            {
                axis = _move.action.ReadValue<float>();
                standPressed = _stand != null && _stand.action != null && _stand.action.WasPressedThisFrame();
                sitPressed = _sit != null && _sit.action != null && _sit.action.WasPressedThisFrame();
                return;
            }

            Keyboard keyboard = Keyboard.current;
            if (keyboard == null)
            {
                axis = 0f;
                standPressed = sitPressed = false;
                return;
            }

            axis = (keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed ? 1f : 0f)
                   - (keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed ? 1f : 0f);
            standPressed = keyboard.wKey.wasPressedThisFrame || keyboard.upArrowKey.wasPressedThisFrame;
            sitPressed = keyboard.sKey.wasPressedThisFrame || keyboard.downArrowKey.wasPressedThisFrame;
        }

        private static void Enable(InputActionReference reference)
        {
            if (reference != null && reference.action != null)
            {
                reference.action.Enable();
            }
        }

        /// <summary>The walk direction toward the clicked point this frame (0 = none); arrives or cancels as needed.</summary>
        private int PointerWalkAxis(bool lockedByOthers)
        {
            if (!_walkTargetX.HasValue)
            {
                return 0;
            }

            if (lockedByOthers || Pose == PlayerPose.Sitting || Pose == PlayerPose.StandingUp || CurrentSeat.HasValue)
            {
                StopPointerWalk(); // a dialogue, cutscene or seat ends a click walk
                return 0;
            }

            float remaining = _walkTargetX.Value - _rigidbody.position.x;
            if (Mathf.Abs(remaining) <= ArriveTolerance)
            {
                Arrive();
                return 0;
            }

            return remaining > 0f ? 1 : -1;
        }

        private void Arrive()
        {
            _walkTargetX = null;
            if (!_approachSeat.HasValue)
            {
                return;
            }

            SeatId seat = _approachSeat.Value;
            Action<SeatRequestResult> done = _approachDone;
            _approachSeat = null;
            _approachDone = null;
            SeatRequestResult result = TrySit(seat);
            if (result != SeatRequestResult.Accepted)
            {
                Debug.Log($"[Player] Reached {seat} but could not sit: {result}.");
            }

            done?.Invoke(result);
        }

        private void StopPointerWalk()
        {
            _walkTargetX = null;
            CancelApproach();
        }

        private void CancelApproach()
        {
            if (_approachSeat.HasValue)
            {
                Debug.Log($"[Player] Walk to {_approachSeat.Value} cancelled; not sitting.");
            }

            _approachSeat = null;
            _approachDone = null;
        }

        private void TickScriptedWalk(float deltaTime)
        {
            if (!_scriptedTargetX.HasValue)
            {
                return;
            }

            if (Pose == PlayerPose.Sitting || CurrentSeat.HasValue)
            {
                if (Pose == PlayerPose.Sitting)
                {
                    _scriptedTargetX = null; // sat down again: nothing to walk
                }

                return; // still standing up: walk once standing
            }

            if (Pose != PlayerPose.Standing)
            {
                return;
            }

            float remaining = _scriptedTargetX.Value - _rigidbody.position.x;
            float stepLength = Mathf.Min(Mathf.Abs(remaining), PlayerTuning.MoveSpeed.Value * deltaTime);
            if (Mathf.Abs(remaining) <= 0.01f || !MoveHorizontally(Mathf.Sign(remaining) * stepLength))
            {
                _scriptedTargetX = null;
            }
        }

        private bool IsLockedByOthers()
        {
            IInputLock inputLock = _gameStateHost.InputLock;
            if (!inputLock.IsLocked)
            {
                return false;
            }

            // Our own StandingUp lock does not count as "locked by others".
            return !(_standingUpLock != null && _standingUpLock.IsActive && inputLock.ActiveLockCount == 1);
        }

        /// <returns>False when a wall blocked the whole move.</returns>
        private bool MoveHorizontally(float delta)
        {
            if (Mathf.Approximately(delta, 0f))
            {
                return false;
            }

            var filter = new ContactFilter2D { useTriggers = false };
            filter.SetLayerMask(LayerMask.GetMask("World"));
            Vector2 direction = delta > 0f ? Vector2.right : Vector2.left;
            float distance = Mathf.Abs(delta);
            int count = _collider.Cast(direction, filter, _hits, distance + CollisionSkin);
            for (int i = 0; i < count; i++)
            {
                distance = Mathf.Min(distance, Mathf.Max(0f, _hits[i].distance - CollisionSkin));
            }

            Vector2 position = _rigidbody.position + direction * distance;
            _rigidbody.position = position;
            transform.position = position;
            return distance > 0.0001f;
        }

        private void SitOn(SeatId seat)
        {
            CurrentSeat = seat;
            if (_seats.TryGetAnchorPosition(seat, out Vector2 anchor))
            {
                _rigidbody.position = anchor;
                transform.position = anchor;
            }

            _machine.NotifySeated();
            ApplyPoseVisual();
        }

        private void CompleteStandUp()
        {
            ReleaseStandingUpLock();
            if (CurrentSeat.HasValue)
            {
                SeatRequestResult result = _seats.Release(CurrentSeat.Value, SeatOccupant.Player);
                if (result != SeatRequestResult.Accepted)
                {
                    Debug.LogError($"[PlayerController] Seat System rejected the release of {CurrentSeat.Value}: {result}.", this);
                }
            }

            CurrentSeat = null;
        }

        private void OnSeatChanged(SeatChangedArgs args)
        {
            // Keep the reference in line with the source of truth if the seat was taken away by the Seat System itself.
            if (CurrentSeat.HasValue && args.Seat == CurrentSeat.Value
                && args.OldOccupant == SeatOccupant.Player && args.NewOccupant != SeatOccupant.Player
                && Pose == PlayerPose.Sitting)
            {
                CurrentSeat = null;
                _machine.ForceStanding();
            }
        }

        private void AcquireStandingUpLock()
        {
            ReleaseStandingUpLock();
            _standingUpLock = _gameStateHost.InputLock.Acquire(InputLockReason.StandingUp, this);
        }

        private void ReleaseStandingUpLock()
        {
            if (_standingUpLock != null)
            {
                _gameStateHost.InputLock.Release(_standingUpLock);
                _standingUpLock = null;
            }
        }

        private void ApplyPoseVisual()
        {
            if (_body == null)
            {
                return;
            }

            CaptureGreybox();
            Sprite art = Pose == PlayerPose.Sitting ? _sittingSprite : _standingSprite;
            if (art != null && _bodySprite != null)
            {
                _bodySprite.sprite = art;
                _body.localScale = Vector3.one;
                _body.localPosition = Vector3.zero;
                _bodySprite.color = Color.white; // no stand-up tint on real art (user 2026-12-13: read as a yellow flash)
                return;
            }

            float height = Pose == PlayerPose.Sitting ? _seatedHeight
                : Pose == PlayerPose.StandingUp ? Mathf.Lerp(_standingHeight, _seatedHeight, StandUpFraction())
                : _standingHeight;
            _body.localScale = new Vector3(_greyboxWidth, height, _greyboxDepth);
            _body.localPosition = new Vector3(0f, height * 0.5f, 0f);
            if (_bodySprite != null)
            {
                _bodySprite.sprite = _greyboxSprite;
                _bodySprite.color = Pose == PlayerPose.StandingUp ? new Color(0.95f, 0.75f, 0.35f) : new Color(0.25f, 0.65f, 0.95f);
            }
        }

        /// <summary>Remembers the scene's greybox block (sprite and width) once, so seated poses without art can fall back to it.</summary>
        private void CaptureGreybox()
        {
            if (_greyboxCaptured)
            {
                return;
            }

            _greyboxCaptured = true;
            _greyboxSprite = _bodySprite != null ? _bodySprite.sprite : null;
            _greyboxWidth = _body.localScale.x;
            _greyboxDepth = _body.localScale.z;
        }

        private float StandUpFraction()
        {
            float duration = PlayerTuning != null ? PlayerTuning.StandUpSeconds.Value : 0f;
            return duration <= 0f ? 0f : Mathf.Clamp01(_machine.StandUpRemaining / duration);
        }
    }
}
