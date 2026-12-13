using CongQuaExpress.UI;
using NUnit.Framework;

namespace CongQuaExpress.Tests.EditMode
{
    /// <summary>Temporary HUD Merit popups (DL-504) and the head popup curves (user 2026-12-13).</summary>
    public sealed class MeritPopupQueueTests
    {
        [Test]
        public void Changes_BecomeSignedPopups_ThatExpire()
        {
            var queue = new MeritPopupQueue(1f);
            queue.Reset(2);
            Assert.That(queue.Active, Is.Empty, "the starting total shows no popup");

            queue.OnTotalChanged(5);
            queue.OnTotalChanged(3);
            Assert.That(queue.Active.Count, Is.EqualTo(2));
            Assert.That(queue.Active[0].Delta, Is.EqualTo(3));
            Assert.That(queue.Active[1].Delta, Is.EqualTo(-2));
            Assert.That(queue.Total, Is.EqualTo(3));
            Assert.That(MeritPopupQueue.Format(3), Is.EqualTo("+3 Công đức"));
            Assert.That(MeritPopupQueue.Format(-2), Is.EqualTo("-2 Công đức"));

            queue.Tick(0.5f);
            Assert.That(queue.Active.Count, Is.EqualTo(2));
            queue.Tick(0.6f);
            Assert.That(queue.Active, Is.Empty);
        }

        [Test]
        public void NoChange_NoPopup_AndTheOldestIsDroppedBeyondTheLimit()
        {
            var queue = new MeritPopupQueue(1f, maxActive: 2);
            queue.OnTotalChanged(0);
            Assert.That(queue.Active, Is.Empty);
            queue.OnTotalChanged(1);
            queue.OnTotalChanged(2);
            queue.OnTotalChanged(4);
            Assert.That(queue.Active.Count, Is.EqualTo(2));
            Assert.That(queue.Active[0].Delta, Is.EqualTo(1));
            Assert.That(queue.Active[1].Delta, Is.EqualTo(2));
        }

        [Test]
        public void SameSignChanges_WithinTheMergeWindow_AddUpAndRestart()
        {
            var queue = new MeritPopupQueue(2f, maxActive: 3, mergeSeconds: 0.4f);
            queue.Reset(0);
            queue.OnTotalChanged(2);
            queue.Tick(0.2f);
            queue.OnTotalChanged(5);
            Assert.That(queue.Active.Count, Is.EqualTo(1), "+2 and +3 close together = one popup");
            Assert.That(queue.Active[0].Delta, Is.EqualTo(5));
            Assert.That(queue.Active[0].Age, Is.EqualTo(0f), "the merged popup plays again from the start");
            Assert.That(MeritPopupQueue.FormatNumber(5), Is.EqualTo("+5"));

            queue.OnTotalChanged(4);
            Assert.That(queue.Active.Count, Is.EqualTo(2), "a loss never merges into a gain");

            queue.Tick(0.5f);
            queue.OnTotalChanged(3);
            Assert.That(queue.Active.Count, Is.EqualTo(3), "after the window a new popup starts");
        }

        [Test]
        public void HeadPopupMotion_PopsIn_OvershootsGains_AndFadesOut()
        {
            const float life = 2.4f;
            Assert.That(MeritBurstMotion.PopScale(0f, MeritBurstMotion.GainOvershoot), Is.EqualTo(0f));
            Assert.That(MeritBurstMotion.PopScale(MeritBurstMotion.PopSeconds, MeritBurstMotion.GainOvershoot), Is.EqualTo(1f));
            float peak = 0f;
            for (float s = 0f; s < MeritBurstMotion.PopSeconds; s += 0.01f)
            {
                peak = UnityEngine.Mathf.Max(peak, MeritBurstMotion.PopScale(s, MeritBurstMotion.GainOvershoot));
            }

            Assert.That(peak, Is.InRange(1.15f, 1.35f), "a gain pops past full size");
            Assert.That(MeritBurstMotion.Alpha(1f, life), Is.EqualTo(1f));
            Assert.That(MeritBurstMotion.Alpha(life, life), Is.EqualTo(0f));
            Assert.That(MeritBurstMotion.Rise(true, life, life), Is.GreaterThan(40f), "a gain floats up");
            Assert.That(MeritBurstMotion.Rise(false, life, life), Is.LessThan(-20f), "a loss sinks");
            Assert.That(MeritBurstMotion.Shake(0.05f), Is.Not.EqualTo(0f));
            Assert.That(MeritBurstMotion.Shake(0.8f), Is.EqualTo(0f), "the loss shake settles");
        }
    }
}
