namespace CongQuaExpress.Interaction
{
    /// <summary>
    /// Outcome of one completed investigation (P1-30). Display data only: the spot's flags and the attempt counter are already updated
    /// when this is raised.
    /// <para>Shared contract v1.4, approved and frozen (DL-480; SHARED_INTERFACES §12). Changes need the user's approval.</para>
    /// </summary>
    public readonly struct SpotResult
    {
        public SpotResult(string spotId, bool isClue, string infoText, string thoughtText, bool consumedAttempt)
        {
            SpotId = spotId ?? string.Empty;
            IsClue = isClue;
            InfoText = infoText ?? string.Empty;
            ThoughtText = thoughtText ?? string.Empty;
            ConsumedAttempt = consumedAttempt;
        }

        public string SpotId { get; }

        /// <summary>True = correct investigation: reveals its intended clue (Báo: Đồng hồ). DL-478.</summary>
        public bool IsClue { get; }

        /// <summary>
        /// Optional factual line shown by Focus View before the thought (Báo watch: "300m trong ngày hôm nay."); "" = none. DL-477.
        /// </summary>
        public string InfoText { get; }

        /// <summary>Verbatim protagonist thought from the data; "" = none; shown through <c>IThoughtView</c>.</summary>
        public string ThoughtText { get; }

        /// <summary>
        /// True ONLY when this completed investigation was incorrect (<see cref="IsClue"/> == false) AND it used one attempt of a limited
        /// budget. Always false for a correct investigation and when the budget is unlimited (RemainingAttempts == -1). DL-478.
        /// </summary>
        public bool ConsumedAttempt { get; }

        public override string ToString() =>
            $"{SpotId}: {(IsClue ? "clue" : "no clue")}{(ConsumedAttempt ? ", attempt used" : string.Empty)}";
    }
}
