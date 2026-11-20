using CongQuaExpress.Core;

namespace CongQuaExpress.Dialogue
{
    /// <summary>Payload of <see cref="IDialogueRunner.DialogueEnded"/>. Raised after the Dialogue mode has been exited.</summary>
    public readonly struct DialogueEndedArgs
    {
        public DialogueEndedArgs(DialogueId dialogue, DialogueContext context, DialogueEndReason reason)
        {
            Dialogue = dialogue;
            Context = context;
            Reason = reason;
        }

        public DialogueId Dialogue { get; }

        public DialogueContext Context { get; }

        public DialogueEndReason Reason { get; }

        public override string ToString() => $"{Dialogue} ({Context}) {Reason}";
    }
}
