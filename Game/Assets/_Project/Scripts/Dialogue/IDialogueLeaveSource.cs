using System;

namespace CongQuaExpress.Dialogue
{
    /// <summary>
    /// Optional extra for an <see cref="IDialogueView"/> (kept separate so the frozen view contract stays unchanged): the player
    /// clicked outside the shown choices. <see cref="DialogueRunner"/> ends the dialogue only when the current node allows it
    /// (<see cref="DialogueNode.ClickOutsideToLeave"/>, DL-506).
    /// </summary>
    public interface IDialogueLeaveSource
    {
        event Action LeaveRequested;
    }
}
