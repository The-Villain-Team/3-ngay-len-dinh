using System;

namespace CongQuaExpress.Dialogue
{
    /// <summary>
    /// Root of a dialogue JSON file (TA-05 → JSON TextAssets; schema in SHARED_INTERFACES §5). Mirrors the file exactly so that
    /// Unity's <c>JsonUtility</c> can read it; <see cref="DialogueLoader"/> validates it and builds a <see cref="DialogueDefinition"/>.
    /// Field names are the JSON keys. Do not use this type at runtime; use <see cref="DialogueDefinition"/>.
    /// </summary>
    [Serializable]
    public sealed class DialogueFileData
    {
        public string dialogueId;

        /// <summary>The first node is the start node.</summary>
        public DialogueNodeData[] nodes;

        /// <summary>
        /// Optional (DL-503): node shown instead of the start node the first time this dialogue starts in a run (e.g. the
        /// protagonist's first impression of an NPC). Empty = none.
        /// </summary>
        public string firstNode;

        /// <summary>
        /// Optional (DL-503): later starts use the first opening whose condition holds; none holds = the start node.
        /// </summary>
        public DialogueOpeningData[] openings;
    }

    /// <summary>One opening in a dialogue JSON file: <c>{ "condition", "node" }</c> (DL-503).</summary>
    [Serializable]
    public sealed class DialogueOpeningData
    {
        /// <summary>Condition in the SHARED_INTERFACES §6 syntax; empty = always true.</summary>
        public string condition;

        public string node;
    }
}
