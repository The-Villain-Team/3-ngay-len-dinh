using CongQuaExpress.Core;
using CongQuaExpress.Player;
using NUnit.Framework;

namespace CongQuaExpress.Tests.EditMode
{
    /// <summary>P1-13 player state rules: hold-to-stand threshold, stand-up once, locks, A/D only while standing.</summary>
    public sealed class PlayerPoseMachineTests
    {
        private const float Hold = 0.45f;
        private const float StandUp = 0.5f;

        private static PlayerPoseStep Tick(PlayerPoseMachine m, float dt, float axis = 0f, bool w = false, bool s = false, bool locked = false) =>
            m.Tick(dt, axis, w, s, locked, Hold, StandUp);

        [Test]
        public void ReleasingBeforeThreshold_DoesNotStand()
        {
            var m = new PlayerPoseMachine(PlayerPose.Sitting);
            Tick(m, 0.2f, w: true);
            Tick(m, 0.2f, w: true);
            Tick(m, 0.1f);
            Assert.That(m.Pose, Is.EqualTo(PlayerPose.Sitting));
            Assert.That(m.HoldSeconds, Is.EqualTo(0f));
            Tick(m, 0.2f, w: true);
            Assert.That(m.Pose, Is.EqualTo(PlayerPose.Sitting), "the hold restarts after a release");
        }

        [Test]
        public void HoldingPastThreshold_StartsStandUpExactlyOnce_ThenCompletes()
        {
            var m = new PlayerPoseMachine(PlayerPose.Sitting);
            int starts = 0, completions = 0;
            for (int i = 0; i < 100; i++)
            {
                PlayerPoseStep step = Tick(m, 0.05f, w: true);
                starts += step.StandUpStarted ? 1 : 0;
                completions += step.StandUpCompleted ? 1 : 0;
            }

            Assert.That(starts, Is.EqualTo(1));
            Assert.That(completions, Is.EqualTo(1));
            Assert.That(m.Pose, Is.EqualTo(PlayerPose.Standing));
        }

        [Test]
        public void StandUp_TakesTheConfiguredDuration()
        {
            var m = new PlayerPoseMachine(PlayerPose.Sitting);
            Assert.That(Tick(m, 0.46f, w: true).StandUpStarted, Is.True);
            Assert.That(Tick(m, 0.3f).StandUpCompleted, Is.False);
            Assert.That(m.Pose, Is.EqualTo(PlayerPose.StandingUp));
            Assert.That(Tick(m, 0.21f).StandUpCompleted, Is.True);
            Assert.That(m.Pose, Is.EqualTo(PlayerPose.Standing));
        }

        [Test]
        public void LockedInput_DoesNotCountTheHold_NorMoveNorSit()
        {
            var m = new PlayerPoseMachine(PlayerPose.Sitting);
            for (int i = 0; i < 20; i++)
            {
                Tick(m, 0.1f, axis: 1f, w: true, s: true, locked: true);
            }

            Assert.That(m.Pose, Is.EqualTo(PlayerPose.Sitting));
            Assert.That(m.HoldSeconds, Is.EqualTo(0f));

            var standing = new PlayerPoseMachine(PlayerPose.Standing);
            PlayerPoseStep step = Tick(standing, 0.1f, axis: 1f, s: true, locked: true);
            Assert.That(step.MoveAxis, Is.EqualTo(0));
            Assert.That(step.SitRequested, Is.False);
            Assert.That(standing.Pose, Is.EqualTo(PlayerPose.Standing));
        }

        [Test]
        public void AxisWhileSeated_IsIgnored()
        {
            var m = new PlayerPoseMachine(PlayerPose.Sitting);
            PlayerPoseStep step = Tick(m, 0.1f, axis: -1f);
            Assert.That(step.MoveAxis, Is.EqualTo(0));
            Assert.That(m.Pose, Is.EqualTo(PlayerPose.Sitting));
        }

        [Test]
        public void Standing_MovesHorizontally_AndRequestsSit()
        {
            var m = new PlayerPoseMachine(PlayerPose.Standing);
            PlayerPoseStep step = Tick(m, 0.1f, axis: -0.7f);
            Assert.That(step.MoveAxis, Is.EqualTo(-1));
            Assert.That(m.Pose, Is.EqualTo(PlayerPose.Moving));
            step = Tick(m, 0.1f, s: true);
            Assert.That(step.SitRequested, Is.True);
            Assert.That(m.Pose, Is.EqualTo(PlayerPose.Standing), "sitting only happens when the Seat System accepts");
            m.NotifySeated();
            Assert.That(m.Pose, Is.EqualTo(PlayerPose.Sitting));
        }

        [Test]
        public void BlockedMove_CountsAsStanding()
        {
            var m = new PlayerPoseMachine(PlayerPose.Standing);
            Tick(m, 0.1f, axis: 1f);
            Assert.That(m.Pose, Is.EqualTo(PlayerPose.Moving));
            m.NotifyBlocked();
            Assert.That(m.Pose, Is.EqualTo(PlayerPose.Standing));
        }

        [Test]
        public void StandUp_RunsToCompletion_EvenIfLockedMeanwhile()
        {
            var m = new PlayerPoseMachine(PlayerPose.Sitting);
            Tick(m, 0.5f, w: true);
            Assert.That(Tick(m, 0.6f, locked: true).StandUpCompleted, Is.True);
        }

        [Test]
        public void RequestStandUp_OnlyFromSitting()
        {
            var m = new PlayerPoseMachine(PlayerPose.Standing);
            Assert.That(m.RequestStandUp(StandUp), Is.False);
            m.NotifySeated();
            Assert.That(m.RequestStandUp(StandUp), Is.True);
            Assert.That(m.Pose, Is.EqualTo(PlayerPose.StandingUp));
        }

        [Test]
        public void ReportedState_FollowsTheMode_AndKeepsThePoseUnderneath()
        {
            Assert.That(PlayerStates.From(PlayerPose.Sitting, GameMode.Dialogue), Is.EqualTo(PlayerState.Dialogue));
            Assert.That(PlayerStates.From(PlayerPose.Sitting, GameMode.FocusView), Is.EqualTo(PlayerState.FocusView));
            Assert.That(PlayerStates.From(PlayerPose.Standing, GameMode.Ending), Is.EqualTo(PlayerState.Ending));
            Assert.That(PlayerStates.From(PlayerPose.Sitting, GameMode.Gameplay), Is.EqualTo(PlayerState.Sitting));
            Assert.That(PlayerStates.From(PlayerPose.Moving, GameMode.Gameplay), Is.EqualTo(PlayerState.Moving));
            Assert.That(PlayerStates.From(PlayerPose.StandingUp, GameMode.Cutscene), Is.EqualTo(PlayerState.StandingUp));
        }
    }
}
