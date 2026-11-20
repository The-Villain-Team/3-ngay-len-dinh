using System;

namespace CongQuaExpress.Systems
{
    /// <summary>
    /// Day timer (P1-39). Timer ↔ GameState contract: the Timer subscribes to <c>IGameState.ModeChanged</c> and is paused
    /// while the mode is not Gameplay (CONFIRMED pause list: Dialogue, FocusView, Ending, mandatory transitions;
    /// Cutscene = mandatory transition is INFERRED).
    /// A StandingUp lock alone does not pause it. It never goes negative and expires once. Start moment TBD (GD-09);
    /// duration configurable (DL-210).
    /// </summary>
    public interface ITimer
    {
        float RemainingSeconds { get; }

        bool IsRunning { get; }

        bool IsPaused { get; }

        /// <summary>Raised once, when the remaining time reaches zero.</summary>
        event Action Expired;
    }
}
