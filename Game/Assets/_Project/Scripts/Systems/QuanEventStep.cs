namespace CongQuaExpress.Systems
{
    /// <summary>Where Quân's event (D1-E02) is (debug view, tests).</summary>
    public enum QuanEventStep
    {
        Waiting = 0,
        Approaching = 1,
        Intro = 2,
        Request = 3,
        AfterChoice = 4,
        Investigating = 5,
        Transfer = 6,
        SteppingAside = 7,
        Done = 8,

        /// <summary>The player had left the seat beside the girl: Quân walks in and takes it silently (user 2026-12-12).</summary>
        TakingSeat = 9,
    }
}
