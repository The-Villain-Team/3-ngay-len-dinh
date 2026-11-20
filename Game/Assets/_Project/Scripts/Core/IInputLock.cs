namespace CongQuaExpress.Core
{
    /// <summary>
    /// The single gameplay input lock (P1-07, DL-111). It is the only source of truth for "is gameplay input locked".
    /// Gameplay input means player movement, hold-to-stand, sit and world clicks (interaction). UI input (dialogue
    /// advance, choices, UI buttons) is not affected.
    /// <para>Rules (P1-06 contract, PROPOSED):</para>
    /// <list type="bullet">
    /// <item>Every <see cref="Acquire"/> returns a new, independent handle. Releasing it never releases another lock,
    /// even one with the same reason or the same owner.</item>
    /// <item><see cref="Release"/> and <see cref="InputLockHandle.Dispose"/> are idempotent. Releasing a released, null or
    /// foreign handle returns false and changes nothing.</item>
    /// <item>Owners release their own locks, at the latest when they are disabled or destroyed
    /// (<see cref="ReleaseAllOwnedBy"/>). There is deliberately no global "release everything" operation.</item>
    /// <item>Locks for Dialogue, FocusView, Cutscene and Ending are taken by <see cref="IGameState"/> when the mode is
    /// entered; feature systems do not acquire those themselves. Locks without a mode (StandingUp) are acquired
    /// directly by the owning system.</item>
    /// </list>
    /// </summary>
    public interface IInputLock
    {
        /// <summary>True while at least one lock is active.</summary>
        bool IsLocked { get; }

        int ActiveLockCount { get; }

        /// <summary>True while at least one active lock has this reason.</summary>
        bool IsLockedBy(InputLockReason reason);

        /// <param name="reason">Why input is locked.</param>
        /// <param name="owner">The object responsible for releasing the lock (usually the calling component). Not null.</param>
        InputLockHandle Acquire(InputLockReason reason, object owner);

        /// <returns>True if this call released the lock; false for null, foreign or already released handles.</returns>
        bool Release(InputLockHandle handle);

        /// <summary>
        /// Releases every lock acquired with exactly this owner (reference equality). Intended for OnDisable/OnDestroy.
        /// Locks held by a game mode are owned by the mode request and are not affected.
        /// </summary>
        /// <returns>The number of locks released.</returns>
        int ReleaseAllOwnedBy(object owner);

        /// <summary>One line per active lock (ID, reason, owner), for debug views and leak diagnosis.</summary>
        string DescribeActiveLocks();
    }
}
