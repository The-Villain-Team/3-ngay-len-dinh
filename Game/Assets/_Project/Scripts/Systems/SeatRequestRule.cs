using CongQuaExpress.Core;
using CongQuaExpress.Train;

namespace CongQuaExpress.Systems
{
    /// <summary>
    /// User rule (DL-505): an NPC asks for the player's seat only when the player's car has no other Free seat; otherwise asking would
    /// make no sense. Used by Báo's, Quân's and the worker's seat requests. Car = the part of the seat ID before the dash (T1-04 → T1).
    /// </summary>
    public static class SeatRequestRule
    {
        public static string CarOf(SeatId seat)
        {
            string name = seat.Value;
            int dash = name.IndexOf('-');
            return dash > 0 ? name.Substring(0, dash) : name;
        }

        /// <summary>True when another seat of <paramref name="playerSeat"/>'s car is Free.</summary>
        public static bool CarHasOtherFreeSeat(SeatRegistry seats, SeatId playerSeat)
        {
            if (seats == null || !playerSeat.IsValid)
            {
                return false;
            }

            string car = CarOf(playerSeat);
            foreach (SeatId seat in seats.Seats)
            {
                if (seat != playerSeat && CarOf(seat) == car && seats.GetState(seat) == SeatState.Free)
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>True when the player is seated and every other seat of that car is taken.</summary>
        public static bool PlayerCarIsFull(SeatRegistry seats) =>
            seats != null && seats.TryGetPlayerSeat(out SeatId playerSeat) && !CarHasOtherFreeSeat(seats, playerSeat);
    }
}
