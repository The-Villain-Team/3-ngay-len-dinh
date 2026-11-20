namespace CongQuaExpress.Train
{
    /// <summary>Initial use of a seat in the seat setup data (P1-18, DL-207). Seats not listed start Free.</summary>
    public enum SeatSetupKind
    {
        /// <summary>A background passenger: occupies the seat, no hover, no interaction (GDD §5.2). Drawn as a silhouette.</summary>
        BackgroundNpc = 0,

        /// <summary>A story or cameo NPC with its own scene object (P1-10 marker).</summary>
        StoryNpc = 1,

        /// <summary>Held for an NPC or event (Reserved state).</summary>
        Reserved = 2,
    }
}
