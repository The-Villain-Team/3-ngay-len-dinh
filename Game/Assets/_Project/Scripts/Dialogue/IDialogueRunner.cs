using System;
using CongQuaExpress.Core;

namespace CongQuaExpress.Dialogue
{
    /// <summary>
    /// Runs one dialogue at a time (P1-25). Responsibilities CONFIRMED by the handoff: on start it stores the NPC context,
    /// enters <see cref="GameMode.Dialogue"/> (which locks input) and shows the first line; it filters choices with
    /// StoryState conditions; it runs a choice's effects only when that choice is picked; on end it exits the mode,
    /// which restores the previous mode (a seated player stays seated). The view (<see cref="IDialogueView"/>) only
    /// displays and forwards input.
    /// <para>Lifecycle rule (PROPOSED): the runner exits its mode in every end path (completion, <see cref="Abort"/>,
    /// errors while running effects, and its own OnDisable).</para>
    /// </summary>
    public interface IDialogueRunner
    {
        bool IsRunning { get; }

        /// <summary>Raised after the dialogue has ended and its mode has been exited.</summary>
        event Action<DialogueEndedArgs> DialogueEnded;

        /// <remarks>Not named <c>Start</c>: a MonoBehaviour implementation would clash with Unity's Start message.</remarks>
        DialogueStartResult StartDialogue(DialogueId dialogue, DialogueContext context);

        /// <summary>Ends the running dialogue early with <see cref="DialogueEndReason.Aborted"/>; no effects run. No-op when idle.</summary>
        void Abort();
    }
}
