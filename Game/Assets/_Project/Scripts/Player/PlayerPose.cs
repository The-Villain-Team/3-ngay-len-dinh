namespace CongQuaExpress.Player
{
    /// <summary>
    /// The player's own body state (P1-13, GDD §4.2). The global modes (Dialogue, Focus View, Ending) are owned by GameState
    /// (DL-301) and do not change the pose: a seated player stays <see cref="Sitting"/> through a dialogue (P1-14).
    /// </summary>
    public enum PlayerPose
    {
        Sitting = 0,
        StandingUp = 1,
        Standing = 2,
        Moving = 3,
    }
}
