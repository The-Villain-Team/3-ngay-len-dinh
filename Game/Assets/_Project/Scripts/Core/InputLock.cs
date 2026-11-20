using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace CongQuaExpress.Core
{
    /// <summary>
    /// Handle-based gameplay input lock (P1-07). Plain C# class; see <see cref="IInputLock"/> for the rules.
    /// Main thread only.
    /// </summary>
    public sealed class InputLock : IInputLock
    {
        private readonly List<InputLockHandle> _active = new List<InputLockHandle>();
        private int _nextId = 1;

        public bool IsLocked => _active.Count > 0;

        public int ActiveLockCount => _active.Count;

        public bool IsLockedBy(InputLockReason reason)
        {
            foreach (InputLockHandle handle in _active)
            {
                if (handle.Reason == reason)
                {
                    return true;
                }
            }

            return false;
        }

        public InputLockHandle Acquire(InputLockReason reason, object owner)
        {
            if (!Enum.IsDefined(typeof(InputLockReason), reason))
            {
                throw new ArgumentOutOfRangeException(nameof(reason), reason, "Unknown input lock reason.");
            }

            ValidateOwner(owner);

            var handle = new InputLockHandle(this, _nextId++, reason, owner);
            _active.Add(handle);
            return handle;
        }

        public bool Release(InputLockHandle handle)
        {
            if (handle == null || handle.Issuer != this || !handle.IsActive)
            {
                return false;
            }

            _active.Remove(handle);
            handle.MarkReleased();
            return true;
        }

        public int ReleaseAllOwnedBy(object owner)
        {
            if (owner == null)
            {
                return 0;
            }

            int released = 0;
            for (int i = _active.Count - 1; i >= 0; i--)
            {
                if (ReferenceEquals(_active[i].Owner, owner) && Release(_active[i]))
                {
                    released++;
                }
            }

            return released;
        }

        /// <summary>
        /// Safety net for leaked locks: releases locks whose owner is a destroyed Unity object and logs a warning for each.
        /// A warning here means the owner broke the lifecycle rule (release in OnDisable/OnDestroy). Called by
        /// <see cref="GameStateHost"/>; not part of <see cref="IInputLock"/>.
        /// </summary>
        /// <returns>The number of locks released.</returns>
        public int ReleaseLocksOfDestroyedOwners()
        {
            int released = 0;
            for (int i = _active.Count - 1; i >= 0; i--)
            {
                InputLockHandle handle = _active[i];
                if (OwnerUtility.IsDestroyed(handle.Owner))
                {
                    Debug.LogWarning($"[InputLock] Released leaked lock: {handle}. Its owner was destroyed without releasing it.");
                    Release(handle);
                    released++;
                }
            }

            return released;
        }

        public string DescribeActiveLocks()
        {
            if (_active.Count == 0)
            {
                return "(no active input locks)";
            }

            var builder = new StringBuilder();
            foreach (InputLockHandle handle in _active)
            {
                builder.AppendLine(handle.ToString());
            }

            return builder.ToString().TrimEnd();
        }

        internal static void ValidateOwner(object owner)
        {
            if (owner == null)
            {
                throw new ArgumentNullException(nameof(owner), "Every request needs an owner that is responsible for releasing it.");
            }

            if (OwnerUtility.IsDestroyed(owner))
            {
                throw new ArgumentException("The owner has already been destroyed.", nameof(owner));
            }
        }
    }
}
