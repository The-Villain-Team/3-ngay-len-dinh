namespace CongQuaExpress.Core
{
    /// <summary>
    /// Global game modes of Prototype 1 (P1-07 source: Gameplay, Dialogue, FocusView, Cutscene/Ending).
    /// Owned by <see cref="IGameState"/> (DL-301). <see cref="Gameplay"/> is the base mode: it is active whenever no
    /// other mode is requested, and it cannot be requested itself.
    /// </summary>
    public enum GameMode
    {
        /// <summary>Normal play: movement, stand/sit and world interaction.</summary>
        Gameplay = 0,

        /// <summary>A dialogue is running (P1-25).</summary>
        Dialogue = 1,

        /// <summary>Focus View / Investigate is open (P1-30, P1-31).</summary>
        FocusView = 2,

        /// <summary>
        /// A mandatory scripted transition. Cutscene = GDD §4.5 "sự kiện chuyển cảnh bắt buộc" is INFERRED;
        /// its input lock mapping to <see cref="InputLockReason.Transition"/> is PROPOSED.
        /// </summary>
        Cutscene = 3,

        /// <summary>An ending is playing (P1-36 – P1-38).</summary>
        Ending = 4,
    }
}
