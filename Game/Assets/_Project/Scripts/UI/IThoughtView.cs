using System;

namespace CongQuaExpress.UI
{
    /// <summary>
    /// The protagonist's thought (P1-23; shared contract, SHARED_INTERFACES v1.3, frozen, DL-453). Shows text sent by its caller exactly, without a speaker name,
    /// visually distinct from NPC dialogue and never as a choice. The caller decides when a thought is shown and owns any game mode
    /// around it (Dialogue, FocusView, ...); the view never changes GameState, flags or Merit.
    /// Close behaviour (DL-455, resolves GD-08): the player closes it with a click, Space or Enter, the same inputs as dialogue advance;
    /// no timer. Consumers: Dialogue (P1-25 / P1-32, mechanism deferred, DL-451), Investigate (P1-30), EventDirector (P1-28).
    /// </summary>
    public interface IThoughtView
    {
        bool IsShowing { get; }

        /// <summary>Raised once when the player closes the shown thought (not when <see cref="Hide"/> is called).</summary>
        event Action Closed;

        void ShowThought(string text);

        /// <summary>Hides without raising <see cref="Closed"/> (for a caller that ends early).</summary>
        void Hide();
    }
}
