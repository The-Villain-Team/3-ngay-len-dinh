using System.Collections.Generic;
using CongQuaExpress.Core;
using CongQuaExpress.NPC;
using CongQuaExpress.Train;
using NUnit.Framework;
using UnityEngine;

namespace CongQuaExpress.Tests.EditMode
{
    /// <summary>DL-551 seated pose rule: an NPC sits only while it occupies a seat and stands on that seat's anchor.</summary>
    public sealed class NpcSeatPoseTests
    {
        private static readonly SeatId A = new SeatId("T1-04");
        private static readonly NpcId Npc = new NpcId("NPC_1");

        private SeatRegistry _seats;

        [SetUp]
        public void SetUp()
        {
            _seats = new SeatRegistry(new[] { new KeyValuePair<SeatId, Vector2>(A, new Vector2(10.75f, 0f)) });
        }

        [Test]
        public void OccupiedSeat_AtAnchor_Sits()
        {
            _seats.PlaceInitial(A, SeatOccupant.ForNpc(Npc), false);
            Assert.That(NpcSeatPose.ShouldSit(_seats, Npc, 10.75f), Is.True);
        }

        [Test]
        public void OccupiedSeat_AwayFromAnchor_Stands()
        {
            _seats.PlaceInitial(A, SeatOccupant.ForNpc(Npc), false);
            Assert.That(NpcSeatPose.ShouldSit(_seats, Npc, 12f), Is.False);
        }

        [Test]
        public void ReservedSeat_Stands()
        {
            _seats.Reserve(A, SeatOccupant.ForNpc(Npc));
            Assert.That(NpcSeatPose.ShouldSit(_seats, Npc, 10.75f), Is.False);
        }

        [Test]
        public void NoSeat_OrReleased_Stands()
        {
            Assert.That(NpcSeatPose.ShouldSit(_seats, Npc, 10.75f), Is.False);
            _seats.PlaceInitial(A, SeatOccupant.ForNpc(Npc), false);
            _seats.Release(A, SeatOccupant.ForNpc(Npc));
            Assert.That(NpcSeatPose.ShouldSit(_seats, Npc, 10.75f), Is.False);
            Assert.That(NpcSeatPose.ShouldSit(null, Npc, 10.75f), Is.False);
        }
    }
}
