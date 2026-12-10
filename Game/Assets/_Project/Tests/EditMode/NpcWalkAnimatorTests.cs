using CongQuaExpress.NPC;
using NUnit.Framework;

namespace CongQuaExpress.Tests.EditMode
{
    /// <summary>NPC walk (presentation only): frame timing loops from frame 0; a step is a small sideways move, not stillness or a teleport.</summary>
    public sealed class NpcWalkAnimatorTests
    {
        [Test]
        public void FrameAt_StartsOnFirstFrame_StepsAtRate_AndLoops()
        {
            Assert.AreEqual(0, NpcWalkAnimator.FrameAt(0f, 5f, 4));
            Assert.AreEqual(0, NpcWalkAnimator.FrameAt(0.199f, 5f, 4));
            Assert.AreEqual(1, NpcWalkAnimator.FrameAt(0.2f, 5f, 4));
            Assert.AreEqual(3, NpcWalkAnimator.FrameAt(0.79f, 5f, 4));
            Assert.AreEqual(0, NpcWalkAnimator.FrameAt(0.8f, 5f, 4));
            Assert.AreEqual(-1, NpcWalkAnimator.FrameAt(1f, 5f, 0));
        }

        [Test]
        public void IsStep_IgnoresStillnessAndTeleports_InBothDirections()
        {
            Assert.IsFalse(NpcWalkAnimator.IsStep(0f, 0.0005f, 0.5f), "still");
            Assert.IsTrue(NpcWalkAnimator.IsStep(0.03f, 0.0005f, 0.5f), "walking right");
            Assert.IsTrue(NpcWalkAnimator.IsStep(-0.03f, 0.0005f, 0.5f), "walking left");
            Assert.IsFalse(NpcWalkAnimator.IsStep(3f, 0.0005f, 0.5f), "Place to a far point");
        }
    }
}
