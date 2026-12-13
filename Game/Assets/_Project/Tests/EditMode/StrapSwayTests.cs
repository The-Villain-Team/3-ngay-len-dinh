using CongQuaExpress.Train;
using NUnit.Framework;

namespace CongQuaExpress.Tests.EditMode
{
    /// <summary>Hanging strap sway (user 2026-12-13): idle swing scaled by train speed, and the inertia lean spring.</summary>
    public sealed class StrapSwayTests
    {
        [Test]
        public void IdleSwing_IsZeroAtAStation_AndBoundedWhileRunning()
        {
            for (float p = 0f; p < 20f; p += 0.13f)
            {
                Assert.That(StrapSway.Angle(p, 1.7f, 0f, 1.5f), Is.EqualTo(0f));
                Assert.That(System.Math.Abs(StrapSway.Angle(p, 1.7f, 1f, 1.5f)), Is.LessThanOrEqualTo(1.5f + 1e-4f));
            }
        }

        [Test]
        public void Spring_SettlesOnTheTarget_AndSurvivesAFrameHitch()
        {
            float value = 0f;
            float velocity = 0f;
            StrapSway.StepSpring(ref value, ref velocity, 5f, 0.8f, 0.25f, 2f); // a 2 s hitch is clamped
            Assert.That(float.IsNaN(value) || System.Math.Abs(value) > 50f, Is.False);

            for (int i = 0; i < 60 * 15; i++)
            {
                StrapSway.StepSpring(ref value, ref velocity, 5f, 0.8f, 0.25f, 1f / 60f);
            }

            Assert.That(value, Is.EqualTo(5f).Within(0.05f));
        }
    }
}
