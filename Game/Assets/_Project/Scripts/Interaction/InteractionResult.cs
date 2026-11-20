namespace CongQuaExpress.Interaction
{
    /// <summary>Outcome of a click on a target, checked in this order (PROPOSED order).</summary>
    public enum InteractionResult
    {
        Accepted = 0,

        /// <summary>Gameplay input is locked (dialogue, Focus View, stand-up, ending, transition). Covers GDD §4.5 "no new NPC click while an interaction runs".</summary>
        RejectedInputLocked = 1,

        /// <summary>Target is missing or not interactable.</summary>
        RejectedNotInteractable = 2,

        /// <summary>Out of range. The router requests the toast "Nhân vật đang ở quá xa." (GDD §5.1). Range value TBD (GD-05).</summary>
        RejectedTooFar = 3,

        /// <summary>A large obstacle is in between (GDD §5.3). Check method TBD (GD-05).</summary>
        RejectedBlocked = 4,
    }
}
