using System;

namespace CongQuaExpress.Core
{
    /// <summary>
    /// Identifies one acquired input lock. Only the issuing <see cref="InputLock"/> creates handles.
    /// Dispose releases this lock only, and may be called any number of times.
    /// </summary>
    public sealed class InputLockHandle : IDisposable
    {
        private readonly InputLock _issuer;

        internal InputLockHandle(InputLock issuer, int id, InputLockReason reason, object owner)
        {
            _issuer = issuer;
            Id = id;
            Reason = reason;
            Owner = owner;
            IsActive = true;
        }

        /// <summary>Unique within the issuing lock instance.</summary>
        public int Id { get; }

        public InputLockReason Reason { get; }

        public object Owner { get; }

        public bool IsActive { get; private set; }

        internal InputLock Issuer => _issuer;

        public void Dispose() => _issuer.Release(this);

        internal void MarkReleased() => IsActive = false;

        public override string ToString() =>
            $"InputLock #{Id} {Reason} owner={OwnerUtility.Describe(Owner)}{(IsActive ? string.Empty : " (released)")}";
    }
}
