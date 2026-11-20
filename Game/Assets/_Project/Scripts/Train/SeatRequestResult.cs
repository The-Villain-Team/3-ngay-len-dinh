namespace CongQuaExpress.Train
{
    /// <summary>Result of a seat request. Every rejection leaves the seat state unchanged.</summary>
    public enum SeatRequestResult
    {
        Accepted = 0,

        /// <summary>The seat ID is not one of the registered gameplay seats.</summary>
        RejectedUnknownSeat = 1,

        /// <summary>Someone else sits on the seat.</summary>
        RejectedOccupied = 2,

        /// <summary>The seat is reserved for someone else.</summary>
        RejectedReserved = 3,

        /// <summary>The requester already occupies or has reserved another seat.</summary>
        RejectedAlreadySeated = 4,

        /// <summary>Release or transfer requested by someone who is not the current occupant / reservation holder.</summary>
        RejectedNotOccupant = 5,
    }
}
