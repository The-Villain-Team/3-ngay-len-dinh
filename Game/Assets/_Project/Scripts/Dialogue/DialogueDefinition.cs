using System.Collections.Generic;
using CongQuaExpress.Core;

namespace CongQuaExpress.Dialogue
{
    /// <summary>
    /// A validated, read-only dialogue (P1-24): what the runner (P1-25) plays. Built only by <see cref="DialogueLoader"/>, so every
    /// node reference inside it points to an existing node.
    /// </summary>
    public sealed class DialogueDefinition
    {
        private readonly Dictionary<string, DialogueNode> _byId;

        internal DialogueDefinition(DialogueId id, IReadOnlyList<DialogueNode> nodes, Dictionary<string, DialogueNode> byId,
            DialogueNode firstNode = null, IReadOnlyList<KeyValuePair<string, DialogueNode>> openings = null)
        {
            Id = id;
            Nodes = nodes;
            _byId = byId;
            FirstNode = firstNode;
            Openings = openings ?? new KeyValuePair<string, DialogueNode>[0];
        }

        /// <summary>Node shown the first time the dialogue starts in a run, or null (DL-503).</summary>
        public DialogueNode FirstNode { get; }

        /// <summary>Condition → opening node for later starts, checked in order (DL-503). Empty when the file has none.</summary>
        public IReadOnlyList<KeyValuePair<string, DialogueNode>> Openings { get; }

        public DialogueId Id { get; }

        /// <summary>All nodes in file order.</summary>
        public IReadOnlyList<DialogueNode> Nodes { get; }

        /// <summary>The first node in the file.</summary>
        public DialogueNode StartNode => Nodes[0];

        public bool TryGetNode(string nodeId, out DialogueNode node)
        {
            if (nodeId == null)
            {
                node = null;
                return false;
            }

            return _byId.TryGetValue(nodeId, out node);
        }
    }
}
