using CongQuaExpress.Core;

namespace CongQuaExpress.Player
{
    /// <summary>Maps pose + mode to the reported <see cref="PlayerState"/>.</summary>
    public static class PlayerStates
    {
        public static PlayerState From(PlayerPose pose, GameMode mode)
        {
            switch (mode)
            {
                case GameMode.Dialogue:
                    return PlayerState.Dialogue;
                case GameMode.FocusView:
                    return PlayerState.FocusView;
                case GameMode.Ending:
                    return PlayerState.Ending;
            }

            switch (pose)
            {
                case PlayerPose.Sitting:
                    return PlayerState.Sitting;
                case PlayerPose.StandingUp:
                    return PlayerState.StandingUp;
                case PlayerPose.Moving:
                    return PlayerState.Moving;
                default:
                    return PlayerState.Standing;
            }
        }
    }
}
