using CongQuaExpress.NPC;
using CongQuaExpress.Player;
using CongQuaExpress.Systems;
using NUnit.Framework;

namespace CongQuaExpress.Tests.EditMode
{
    /// <summary>Intro gameplay acting (user 2026-12-10): protagonist poses per opening step; passenger idle loops; screen glow.</summary>
    public sealed class OpeningActingTests
    {
        [Test]
        public void Acting_FollowsTheDefaultOpeningScript()
        {
            var acting = new OpeningActing();
            Assert.That(acting.IsActive, Is.False);
            Assert.That(acting.Pose, Is.EqualTo(OpeningActingPose.Normal));

            acting.OnStep(OpeningSystemStepKind.Chime);
            Assert.That(acting.Pose, Is.EqualTo(OpeningActingPose.Surprised));
            acting.Tick(1.5f);
            Assert.That(acting.Pose, Is.EqualTo(OpeningActingPose.Surprised), "startled for the whole chime step");

            acting.OnStep(OpeningSystemStepKind.Thought); // "(...Tiếng gì vậy?)"
            Assert.That(acting.Pose, Is.EqualTo(OpeningActingPose.LookLeft));
            acting.Tick(OpeningActing.GlanceSeconds);
            Assert.That(acting.Pose, Is.EqualTo(OpeningActingPose.LookRight));
            acting.Tick(OpeningActing.GlanceSeconds);
            Assert.That(acting.Pose, Is.EqualTo(OpeningActingPose.LookLeft), "keeps looking around until the click");

            acting.OnStep(OpeningSystemStepKind.Activation);
            Assert.That(acting.Pose, Is.EqualTo(OpeningActingPose.LookRight), "looks at the window and the mascot (top right)");
            acting.OnStep(OpeningSystemStepKind.Window);
            acting.OnStep(OpeningSystemStepKind.Window);
            acting.Tick(10f);
            Assert.That(acting.Pose, Is.EqualTo(OpeningActingPose.LookRight));

            acting.OnStep(OpeningSystemStepKind.CloseWindow);
            Assert.That(acting.Pose, Is.EqualTo(OpeningActingPose.Surprised));
            acting.Tick(OpeningActing.CloseStartleSeconds);
            Assert.That(acting.Pose, Is.EqualTo(OpeningActingPose.Normal));

            acting.OnStep(OpeningSystemStepKind.Thought); // "(...Mình bị ảo giác à?)"
            Assert.That(acting.Pose, Is.EqualTo(OpeningActingPose.Normal), "after the window the last thought is calm");

            acting.End();
            Assert.That(acting.IsActive, Is.False);
            Assert.That(acting.Pose, Is.EqualTo(OpeningActingPose.Normal));
        }

        [Test]
        public void Acting_EndAtAnyTime_ReturnsToNormal()
        {
            var acting = new OpeningActing();
            acting.OnStep(OpeningSystemStepKind.Chime);
            acting.OnStep(OpeningSystemStepKind.Thought);
            acting.End(); // "Bỏ qua"
            Assert.That(acting.Pose, Is.EqualTo(OpeningActingPose.Normal));

            acting.OnStep(OpeningSystemStepKind.Thought);
            Assert.That(acting.Pose, Is.EqualTo(OpeningActingPose.LookLeft), "a new run starts fresh (window not seen yet)");
        }

        [Test]
        public void FrameLoop_WrapsAndClampsHoldTimes()
        {
            Assert.That(SpriteFrameLoop.NextFrame(0, 2), Is.EqualTo(1));
            Assert.That(SpriteFrameLoop.NextFrame(1, 2), Is.EqualTo(0));
            Assert.That(SpriteFrameLoop.NextFrame(2, 3), Is.EqualTo(0));
            Assert.That(SpriteFrameLoop.NextFrame(5, 0), Is.EqualTo(0));

            Assert.That(SpriteFrameLoop.HoldFor(0f, 0.6f, 1.6f), Is.EqualTo(0.6f).Within(1e-5f));
            Assert.That(SpriteFrameLoop.HoldFor(1f, 0.6f, 1.6f), Is.EqualTo(1.6f).Within(1e-5f));
            Assert.That(SpriteFrameLoop.HoldFor(0.5f, 1.6f, 0.6f), Is.EqualTo(1.1f).Within(1e-5f), "swapped bounds still work");
            Assert.That(SpriteFrameLoop.HoldFor(0f, 0f, 0f), Is.EqualTo(0.05f).Within(1e-5f), "never a zero hold");
        }

        [Test]
        public void ScreenGlow_EasesSmoothlyWithoutOvershoot()
        {
            float v = 0f;
            float previous = 0f;
            for (int i = 0; i < 60; i++)
            {
                v = ScreenGlow.Ease(v, 0.7f, 1f / 60f, 0.35f);
                Assert.That(v, Is.GreaterThanOrEqualTo(previous));
                Assert.That(v, Is.LessThanOrEqualTo(0.7f));
                previous = v;
            }

            Assert.That(v, Is.GreaterThan(0.65f), "reaches the goal within about a second");
            float oneStep = ScreenGlow.Ease(0f, 0.7f, 1f / 60f, 0.35f);
            Assert.That(oneStep, Is.LessThan(0.1f), "no jump in a single frame");
            Assert.That(ScreenGlow.Ease(0.2f, 0.5f, 0.1f, 0f), Is.EqualTo(0.5f));
        }
    }
}
