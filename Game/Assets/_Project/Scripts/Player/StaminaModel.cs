using System;
using CongQuaExpress.Core;
using UnityEngine;

namespace CongQuaExpress.Player
{
    /// <summary>
    /// Stamina rules (P1-15, GDD §12.1, DL-121), plain C#. Drains while moving, drains more slowly while standing (also while
    /// standing up, INFERRED), regenerates while seated; always clamped to 0 … max; no change in Dialogue, Focus View and Ending
    /// (CONFIRMED); Cutscene follows the TBD switch (TA-14 item 2). Low stamina only slows movement, it never stops it.
    /// No other penalty exists.
    /// </summary>
    public sealed class StaminaModel
    {
        private readonly StaminaSettings _settings;

        public StaminaModel(StaminaSettings settings)
        {
            _settings = settings;
            Value = Mathf.Clamp(settings.Start, 0f, settings.Max);
        }

        /// <summary>Raised when the value changes; payload = new value (HUD, P1-42).</summary>
        public event Action<float> Changed;

        public float Value { get; private set; }

        public float Max => _settings.Max;

        /// <summary>Movement speed factor for the current value (three bands, GDD §12.1).</summary>
        public float SpeedMultiplier =>
            Value > _settings.FullSpeedAbove ? _settings.FullSpeedMultiplier
            : Value > _settings.ReducedSpeedAbove ? _settings.ReducedSpeedMultiplier
            : _settings.LowSpeedMultiplier;

        /// <summary>True when stamina must not change in <paramref name="mode"/>.</summary>
        public bool IsPausedIn(GameMode mode)
        {
            switch (mode)
            {
                case GameMode.Dialogue:
                case GameMode.FocusView:
                case GameMode.Ending:
                    return true;
                case GameMode.Cutscene:
                    return _settings.PauseDuringCutscene;
                default:
                    return false;
            }
        }

        /// <summary>Applies one frame for the given pose unless the mode pauses stamina.</summary>
        public void Tick(float deltaTime, PlayerPose pose, GameMode mode)
        {
            if (deltaTime <= 0f || IsPausedIn(mode))
            {
                return;
            }

            float rate = pose switch
            {
                PlayerPose.Sitting => _settings.SitRegen,
                PlayerPose.Moving => -_settings.MoveDrain,
                _ => -_settings.IdleDrain,
            };

            float next = Mathf.Clamp(Value + rate * deltaTime, 0f, _settings.Max);
            if (next != Value)
            {
                Value = next;
                Changed?.Invoke(Value);
            }
        }
    }
}
