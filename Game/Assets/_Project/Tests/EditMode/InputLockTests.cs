using System;
using System.Text.RegularExpressions;
using CongQuaExpress.Core;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace CongQuaExpress.Tests.EditMode
{
    /// <summary>P1-07 InputLock: independent locks, safe release, owner cleanup and the leak safety net.</summary>
    public sealed class InputLockTests
    {
        private InputLock _lock;
        private object _ownerA;
        private object _ownerB;

        [SetUp]
        public void SetUp()
        {
            _lock = new InputLock();
            _ownerA = new object();
            _ownerB = new object();
        }

        [Test]
        public void NewLock_IsUnlocked()
        {
            Assert.That(_lock.IsLocked, Is.False);
            Assert.That(_lock.ActiveLockCount, Is.Zero);
            foreach (InputLockReason reason in Enum.GetValues(typeof(InputLockReason)))
            {
                Assert.That(_lock.IsLockedBy(reason), Is.False, reason.ToString());
            }
        }

        [Test]
        public void Acquire_LocksWithThatReasonOnly()
        {
            InputLockHandle handle = _lock.Acquire(InputLockReason.StandingUp, _ownerA);

            Assert.That(handle.IsActive, Is.True);
            Assert.That(handle.Reason, Is.EqualTo(InputLockReason.StandingUp));
            Assert.That(handle.Owner, Is.SameAs(_ownerA));
            Assert.That(_lock.IsLocked, Is.True);
            Assert.That(_lock.IsLockedBy(InputLockReason.StandingUp), Is.True);
            Assert.That(_lock.IsLockedBy(InputLockReason.Dialogue), Is.False);
        }

        [Test]
        public void MultipleLocks_FromDifferentSystems_AreAllActive()
        {
            InputLockHandle standing = _lock.Acquire(InputLockReason.StandingUp, _ownerA);
            InputLockHandle dialogue = _lock.Acquire(InputLockReason.Dialogue, _ownerB);

            Assert.That(_lock.ActiveLockCount, Is.EqualTo(2));
            Assert.That(standing.Id, Is.Not.EqualTo(dialogue.Id));
            Assert.That(_lock.IsLockedBy(InputLockReason.StandingUp), Is.True);
            Assert.That(_lock.IsLockedBy(InputLockReason.Dialogue), Is.True);
        }

        [Test]
        public void ReleasingOneLock_KeepsTheOtherActive()
        {
            InputLockHandle standing = _lock.Acquire(InputLockReason.StandingUp, _ownerA);
            InputLockHandle dialogue = _lock.Acquire(InputLockReason.Dialogue, _ownerB);

            Assert.That(_lock.Release(standing), Is.True);

            Assert.That(standing.IsActive, Is.False);
            Assert.That(dialogue.IsActive, Is.True);
            Assert.That(_lock.IsLocked, Is.True);
            Assert.That(_lock.IsLockedBy(InputLockReason.StandingUp), Is.False);
            Assert.That(_lock.IsLockedBy(InputLockReason.Dialogue), Is.True);
        }

        [Test]
        public void ReleasingTheFinalLock_Unlocks()
        {
            InputLockHandle first = _lock.Acquire(InputLockReason.StandingUp, _ownerA);
            InputLockHandle second = _lock.Acquire(InputLockReason.Ending, _ownerB);

            _lock.Release(second);
            _lock.Release(first);

            Assert.That(_lock.IsLocked, Is.False);
            Assert.That(_lock.ActiveLockCount, Is.Zero);
        }

        [Test]
        public void LocksWithTheSameReason_AreIndependent()
        {
            InputLockHandle first = _lock.Acquire(InputLockReason.Transition, _ownerA);
            InputLockHandle second = _lock.Acquire(InputLockReason.Transition, _ownerB);

            _lock.Release(first);

            Assert.That(second.IsActive, Is.True);
            Assert.That(_lock.IsLockedBy(InputLockReason.Transition), Is.True);

            _lock.Release(second);
            Assert.That(_lock.IsLockedBy(InputLockReason.Transition), Is.False);
        }

        [Test]
        public void LocksWithTheSameReasonAndOwner_AreIndependent()
        {
            InputLockHandle first = _lock.Acquire(InputLockReason.StandingUp, _ownerA);
            InputLockHandle second = _lock.Acquire(InputLockReason.StandingUp, _ownerA);

            first.Dispose();

            Assert.That(second.IsActive, Is.True);
            Assert.That(_lock.IsLocked, Is.True);
        }

        [Test]
        public void RepeatedRelease_ReturnsFalse_AndDoesNotReleaseOtherLocks()
        {
            InputLockHandle first = _lock.Acquire(InputLockReason.StandingUp, _ownerA);
            InputLockHandle other = _lock.Acquire(InputLockReason.StandingUp, _ownerB);

            Assert.That(_lock.Release(first), Is.True);
            Assert.That(_lock.Release(first), Is.False);
            first.Dispose();
            first.Dispose();

            Assert.That(other.IsActive, Is.True);
            Assert.That(_lock.ActiveLockCount, Is.EqualTo(1));
        }

        [Test]
        public void Dispose_ReleasesTheLock()
        {
            using (_lock.Acquire(InputLockReason.FocusView, _ownerA))
            {
                Assert.That(_lock.IsLocked, Is.True);
            }

            Assert.That(_lock.IsLocked, Is.False);
        }

        [Test]
        public void ReleasingNullOrForeignHandle_ReturnsFalse_AndChangesNothing()
        {
            var otherLock = new InputLock();
            InputLockHandle foreign = otherLock.Acquire(InputLockReason.Dialogue, _ownerA);
            InputLockHandle own = _lock.Acquire(InputLockReason.Dialogue, _ownerA);

            Assert.That(_lock.Release(null), Is.False);
            Assert.That(_lock.Release(foreign), Is.False);

            Assert.That(foreign.IsActive, Is.True);
            Assert.That(own.IsActive, Is.True);
            Assert.That(_lock.ActiveLockCount, Is.EqualTo(1));
            Assert.That(otherLock.ActiveLockCount, Is.EqualTo(1));
        }

        [Test]
        public void Acquire_WithoutOwner_Throws()
        {
            Assert.Throws<ArgumentNullException>(() => _lock.Acquire(InputLockReason.Dialogue, null));
            Assert.That(_lock.IsLocked, Is.False);
        }

        [Test]
        public void Acquire_WithUndefinedReason_Throws()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => _lock.Acquire((InputLockReason)999, _ownerA));
            Assert.That(_lock.IsLocked, Is.False);
        }

        [Test]
        public void ReleaseAllOwnedBy_ReleasesOnlyThatOwnersLocks()
        {
            InputLockHandle a1 = _lock.Acquire(InputLockReason.StandingUp, _ownerA);
            InputLockHandle a2 = _lock.Acquire(InputLockReason.Transition, _ownerA);
            InputLockHandle b = _lock.Acquire(InputLockReason.StandingUp, _ownerB);

            Assert.That(_lock.ReleaseAllOwnedBy(_ownerA), Is.EqualTo(2));

            Assert.That(a1.IsActive, Is.False);
            Assert.That(a2.IsActive, Is.False);
            Assert.That(b.IsActive, Is.True);
            Assert.That(_lock.ReleaseAllOwnedBy(_ownerA), Is.Zero);
            Assert.That(_lock.ReleaseAllOwnedBy(null), Is.Zero);
        }

        [Test]
        public void DestroyedUnityOwner_IsReleasedBySafetyNet_WithWarning()
        {
            var ownerObject = new GameObject("InputLockTests_Owner");
            InputLockHandle leaked = _lock.Acquire(InputLockReason.StandingUp, ownerObject);
            InputLockHandle kept = _lock.Acquire(InputLockReason.Dialogue, _ownerB);

            UnityEngine.Object.DestroyImmediate(ownerObject);

            LogAssert.Expect(LogType.Warning, new Regex(@"\[InputLock\] Released leaked lock: InputLock #\d+ StandingUp"));
            Assert.That(_lock.ReleaseLocksOfDestroyedOwners(), Is.EqualTo(1));

            Assert.That(leaked.IsActive, Is.False);
            Assert.That(kept.IsActive, Is.True);
            Assert.That(_lock.ReleaseLocksOfDestroyedOwners(), Is.Zero);
        }

        [Test]
        public void Acquire_WithDestroyedUnityOwner_Throws()
        {
            var ownerObject = new GameObject("InputLockTests_DestroyedOwner");
            UnityEngine.Object.DestroyImmediate(ownerObject);

            Assert.Throws<ArgumentException>(() => _lock.Acquire(InputLockReason.StandingUp, ownerObject));
        }

        [Test]
        public void DescribeActiveLocks_ListsEachLock()
        {
            Assert.That(_lock.DescribeActiveLocks(), Does.Contain("no active input locks"));

            _lock.Acquire(InputLockReason.StandingUp, _ownerA);
            _lock.Acquire(InputLockReason.Dialogue, _ownerB);

            string description = _lock.DescribeActiveLocks();
            Assert.That(description, Does.Contain("StandingUp"));
            Assert.That(description, Does.Contain("Dialogue"));
        }
    }
}
