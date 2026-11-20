namespace CongQuaExpress.Dialogue
{
    public enum DialogueEndReason
    {
        /// <summary>The dialogue reached its end node.</summary>
        Completed = 0,

        /// <summary>The dialogue was ended early by <see cref="IDialogueRunner.Abort"/> or by an error.</summary>
        Aborted = 1,
    }
}
