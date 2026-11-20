using CongQuaExpress.Core;
using UnityEngine;

namespace CongQuaExpress.Interaction
{
    /// <summary>Payload of <see cref="IInteractionRouter.InteractionRequested"/> and <see cref="IInteractionRouter.InteractionRejected"/>.</summary>
    public readonly struct InteractionRequest
    {
        public InteractionRequest(IInteractable target, Vector2 origin, SeatId? playerSeat, InteractionResult result)
        {
            Target = target;
            Origin = origin;
            PlayerSeat = playerSeat;
            Result = result;
        }

        /// <summary>The clicked target; may be null for a rejected click on nothing interactable.</summary>
        public IInteractable Target { get; }

        /// <summary>The player's interaction origin at the time of the click.</summary>
        public Vector2 Origin { get; }

        /// <summary>The player's seat at the time of the click (null while standing).</summary>
        public SeatId? PlayerSeat { get; }

        public InteractionResult Result { get; }
    }
}
