namespace CongQuaExpress.Train
{
    /// <summary>Kinds of fixed anchor in the standard carriage (P1-08 deliverable: door, window and connector markers).</summary>
    public enum CarriageAnchorKind
    {
        /// <summary>Door Anchor; numbers 1 (left) – 3 (right), door 2 in the middle (DL-108, DL-205).</summary>
        Door = 0,

        /// <summary>Window band segment behind the seats; numbers 1 – 4 left to right.</summary>
        Window = 1,

        /// <summary>Connector end on the left (number 1) or right (number 2) of the carriage.</summary>
        Connector = 2,
    }
}
