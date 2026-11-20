using CongQuaExpress.Core;
using UnityEngine;

namespace CongQuaExpress.Interaction
{
    /// <summary>
    /// A pickable world object (P1-19). It only describes itself; the router (P1-20) decides range, locks and dispatch.
    /// Decorative seats and background/cameo NPCs either have no IInteractable or report <see cref="IsInteractable"/> false
    /// (DL-201, GDD §5.2).
    /// </summary>
    public interface IInteractable
    {
        InteractableKind Kind { get; }

        /// <summary>False for objects that must never be highlighted or clicked.</summary>
        bool IsInteractable { get; }

        /// <summary>Valid when <see cref="Kind"/> is Npc.</summary>
        NpcId Npc { get; }

        /// <summary>Valid when <see cref="Kind"/> is Seat.</summary>
        SeatId Seat { get; }

        /// <summary>Position used for the range check.</summary>
        Vector2 Position { get; }
    }
}
