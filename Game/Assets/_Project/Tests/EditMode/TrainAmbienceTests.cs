using CongQuaExpress.Systems;
using CongQuaExpress.Train;
using NUnit.Framework;
using UnityEngine;

namespace CongQuaExpress.Tests.EditMode
{
    /// <summary>DL-560: train sway (camera offset), synthesised rumble / stand-in music, and the CameraRig shake offset.</summary>
    public sealed class TrainAmbienceTests
    {
        [Test]
        public void Shake_IsZeroAtAStation_EvenDuringAJolt()
        {
            for (float t = 0f; t < 3f; t += 0.07f)
            {
                Assert.That(TrainCameraShake.Offset(t, 0f, 0.1f, 1f), Is.EqualTo(Vector2.zero));
            }
        }

        [Test]
        public void Shake_WhileRunning_StaysSmall_AndAJoltIsBiggerThanTheVibration()
        {
            float vibration = 0f;
            float jolt = 0f;
            for (float t = 0f; t < 10f; t += 0.01f)
            {
                Vector2 calm = TrainCameraShake.Offset(t, 1f, 99f, 1f);
                Assert.That(Mathf.Abs(calm.x), Is.LessThanOrEqualTo(TrainCameraShake.VibrationX + 1e-5f));
                Assert.That(Mathf.Abs(calm.y), Is.LessThanOrEqualTo(TrainCameraShake.VibrationY + 1e-5f));
                vibration = Mathf.Max(vibration, calm.magnitude);
            }

            for (float age = 0f; age < 0.6f; age += 0.005f)
            {
                Vector2 offset = TrainCameraShake.Offset(0f, 1f, age, 1f);
                Assert.That(offset.magnitude, Is.LessThan(0.1f), "never more than a tenth of a unit (no dizziness)");
                jolt = Mathf.Max(jolt, offset.magnitude);
            }

            Assert.That(vibration, Is.GreaterThan(0f));
            Assert.That(jolt, Is.GreaterThan(vibration * 3f));
        }

        [Test]
        public void Shake_JoltFadesOut()
        {
            Assert.That(TrainCameraShake.Offset(0f, 1f, 1f, 1f).magnitude, Is.LessThanOrEqualTo(0.01f), "jolt over after its length");
        }

        [Test]
        public void Rumble_LoopsWithoutAClick_AndIsNotSilent()
        {
            float[] samples = TrainAmbienceSounds.BuildRumble(8f, 1);
            Assert.That(samples.Length, Is.EqualTo(8 * TrainAmbienceSounds.SampleRate));
            float peak = 0f;
            float largestStep = 0f;
            for (int i = 1; i < samples.Length; i++)
            {
                peak = Mathf.Max(peak, Mathf.Abs(samples[i]));
                largestStep = Mathf.Max(largestStep, Mathf.Abs(samples[i] - samples[i - 1]));
            }

            Assert.That(peak, Is.InRange(0.5f, 1f));
            float wrapStep = Mathf.Abs(samples[0] - samples[samples.Length - 1]);
            Assert.That(wrapStep, Is.LessThanOrEqualTo(largestStep + 1e-4f), "the loop point is no bigger a jump than the clip itself has");
        }

        [Test]
        public void FallbackMusic_IsEightBars_AndWithinRange()
        {
            float[] samples = TrainAmbienceSounds.BuildMusic(1);
            float seconds = samples.Length / (float)TrainAmbienceSounds.SampleRate;
            Assert.That(seconds, Is.EqualTo(8 * 4 * 60f / 116f).Within(0.01f));
            float peak = 0f;
            foreach (float sample in samples)
            {
                Assert.That(float.IsNaN(sample), Is.False);
                peak = Mathf.Max(peak, Mathf.Abs(sample));
            }

            Assert.That(peak, Is.EqualTo(0.8f).Within(1e-3f));
        }

        [Test]
        public void Ambience_IsNotCreatedOutsidePlayMode()
        {
            Assert.That(TrainAmbience.Ensure(), Is.Null);
        }

        [Test]
        public void CameraRig_ShakeOffset_DefaultsToZero()
        {
            var go = new GameObject("RigTest", typeof(Camera));
            try
            {
                CameraRig rig = go.AddComponent<CameraRig>();
                Assert.That(rig.ShakeOffset, Is.EqualTo(Vector2.zero));
            }
            finally
            {
                Object.DestroyImmediate(go);
            }
        }
    }
}
