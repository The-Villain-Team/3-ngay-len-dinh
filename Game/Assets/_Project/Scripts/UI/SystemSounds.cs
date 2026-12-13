using System;
using System.Collections.Generic;
using UnityEngine;

namespace CongQuaExpress.UI
{
    /// <summary>Sounds of the "Hệ thống Tích Đức" window (DL-530; synthesised placeholders until real audio exists).</summary>
    public enum SystemSound
    {
        /// <summary>A bright two-note "ting".</summary>
        Ting,

        /// <summary>A soft two-note error chord, like a desktop error pop-up (an imitation, not a real OS sound).</summary>
        Error,

        /// <summary>Short digital crackle while the window glitches.</summary>
        Glitch,

        /// <summary>Tiny tick per typed character.</summary>
        Type,

        /// <summary>Rising chirp when the activation bar is full.</summary>
        Activated,

        /// <summary>Click on "next".</summary>
        Next,

        /// <summary>The window collapses.</summary>
        Close,

        /// <summary>Merit gained (popup above the head, user 2026-12-13): a bright rising four-note sparkle.</summary>
        MeritGain,

        /// <summary>Merit lost: two soft falling notes, a gentle "uh-oh", not harsh.</summary>
        MeritLoss,

        /// <summary>A comic panel slams onto the screen (day-end reaction, DL-614): a soft low thud.</summary>
        Slam,

        ThuDelivery,
    }

    /// <summary>Longer gag stings of the day-end reaction strip (DL-614; not system-window sounds, so not in <see cref="SystemSound"/>).</summary>
    public enum GagSound
    {
        /// <summary>Failure (crush taken): a "wah wah wah wahhh" falling brass line.</summary>
        SadTrombone,

        /// <summary>Good outcomes: a short bright rising jingle.</summary>
        HappyJingle,
    }

    /// <summary>Procedurally synthesised clips for the system window. <see cref="Samples"/> is pure; <see cref="Clip"/> caches.</summary>
    public static class SystemSounds
    {
        public const int SampleRate = 44100;

        private static readonly Dictionary<SystemSound, AudioClip> Clips = new Dictionary<SystemSound, AudioClip>();

        public static AudioClip Clip(SystemSound sound)
        {
            if (Clips.TryGetValue(sound, out AudioClip clip) && clip != null)
            {
                return clip;
            }

            float[] samples = Samples(sound);
            clip = AudioClip.Create("System_" + sound, samples.Length, 1, SampleRate, false);
            clip.SetData(samples, 0);
            Clips[sound] = clip;
            return clip;
        }

        /// <summary>Mono samples in −1 … 1.</summary>
        public static float[] Samples(SystemSound sound)
        {
            var noise = new System.Random((int)sound + 31);
            float Noise() => (float)(noise.NextDouble() * 2.0 - 1.0);
            switch (sound)
            {
                case SystemSound.Ting:
                    return Synth(0.6f, t =>
                    {
                        float first = Bell(t, 1567.98f, 0.12f);
                        float second = Bell(t - 0.09f, 2093f, 0.25f);
                        return 0.4f * (first + second);
                    });
                case SystemSound.Error:
                    // Two soft notes a fifth apart, the second lower: a "dun-dun" error pop-up feel.
                    return Synth(0.75f, t =>
                    {
                        float a = Pad(t, 0f, 659.25f, 0.28f);
                        float b = Pad(t, 0.14f, 440f, 0.5f);
                        return 0.38f * (a + b);
                    });
                case SystemSound.Glitch:
                    return Synth(0.32f, t =>
                    {
                        float gate = Mathf.Sin(t * 180f) > 0.2f ? 1f : 0.15f;
                        float crush = Mathf.Round(Noise() * 4f) / 4f;
                        return 0.22f * gate * crush * Envelope(t, 0.32f) + 0.15f * Square(t, 120f + 900f * t) * Envelope(t, 0.32f);
                    });
                case SystemSound.Type: return Synth(0.03f, t => 0.18f * Tone(t, 2400f) * Decay(t, 0.006f));
                case SystemSound.Activated:
                    return Synth(0.5f, t => 0.32f * Tone(t, 700f + 1600f * Mathf.Clamp01(t / 0.25f)) * Envelope(t, 0.5f));
                case SystemSound.Next: return Synth(0.06f, t => 0.3f * Tone(t, 1250f) * Decay(t, 0.015f));
                case SystemSound.Close:
                    return Synth(0.25f, t => 0.3f * Tone(t, 1400f - 1000f * t / 0.25f) * Envelope(t, 0.25f));
                case SystemSound.MeritGain:
                    // C6 E6 G6 C7, quick arpeggio; the last note rings longer.
                    return Synth(0.8f, t => 0.24f * (Bell(t, 1046.5f, 0.08f) + Bell(t - 0.06f, 1318.5f, 0.08f)
                        + Bell(t - 0.12f, 1568f, 0.1f) + Bell(t - 0.19f, 2093f, 0.28f)) * Envelope(t, 0.8f));
                case SystemSound.MeritLoss:
                    // G4 → D#4, soft and short.
                    return Synth(0.6f, t => 0.3f * (Pad(t, 0f, 392f, 0.22f) + Pad(t, 0.13f, 311.1f, 0.4f)) * Envelope(t, 0.6f));
                case SystemSound.Slam:
                    // Pitch-dropping low sine plus a short noise puff.
                    return Synth(0.28f, t =>
                    {
                        float body = Mathf.Sin(2f * Mathf.PI * (95f * t - 60f * t * t)) * Decay(t, 0.07f);
                        float puff = Noise() * Decay(t, 0.018f);
                        return (0.55f * body + 0.18f * puff) * Envelope(t, 0.28f);
                    });
                case SystemSound.ThuDelivery:
                {
                    float Step(float t) => t < 0f ? 0f : (Tone(t, 132f) * 0.2f + Noise() * 0.1f) * Decay(t, 0.055f);
                    return Synth(0.98f, t =>
                    {
                        float steps = Step(t - 0.04f) + Step(t - 0.22f) + Step(t - 0.40f);
                        float paper = t >= 0.55f ? Noise() * 0.24f * Envelope(t - 0.55f, 0.43f)
                            * (0.55f + 0.45f * Mathf.Sin(t * 62f)) : 0f;
                        return steps + paper;
                    });
                }
                default: throw new ArgumentOutOfRangeException(nameof(sound), sound, null);
            }
        }

        private static readonly Dictionary<GagSound, AudioClip> GagClips = new Dictionary<GagSound, AudioClip>();

        public static AudioClip Clip(GagSound sound)
        {
            if (GagClips.TryGetValue(sound, out AudioClip clip) && clip != null)
            {
                return clip;
            }

            float[] samples = Samples(sound);
            clip = AudioClip.Create("Gag_" + sound, samples.Length, 1, SampleRate, false);
            clip.SetData(samples, 0);
            GagClips[sound] = clip;
            return clip;
        }

        /// <summary>Mono samples in −1 … 1.</summary>
        public static float[] Samples(GagSound sound)
        {
            switch (sound)
            {
                case GagSound.SadTrombone:
                    // Bb3 A3 Ab3, then a long G3 with a wobbling vibrato.
                    return Synth(2.2f, t =>
                    {
                        float v = Brass(t, 0f, 233.08f, 0.36f, 0f) + Brass(t, 0.38f, 220f, 0.36f, 0f)
                            + Brass(t, 0.76f, 207.65f, 0.36f, 0f) + Brass(t, 1.14f, 196f, 1.0f, 0.035f);
                        return 0.26f * v * Envelope(t, 2.2f);
                    });
                case GagSound.HappyJingle:
                    // C5 E5 G5, then C6 + E6 ringing.
                    return Synth(1.1f, t => 0.22f * (Bell(t, 523.25f, 0.1f) + Bell(t - 0.11f, 659.25f, 0.1f)
                        + Bell(t - 0.22f, 783.99f, 0.12f) + Bell(t - 0.34f, 1046.5f, 0.35f) + 0.7f * Bell(t - 0.34f, 1318.5f, 0.3f))
                        * Envelope(t, 1.1f));
                default: throw new ArgumentOutOfRangeException(nameof(sound), sound, null);
            }
        }

        /// <summary>A soft brass-like note (odd-heavy harmonics); <paramref name="vibrato"/> = relative depth of a 5.5 Hz wobble.</summary>
        private static float Brass(float t, float start, float frequency, float length, float vibrato)
        {
            float local = t - start;
            if (local < 0f || local > length)
            {
                return 0f;
            }

            const float rate = 5.5f;
            float phase = 2f * Mathf.PI * frequency * local + frequency * vibrato / rate * Mathf.Sin(2f * Mathf.PI * rate * local);
            float body = 0f;
            for (int k = 1; k <= 6; k++)
            {
                body += Mathf.Sin(k * phase) / k;
            }

            float attack = Mathf.Clamp01(local / 0.035f);
            float release = Mathf.Clamp01((length - local) / 0.08f);
            return 0.6f * body * attack * release;
        }

        private static float[] Synth(float seconds, Func<float, float> wave)
        {
            var samples = new float[Mathf.CeilToInt(seconds * SampleRate)];
            for (int i = 0; i < samples.Length; i++)
            {
                samples[i] = Mathf.Clamp(wave(i / (float)SampleRate), -1f, 1f);
            }

            return samples;
        }

        private static float Bell(float t, float frequency, float decay) =>
            t < 0f ? 0f : (Tone(t, frequency) + 0.35f * Tone(t, frequency * 2.01f)) * Decay(t, decay) * Mathf.Clamp01(t / 0.002f);

        private static float Pad(float t, float start, float frequency, float length)
        {
            float local = t - start;
            if (local < 0f)
            {
                return 0f;
            }

            float body = Tone(local, frequency) + 0.5f * Tone(local, frequency * 1.5f) + 0.25f * Tone(local, frequency * 2f);
            return body * Mathf.Clamp01(local / 0.01f) * Decay(local, length * 0.45f);
        }

        private static float Tone(float t, float frequency) => Mathf.Sin(2f * Mathf.PI * frequency * t);

        private static float Square(float t, float frequency) => Tone(t, frequency) >= 0f ? 1f : -1f;

        private static float Decay(float t, float time) => t < 0f ? 0f : Mathf.Exp(-t / time);

        private static float Envelope(float t, float length) => Mathf.Clamp01(t / 0.01f) * Mathf.Clamp01((length - t) / 0.05f);
    }
}
