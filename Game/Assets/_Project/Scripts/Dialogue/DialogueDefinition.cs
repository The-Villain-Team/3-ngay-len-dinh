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

        internal DialogueDefinition(DialogueId id, IReadOnlyList<DialogueNode> nodes, Dictionary<string, DialogueNode> byId)
        {
            Id = id;
            Nodes = nodes;
            _byId = byId;
        }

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
