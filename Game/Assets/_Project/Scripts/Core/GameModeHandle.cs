using System;

namespace CongQuaExpress.Core
{
    /// <summary>
    /// Identifies one active mode request. Only the issuing <see cref="GameState"/> creates handles.
    /// Dispose exits this request only (restoring the previous mode if it was the current one) and may be called any
    /// number of times.
    /// </summary>
    public sealed class GameModeHandle : IDisposable
    {
        private readonly GameState _issuer;

        internal GameModeHandle(GameState issuer, int id, GameMode mode, object owner)
        {
            _issuer = issuer;
            Id = id;
            Mode = mode;
            Owner = owner;
            IsActive = true;
        }

        /// <summary>Unique within the issuing game state instance.</summary>
        public int Id { get; }

        public GameMode Mode { get; }

        public object Owner { get; }

        public bool IsActive { get; private set; }

        internal GameState Issuer => _issuer;

        /// <summary>The input lock held on behalf of this request. Internal: nobody else can release it separately.</summary>
        internal InputLockHandle InputLockHandle { get; set; }

        public void Dispose() => _issuer.ExitMode(this);

        internal void MarkExited() => IsActive = false;

        public override string ToString() =>
            $"Mode #{Id} {Mode} owner={OwnerUtility.Describe(Owner)}{(IsActive ? string.Empty : " (exited)")}";
    }
}
