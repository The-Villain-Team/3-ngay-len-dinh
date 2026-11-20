using System;
using CongQuaExpress.Core;
using UnityEngine;

namespace CongQuaExpress.Train
{
    /// <summary>
    /// Seat registry and the single source of truth for seat state and occupant (CONFIRMED: P1-06, P1-18, DL-110).
    /// Only the gameplay seat row is registered (DL-201). Player keeps a CurrentSeat reference that it sets from the
    /// results of this interface; nobody else writes occupants. Implemented in P1-18.
    /// <para>Seat transfer to an NPC (order CONFIRMED by DL-208: the protagonist stands first, then the NPC sits;
    /// mechanism PROPOSED):</para>
    /// <list type="number">
    /// <item><see cref="BeginTransfer"/> records a pending reservation for the NPC; the player still occupies the seat.</item>
    /// <item>The orchestrating system asks the player to stand (<c>IPlayer.RequestStandUp</c>). When stand-up has
    /// completed, Player calls <see cref="Release"/>; because of the pending reservation the seat becomes
    /// <see cref="SeatState.Reserved"/> for the NPC instead of Free.</item>
    /// <item>When the NPC has reached the seat anchor (P1-29), <see cref="CompleteTransfer"/> makes it OccupiedByNpc.</item>
    /// </list>
    /// </summary>
    public interface ISeatSystem
    {
        /// <summary>Raised after every change of a seat's state or occupant.</summary>
        event Action<SeatChangedArgs> SeatChanged;

        /// <summary>
        /// Raised once per run, the first time the player sits. Whether the initial seated start (T1-04, DL-206) counts is
        /// TBD (GD-09). Báo is not triggered by this event (DL-209).
        /// </summary>
        event Action<SeatId> PlayerFirstSit;

        bool IsRegistered(SeatId seat);

        /// <summary>Free for unknown seats; check <see cref="IsRegistered"/> first where it matters.</summary>
        SeatState GetState(SeatId seat);

        /// <summary>The occupant, or the reservation holder for a Reserved seat; <see cref="SeatOccupant.None"/> when Free or unknown.</summary>
        SeatOccupant GetOccupant(SeatId seat);

        /// <summary>World position where a character sits (Seat Anchor). Also the interaction origin of a seated player.</summary>
        bool TryGetAnchorPosition(SeatId seat, out Vector2 position);

        /// <summary>The seat the player occupies, if any (source of truth for Player.CurrentSeat).</summary>
        bool TryGetPlayerSeat(out SeatId seat);

        /// <summary>Occupy a Free seat, or a Reserved seat by its reservation holder.</summary>
        SeatRequestResult TryOccupy(SeatId seat, SeatOccupant who);

        /// <summary>Leave a seat. The seat becomes Free, or Reserved if a transfer is pending for it.</summary>
        SeatRequestResult Release(SeatId seat, SeatOccupant who);

        /// <summary>Start giving the player's seat to <paramref name="to"/> (an NPC). The player must currently occupy it.</summary>
        SeatRequestResult BeginTransfer(SeatId seat, SeatOccupant to);

        /// <summary>The NPC that the seat was reserved for sits down. Equivalent to <see cref="TryOccupy"/> by the reservation holder.</summary>
        SeatRequestResult CompleteTransfer(SeatId seat, SeatOccupant to);
    }
}
