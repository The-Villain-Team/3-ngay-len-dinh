namespace CongQuaExpress.Dialogue
{
    /// <summary>Effect types of a dialogue choice (CONFIRMED by P1-24/P1-25: set a Story Flag, award Merit, call a registered command).</summary>
    public enum DialogueEffectKind
    {
        SetFlag = 0,
        AwardMerit = 1,
        Command = 2,
    }
}
