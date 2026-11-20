using System.Collections.Generic;

namespace CongQuaExpress.Dialogue
{
    /// <summary>A validated, read-only dialogue choice (P1-24). Built only by <see cref="DialogueLoader"/>.</summary>
    public sealed class DialogueChoice
    {
        internal DialogueChoice(string text, string condition, IReadOnlyList<DialogueEffect> effects, string next)
        {
            Text = text;
            Condition = condition;
            Effects = effects;
            Next = next;
        }

        /// <summary>Choice label exactly as in the data.</summary>
        public string Text { get; }

        /// <summary>Condition in the SHARED_INTERFACES §6 syntax; empty = always available.</summary>
        public string Condition { get; }

        /// <summary>Effects run by the runner (P1-25) when this choice is picked, in order.</summary>
        public IReadOnlyList<DialogueEffect> Effects { get; }

        /// <summary>ID of the next node, or null when the choice ends the dialogue.</summary>
        public string Next { get; }
    }
}
