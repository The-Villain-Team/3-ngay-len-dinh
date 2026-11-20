using CongQuaExpress.Core;

namespace CongQuaExpress.Train
{
    /// <summary>Payload of <see cref="ISeatSystem.SeatChanged"/>: one seat's state and occupant before and after a change.</summary>
    public readonly struct SeatChangedArgs
    {
        public SeatChangedArgs(SeatId seat, SeatState oldState, SeatState newState, SeatOccupant oldOccupant, SeatOccupant newOccupant)
        {
            Seat = seat;
            OldState = oldState;
            NewState = newState;
            OldOccupant = oldOccupant;
            NewOccupant = newOccupant;
        }

        public SeatId Seat { get; }

        public SeatState OldState { get; }

        public SeatState NewState { get; }

        /// <summary>Occupant before the change, or the reservation holder when <see cref="OldState"/> is Reserved.</summary>
        public SeatOccupant OldOccupant { get; }

        /// <summary>Occupant after the change, or the reservation holder when <see cref="NewState"/> is Reserved.</summary>
        public SeatOccupant NewOccupant { get; }

        public override string ToString() => $"{Seat}: {OldState}/{OldOccupant} -> {NewState}/{NewOccupant}";
    }
}
