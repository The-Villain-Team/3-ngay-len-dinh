using System;
using CongQuaExpress.Dialogue;

namespace CongQuaExpress.Interaction
{
    /// <summary>
    /// JSON mirror of one investigate set file (DL-477; read with <c>JsonUtility</c> like the dialogue files, DL-447). Example:
    /// <code>
    /// { "npcId": "NPC_X", "spots": [
    ///   { "id": "SPOT_A", "region": { "x": -0.3, "y": 1.0, "width": 0.6, "height": 0.4 }, "clue": "true",
    ///     "info": "optional factual line", "thought": "verbatim thought",
    ///     "effects": [ { "type": "SetFlag", "flag": "FLAG_ID", "value": "true" } ] } ] }
    /// </code>
    /// <c>clue</c> is text ("true" / "false") so that a missing value can be told apart from false. Effects reuse the dialogue effect
    /// shape (<see cref="DialogueEffectData"/>); only SetFlag is accepted.
    /// </summary>
    [Serializable]
    public sealed class SpotSetFileData
    {
        public string npcId;
        public SpotData[] spots;
    }
}
