using System;

namespace CongQuaExpress.Player
{
    /// <summary>
    /// Player pose rules (P1-13, DL-203), plain C# so they are EditMode-testable. Transitions (GDD §4.3, adapted by DL-203):
    /// Sitting → StandingUp (W / Up held for the hold threshold; or <see cref="RequestStandUp"/>) → Standing ⇄ Moving (A/D only
    /// while standing) → Sitting (only through <see cref="NotifySeated"/>, after the Seat System accepted the sit).
    /// <list type="bullet">
    /// <item>Releasing W before the threshold cancels; reaching it starts the stand-up exactly once.</item>
    /// <item>While gameplay input is locked, the hold does not count (it restarts), A/D and S do nothing (GDD §4.5).</item>
    /// <item>The stand-up runs to completion once started (its own StandingUp lock is held by the controller meanwhile).</item>
    /// <item>A/D held when the stand-up completes starts movement on the next tick (no extra rule; BASELINE FOR TESTING, DL-463).</item>
    /// </list>
    /// </summary>
    public sealed class PlayerPoseMachine
    {
        private const float MoveDeadZone = 0.1f;

        public PlayerPoseMachine(PlayerPose initial)
        {
            if (initial == PlayerPose.StandingUp)
            {
                throw new ArgumentException("A player cannot start in the middle of standing up.", nameof(initial));
            }

            Pose = initial;
        }

        public PlayerPose Pose { get; private set; }

        /// <summary>Seconds W has been held toward the hold threshold (0 when not holding).</summary>
        public float HoldSeconds { get; private set; }

        /// <summary>Seconds left in the current stand-up.</summary>
        public float StandUpRemaining { get; private set; }

        /// <summary>
        /// Advances the rules by one frame.
        /// </summary>
        /// <param name="deltaTime">Frame time in seconds.</param>
        /// <param name="moveAxis">-1 … 1 from A/D (Left/Right).</param>
        /// <param name="standHeld">W or Up arrow is held.</param>
        /// <param name="sitPressed">S or Down arrow was pressed this frame.</param>
        /// <param name="inputLocked">Gameplay input is locked by anything other than this player's own stand-up.</param>
        /// <param name="holdThreshold">Hold-to-stand duration (config).</param>
        /// <param name="standUpDuration">Stand-up duration (config).</param>
        public PlayerPoseStep Tick(float deltaTime, float moveAxis, bool standHeld, bool sitPressed, bool inputLocked,
            float holdThreshold, float standUpDuration)
        {
            var step = new PlayerPoseStep();
            switch (Pose)
            {
                case PlayerPose.Sitting:
                    if (inputLocked || !standHeld)
                    {
                        HoldSeconds = 0f;
                        break;
                    }

                    HoldSeconds += deltaTime;
                    if (HoldSeconds >= holdThreshold)
                    {
                        BeginStandUp(standUpDuration);
                        step.StandUpStarted = true;
                    }

                    break;

                case PlayerPose.StandingUp:
                    StandUpRemaining -= deltaTime;
                    if (StandUpRemaining <= 0f)
                    {
                        StandUpRemaining = 0f;
                        Pose = PlayerPose.Standing;
                        step.StandUpCompleted = true;
                    }

                    break;

                default:
                    if (inputLocked)
                    {
                        Pose = PlayerPose.Standing;
                        break;
                    }

                    if (sitPressed)
                    {
                        step.SitRequested = true;
                    }

                    if (Math.Abs(moveAxis) > MoveDeadZone)
                    {
                        Pose = PlayerPose.Moving;
                        step.MoveAxis = Math.Sign(moveAxis);
                    }
                    else
                    {
                        Pose = PlayerPose.Standing;
                    }

                    break;
            }

            return step;
        }

        /// <summary>Starts a stand-up from Sitting (transfer request, <c>IPlayer.RequestStandUp</c>). False if not seated.</summary>
        public bool RequestStandUp(float standUpDuration)
        {
            if (Pose != PlayerPose.Sitting)
            {
                return false;
            }

            BeginStandUp(standUpDuration);
            return true;
        }

        /// <summary>The Seat System accepted a sit: the pose becomes Sitting.</summary>
        public void NotifySeated()
        {
            Pose = PlayerPose.Sitting;
            HoldSeconds = 0f;
            StandUpRemaining = 0f;
        }

        /// <summary>
        /// The requested move was fully blocked (e.g. a closed train end): the player is standing still, not moving, so
        /// stamina uses the standing rate (P1-15).
        /// </summary>
        public void NotifyBlocked()
        {
            if (Pose == PlayerPose.Moving)
            {
                Pose = PlayerPose.Standing;
            }
        }

        /// <summary>The seat was taken away by the Seat System (not through a stand-up): the pose becomes Standing.</summary>
        public void ForceStanding()
        {
            Pose = PlayerPose.Standing;
            HoldSeconds = 0f;
            StandUpRemaining = 0f;
        }

        private void BeginStandUp(float duration)
        {
            Pose = PlayerPose.StandingUp;
            HoldSeconds = 0f;
            StandUpRemaining = Math.Max(0f, duration);
        }
    }
}
