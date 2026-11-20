using System;

namespace CongQuaExpress.Interaction
{
    /// <summary>
    /// Click dispatch (P1-20). Picking (P1-19) passes the exact clicked target; there is no auto-target, no auto-walk and
    /// no E key (CONFIRMED, GDD §5.1). The router checks the input lock and range and then raises exactly one of the two events.
    /// Handlers subscribe to <see cref="InteractionRequested"/>: for an NPC the dialogue side starts the NPC's dialogue
    /// (NPC → DialogueId mapping lives in data, P1-24); what a seat click does is TBD (GD-10).
    /// </summary>
    public interface IInteractionRouter
    {
        /// <summary>An accepted click on a target.</summary>
        event Action<InteractionRequest> InteractionRequested;

        /// <summary>A rejected click; the notification UI shows the Too Far toast for <see cref="InteractionResult.RejectedTooFar"/>.</summary>
        event Action<InteractionRequest> InteractionRejected;

        InteractionResult TryInteract(IInteractable target);
    }
}
