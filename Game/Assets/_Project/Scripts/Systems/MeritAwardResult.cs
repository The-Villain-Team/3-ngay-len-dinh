namespace CongQuaExpress.Systems
{
    public enum MeritAwardResult
    {
        Awarded = 0,

        /// <summary>Each award ID applies at most once (CONFIRMED, P1-27).</summary>
        AlreadyAwarded = 1,

        /// <summary>The award ID is not in the Merit configuration.</summary>
        UnknownAward = 2,
    }
}
