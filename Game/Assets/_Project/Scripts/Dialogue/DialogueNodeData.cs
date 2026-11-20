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
    }
}
