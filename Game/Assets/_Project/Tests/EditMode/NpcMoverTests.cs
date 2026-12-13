using System;
using System.Collections.Generic;
using CongQuaExpress.Core;
using CongQuaExpress.NPC;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace CongQuaExpress.Tests.EditMode
{
    /// <summary>P1-29 NPC mover against the frozen v1.4 <see cref="INpcMover"/> contract (SHARED_INTERFACES §12).</summary>
    public sealed class NpcMoverTests
    {
        private static readonly NpcId Bao = new NpcId("NPC_BAO");
        private static readonly NpcId Other = new NpcId("NPC_OTHER");
        private static readonly NpcId Hidden = new NpcId("NPC_HIDDEN");

        private float _speed;
        private NpcMover _mover;
        private List<NpcId> _arrived;

        [SetUp]
        public void SetUp()
        {
            _speed = 2f;
            _mover = new NpcMover(() => _speed);
            _mover.SetBounds(0f, 100f);
            _arrived = new List<NpcId>();
            _mover.Arrived += _arrived.Add;
            Assert.That(_mover.Register(Bao, new Vector2(10f, 0.5f), true), Is.True);
            Assert.That(_mover.Register(Other, new Vector2(20f, 0f), true), Is.True);
            Assert.That(_mover.Register(Hidden, new Vector2(30f, 0f), false), Is.True);
        }

        [Test]
        public void MoveAlongside_KeepsSpacingOnlyForTheGroupWalk()
        {
            var fast = new NpcId("NPC_FAST");
            _mover.Register(fast, new Vector2(12f, 0f), true, 1.5f);
            _mover.MoveTo(Bao, 2f);
            _mover.MoveAlongside(fast, 4f, Bao);
            _mover.Tick(1f);
            _mover.TryGetPosition(fast, out Vector2 position);
            Assert.That(position.x, Is.EqualTo(10f));
            _mover.MoveTo(fast, 20f);
            _mover.Tick(1f);
            _mover.TryGetPosition(fast, out position);
            Assert.That(position.x, Is.EqualTo(13f));
        }

        [Test]
        public void Register_RejectsInvalidAndDuplicateIds()
        {
            Assert.That(_mover.Register(default, Vector2.zero, true), Is.False);
            Assert.That(_mover.Register(Bao, Vector2.zero, true), Is.False);
        }

        [Test]
        public void MoveTo_IsHorizontalAtConfiguredSpeed_AndArrivesExactlyOnce()
        {
            Assert.That(_mover.MoveTo(Bao, 14f), Is.True);
            Assert.That(_mover.IsMoving(Bao), Is.True);

            _mover.Tick(1f);
            Assert.That(_mover.TryGetPosition(Bao, out Vector2 position), Is.True);
            Assert.That(position.x, Is.EqualTo(12f).Within(1e-4f));
            Assert.That(position.y, Is.EqualTo(0.5f), "y never changes during a move");
            Assert.That(_arrived, Is.Empty);

            _mover.Tick(1f);
            Assert.That(_arrived, Is.EqualTo(new[] { Bao }));
            Assert.That(_mover.IsMoving(Bao), Is.False);
            _mover.TryGetPosition(Bao, out position);
            Assert.That(position, Is.EqualTo(new Vector2(14f, 0.5f)));

            _mover.Tick(1f);
            _mover.Tick(1f);
            Assert.That(_arrived.Count, Is.EqualTo(1), "Arrived is raised once per move");
        }

        [Test]
        public void MoveTo_NeverRaisesArrivedSynchronously_EvenWhenAlreadyAtTarget()
        {
            Assert.That(_mover.MoveTo(Bao, 10f), Is.True);
            Assert.That(_arrived, Is.Empty, "no Arrived inside MoveTo");
            _mover.Tick(0.016f);
            Assert.That(_arrived, Is.EqualTo(new[] { Bao }), "arrives on the next tick");
        }

        [Test]
        public void MoveTo_UsesTheNpcsOwnSpeedScale_AndInvalidScalesCountAsOne()
        {
            var slow = new NpcId("NPC_SLOW");
            var bad = new NpcId("NPC_BAD");
            Assert.That(_mover.Register(slow, new Vector2(40f, 0f), true, 0.5f), Is.True);
            Assert.That(_mover.Register(bad, new Vector2(60f, 0f), true, float.NaN), Is.True);
            _mover.MoveTo(slow, 50f);
            _mover.MoveTo(bad, 70f);
            _mover.MoveTo(Bao, 20f);

            _mover.Tick(1f);

            _mover.TryGetPosition(slow, out Vector2 slowPos);
            _mover.TryGetPosition(bad, out Vector2 badPos);
            _mover.TryGetPosition(Bao, out Vector2 baoPos);
            Assert.That(slowPos.x, Is.EqualTo(41f).Within(1e-4f), "scale 0.5 at speed 2 moves 1 unit per second");
            Assert.That(badPos.x, Is.EqualTo(62f).Within(1e-4f), "a NaN scale counts as 1");
            Assert.That(baoPos.x, Is.EqualTo(12f).Within(1e-4f), "the default scale is 1");
        }

        [Test]
        public void MoveTo_SpeedIsReadEveryTick()
        {
            _mover.MoveTo(Bao, 20f);
            _mover.Tick(1f);
            _speed = 4f;
            _mover.Tick(1f);
            _mover.TryGetPosition(Bao, out Vector2 position);
            Assert.That(position.x, Is.EqualTo(16f).Within(1e-4f));
        }

        [Test]
        public void MoveTo_ClampsTheTargetToTheTrainExtent()
        {
            _mover.SetBounds(5f, 12f);
            _mover.MoveTo(Bao, 50f);
            _mover.Tick(10f);
            _mover.TryGetPosition(Bao, out Vector2 position);
            Assert.That(position.x, Is.EqualTo(12f));
            Assert.That(_arrived, Is.EqualTo(new[] { Bao }));
        }

        [Test]
        public void MoveTo_UnknownOrNotPresentNpc_IsRejectedAndChangesNothing()
        {
            LogAssert.Expect(LogType.Warning, new System.Text.RegularExpressions.Regex("unknown NPC"));
            Assert.That(_mover.MoveTo(new NpcId("NPC_NONE"), 5f), Is.False);
            LogAssert.Expect(LogType.Warning, new System.Text.RegularExpressions.Regex("not present"));
            Assert.That(_mover.MoveTo(Hidden, 5f), Is.False);
            Assert.That(_mover.IsMoving(Hidden), Is.False);
            _mover.Tick(10f);
            Assert.That(_arrived, Is.Empty);
        }

        [Test]
        public void Stop_CancelsTheMove_AndNoStaleArrivedFollows()
        {
            _mover.MoveTo(Bao, 12f);
            _mover.Tick(0.5f);
            _mover.Stop(Bao);
            Assert.That(_mover.IsMoving(Bao), Is.False);
            _mover.Tick(10f);
            Assert.That(_arrived, Is.Empty);
            _mover.TryGetPosition(Bao, out Vector2 position);
            Assert.That(position.x, Is.EqualTo(11f).Within(1e-4f), "stays where it stopped");
        }

        [Test]
        public void Place_CancelsTheMove_SnapsAndMakesPresent_NoArrived()
        {
            _mover.MoveTo(Bao, 12f);
            Assert.That(_mover.Place(Bao, new Vector2(3f, 1f)), Is.True);
            _mover.Tick(10f);
            Assert.That(_arrived, Is.Empty);
            _mover.TryGetPosition(Bao, out Vector2 position);
            Assert.That(position, Is.EqualTo(new Vector2(3f, 1f)));

            Assert.That(_mover.Place(Hidden, new Vector2(6.5f, 0f)), Is.True);
            Assert.That(_mover.IsPresent(Hidden), Is.True);
            Assert.That(_mover.MoveTo(Hidden, 8f), Is.True);
        }

        [Test]
        public void Remove_HidesAndCancels_NoArrived_ThenPositionIsUnavailable()
        {
            _mover.MoveTo(Bao, 12f);
            Assert.That(_mover.Remove(Bao), Is.True);
            _mover.Tick(10f);
            Assert.That(_arrived, Is.Empty);
            Assert.That(_mover.TryGetPosition(Bao, out _), Is.False);
            Assert.That(_mover.IsPresent(Bao), Is.False);
            LogAssert.Expect(LogType.Warning, new System.Text.RegularExpressions.Regex("not present"));
            Assert.That(_mover.MoveTo(Bao, 5f), Is.False);
        }

        [Test]
        public void UnknownNpc_PlaceRemoveReturnFalse_StopIsNoOp()
        {
            var none = new NpcId("NPC_NONE");
            LogAssert.Expect(LogType.Warning, new System.Text.RegularExpressions.Regex("unknown NPC"));
            Assert.That(_mover.Place(none, Vector2.zero), Is.False);
            LogAssert.Expect(LogType.Warning, new System.Text.RegularExpressions.Regex("unknown NPC"));
            Assert.That(_mover.Remove(none), Is.False);
            Assert.DoesNotThrow(() => _mover.Stop(none));
            Assert.That(_mover.IsMoving(none), Is.False);
            Assert.That(_mover.TryGetPosition(none, out _), Is.False);
        }

        [Test]
        public void NewerMoveTo_ReplacesTheMove_OnlyTheNewTargetArrives()
        {
            _mover.MoveTo(Bao, 11f);
            _mover.Tick(0.25f);
            _mover.MoveTo(Bao, 9f);
            _mover.Tick(10f);
            Assert.That(_arrived, Is.EqualTo(new[] { Bao }));
            _mover.TryGetPosition(Bao, out Vector2 position);
            Assert.That(position.x, Is.EqualTo(9f));
        }

        [Test]
        public void ReplacingMoveInTheSameTickAsArrival_DoesNotDeliverTheOldArrival()
        {
            // Both arrive in the same tick; Bao's handler (delivered first) replaces Other's move, so Other's arrival is stale.
            _mover.MoveTo(Bao, 10.5f);
            _mover.MoveTo(Other, 20.5f);
            var delivered = new List<NpcId>();
            _mover.Arrived -= _arrived.Add;
            _mover.Arrived += npc =>
            {
                delivered.Add(npc);
                if (npc == Bao)
                {
                    _mover.MoveTo(Other, 25f);
                }
            };

            _mover.Tick(1f);
            Assert.That(delivered, Is.EqualTo(new[] { Bao }), "Other's old arrival is not delivered");
            Assert.That(_mover.IsMoving(Other), Is.True);

            _mover.Tick(10f);
            Assert.That(delivered, Is.EqualTo(new[] { Bao, Other }), "Other arrives once at its new target");
        }

        [TestCase("stop")]
        [TestCase("place")]
        [TestCase("remove")]
        public void CancellingAnotherNpcInsideArrived_SuppressesItsSameTickArrival(string action)
        {
            _mover.MoveTo(Bao, 10.5f);
            _mover.MoveTo(Other, 20.5f);
            var delivered = new List<NpcId>();
            _mover.Arrived -= _arrived.Add;
            _mover.Arrived += npc =>
            {
                delivered.Add(npc);
                if (npc != Bao)
                {
                    return;
                }

                switch (action)
                {
                    case "stop":
                        _mover.Stop(Other);
                        break;
                    case "place":
                        _mover.Place(Other, new Vector2(40f, 0f));
                        break;
                    default:
                        _mover.Remove(Other);
                        break;
                }
            };

            _mover.Tick(1f);
            Assert.That(delivered, Is.EqualTo(new[] { Bao }));
        }

        [Test]
        public void ArrivedHandler_MayStartANewMove_WhichArrivesOnALaterTick()
        {
            int count = 0;
            _mover.Arrived += npc =>
            {
                if (npc == Bao && ++count == 1)
                {
                    _mover.MoveTo(Bao, 8f);
                }
            };

            _mover.MoveTo(Bao, 11f);
            _mover.Tick(1f);
            Assert.That(_arrived, Is.EqualTo(new[] { Bao }));
            Assert.That(_mover.IsMoving(Bao), Is.True);
            _mover.Tick(10f);
            Assert.That(_arrived, Is.EqualTo(new[] { Bao, Bao }));
        }

        [Test]
        public void ThrowingSubscriber_IsIsolated()
        {
            var later = new List<NpcId>();
            _mover.Arrived += _ => throw new InvalidOperationException("boom");
            _mover.Arrived += later.Add;
            _mover.MoveTo(Bao, 10f);
            LogAssert.Expect(LogType.Exception, new System.Text.RegularExpressions.Regex("boom"));
            _mover.Tick(0.1f);
            Assert.That(later, Is.EqualTo(new[] { Bao }));
        }

        [Test]
        public void NpcChanged_ReportsPlaceRemoveAndMovingTicks_ForTheSceneHost()
        {
            var changed = new List<NpcId>();
            _mover.NpcChanged += changed.Add;
            _mover.Place(Hidden, new Vector2(1f, 0f));
            _mover.MoveTo(Bao, 12f);
            _mover.Tick(0.5f);
            _mover.Remove(Other);
            Assert.That(changed, Is.EqualTo(new[] { Hidden, Bao, Other }));
        }

        [TestCase(-1f)]
        [TestCase(float.NaN)]
        public void NegativeOrNaNSpeed_DoesNotMove(float speed)
        {
            _speed = speed;
            _mover.MoveTo(Bao, 12f);
            _mover.Tick(5f);
            _mover.TryGetPosition(Bao, out Vector2 position);
            Assert.That(position.x, Is.EqualTo(10f));
            Assert.That(_arrived, Is.Empty);
        }

        [Test]
        public void NegativeDeltaTime_IsIgnored()
        {
            _mover.MoveTo(Bao, 12f);
            _mover.Tick(-1f);
            _mover.TryGetPosition(Bao, out Vector2 position);
            Assert.That(position.x, Is.EqualTo(10f));
            Assert.That(_mover.IsMoving(Bao), Is.True);
        }
    }
}
