using UnityEngine;

namespace CongQuaExpress.UI
{
    /// <summary>
    /// Timing curves of the Merit popup above the protagonist's head (<see cref="MeritHeadPopupView"/>, user 2026-12-13, PROPOSED).
    /// Plain functions of the popup's age in seconds, so they are tested without a scene. Offsets are in reference pixels (1920 × 1080).
    /// </summary>
    public static class MeritBurstMotion
    {
        /// <summary>Length of the pop-in.</summary>
        public const float PopSeconds = 0.34f;

        /// <summary>Overshoot of a gain pop (peak ≈ 1.25×).</summary>
        public const float GainOvershoot = 3f;

        /// <summary>Overshoot of a loss pop (peak ≈ 1.1×).</summary>
        public const float LossOvershoot = 1.7f;

        public const float FadeInSeconds = 0.05f;
        public const float FadeOutSeconds = 0.45f;

        /// <summary>Scale of the chip: 0 at the start, overshoots, settles at 1 after <see cref="PopSeconds"/> (ease-out-back).</summary>
        public static float PopScale(float seconds, float overshoot)
        {
            if (seconds <= 0f) return 0f;
            if (seconds >= PopSeconds) return 1f;
            float u = seconds / PopSeconds - 1f;
            return 1f + (overshoot + 1f) * u * u * u + overshoot * u * u;
        }

        /// <summary>Opacity: quick fade-in, full, then fades out over the last <see cref="FadeOutSeconds"/>.</summary>
        public static float Alpha(float seconds, float lifetime) =>
            Mathf.Min(Mathf.Clamp01(seconds / FadeInSeconds), Mathf.Clamp01((lifetime - seconds) / FadeOutSeconds));

        /// <summary>Vertical offset: a gain floats up (fast, then drifting); a loss sags a little and drops while it fades.</summary>
        public static float Rise(bool gain, float seconds, float lifetime)
        {
            if (gain)
            {
                return 52f * EaseOutCubic(seconds / 0.6f) + 22f * Mathf.Clamp01(seconds / lifetime);
            }

            float sag = -10f * EaseOutCubic(seconds / 0.3f);
            float fadeStart = lifetime - FadeOutSeconds;
            float drop = seconds > fadeStart ? -26f * Square((seconds - fadeStart) / FadeOutSeconds) : 0f;
            return sag + drop;
        }

        /// <summary>Horizontal shake of a loss: a decaying wobble that is gone after 0.7 s.</summary>
        public static float Shake(float seconds) =>
            seconds <= 0f || seconds >= 0.7f ? 0f : Mathf.Sin(seconds * 60f) * 11f * Mathf.Exp(-seconds * 7f);

        /// <summary>Opacity of the glow behind the chip: a bright flash, then a soft breathing halo.</summary>
        public static float Glow(float seconds)
        {
            if (seconds <= 0f) return 0f;
            if (seconds < 0.1f) return seconds / 0.1f;
            float settle = Mathf.Lerp(1f, 0.32f, EaseOutCubic((seconds - 0.1f) / 0.5f));
            return settle + 0.08f * Mathf.Sin(seconds * 6f) * Mathf.Clamp01((seconds - 0.6f) / 0.3f);
        }

        /// <summary>The shock ring: 0 … 1 progress of its expansion (0.5 s); it is gone afterwards.</summary>
        public static float Ring(float seconds) => Mathf.Clamp01(seconds / 0.5f);

        public static float EaseOutCubic(float t)
        {
            t = Mathf.Clamp01(t);
            float u = 1f - t;
            return 1f - u * u * u;
        }

        private static float Square(float t)
        {
            t = Mathf.Clamp01(t);
            return t * t;
        }
    }
}
