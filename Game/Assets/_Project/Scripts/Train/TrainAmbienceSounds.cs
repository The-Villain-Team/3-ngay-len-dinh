using UnityEngine;

namespace CongQuaExpress.Train
{
    /// <summary>
    /// Synthesised loops for <see cref="TrainAmbience"/> (user 2026-12-10; sound PROPOSED): the metro rumble (low rolling noise, a soft
    /// electric motor hum and "ta-dum" wheel clacks over the rail joints) and a stand-in background tune (cheerful chiptune, no
    /// vocals) used until a real music file is added. Both loops are seamless: notes and the noise wrap around the clip end.
    /// Built once, then cached.
    /// </summary>
    public static class TrainAmbienceSounds
    {
        public const int SampleRate = 22050;

        private static AudioClip _rumble;
        private static AudioClip _music;

        /// <summary>The train rumble loop (8 s).</summary>
        public static AudioClip Rumble()
        {
            if (_rumble == null)
            {
                float[] samples = BuildRumble(8f, 12345);
                _rumble = AudioClip.Create("Train_Rumble", samples.Length, 1, SampleRate, false);
                _rumble.SetData(samples, 0);
            }

            return _rumble;
        }

        /// <summary>The stand-in background tune (8 bars, loops).</summary>
        public static AudioClip FallbackMusic()
        {
            if (_music == null)
            {
                float[] samples = BuildMusic(54321);
                _music = AudioClip.Create("Train_FallbackMusic", samples.Length, 1, SampleRate, false);
                _music.SetData(samples, 0);
            }

            return _music;
        }

        // ---------------------------------------------------------------- rumble

        public static float[] BuildRumble(float seconds, int seed)
        {
            int length = Mathf.RoundToInt(seconds * SampleRate);
            var buffer = new float[length];
            var random = new System.Random(seed);

            // Rolling noise: white noise through two one-pole low-pass filters, made a little longer than the clip; the extra part is
            // cross-faded into the start so the loop point is seamless.
            int fade = SampleRate / 4;
            var noise = new float[length + fade];
            float low = 0f;
            float lower = 0f;
            for (int i = 0; i < noise.Length; i++)
            {
                float white = (float)(random.NextDouble() * 2.0 - 1.0);
                low += 0.06f * (white - low);
                lower += 0.02f * (low - lower);
                noise[i] = lower * 6f;
            }

            for (int i = 0; i < length; i++)
            {
                buffer[i] = i < fade ? Mathf.Lerp(noise[length + i], noise[i], i / (float)fade) : noise[i];
            }

            // Slow swell (whole number of cycles in the clip, so it loops) and a soft motor hum.
            for (int i = 0; i < length; i++)
            {
                float t = i / (float)SampleRate;
                float swell = 0.8f + 0.2f * Mathf.Sin(2f * Mathf.PI * t * 2f / seconds);
                float hum = 0.05f * Mathf.Sin(2f * Mathf.PI * 100f * t) + 0.025f * Mathf.Sin(2f * Mathf.PI * 300f * t);
                buffer[i] = buffer[i] * swell + hum;
            }

            // Wheel clacks: the two bogies of a car cross a rail joint ("ta-dum") every 2 s.
            float[] clackTimes = { 0.30f, 0.48f, 2.30f, 2.48f, 4.30f, 4.48f, 6.30f, 6.48f };
            foreach (float time in clackTimes)
            {
                AddClack(buffer, Mathf.RoundToInt(time * SampleRate), random);
            }

            Normalize(buffer, 0.7f);
            return buffer;
        }

        private static void AddClack(float[] buffer, int start, System.Random random)
        {
            int length = Mathf.RoundToInt(0.12f * SampleRate);
            float noise = 0f;
            for (int k = 0; k < length; k++)
            {
                float t = k / (float)SampleRate;
                float white = (float)(random.NextDouble() * 2.0 - 1.0);
                noise += 0.25f * (white - noise);
                float thump = Mathf.Sin(2f * Mathf.PI * 70f * t) * Mathf.Exp(-t / 0.04f);
                float click = noise * Mathf.Exp(-t / 0.015f);
                buffer[(start + k) % buffer.Length] += 0.55f * thump + 0.5f * click;
            }
        }

        // ---------------------------------------------------------------- music

        private const float Bpm = 116f;
        private const float BeatSeconds = 60f / Bpm;

        // Chord roots per bar (MIDI) and whether the chord is minor: C, Am, F, G, C, Am, F, G.
        private static readonly int[] ChordRoots = { 60, 57, 53, 55, 60, 57, 53, 55 };
        private static readonly bool[] ChordMinor = { false, true, false, false, false, true, false, false };

        // Melody per bar: (start beat, length in beats, MIDI note).
        private static readonly float[][] Melody =
        {
            new float[] { 0f, 0.5f, 76, 0.5f, 0.5f, 79, 1f, 0.5f, 81, 1.5f, 0.5f, 79, 2f, 1f, 76, 3f, 1f, 74 },
            new float[] { 0f, 0.5f, 72, 0.5f, 0.5f, 76, 1f, 1f, 81, 2f, 0.5f, 79, 2.5f, 0.5f, 76, 3f, 1f, 74 },
            new float[] { 0f, 0.5f, 72, 0.5f, 0.5f, 74, 1f, 1f, 77, 2f, 1f, 81, 3f, 1f, 79 },
            new float[] { 0f, 1.5f, 79, 1.5f, 0.5f, 74, 2f, 1.5f, 71 },
            new float[] { 0f, 0.5f, 76, 0.5f, 0.5f, 79, 1f, 0.5f, 81, 1.5f, 0.5f, 84, 2f, 1f, 81, 3f, 1f, 79 },
            new float[] { 0f, 0.5f, 76, 0.5f, 0.5f, 72, 1f, 1f, 76, 2f, 0.5f, 74, 2.5f, 0.5f, 72, 3f, 1f, 69 },
            new float[] { 0f, 0.5f, 69, 0.5f, 0.5f, 72, 1f, 1f, 77, 2f, 1f, 76, 3f, 1f, 74 },
            new float[] { 0f, 0.5f, 79, 0.5f, 0.5f, 81, 1f, 0.5f, 79, 1.5f, 0.5f, 76, 2f, 1f, 74, 3f, 1f, 72 },
        };

        public static float[] BuildMusic(int seed)
        {
            int bars = ChordRoots.Length;
            int length = Mathf.RoundToInt(bars * 4 * BeatSeconds * SampleRate);
            var buffer = new float[length];
            var random = new System.Random(seed);

            for (int bar = 0; bar < bars; bar++)
            {
                float barStart = bar * 4f;
                int root = ChordRoots[bar];
                int third = ChordMinor[bar] ? 3 : 4;
                int[] chord = { 0, third, 7, 12 };

                // Bass: eighth notes, root and octave.
                for (int e = 0; e < 8; e++)
                {
                    int note = root - 24 + (e % 2 == 0 ? 0 : 12);
                    AddNote(buffer, barStart + e * 0.5f, 0.45f, note, 0.22f, Voice.Bass);
                }

                // Arpeggio: sixteenth notes over the chord, an octave up.
                for (int s = 0; s < 16; s++)
                {
                    int note = root + 12 + chord[s % 4];
                    AddNote(buffer, barStart + s * 0.25f, 0.2f, note, 0.06f, Voice.Pluck);
                }

                // Melody.
                float[] line = Melody[bar];
                for (int n = 0; n + 2 < line.Length; n += 3)
                {
                    AddNote(buffer, barStart + line[n], line[n + 1] * 0.9f, (int)line[n + 2], 0.13f, Voice.Lead);
                }

                // Drums: kick on 1 and 3 (and the "and" of 4 every other bar), clap on 2 and 4, hats on the off-beats.
                AddKick(buffer, barStart);
                AddKick(buffer, barStart + 2f);
                if (bar % 2 == 1)
                {
                    AddKick(buffer, barStart + 3.5f);
                }

                AddNoiseHit(buffer, barStart + 1f, 0.09f, 0.07f, 0.35f, random);
                AddNoiseHit(buffer, barStart + 3f, 0.09f, 0.07f, 0.35f, random);
                for (int e = 0; e < 8; e++)
                {
                    AddNoiseHit(buffer, barStart + e * 0.5f + 0.25f, 0.03f, 0.012f, 0.9f, random, 0.05f);
                }
            }

            Normalize(buffer, 0.8f);
            return buffer;
        }

        private enum Voice { Bass, Pluck, Lead }

        private static void AddNote(float[] buffer, float startBeat, float beats, int midi, float volume, Voice voice)
        {
            float frequency = 440f * Mathf.Pow(2f, (midi - 69) / 12f);
            float duration = beats * BeatSeconds;
            float tail = voice == Voice.Pluck ? 0.05f : 0.08f;
            int start = Mathf.RoundToInt(startBeat * BeatSeconds * SampleRate);
            int count = Mathf.RoundToInt((duration + tail) * SampleRate);
            for (int k = 0; k < count; k++)
            {
                float t = k / (float)SampleRate;
                float phase = frequency * t;
                float wave;
                float envelope;
                switch (voice)
                {
                    case Voice.Bass:
                        wave = Triangle(phase);
                        envelope = Mathf.Exp(-t / 0.25f);
                        break;
                    case Voice.Pluck:
                        wave = Pulse(phase, 0.25f) * 0.6f + Mathf.Sin(2f * Mathf.PI * phase) * 0.4f;
                        envelope = Mathf.Exp(-t / 0.06f);
                        break;
                    default:
                        // Soft square lead with a gentle vibrato after the attack.
                        float vibrato = 1f + 0.004f * Mathf.Sin(2f * Mathf.PI * 5.5f * t) * Mathf.Clamp01((t - 0.15f) / 0.2f);
                        wave = Pulse(phase * vibrato, 0.5f) * 0.5f + Triangle(phase * vibrato) * 0.5f;
                        envelope = 0.75f + 0.25f * Mathf.Exp(-t / 0.08f);
                        break;
                }

                float attack = Mathf.Clamp01(t / 0.004f);
                float release = t > duration ? Mathf.Clamp01(1f - (t - duration) / tail) : 1f;
                buffer[(start + k) % buffer.Length] += volume * wave * envelope * attack * release;
            }
        }

        private static void AddKick(float[] buffer, float startBeat)
        {
            int start = Mathf.RoundToInt(startBeat * BeatSeconds * SampleRate);
            int count = Mathf.RoundToInt(0.18f * SampleRate);
            float phase = 0f;
            for (int k = 0; k < count; k++)
            {
                float t = k / (float)SampleRate;
                float frequency = 45f + 95f * Mathf.Exp(-t / 0.03f);
                phase += frequency / SampleRate;
                buffer[(start + k) % buffer.Length] += 0.35f * Mathf.Sin(2f * Mathf.PI * phase) * Mathf.Exp(-t / 0.07f);
            }
        }

        /// <summary>Noise burst (clap / hat). <paramref name="brightness"/> 0..1: 1 keeps only the high part of the noise.</summary>
        private static void AddNoiseHit(float[] buffer, float startBeat, float seconds, float decay, float brightness, System.Random random,
            float volume = 0.12f)
        {
            int start = Mathf.RoundToInt(startBeat * BeatSeconds * SampleRate);
            int count = Mathf.RoundToInt(seconds * SampleRate);
            float low = 0f;
            for (int k = 0; k < count; k++)
            {
                float t = k / (float)SampleRate;
                float white = (float)(random.NextDouble() * 2.0 - 1.0);
                low += 0.3f * (white - low);
                float sample = Mathf.Lerp(low, white - low, brightness);
                buffer[(start + k) % buffer.Length] += volume * sample * Mathf.Exp(-t / decay);
            }
        }

        private static float Triangle(float phase)
        {
            float x = phase - Mathf.Floor(phase);
            return 4f * Mathf.Abs(x - 0.5f) - 1f;
        }

        private static float Pulse(float phase, float width)
        {
            float x = phase - Mathf.Floor(phase);
            return x < width ? 1f : -1f;
        }

        private static void Normalize(float[] buffer, float peak)
        {
            float max = 0f;
            foreach (float sample in buffer)
            {
                max = Mathf.Max(max, Mathf.Abs(sample));
            }

            if (max <= 0f)
            {
                return;
            }

            float gain = peak / max;
            for (int i = 0; i < buffer.Length; i++)
            {
                buffer[i] *= gain;
            }
        }
    }
}
