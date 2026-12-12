namespace CongQuaExpress.Interaction
{
    /// <summary>Read-only alternative text of a spot (built by <see cref="SpotSetLoader"/> from <see cref="SpotVariantData"/>).</summary>
    public sealed class SpotVariant
    {
        public SpotVariant(string condition, string infoText, string thoughtText)
        {
            Condition = condition ?? string.Empty;
            InfoText = infoText ?? string.Empty;
            ThoughtText = thoughtText ?? string.Empty;
        }

        /// <summary>Condition over Story Flags (ConditionEvaluator syntax); never empty.</summary>
        public string Condition { get; }

        public string InfoText { get; }

        public string ThoughtText { get; }
    }
}
