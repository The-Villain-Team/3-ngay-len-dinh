using CongQuaExpress.UI;
using NUnit.Framework;

namespace CongQuaExpress.Tests.EditMode
{
    /// <summary>Temporary HUD Merit popups (DL-504).</summary>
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
    }
}
