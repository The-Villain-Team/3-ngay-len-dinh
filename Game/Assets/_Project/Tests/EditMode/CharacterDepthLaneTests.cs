using System.Collections.Generic;
using CongQuaExpress.NPC;
using NUnit.Framework;
using State = CongQuaExpress.NPC.CharacterDepthLane.LaneState;

namespace CongQuaExpress.Tests.EditMode
{
    /// <summary>train_v2 walk-through fix (a + b): draw order by state and the front-lane rule.</summary>
    public sealed class CharacterDepthLaneTests
    {
        private const float Overlap = 1.3f;

        [Test]
        public void Order_SeatedBelowStandingBelowFront_PlayerWinsTies_PartsKeepTheirOffsets()
        {
            int seated = CharacterDepthLane.OrderFor(State.Seated, false, 5, 5);
            int standing = CharacterDepthLane.OrderFor(State.Standing, false, 5, 5);
            int front = CharacterDepthLane.OrderFor(State.Front, false, 5, 5);
            Assert.That(seated, Is.LessThan(standing));
            Assert.That(standing, Is.LessThan(front));
            Assert.That(CharacterDepthLane.OrderFor(State.Standing, true, 10, 10), Is.GreaterThan(standing), "player in front of a standing NPC");
            Assert.That(CharacterDepthLane.OrderFor(State.Standing, true, 10, 10), Is.LessThan(front), "a walking NPC passes in front of the standing player");
            Assert.That(CharacterDepthLane.OrderFor(State.Standing, false, 4, 5), Is.EqualTo(standing - 1), "outline / shadow stay one below the body");
            Assert.That(CharacterDepthLane.OrderFor(State.Seated, false, 0, 5), Is.GreaterThan(0), "story NPCs stay above seat passengers (order 0)");
        }

        [Test]
        public void Front_TakenOnlyWhileWalkingIntoAStandingCharacter()
        {
            var standingNear = new List<(float, State)> { (10.5f, State.Standing) };
            Assert.That(CharacterDepthLane.WantsFront(true, false, 10f, standingNear, Overlap), Is.True);
            Assert.That(CharacterDepthLane.WantsFront(false, false, 10f, standingNear, Overlap), Is.False, "standing still never steps forward");
            Assert.That(CharacterDepthLane.WantsFront(true, false, 12f, standingNear, Overlap), Is.False, "too far");
        }

        [Test]
        public void Front_KeptAfterStoppingWhileStillOverlapping_DroppedWhenClear()
        {
            var near = new List<(float, State)> { (10.5f, State.Standing) };
            Assert.That(CharacterDepthLane.WantsFront(false, true, 10f, near, Overlap), Is.True);
            Assert.That(CharacterDepthLane.WantsFront(false, true, 14f, near, Overlap), Is.False);
        }

        [Test]
        public void Front_IgnoresSeatedCharactersAndOnesAlreadyInFront()
        {
            var others = new List<(float, State)> { (10.2f, State.Seated), (9.8f, State.Front) };
            Assert.That(CharacterDepthLane.WantsFront(true, false, 10f, others, Overlap), Is.False);
        }
    }
}
