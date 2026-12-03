using System;
using System.Collections.Generic;
using UnityEngine;

namespace CongQuaExpress.UI
{
    /// <summary>Sounds of the clock repair (PROPOSED placeholders until real audio exists).</summary>
    public enum ClockSound
    {
        Drip,
        Splat,
        Squeak,
        SyncChime,
        Place,
        PawlClack,
        PawlSlip,
        Thud,
        Grind,
        Fail,
        Success,
        Warning,
        Sneeze,
        Cuckoo,
        Unscrew,
    }

    /// <summary>
    /// Procedurally synthesised clips for the clock repair (the project has no audio assets yet). <see cref="Samples"/> is pure and
    /// testable; <see cref="Clip"/> wraps it in a cached <see cref="AudioClip"/>.
    /// </summary>
    public static class ClockRepairSounds
    {
        public const int SampleRate = 44100;

        private static readonly float[] SuccessNotes = { 1046.5f, 1318.5f, 1568f, 2093f };

        private static readonly Dictionary<ClockSound, AudioClip> Clips = new Dictionary<ClockSound, AudioClip>();

        public static AudioClip Clip(ClockSound sound)
        {
            if (Clips.TryGetValue(sound, out AudioClip clip) && clip != null)
            {
                return clip;
            }

            float[] samples = Samples(sound);
            clip = AudioClip.Create("Clock_" + sound, samples.Length, 1, SampleRate, false);
            clip.SetData(samples, 0);
            Clips[sound] = clip;
            return clip;
        }

        /// <summary>Mono samples in −1 … 1.</summary>
        public static float[] Samples(ClockSound sound)
        {
            var noise = new System.Random((int)sound + 17);
            float Noise() => (float)(noise.NextDouble() * 2.0 - 1.0);
            switch (sound)
            {
                case ClockSound.Drip: return Synth(0.12f, t => 0.6f * Tone(t, 700f + 900f * Mathf.Exp(-t / 0.02f)) * Decay(t, 0.03f));
                case ClockSound.Splat: return Synth(0.15f, t => 0.35f * Noise() * Decay(t, 0.03f) + 0.3f * Tone(t, 240f) * Decay(t, 0.04f));
                case ClockSound.Squeak:
                    return Synth(0.45f, t => 0.3f * Tone(t, 950f + 350f * t / 0.45f + 40f * Mathf.Sin(t * 90f)) * Envelope(t, 0.45f));
                case ClockSound.SyncChime: return Synth(0.35f, t => 0.5f * Tone(t, 1318.5f) * Decay(t, 0.12f));
                case ClockSound.Place: return Synth(0.08f, t => Click(t, 520f, 0.025f) + Noise() * 0.15f * Decay(t, 0.006f));
                case ClockSound.PawlClack:
                    return Synth(0.09f, t => 0.8f * Click(t, 1900f, 0.008f) + 0.5f * Click(t, 380f, 0.03f));
                case ClockSound.PawlSlip: return Synth(0.04f, t => 0.3f * Click(t, 3400f, 0.004f) + Noise() * 0.1f * Decay(t, 0.003f));
                case ClockSound.Thud: return Synth(0.25f, t => Tone(t, 90f) * Decay(t, 0.06f));
                case ClockSound.Grind:
                    return Synth(0.7f, t => 0.5f * Noise() * (0.6f + 0.4f * Mathf.Sin(t * 60f)) * Envelope(t, 0.7f) + 0.3f * Square(t, 55f) * Envelope(t, 0.7f));
                case ClockSound.Fail: return Synth(0.4f, t => 0.45f * Square(t, 140f) * Decay(t, 0.15f));
                case ClockSound.Success:
                    return Synth(0.9f, t =>
                    {
                        float[] notes = SuccessNotes;
                        int index = Mathf.Min(notes.Length - 1, (int)(t / 0.12f));
                        float local = t - index * 0.12f;
                        return 0.45f * Tone(t, notes[index]) * Decay(local, index == notes.Length - 1 ? 0.3f : 0.1f);
                    });
                case ClockSound.Warning: return Synth(0.1f, t => 0.35f * Tone(t, 880f) * Envelope(t, 0.1f));
                case ClockSound.Sneeze: // "hắt" (a rising squeak) then "xì" (a burst of noise)
                    return Synth(0.75f, t => t < 0.25f
                        ? 0.35f * Tone(t, 300f + 900f * t) * Envelope(t, 0.25f)
                        : 0.55f * Noise() * Decay(t - 0.25f, 0.12f) * Mathf.Clamp01((t - 0.25f) / 0.01f));
                case ClockSound.Cuckoo: // "cúc – cu", twice
                    return Synth(1.2f, t =>
                    {
                        float local = Mathf.Repeat(t, 0.6f);
                        float frequency = local < 0.2f ? 659.3f : 523.3f;
                        float start = local < 0.2f ? 0f : 0.2f;
                        return 0.45f * (Tone(t, frequency) + 0.3f * Tone(t, frequency * 2f)) * Decay(local - start, 0.09f)
                            * Mathf.Clamp01((local - start) / 0.01f);
                    });
                case ClockSound.Unscrew:
                    return Synth(0.3f, t => 0.25f * Noise() * (0.5f + 0.5f * Mathf.Sin(t * 260f)) * Envelope(t, 0.3f) + 0.4f * Click(t - 0.26f, 1500f, 0.01f));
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

        private static float Tone(float t, float frequency) => Mathf.Sin(2f * Mathf.PI * frequency * t);

        private static float Square(float t, float frequency) => Tone(t, frequency) >= 0f ? 1f : -1f;

        private static float Decay(float t, float time) => t < 0f ? 0f : Mathf.Exp(-t / time);

        private static float Click(float t, float frequency, float decay) => Tone(t, frequency) * Decay(t, decay);

        /// <summary>Short fade in and out over <paramref name="length"/> seconds.</summary>
        private static float Envelope(float t, float length) => Mathf.Clamp01(t / 0.01f) * Mathf.Clamp01((length - t) / 0.05f);
    }
}
