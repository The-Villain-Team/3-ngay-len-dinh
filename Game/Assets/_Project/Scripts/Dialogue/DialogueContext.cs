using CongQuaExpress.Core;

namespace CongQuaExpress.Dialogue
{
    /// <summary>NPC context stored by the runner when a dialogue starts (P1-25) and returned in <see cref="DialogueEndedArgs"/>.</summary>
    public readonly struct DialogueContext
    {
        public DialogueContext(NpcId npc, DialogueStartSource source)
        {
            Npc = npc;
            Source = source;
        }

        /// <summary>The NPC spoken to; <c>default</c> for a dialogue without an NPC.</summary>
        public NpcId Npc { get; }

        public DialogueStartSource Source { get; }

        public override string ToString() => $"npc={Npc} source={Source}";
    }
}
