using System;
using CongQuaExpress.Core;
using CongQuaExpress.NPC;
using CongQuaExpress.Player;
using CongQuaExpress.Train;
using UnityEngine;

namespace CongQuaExpress.Systems
{
    /// <summary>
    /// The player gives their seat to one NPC: the safety step table of SHARED_INTERFACES §12 (DL-479, DL-484), reusable outside Báo
    /// (Quân, DL-490). Báo's own flow keeps its reviewed copy of the same steps. Plain C#; the owner calls <see cref="Tick"/> every frame.
    /// <list type="number">
    /// <item>Check: the player sits on the seat, no transfer is pending, the NPC is present. Nothing changes on failure.</item>
    /// <item><c>BeginTransfer</c>, then the player stands up; its Release leaves the seat Reserved for the NPC (DL-208).</item>
    /// <item>The NPC walks to the seat anchor (timeout: placed there).</item>
    /// <item><c>CompleteTransfer</c>: only <c>Accepted</c> counts as done (<see cref="Finished"/> with true). The owner writes its
    /// outcome (flags, Merit) only then (as DL-483 for Báo).</item>
    /// <item>Failures: stand-up timeout → <c>CancelTransfer</c> (the player keeps the seat); rejected completion → <c>Release</c> (the seat
    /// is Free, never left Reserved). <see cref="Finished"/> with false and the reason.</item>
    /// </list>
    /// </summary>
    public sealed class NpcSeatTransfer : IDisposable
    {
        private readonly SeatRegistry _seats;
        private readonly IPlayer _player;
        private readonly INpcMover _mover;
        private readonly NpcId _npc;
        private readonly SeatOccupant _occupant;
        private readonly Func<float> _standUpTimeout;
        private readonly Func<float> _arrivalTimeout;
        private readonly float _floorY;

        private Phase _phase;
        private SeatId _seat;
        private Vector2 _anchor;
        private float _timer;

        public NpcSeatTransfer(SeatRegistry seats, IPlayer player, INpcMover mover, NpcId npc, float floorY, Func<float> standUpTimeout,
            Func<float> arrivalTimeout)
        {
            _seats = seats ?? throw new ArgumentNullException(nameof(seats));
            _player = player ?? throw new ArgumentNullException(nameof(player));
            _mover = mover ?? throw new ArgumentNullException(nameof(mover));
            _npc = npc;
            _occupant = SeatOccupant.ForNpc(npc);
            _floorY = floorY;
            _standUpTimeout = standUpTimeout ?? (() => 5f);
            _arrivalTimeout = arrivalTimeout ?? (() => 10f);
            _seats.SeatChanged += OnSeatChanged;
            _mover.Arrived += OnArrived;
        }

        private enum Phase
        {
            Idle,
            WaitingForStandUp,
            Walking,
        }

        /// <summary>Raised once per transfer: true when <c>CompleteTransfer</c> was Accepted; otherwise false and the reason.</summary>
        public event Action<bool, string> Finished;

        public bool IsRunning => _phase != Phase.Idle;

        /// <summary>Steps 1 – 2. False (nothing changed, no <see cref="Finished"/>) when the check or <c>BeginTransfer</c> fails.</summary>
        public bool Begin(SeatId seat, out string failure)
        {
            failure = string.Empty;
            if (IsRunning)
            {
                failure = "a transfer is already running";
                return false;
            }

            if (!_seats.TryGetPlayerSeat(out SeatId current) || current != seat || _seats.GetState(seat) != SeatState.OccupiedByPlayer
                || !_seats.GetPendingTransfer(seat).IsNone || !_mover.TryGetPosition(_npc, out _) || !_seats.TryGetAnchorPosition(seat, out _anchor))
            {
                failure = "seat check failed before the transfer";
                return false;
            }

            SeatRequestResult begin = _seats.BeginTransfer(seat, _occupant);
            if (begin != SeatRequestResult.Accepted)
            {
                failure = "BeginTransfer " + begin;
                return false;
            }

            _seat = seat;
            _phase = Phase.WaitingForStandUp;
            _timer = Mathf.Max(0.1f, _standUpTimeout());
            _player.RequestStandUp();
            Debug.Log($"[NpcSeatTransfer] Transfer of {seat} to {_npc} begun; waiting for the player to stand up.");
            return true;
        }

        public void Tick(float deltaTime)
        {
            if (_phase == Phase.Idle || !(deltaTime > 0f))
            {
                return;
            }

            _timer -= deltaTime;
            if (_timer > 0f)
            {
                return;
            }

            if (_phase == Phase.WaitingForStandUp)
            {
                if (_seats.GetState(_seat) == SeatState.Reserved && _seats.GetOccupant(_seat) == _occupant)
                {
                    WalkToSeat();
                    return;
                }

                Debug.LogWarning($"[NpcSeatTransfer] The player did not stand up in time; the transfer to {_npc} is cancelled.");
                _seats.CancelTransfer(_seat, _occupant);
                End(false, "stand-up timeout");
                return;
            }

            Debug.LogWarning($"[NpcSeatTransfer] {_npc}'s walk to the seat timed out; placed at the seat anchor.");
            _mover.Place(_npc, new Vector2(_anchor.x, _floorY));
            Complete();
        }

        /// <summary>Recovery: undoes a pending transfer or a reservation and stops. No <see cref="Finished"/>.</summary>
        public void Cancel()
        {
            if (_phase == Phase.Idle)
            {
                return;
            }

            if (_seats.GetPendingTransfer(_seat) == _occupant)
            {
                _seats.CancelTransfer(_seat, _occupant);
            }

            if (_seats.GetState(_seat) == SeatState.Reserved && _seats.GetOccupant(_seat) == _occupant)
            {
                _seats.Release(_seat, _occupant);
            }

            _phase = Phase.Idle;
            _timer = 0f;
        }

        public void Dispose()
        {
            _seats.SeatChanged -= OnSeatChanged;
            _mover.Arrived -= OnArrived;
        }

        private void OnSeatChanged(SeatChangedArgs args)
        {
            if (_phase == Phase.WaitingForStandUp && args.Seat == _seat && args.NewState == SeatState.Reserved && args.NewOccupant == _occupant)
            {
                WalkToSeat();
            }
        }

        private void OnArrived(NpcId npc)
        {
            if (_phase == Phase.Walking && npc == _npc)
            {
                Complete();
            }
        }

        private void WalkToSeat()
        {
            if (_mover.MoveTo(_npc, _anchor.x))
            {
                _phase = Phase.Walking;
                _timer = Mathf.Max(0.1f, _arrivalTimeout());
                return;
            }

            _mover.Place(_npc, new Vector2(_anchor.x, _floorY));
            Complete();
        }

        private void Complete()
        {
            SeatRequestResult result = _seats.CompleteTransfer(_seat, _occupant);
            if (result != SeatRequestResult.Accepted)
            {
                Debug.LogWarning($"[NpcSeatTransfer] CompleteTransfer {result}: the seat is released.");
                if (_seats.GetState(_seat) == SeatState.Reserved && _seats.GetOccupant(_seat) == _occupant)
                {
                    _seats.Release(_seat, _occupant);
                }

                End(false, "transfer rejected");
                return;
            }

            _mover.Place(_npc, new Vector2(_anchor.x, _floorY));
            End(true, "seat taken");
        }

        private void End(bool success, string reason)
        {
            _phase = Phase.Idle;
            _timer = 0f;
            Finished?.Invoke(success, reason);
        }
    }
}
