namespace CongQuaExpress.Player
{
    /// <summary>What happened in one <see cref="PlayerPoseMachine.Tick"/>; the controller acts on it.</summary>
    public struct PlayerPoseStep
    {
        /// <summary>The hold threshold was reached this frame; acquire the StandingUp lock.</summary>
        public bool StandUpStarted;

        /// <summary>The stand-up finished this frame; release the lock and the seat (the "stand-up completed" signal).</summary>
        public bool StandUpCompleted;

        /// <summary>S / Down was pressed while standing; ask the Seat System for a seat.</summary>
        public bool SitRequested;

        /// <summary>-1, 0 or 1: the direction to move this frame.</summary>
        public int MoveAxis;
    }
}
