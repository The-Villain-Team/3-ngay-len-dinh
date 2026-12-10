using CongQuaExpress.Interaction;
using NUnit.Framework;

namespace CongQuaExpress.Tests.EditMode
{
    /// <summary>Mouse rules (DL-565, DL-566): the mouse interacts; walking is A/D.</summary>
    public sealed class PointerGestureTests
    {
        [Test]
        public void Standing_ClickOnEmptySpace_DoesNothing()
        {
            Assert.That(PointerGesture.Classify(false, false, false, false), Is.EqualTo(PointerPressKind.None));
        }

        [Test]
        public void Standing_ClickOnASeat_AsksToSit()
        {
            Assert.That(PointerGesture.Classify(false, true, false, false), Is.EqualTo(PointerPressKind.Seat));
        }

        [Test]
        public void Standing_ClickOnOwnBody_DoesNothing()
        {
            Assert.That(PointerGesture.Classify(false, false, true, false), Is.EqualTo(PointerPressKind.None));
        }

        [Test]
        public void Seated_ClickOnThePlayer_StandsUp_EvenOverTheSeat()
        {
            Assert.That(PointerGesture.Classify(false, false, true, true), Is.EqualTo(PointerPressKind.Stand));
            Assert.That(PointerGesture.Classify(false, true, true, true), Is.EqualTo(PointerPressKind.Stand), "the own seat is under the player");
        }

        [Test]
        public void Seated_EmptySpaceAndOtherSeats_DoNothing()
        {
            Assert.That(PointerGesture.Classify(false, false, false, true), Is.EqualTo(PointerPressKind.None));
            Assert.That(PointerGesture.Classify(false, true, false, true), Is.EqualTo(PointerPressKind.None));
        }

        [Test]
        public void NpcOrProp_IsAnInteraction_NotAGesture()
        {
            Assert.That(PointerGesture.Classify(true, false, false, false), Is.EqualTo(PointerPressKind.None));
            Assert.That(PointerGesture.Classify(true, false, true, true), Is.EqualTo(PointerPressKind.None));
        }
    }
}
