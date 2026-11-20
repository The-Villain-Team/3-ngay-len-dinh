namespace CongQuaExpress.Systems
{
    /// <summary>
    /// Evaluates a choice/event condition against StoryState (P1-26). CONFIRMED: AND/OR/NOT over Story Flags.
    /// Expression syntax (v1.1, PROPOSED, pending approval; implemented by <see cref="ConditionEvaluator"/>): flag IDs with
    /// <c>!</c>, <c>&amp;&amp;</c>, <c>||</c> and parentheses; precedence NOT &gt; AND &gt; OR.
    /// </summary>
    public interface IConditionEvaluator
    {
        /// <summary>An empty condition is true.</summary>
        /// <returns>False (and logs an error) for an invalid expression or unknown flag.</returns>
        bool Evaluate(string condition);
    }
}
