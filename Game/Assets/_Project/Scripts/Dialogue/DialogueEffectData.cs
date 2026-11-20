using System;

namespace CongQuaExpress.Dialogue
{
    /// <summary>
    /// One effect in a dialogue JSON file. All fields are strings so that a missing value can be told apart from an explicit one
    /// (with <c>JsonUtility</c> a missing bool and <c>false</c> are indistinguishable):
    /// <list type="bullet">
    /// <item><c>{ "type": "SetFlag", "flag": "&lt;flag id&gt;", "value": "true" | "false" }</c>: <c>value</c> is required.</item>
    /// <item><c>{ "type": "AwardMerit", "awardId": "&lt;award id&gt;" }</c></item>
    /// <item><c>{ "type": "Command", "command": "&lt;command id&gt;", "args": "&lt;optional single string&gt;" }</c>: <c>args</c> is
    /// one string, matching <c>ICommandRegistry.Execute(CommandId, string)</c>.</item>
    /// </list>
    /// </summary>
    [Serializable]
    public sealed class DialogueEffectData
    {
        public string type;
        public string flag;
        public string value;
        public string awardId;
        public string command;
        public string args;
    }
}
