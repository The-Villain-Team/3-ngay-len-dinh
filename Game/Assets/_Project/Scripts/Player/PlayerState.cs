namespace CongQuaExpress.Player
{
    /// <summary>
    /// The eight player states of P1-13 / GDD §4.2. Sitting, StandingUp, Standing and Moving come from the pose; Dialogue,
    /// FocusView and Ending mirror the GameState mode (DL-301), with the pose kept underneath so the previous state returns
    /// when the mode ends (GDD §4.3). Interacting ("entering or leaving an interaction") has no enter/exit animation in the
    /// greybox, so it is never reported (minimum support, as P1-13 allows).
    /// </summary>
    public enum PlayerState
    {
        Sitting = 0,
        StandingUp = 1,
        Standing = 2,
        Moving = 3,
        Interacting = 4,
        Dialogue = 5,
        FocusView = 6,
        Ending = 7,
    }
}
