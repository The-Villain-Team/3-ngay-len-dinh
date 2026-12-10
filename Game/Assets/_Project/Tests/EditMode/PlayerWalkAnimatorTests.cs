using CongQuaExpress.Player;
using NUnit.Framework;

namespace CongQuaExpress.Tests.EditMode
{
    /// <summary>Walk cycle frame timing (presentation only): starts on frame 0, steps at the given rate, loops.</summary>
    public sealed class PlayerWalkAnimatorTests
    {
        [Test]
        public void FrameAt_StartsOnFirstFrame_StepsAtRate_AndLoops()
        {
            Assert.AreEqual(0, PlayerWalkAnimator.FrameAt(0f, 10f, 8));
            Assert.AreEqual(0, PlayerWalkAnimator.FrameAt(0.099f, 10f, 8));
            Assert.AreEqual(1, PlayerWalkAnimator.FrameAt(0.1f, 10f, 8));
            Assert.AreEqual(7, PlayerWalkAnimator.FrameAt(0.75f, 10f, 8));
            Assert.AreEqual(0, PlayerWalkAnimator.FrameAt(0.8f, 10f, 8));
            Assert.AreEqual(2, PlayerWalkAnimator.FrameAt(1.0f, 10f, 8));
        }

        [Test]
        public void Step_OnFrameChange_MovesOnlyWhenTheFrameChanges_ByThatFramesDistance()
        {
            float[] advance = { 0.1f, 0.2f, 0.3f };
            int frame = 0;
            float time = 0f;
            Assert.AreEqual(0f, PlayerWalkAnimator.Step(advance, 10f, true, 0.05f, ref frame, ref time), 1e-5f, "mid-frame: foot planted");
            Assert.AreEqual(0.1f, PlayerWalkAnimator.Step(advance, 10f, true, 0.05f, ref frame, ref time), 1e-5f, "frame 0 -> 1");
            Assert.AreEqual(1, frame);
            Assert.AreEqual(0.5f, PlayerWalkAnimator.Step(advance, 10f, true, 0.2f, ref frame, ref time), 1e-5f, "two frames in one tick");
            Assert.AreEqual(0, frame, "loops");
        }

        [Test]
        public void Step_Glide_SpreadsTheDistanceEvenly_AndNeverMovesBackward()
        {
            float[] advance = { 0.2f, -0.1f };
            int frame = 0;
            float time = 0f;
            Assert.AreEqual(0.1f, PlayerWalkAnimator.Step(advance, 10f, false, 0.05f, ref frame, ref time), 1e-5f);
            Assert.AreEqual(0.1f, PlayerWalkAnimator.Step(advance, 10f, false, 0.1f, ref frame, ref time), 1e-5f, "negative = 0");
        }

        [Test]
        public void FrameAt_NoFrames_ReturnsMinusOne()
        {
            Assert.AreEqual(-1, PlayerWalkAnimator.FrameAt(1f, 10f, 0));
        }
    }
}
