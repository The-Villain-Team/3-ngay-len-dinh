using CongQuaExpress.Core;
using UnityEngine;

namespace CongQuaExpress.Player
{
    /// <summary>
    /// What other systems may read from or ask of the protagonist (P1-06: Player ↔ Seat, Player ↔ Interaction).
    /// Implemented in P1-12 – P1-14. Player reads <see cref="IInputLock"/> and may hold its own StandingUp lock; it never
    /// implements a second input lock (DL-111) and never writes seat occupancy (DL-110).
    /// </summary>
    public interface IPlayer
    {
        /// <summary>
        /// Reference to the seat the player sits on, set only from <c>ISeatSystem</c> results; null while standing.
        /// The seat system stays the source of truth.
        /// </summary>
        SeatId? CurrentSeat { get; }

        /// <summary>
        /// Point from which interaction range is measured: the Seat Anchor while seated, otherwise the player position
        /// (CONFIRMED rule, SHARED_INTERFACES §4). Range value TBD (GD-05).
        /// </summary>
        Vector2 InteractionOrigin { get; }

        /// <summary>
        /// Ask a seated player to stand up (for a seat transfer, DL-208). Uses the normal stand-up behaviour; when it has
        /// completed, Player releases its seat through <c>ISeatSystem.Release</c>. Ignored if the player is not seated.
        /// Interaction with an active dialogue or lock at that moment: TBD (P1-33, GD-11).
        /// </summary>
        void RequestStandUp();
    }
}
