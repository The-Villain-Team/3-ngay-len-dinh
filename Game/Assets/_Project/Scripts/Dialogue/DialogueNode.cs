using System.Collections.Generic;

namespace CongQuaExpress.Dialogue
{
    /// <summary>A validated, read-only dialogue node (P1-24). Built only by <see cref="DialogueLoader"/>.</summary>
    public sealed class DialogueNode
    {
        internal DialogueNode(string id, string speaker, string text, string next, IReadOnlyList<DialogueChoice> choices,
            bool clickOutsideToLeave = false, string image = null, string expression = null)
        {
            ClickOutsideToLeave = clickOutsideToLeave;
            Image = string.IsNullOrWhiteSpace(image) ? null : image.Trim();
            Expression = string.IsNullOrWhiteSpace(expression) ? null : expression.Trim();
            Id = id;
            Speaker = speaker;
            Text = text;
            Next = next;
            Choices = choices;
        }

        /// <summary>Unique within its dialogue.</summary>
        public string Id { get; }

        public string Speaker { get; }

        /// <summary>Approved text exactly as in the data (not trimmed or normalized).</summary>
        public string Text { get; }

        /// <summary>ID of the next node, or null. Never set together with <see cref="Choices"/>.</summary>
        public string Next { get; }

        /// <summary>The node's choices; empty when the node has none.</summary>
        public IReadOnlyList<DialogueChoice> Choices { get; }

        public bool HasChoices => Choices.Count > 0;

        /// <summary>A click outside the shown choices ends the dialogue (Completed), see <see cref="DialogueRunner.RequestLeave"/>.</summary>
        public bool ClickOutsideToLeave { get; }

        /// <summary>Key of the picture shown with this node (DL-526), or null.</summary>
        public string Image { get; }

        /// <summary>The speaker's talk expression key while this node is shown (DL-596, e.g. <c>Smug</c>), or null.</summary>
        public string Expression { get; }

        /// <summary>True when the dialogue ends after this node.</summary>
        public bool IsEnd => Next == null && Choices.Count == 0;
    }
}
