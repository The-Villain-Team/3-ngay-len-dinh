using System;

namespace CongQuaExpress.Dialogue
{
    /// <summary>One node in a dialogue JSON file: <c>{ "id", "speaker", "text", "next" | "choices" }</c>.</summary>
    [Serializable]
    public sealed class DialogueNodeData
    {
        public string id;
        public string speaker;

        /// <summary>Approved text, copied verbatim from the GDD. Never trimmed or normalized.</summary>
        public string text;

        /// <summary>ID of the next node. Leave out (or empty) for a node with choices or for the last node.</summary>
        public string next;

        public DialogueChoiceData[] choices;

        /// <summary>
        /// Optional: while this node's choices are shown, a click outside the choices (on the dialogue overlay) ends the dialogue
        /// like a choice without <c>next</c> (Completed). Replaces the old "Mà thôi." leave choice (user request, DL-506).
        /// </summary>
        public bool clickOutsideToLeave;

        /// <summary>
        /// Optional: key of a picture shown above the dialogue box while this node is on screen (user 2026-11-30, DL-526; e.g.
        /// <c>CHU_TRAN_NOTEBOOK</c>). Drawn by <c>UI/DialogueImageView</c>; an unknown key shows nothing.
        /// </summary>
        public string image;

        /// <summary>
        /// Optional: the speaker's talk expression while this node is on screen (user 2026-12-13, DL-596; e.g. <c>Smug</c>). The speaker's
        /// body shows the sprite named <c>&lt;current body sprite&gt;_&lt;expression&gt;</c> (<c>PLAYER_Stand</c> → <c>PLAYER_Stand_Smug</c>) when it
        /// exists; otherwise the normal sprite stays. Drawn by <c>Systems/DialogueActing</c>.
        /// </summary>
        public string expression;
    }
}
