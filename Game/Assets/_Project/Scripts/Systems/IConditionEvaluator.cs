namespace CongQuaExpress.Systems
{
    /// <summary>
    /// Evaluates a choice/event condition against StoryState (P1-26). CONFIRMED: AND/OR/NOT over Story Flags.
    /// The expression syntax is TBD (decided in P1-24/P1-26 together with TA-05).
    /// </summary>
    public interface IConditionEvaluator
    {
        /// <summary>An empty condition is true.</summary>
        /// <returns>False (and logs an error) for an invalid expression or unknown flag.</returns>
        bool Evaluate(string condition);
    }
}
