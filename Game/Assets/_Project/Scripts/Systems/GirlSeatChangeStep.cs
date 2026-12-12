namespace CongQuaExpress.Systems
{
    /// <summary>Where the girl's seat change (D1-I04 warning outcome) is (debug view, tests).</summary>
    public enum GirlSeatChangeStep
    {
        Idle = 0,
        Waiting = 1,
        Walking = 2,
        Confrontation = 3,
        Done = 4,

        /// <summary>She sits beside Quân; the protagonist stood up and the scene waits until the player clicks the girl or Quân (PROPOSED, DL-502).</summary>
        AwaitingPlayer = 5,

        /// <summary>Quân sits beside her: she first asks him to come and talk (<c>D1_GIRL_CALL_QUAN</c>, user 2026-12-12).</summary>
        CallingQuan = 6,
    }
}
