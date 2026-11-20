namespace CongQuaExpress.Dialogue
{
    public enum DialogueStartResult
    {
        Started = 0,

        /// <summary>Another dialogue is running; only one dialogue runs at a time.</summary>
        RejectedAlreadyRunning = 1,

        /// <summary>No dialogue data exists for the ID.</summary>
        RejectedUnknownDialogue = 2,
    }
}
