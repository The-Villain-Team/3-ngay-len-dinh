namespace CongQuaExpress.Systems
{
    /// <summary>
    /// Command ID strings approved for the Báo package (DL-481; SHARED_INTERFACES §12). Kept in one place so dialogue data and handlers
    /// cannot drift. Each of these starts a transition and is run only after <c>DialogueEnded</c> = <c>Completed</c> (DL-473, DL-476).
    /// The handlers themselves belong to P1-33.
    /// </summary>
    public static class CommandIds
    {
        /// <summary>Branch A: start the seat transfer to Báo. Argument: none.</summary>
        public const string BaoGiveSeat = "BAO_GIVE_SEAT";

        /// <summary>Branch B / Expose: Báo leaves. Argument: none.</summary>
        public const string BaoLeave = "BAO_LEAVE";

        /// <summary>Branch C: open Investigate. Argument: the NPC ID, e.g. <c>NPC_BAO</c>.</summary>
        public const string OpenInvestigate = "OPEN_INVESTIGATE";

        /// <summary>Show a protagonist thought after a choice. Argument: the verbatim thought text from the dialogue data.</summary>
        public const string ShowThought = "SHOW_THOUGHT";
    }
}
