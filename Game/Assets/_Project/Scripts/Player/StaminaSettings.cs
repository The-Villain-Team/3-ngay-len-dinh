namespace CongQuaExpress.Player
{
    /// <summary>Plain copy of the <see cref="StaminaConfig"/> values used by <see cref="StaminaModel"/> (keeps the model testable).</summary>
    public readonly struct StaminaSettings
    {
        public StaminaSettings(float max, float start, float moveDrain, float idleDrain, float sitRegen, float fullSpeedAbove,
            float reducedSpeedAbove, float fullSpeedMultiplier, float reducedSpeedMultiplier, float lowSpeedMultiplier,
            bool pauseDuringCutscene)
        {
            Max = max;
            Start = start;
            MoveDrain = moveDrain;
            IdleDrain = idleDrain;
            SitRegen = sitRegen;
            FullSpeedAbove = fullSpeedAbove;
            ReducedSpeedAbove = reducedSpeedAbove;
            FullSpeedMultiplier = fullSpeedMultiplier;
            ReducedSpeedMultiplier = reducedSpeedMultiplier;
            LowSpeedMultiplier = lowSpeedMultiplier;
            PauseDuringCutscene = pauseDuringCutscene;
        }

        public float Max { get; }

        public float Start { get; }

        public float MoveDrain { get; }

        public float IdleDrain { get; }

        public float SitRegen { get; }

        public float FullSpeedAbove { get; }

        public float ReducedSpeedAbove { get; }

        public float FullSpeedMultiplier { get; }

        public float ReducedSpeedMultiplier { get; }

        public float LowSpeedMultiplier { get; }

        public bool PauseDuringCutscene { get; }

        public static StaminaSettings From(StaminaConfig config) => new StaminaSettings(
            config.Max.Value, config.Start.Value, config.MoveDrainPerSecond.Value, config.IdleDrainPerSecond.Value,
            config.SitRegenPerSecond.Value, config.FullSpeedAbove.Value, config.ReducedSpeedAbove.Value,
            config.FullSpeedMultiplier.Value, config.ReducedSpeedMultiplier.Value, config.LowSpeedMultiplier.Value,
            config.PauseDuringCutscene.Value);
    }
}
