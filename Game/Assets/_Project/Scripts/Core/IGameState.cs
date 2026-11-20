using System;

namespace CongQuaExpress.Core
{
    /// <summary>
    /// Owner of the global game mode (P1-07, DL-301). Systems request modes through handles; nobody sets the mode directly.
    /// <para>Rules (P1-06 contract, PROPOSED):</para>
    /// <list type="bullet">
    /// <item>Handle stack: the current mode is the mode of the most recently entered request that is still active, or
    /// <see cref="GameMode.Gameplay"/> when there is none. There is no transition matrix.</item>
    /// <item>Exiting a request restores the previous active mode. Requests may be exited in any order; exiting one that
    /// is not on top removes it without changing the current mode.</item>
    /// <item>Entering a mode acquires the matching input lock (Dialogue → Dialogue, FocusView → FocusView,
    /// Cutscene → Transition, Ending → Ending) for the lifetime of the request.</item>
    /// <item>Exiting a released, null or foreign handle returns false and changes nothing.</item>
    /// <item><see cref="ModeChanged"/> is raised only when <see cref="CurrentMode"/> actually changes, after the mode
    /// and its lock have been updated. An exception in one subscriber is logged and does not stop the others.</item>
    /// </list>
    /// Consumers: Timer pauses while the mode is not Gameplay (P1-39); Stamina, Player and UI read the mode or the lock.
    /// </summary>
    public interface IGameState
    {
        GameMode CurrentMode { get; }

        int ActiveModeCount { get; }

        /// <summary>The input lock that this game state uses for its modes.</summary>
        IInputLock InputLock { get; }

        event Action<ModeChangedArgs> ModeChanged;

        /// <param name="mode">Any mode except <see cref="GameMode.Gameplay"/>.</param>
        /// <param name="owner">The object responsible for exiting the mode (usually the calling component). Not null.</param>
        GameModeHandle EnterMode(GameMode mode, object owner);

        /// <returns>True if this call exited the request; false for null, foreign or already exited handles.</returns>
        bool ExitMode(GameModeHandle handle);

        /// <summary>Exits every request entered with exactly this owner, raising at most one <see cref="ModeChanged"/>.</summary>
        /// <returns>The number of requests exited.</returns>
        int ExitAllOwnedBy(object owner);

        /// <summary>One line per active request, bottom to top, for debug views and leak diagnosis.</summary>
        string DescribeActiveModes();
    }
}
