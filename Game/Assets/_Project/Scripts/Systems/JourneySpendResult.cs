namespace CongQuaExpress.Systems
{
    /// <summary>Result of <see cref="TrainJourney.Spend"/>.</summary>
    public enum JourneySpendResult
    {
        /// <summary>The train advanced by the requested number of stations (or up to the final station).</summary>
        Advanced = 0,

        /// <summary>The once-key was already charged; nothing changed.</summary>
        AlreadySpent = 1,

        /// <summary>A cost below 1; nothing changed (a zero cost is not a charge).</summary>
        InvalidCost = 2,

        /// <summary>The train is already at the final station; nothing changed.</summary>
        AtFinalStation = 3,

        /// <summary>A station hold took the whole charge (<see cref="TrainJourney.HeldStations"/>): the train waited, nothing moved.</summary>
        Held = 4,
    }
}
