using CongQuaExpress.Interaction;
using NUnit.Framework;

namespace CongQuaExpress.Tests.EditMode
{
    /// <summary>Mouse-only control rules (DL-529).</summary>
    public sealed class PointerGestureTests
    {
        private const float PlayerX = 500f;
        private const float Hold = 0.5f;

        [Test]
        public void Walk_PointerRightOfPlayer_MovesRight_LeftOfPlayer_MovesLeft()
        {
            var gesture = new PointerGesture();
            gesture.Begin(PointerPressKind.Walk);
            Assert.That(gesture.Tick(0.1f, true, 100f + PlayerX, PlayerX, Hold).MoveAxis, Is.EqualTo(1));
            Assert.That(gesture.Tick(0.1f, true, PlayerX - 100f, PlayerX, Hold).MoveAxis, Is.EqualTo(-1));
        }

        [Test]
        public void Walk_ReferenceIsThePlayerNotTheScreenCentre()
        {
            var gesture = new PointerGesture();
            gesture.Begin(PointerPressKind.Walk);
            // Pointer on the left part of the screen but right of a player standing further left: right.
            Assert.That(gesture.Tick(0.1f, true, 300f, 100f, Hold).MoveAxis, Is.EqualTo(1));
        }

        [Test]
        public void Walk_PointerOverThePlayer_Pauses()
        {
            var gesture = new PointerGesture();
            gesture.Begin(PointerPressKind.Walk);
            Assert.That(gesture.Tick(0.1f, true, PlayerX + PointerGesture.WalkDeadZonePixels * 0.5f, PlayerX, Hold).MoveAxis, Is.Zero);
            Assert.That(gesture.Active, Is.EqualTo(PointerPressKind.Walk), "the walk resumes if the pointer moves away");
        }

        [Test]
        public void Release_EndsAnyGesture()
        {
            var gesture = new PointerGesture();
            gesture.Begin(PointerPressKind.Walk);
            PointerGestureStep step = gesture.Tick(0.1f, false, PlayerX + 100f, PlayerX, Hold);
            Assert.That(step.MoveAxis, Is.Zero);
            Assert.That(gesture.Active, Is.EqualTo(PointerPressKind.None));
            Assert.That(gesture.Tick(0.1f, true, PlayerX + 100f, PlayerX, Hold).MoveAxis, Is.Zero, "holding again needs a new press");
        }

        [Test]
        public void Stand_ReportsTheHoldOnlyWhileHeld()
        {
            var gesture = new PointerGesture();
            gesture.Begin(PointerPressKind.Stand);
            PointerGestureStep step = gesture.Tick(0.1f, true, 0f, PlayerX, Hold);
            Assert.That(step.StandHeld, Is.True);
            Assert.That(step.MoveAxis, Is.Zero, "a stand hold never walks");
            Assert.That(gesture.Tick(0.1f, false, 0f, PlayerX, Hold).StandHeld, Is.False);
        }

        [Test]
        public void Seat_CompletesOnceAfterTheThreshold()
        {
            var gesture = new PointerGesture();
            gesture.Begin(PointerPressKind.Seat);
            Assert.That(gesture.Tick(0.3f, true, 0f, PlayerX, Hold).SeatHoldCompleted, Is.False);
            Assert.That(gesture.Tick(0.3f, true, 0f, PlayerX, Hold).SeatHoldCompleted, Is.True);
            Assert.That(gesture.Tick(0.3f, true, 0f, PlayerX, Hold).SeatHoldCompleted, Is.False, "fires once per press");
        }

        [Test]
        public void Seat_ReleasedEarly_DoesNotSit()
        {
            var gesture = new PointerGesture();
            gesture.Begin(PointerPressKind.Seat);
            gesture.Tick(0.3f, true, 0f, PlayerX, Hold);
            gesture.Tick(0.1f, false, 0f, PlayerX, Hold);
            Assert.That(gesture.Tick(0.3f, true, 0f, PlayerX, Hold).SeatHoldCompleted, Is.False);
        }

        [Test]
        public void Cancel_StopsTheGesture()
        {
            var gesture = new PointerGesture();
            gesture.Begin(PointerPressKind.Seat);
            gesture.Tick(0.4f, true, 0f, PlayerX, Hold);
            gesture.Cancel();
            Assert.That(gesture.Tick(0.4f, true, 0f, PlayerX, Hold).SeatHoldCompleted, Is.False);
        }
    }
}
