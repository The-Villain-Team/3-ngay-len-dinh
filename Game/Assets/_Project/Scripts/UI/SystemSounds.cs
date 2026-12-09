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
                default: throw new ArgumentOutOfRangeException(nameof(sound), sound, null);
            }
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
