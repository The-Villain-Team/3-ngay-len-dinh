using System;

namespace CongQuaExpress.Dialogue
{
    /// <summary>One choice in a dialogue JSON file: <c>{ "text", "condition", "effects", "next" }</c>.</summary>
    [Serializable]
    public sealed class DialogueChoiceData
    {
        public string text;

        /// <summary>Condition in the SHARED_INTERFACES §6 syntax; empty = always shown.</summary>
        public string condition;

        public DialogueEffectData[] effects;

        /// <summary>Node shown after the choice; empty ends the dialogue.</summary>
        public string next;
    }
}
