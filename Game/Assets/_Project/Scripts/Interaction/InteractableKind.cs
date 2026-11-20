namespace CongQuaExpress.Interaction
{
    /// <summary>Kinds of pickable targets (layers `NPC` and `Interactable`, DL-418).</summary>
    public enum InteractableKind
    {
        Npc = 0,

        /// <summary>A gameplay seat. Whether clicking a seat does anything is TBD (GD-10).</summary>
        Seat = 1,

        /// <summary>A generic clickable prop.</summary>
        Prop = 2,
    }
}
