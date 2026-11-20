namespace CongQuaExpress.Dialogue
{
    /// <summary>Who started a dialogue. Báo's dialogue is started by EventDirector, not by a click (DL-209).</summary>
    public enum DialogueStartSource
    {
        PlayerInteraction = 0,
        EventDirector = 1,
    }
}
