using System;
using System.Collections.Generic;
using System.Text;
using CongQuaExpress.Core;
using UnityEngine;

namespace CongQuaExpress.Train
{
    /// <summary>
    /// Seat registry (P1-18): the single source of truth for seat state and occupant, implementing <see cref="ISeatSystem"/>.
    /// Plain C#; wrapped by <see cref="SeatSystemHost"/>. Only gameplay-row seats are registered (DL-201).
    /// <list type="bullet">
    /// <item>Every request is checked before anything changes; a rejection changes nothing (atomic).</item>
    /// <item>One occupant per seat; one seat (occupied or reserved) per occupant.</item>
    /// <item>Transfer (DL-208, mechanism SHARED_INTERFACES §1): <see cref="BeginTransfer"/> records the pending holder; the
    /// player's <see cref="Release"/> (= "stand-up completed") makes the seat Reserved for it; <see cref="CompleteTransfer"/>
    /// seats the NPC.</item>
    /// <item><see cref="PlayerFirstSit"/> fires once per run, on the first accepted player sit. Whether the initial seat counts is
    /// TBD (GD-09); <see cref="PlaceInitial"/> takes that choice from the seat setup data.</item>
    /// <item>Events are raised after the state is updated; an exception in one subscriber is logged and the others still run.</item>
    /// </list>
    /// </summary>
    public sealed class SeatRegistry : ISeatSystem
    {
        private readonly Dictionary<SeatId, SeatRecord> _seats = new Dictionary<SeatId, SeatRecord>();
        private readonly List<SeatId> _order = new List<SeatId>();
        private readonly Dictionary<SeatOccupant, SeatId> _seatOf = new Dictionary<SeatOccupant, SeatId>();
        private bool _playerFirstSitRaised;

        /// <param name="seats">Each gameplay seat with its anchor position. IDs must be valid and unique.</param>
        /// <exception cref="ArgumentException">An invalid or duplicate seat ID.</exception>
        public SeatRegistry(IEnumerable<KeyValuePair<SeatId, Vector2>> seats)
        {
            if (seats == null)
            {
                throw new ArgumentNullException(nameof(seats));
            }

            foreach (KeyValuePair<SeatId, Vector2> seat in seats)
            {
                if (!seat.Key.IsValid)
                {
                    throw new ArgumentException("Seat IDs must be valid.", nameof(seats));
                }

                if (_seats.ContainsKey(seat.Key))
                {
                    throw new ArgumentException($"Duplicate seat ID '{seat.Key}'.", nameof(seats));
                }

                _seats.Add(seat.Key, new SeatRecord(seat.Value));
                _order.Add(seat.Key);
            }
        }

        public event Action<SeatChangedArgs> SeatChanged;

        public event Action<SeatId> PlayerFirstSit;

        public int Count => _seats.Count;

        /// <summary>Registered seats in registration order (debug views, seat selection).</summary>
        public IReadOnlyList<SeatId> Seats => _order;

        /// <summary>True once <see cref="PlayerFirstSit"/> has fired (or the initial seat was configured to count, GD-09).</summary>
        public bool HasPlayerFirstSit => _playerFirstSitRaised;

        public bool IsRegistered(SeatId seat) => _seats.ContainsKey(seat);

        public SeatState GetState(SeatId seat) => _seats.TryGetValue(seat, out SeatRecord record) ? record.State : SeatState.Free;

        public SeatOccupant GetOccupant(SeatId seat) => _seats.TryGetValue(seat, out SeatRecord record) ? record.Occupant : SeatOccupant.None;

        /// <summary>The NPC a transfer is pending for while the player still sits (none otherwise). Debug / tests.</summary>
        public SeatOccupant GetPendingTransfer(SeatId seat) =>
            _seats.TryGetValue(seat, out SeatRecord record) ? record.Pending : SeatOccupant.None;

        public bool TryGetAnchorPosition(SeatId seat, out Vector2 position)
        {
            if (_seats.TryGetValue(seat, out SeatRecord record))
            {
                position = record.Anchor;
                return true;
            }

            position = default;
            return false;
        }

        public bool TryGetPlayerSeat(out SeatId seat)
        {
            if (_seatOf.TryGetValue(SeatOccupant.Player, out seat) && _seats[seat].State == SeatState.OccupiedByPlayer)
            {
                return true;
            }

            seat = default;
            return false;
        }

        /// <summary>The seat <paramref name="who"/> occupies or has reserved, if any.</summary>
        public bool TryGetSeatOf(SeatOccupant who, out SeatId seat) => _seatOf.TryGetValue(who, out seat);

        public SeatRequestResult TryOccupy(SeatId seat, SeatOccupant who) => Occupy(seat, who, raiseFirstSit: true);

        /// <summary>
        /// Initial seat assignment from the seat setup data (scene start). For the player, <paramref name="countsAsPlayerFirstSit"/>
        /// decides whether this seated start fires <see cref="PlayerFirstSit"/> (TBD, GD-09; the value comes from the setup data).
        /// </summary>
        public SeatRequestResult PlaceInitial(SeatId seat, SeatOccupant who, bool countsAsPlayerFirstSit) =>
            Occupy(seat, who, raiseFirstSit: countsAsPlayerFirstSit);

        /// <summary>Initial reservation for an NPC or event (Reserved state, P1-18). Not part of the shared contract.</summary>
        public SeatRequestResult Reserve(SeatId seat, SeatOccupant holder)
        {
            if (!_seats.TryGetValue(seat, out SeatRecord record))
            {
                return SeatRequestResult.RejectedUnknownSeat;
            }

            if (holder.IsNone)
            {
                return SeatRequestResult.RejectedNotOccupant;
            }

            SeatRequestResult blocked = CheckFree(record, holder);
            if (blocked != SeatRequestResult.Accepted)
            {
                return blocked;
            }

            if (_seatOf.ContainsKey(holder))
            {
                return SeatRequestResult.RejectedAlreadySeated;
            }

            Apply(seat, record, SeatState.Reserved, holder, SeatOccupant.None);
            return SeatRequestResult.Accepted;
        }

        public SeatRequestResult Release(SeatId seat, SeatOccupant who)
        {
            if (!_seats.TryGetValue(seat, out SeatRecord record))
            {
                return SeatRequestResult.RejectedUnknownSeat;
            }

            if (who.IsNone || record.Occupant != who || record.State == SeatState.Free)
            {
                return SeatRequestResult.RejectedNotOccupant;
            }

            if (record.State != SeatState.Reserved && !record.Pending.IsNone)
            {
                // The occupant leaves while a transfer is pending: the seat is held for the NPC (DL-208).
                SeatOccupant holder = record.Pending;
                _seatOf.Remove(who);
                Apply(seat, record, SeatState.Reserved, holder, SeatOccupant.None);
                return SeatRequestResult.Accepted;
            }

            // Occupant leaves, or a reservation holder gives up its reservation.
            _seatOf.Remove(who);
            Apply(seat, record, SeatState.Free, SeatOccupant.None, SeatOccupant.None);
            return SeatRequestResult.Accepted;
        }

        public SeatRequestResult BeginTransfer(SeatId seat, SeatOccupant to)
        {
            if (!_seats.TryGetValue(seat, out SeatRecord record))
            {
                return SeatRequestResult.RejectedUnknownSeat;
            }

            if (record.State != SeatState.OccupiedByPlayer)
            {
                return SeatRequestResult.RejectedNotOccupant;
            }

            if (to.Kind != SeatOccupantKind.Npc)
            {
                return SeatRequestResult.RejectedNotOccupant;
            }

            if (!record.Pending.IsNone)
            {
                return SeatRequestResult.RejectedReserved;
            }

            if (_seatOf.ContainsKey(to))
            {
                return SeatRequestResult.RejectedAlreadySeated;
            }

            // State and occupant are unchanged, so no SeatChanged event; the holder is blocked from other seats.
            record.Pending = to;
            _seatOf[to] = seat;
            return SeatRequestResult.Accepted;
        }

        /// <summary>
        /// Cancels a pending transfer (DL-472; implementation member, not on <see cref="ISeatSystem"/>). Accepted only while the transfer is
        /// pending: the player still sits on the seat and <paramref name="to"/> is the pending holder. Clears the holder and frees the NPC to
        /// take another seat. No <see cref="SeatChanged"/> (state and occupant do not change). After the player's Release the seat is
        /// <see cref="SeatState.Reserved"/> instead, and the NPC gives it up with <see cref="Release"/>.
        /// </summary>
        public SeatRequestResult CancelTransfer(SeatId seat, SeatOccupant to)
        {
            if (!_seats.TryGetValue(seat, out SeatRecord record))
            {
                return SeatRequestResult.RejectedUnknownSeat;
            }

            if (to.IsNone || record.Pending != to || record.State != SeatState.OccupiedByPlayer)
            {
                return SeatRequestResult.RejectedNotOccupant;
            }

            record.Pending = SeatOccupant.None;
            if (_seatOf.TryGetValue(to, out SeatId held) && held == seat)
            {
                _seatOf.Remove(to);
            }

            return SeatRequestResult.Accepted;
        }

        public SeatRequestResult CompleteTransfer(SeatId seat, SeatOccupant to)
        {
            if (!_seats.TryGetValue(seat, out SeatRecord record))
            {
                return SeatRequestResult.RejectedUnknownSeat;
            }

            if (record.State == SeatState.OccupiedByPlayer || record.State == SeatState.OccupiedByNpc)
            {
                return SeatRequestResult.RejectedOccupied;
            }

            if (record.State != SeatState.Reserved || record.Occupant != to)
            {
                return SeatRequestResult.RejectedNotOccupant;
            }

            return Occupy(seat, to, raiseFirstSit: true);
        }

        /// <summary>One line per seat (state, occupant, pending transfer). P1-18 debug view.</summary>
        public string DescribeSeats()
        {
            var text = new StringBuilder();
            foreach (SeatId id in _order)
            {
                SeatRecord record = _seats[id];
                text.Append(id).Append(": ").Append(record.State);
                if (!record.Occupant.IsNone)
                {
                    text.Append(" (").Append(record.Occupant).Append(')');
                }

                if (!record.Pending.IsNone)
                {
                    text.Append(" pending -> ").Append(record.Pending);
                }

                text.AppendLine();
            }

            return text.ToString();
        }

        private SeatRequestResult Occupy(SeatId seat, SeatOccupant who, bool raiseFirstSit)
        {
            if (!_seats.TryGetValue(seat, out SeatRecord record))
            {
                return SeatRequestResult.RejectedUnknownSeat;
            }

            if (who.IsNone)
            {
                return SeatRequestResult.RejectedNotOccupant;
            }

            bool holdsThisReservation = record.State == SeatState.Reserved && record.Occupant == who;
            if (!holdsThisReservation)
            {
                SeatRequestResult blocked = CheckFree(record, who);
                if (blocked != SeatRequestResult.Accepted)
                {
                    return blocked;
                }

                if (_seatOf.ContainsKey(who))
                {
                    return SeatRequestResult.RejectedAlreadySeated;
                }
            }

            SeatState state = who.Kind == SeatOccupantKind.Player ? SeatState.OccupiedByPlayer : SeatState.OccupiedByNpc;
            _seatOf[who] = seat;
            Apply(seat, record, state, who, SeatOccupant.None);

            if (who.Kind == SeatOccupantKind.Player && !_playerFirstSitRaised && raiseFirstSit)
            {
                _playerFirstSitRaised = true;
                Raise(PlayerFirstSit, seat);
            }

            return SeatRequestResult.Accepted;
        }

        private static SeatRequestResult CheckFree(SeatRecord record, SeatOccupant who)
        {
            switch (record.State)
            {
                case SeatState.Free:
                    return SeatRequestResult.Accepted;
                case SeatState.Reserved:
                    return SeatRequestResult.RejectedReserved;
                default:
                    return record.Occupant == who ? SeatRequestResult.RejectedAlreadySeated : SeatRequestResult.RejectedOccupied;
            }
        }

        private void Apply(SeatId seat, SeatRecord record, SeatState state, SeatOccupant occupant, SeatOccupant pending)
        {
            var args = new SeatChangedArgs(seat, record.State, state, record.Occupant, occupant);
            record.State = state;
            record.Occupant = occupant;
            record.Pending = pending;
            Raise(SeatChanged, args);
        }

        private static void Raise<T>(Action<T> handlers, T args)
        {
            if (handlers == null)
            {
                return;
            }

            foreach (Delegate subscriber in handlers.GetInvocationList())
            {
                try
                {
                    ((Action<T>)subscriber).Invoke(args);
                }
                catch (Exception exception)
                {
                    Debug.LogException(exception);
                }
            }
        }

        private sealed class SeatRecord
        {
            public SeatRecord(Vector2 anchor)
            {
                Anchor = anchor;
            }

            public Vector2 Anchor { get; }

            public SeatState State { get; set; }

            public SeatOccupant Occupant { get; set; }

            public SeatOccupant Pending { get; set; }
        }
    }
}
