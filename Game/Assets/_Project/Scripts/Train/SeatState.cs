namespace CongQuaExpress.Train
{
    /// <summary>Seat states (CONFIRMED: P1-18, GDD §5.5, DL-110). Owned by <see cref="ISeatSystem"/> only.</summary>
    public enum SeatState
    {
        Free = 0,
        OccupiedByPlayer = 1,
        OccupiedByNpc = 2,

        /// <summary>Held for a specific NPC during a seat transfer (mechanism PROPOSED, see <see cref="ISeatSystem.BeginTransfer"/>).</summary>
        Reserved = 3,
    }
}
