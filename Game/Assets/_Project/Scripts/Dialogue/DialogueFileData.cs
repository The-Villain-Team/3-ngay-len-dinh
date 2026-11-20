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
    }
}
