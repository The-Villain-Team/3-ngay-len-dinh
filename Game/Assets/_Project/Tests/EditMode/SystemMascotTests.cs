using CongQuaExpress.Train;
using CongQuaExpress.UI;
using NUnit.Framework;
using UnityEngine;

namespace CongQuaExpress.Tests.EditMode
{
    /// <summary>DL-561 / DL-563 winged-tyre mascot states and motion; DL-560 music levels.</summary>
    public sealed class SystemMascotTests
    {
        private GameObject _canvas;
        private SystemMascotView _mascot;

        [SetUp]
        public void SetUp()
        {
            _canvas = new GameObject("Canvas", typeof(RectTransform), typeof(Canvas));
            _mascot = SystemMascotView.Create(_canvas.transform);
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(_canvas);
        }

        [Test]
        public void StartsHidden_Appears_Disappears_AndHides()
        {
            Assert.That(_mascot.Current, Is.EqualTo(SystemMascotView.State.Hidden));
            Assert.That(_mascot.gameObject.activeSelf, Is.False);

            _mascot.Appear(SystemMascotView.FreePosition, SystemMascotView.FreeSwing);
            Assert.That(_mascot.Current, Is.EqualTo(SystemMascotView.State.Appearing));
            Assert.That(_mascot.IsShown, Is.True);
            Assert.That(_mascot.gameObject.activeSelf, Is.True);
            Assert.That(_mascot.Position, Is.EqualTo(SystemMascotView.FreePosition));

            _mascot.Disappear();
            Assert.That(_mascot.Current, Is.EqualTo(SystemMascotView.State.Disappearing));
            Assert.That(_mascot.IsShown, Is.False);

            _mascot.Hide();
            Assert.That(_mascot.Current, Is.EqualTo(SystemMascotView.State.Hidden));
            Assert.That(_mascot.gameObject.activeSelf, Is.False);
        }

        [Test]
        public void Disappear_WhenHidden_DoesNothing()
        {
            _mascot.Disappear();
            Assert.That(_mascot.Current, Is.EqualTo(SystemMascotView.State.Hidden));
        }

        [Test]
        public void PopIn_OvershootsThenSettles_AndVanishShrinksToNothing()
        {
            Assert.That(SystemMascotView.AppearScale(0f), Is.EqualTo(0f).Within(1e-4f));
            Assert.That(SystemMascotView.AppearScale(1f), Is.EqualTo(1f).Within(1e-4f));
            float peak = 0f;
            for (float k = 0f; k <= 1f; k += 0.01f)
            {
                peak = Mathf.Max(peak, SystemMascotView.AppearScale(k));
            }

            Assert.That(peak, Is.GreaterThan(1.02f).And.LessThan(1.3f), "a small, readable overshoot");
            Assert.That(SystemMascotView.DisappearScale(0f), Is.EqualTo(1f).Within(1e-4f));
            Assert.That(SystemMascotView.DisappearScale(0.3f), Is.GreaterThan(1f), "swells before it pops");
            Assert.That(SystemMascotView.DisappearScale(1f), Is.EqualTo(0f).Within(1e-4f));
        }

        [Test]
        public void FliesBackAndForth_WithinItsSwing_AndStaysOnScreen()
        {
            float minX = float.MaxValue;
            float maxX = float.MinValue;
            for (float t = 0f; t < SystemMascotView.SwingPeriod; t += 0.05f)
            {
                Vector2 offset = SystemMascotView.SwingOffset(t, SystemMascotView.FreeSwing);
                Assert.That(Mathf.Abs(offset.y), Is.LessThanOrEqualTo(SystemMascotView.FreeSwing.y + 1e-3f));
                minX = Mathf.Min(minX, offset.x);
                maxX = Mathf.Max(maxX, offset.x);
            }

            Assert.That(maxX - minX, Is.GreaterThan(SystemMascotView.FreeSwing.x * 1.9f), "sweeps across its whole swing");

            // Wings reach about 0.9 × Size from the tyre centre; the screen edges are at ±960 / ±540.
            float reach = SystemMascotView.Size * 0.9f;
            Assert.That(SystemMascotView.FreePosition.x + SystemMascotView.FreeSwing.x + reach, Is.LessThan(960f));
            Assert.That(SystemMascotView.RestPosition.x + SystemMascotView.RestSwing.x + reach, Is.LessThan(960f));
            Assert.That(SystemMascotView.FreePosition.y + SystemMascotView.FreeSwing.y + SystemMascotView.Size * 0.6f, Is.LessThan(540f));
        }

        [Test]
        public void RestsCentredAboveTheWindow_WithoutTouchingIt()
        {
            Assert.That(SystemMascotView.RestPosition.x, Is.EqualTo(0f), "centred on the window");
            float windowTop = SystemWindowView.WindowY + SystemWindowView.WindowHeight * 0.5f + SystemWindowView.WindowGlow;
            // Lowest point: tyre half height, body bob (6) and vertical swing, all at the rest size.
            float lowest = SystemMascotView.RestPosition.y
                - SystemMascotView.RestScale * (SystemMascotView.Size * 0.5f + 6f) - SystemMascotView.RestSwing.y;
            Assert.That(lowest, Is.GreaterThan(windowTop));
            // Highest point (a raised wing reaches about 0.75 × Size above the centre) stays on screen (top edge at 540).
            float highest = SystemMascotView.RestPosition.y
                + SystemMascotView.RestScale * (SystemMascotView.Size * 0.75f + 6f) + SystemMascotView.RestSwing.y;
            Assert.That(highest, Is.LessThan(540f));
        }

        [Test]
        public void Music_StartsLouder_ThanItSettles()
        {
            Assert.That(TrainAmbience.MusicStartVolume, Is.GreaterThan(TrainAmbience.MusicSettledVolume));
            Assert.That(TrainAmbience.MusicSettledVolume, Is.GreaterThan(0f));
        }
    }
}
