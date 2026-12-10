using CongQuaExpress.Train;
using CongQuaExpress.UI;
using NUnit.Framework;
using UnityEngine;

namespace CongQuaExpress.Tests.EditMode
{
    /// <summary>DL-561 winged-tyre mascot states; DL-560 music levels.</summary>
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
        public void StartsHidden_FliesIn_FliesOut_AndHides()
        {
            Assert.That(_mascot.Current, Is.EqualTo(SystemMascotView.State.Hidden));
            Assert.That(_mascot.gameObject.activeSelf, Is.False);

            _mascot.FlyIn();
            Assert.That(_mascot.Current, Is.EqualTo(SystemMascotView.State.FlyingIn));
            Assert.That(_mascot.gameObject.activeSelf, Is.True);
            Assert.That(((RectTransform)_mascot.transform).anchoredPosition, Is.EqualTo(SystemMascotView.OffscreenPosition));

            _mascot.FlyOut();
            Assert.That(_mascot.Current, Is.EqualTo(SystemMascotView.State.FlyingOut));

            _mascot.Hide();
            Assert.That(_mascot.Current, Is.EqualTo(SystemMascotView.State.Hidden));
            Assert.That(_mascot.gameObject.activeSelf, Is.False);
        }

        [Test]
        public void FlyOut_WhenHidden_DoesNothing()
        {
            _mascot.FlyOut();
            Assert.That(_mascot.Current, Is.EqualTo(SystemMascotView.State.Hidden));
        }

        [Test]
        public void RestsRightOfTheWindow_AndOnScreen()
        {
            // The system window is 1000 wide and centred: its right edge is at x 500; the screen edge is at x 960.
            float left = SystemMascotView.RestPosition.x - SystemMascotView.Size * 0.5f;
            float right = SystemMascotView.RestPosition.x + SystemMascotView.Size * 0.5f;
            Assert.That(left, Is.GreaterThan(500f));
            Assert.That(right, Is.LessThan(960f));
            Assert.That(SystemMascotView.OffscreenPosition.x - SystemMascotView.Size * 0.5f, Is.GreaterThan(960f), "starts fully off screen");
        }

        [Test]
        public void Music_StartsLouder_ThanItSettles()
        {
            Assert.That(TrainAmbience.MusicStartVolume, Is.GreaterThan(TrainAmbience.MusicSettledVolume));
            Assert.That(TrainAmbience.MusicSettledVolume, Is.GreaterThan(0f));
        }
    }
}
