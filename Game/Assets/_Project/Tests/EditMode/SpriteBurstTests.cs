using CongQuaExpress.NPC;
using NUnit.Framework;

namespace CongQuaExpress.Tests.EditMode
{
    /// <summary>Occasional sprite burst (presentation only): waits stay in range, frames follow their durations, then the burst ends.</summary>
    public sealed class SpriteBurstTests
    {
        [Test]
        public void WaitFor_StaysInTheGivenRange_AndIsClamped()
        {
            Assert.AreEqual(8f, SpriteBurst.WaitFor(0f, 8f, 12f), 1e-4f);
            Assert.AreEqual(12f, SpriteBurst.WaitFor(1f, 8f, 12f), 1e-4f);
            Assert.AreEqual(10f, SpriteBurst.WaitFor(0.5f, 12f, 8f), 1e-4f, "min and max swapped");
            Assert.AreEqual(0.5f, SpriteBurst.WaitFor(0.3f, 0f, 0f), 1e-4f, "never shorter than 0.5 s");
        }

        [Test]
        public void FrameAt_FollowsTheDurations_ThenEnds()
        {
            float[] d = { 0.3f, 1.2f };
            Assert.AreEqual(0, SpriteBurst.FrameAt(0f, 2, d));
            Assert.AreEqual(0, SpriteBurst.FrameAt(0.29f, 2, d));
            Assert.AreEqual(1, SpriteBurst.FrameAt(0.31f, 2, d));
            Assert.AreEqual(1, SpriteBurst.FrameAt(1.49f, 2, d));
            Assert.AreEqual(-1, SpriteBurst.FrameAt(1.51f, 2, d), "over: back to the idle loop");
        }

        [Test]
        public void DurationOf_UsesTheLastGivenDuration_ForMissingEntries()
        {
            Assert.AreEqual(0.4f, SpriteBurst.DurationOf(3, new[] { 0.2f, 0.4f }), 1e-4f);
            Assert.AreEqual(0.2f, SpriteBurst.DurationOf(0, null), 1e-4f);
            Assert.AreEqual(0.05f, SpriteBurst.DurationOf(0, new[] { 0f }), 1e-4f);
        }
    }
}
