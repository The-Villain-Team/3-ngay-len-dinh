using System;
using CongQuaExpress.Systems;
using NUnit.Framework;
using UnityEngine;

namespace CongQuaExpress.Tests.EditMode
{
    /// <summary>P1-16 follow bounds and P1-17 override stack (nested overrides, any-order pop, restore).</summary>
    public sealed class CameraTests
    {
        private const float HalfWidth = 5.2f; // 2.925 × 16/9

        [TestCase(10.75f, 10.75f)]
        [TestCase(0f, 5.2f)]
        [TestCase(-3f, 5.2f)]
        [TestCase(135.8f, 130.6f)]
        [TestCase(200f, 130.6f)]
        public void Follow_IsClampedToTheTrainEnds(float target, float expected)
        {
            Assert.That(CameraFollowMath.ClampCenterX(target, HalfWidth, 0f, 135.8f), Is.EqualTo(expected).Within(1e-4f));
        }

        [TestCase(-10f, 2.6f)]      // left end: view edge stops at −2.6 (end wall visible)
        [TestCase(300f, 133.2f)]    // right end: view edge stops at 138.4
        public void Follow_WithEndMargin_ShowsTheEndWalls(float target, float expected)
        {
            const float margin = 2.6f; // CameraConfig.EndMargin (DL-546 end-wall art)
            Assert.That(CameraFollowMath.ClampCenterX(target, HalfWidth, 0f - margin, 135.8f + margin),
                Is.EqualTo(expected).Within(1e-4f));
        }

        [Test]
        public void Follow_ViewWiderThanTheArea_IsCentred()
        {
            Assert.That(CameraFollowMath.ClampCenterX(3f, 10f, 0f, 8f), Is.EqualTo(4f));
        }

        [Test]
        public void Overrides_NewestWins_AndPoppingRestoresThePrevious()
        {
            var stack = new CameraOverrideStack();
            IDisposable focus = stack.Push(new CameraView(new Vector2(1f, 1f), 1.8f), this);
            IDisposable ending = stack.Push(new CameraView(new Vector2(9f, 2f)), this);
            Assert.That(stack.Current.Center, Is.EqualTo(new Vector2(9f, 2f)));

            ending.Dispose();
            Assert.That(stack.Current.Center, Is.EqualTo(new Vector2(1f, 1f)));
            Assert.That(stack.Current.OrthographicSize, Is.EqualTo(1.8f));

            focus.Dispose();
            Assert.That(stack.HasOverride, Is.False, "the camera returns to following the player");
        }

        [Test]
        public void Overrides_PopInAnyOrder_AndDisposeIsIdempotent()
        {
            var stack = new CameraOverrideStack();
            int changes = 0;
            stack.Changed += () => changes++;
            IDisposable a = stack.Push(new CameraView(Vector2.zero), this);
            IDisposable b = stack.Push(new CameraView(Vector2.one), this);
            changes = 0;

            a.Dispose();
            Assert.That(stack.Current.Center, Is.EqualTo(Vector2.one));
            Assert.That(changes, Is.EqualTo(0), "removing a lower override does not change the view");
            a.Dispose();
            Assert.That(stack.Count, Is.EqualTo(1));
            b.Dispose();
            b.Dispose();
            Assert.That(stack.Count, Is.EqualTo(0));
            Assert.That(changes, Is.EqualTo(1));
        }

        [Test]
        public void Overrides_TrackTheActorAndResumeAfterAHigherOverride()
        {
            var stack = new CameraOverrideStack();
            float actorX = 4f;
            using (stack.Track(() => new CameraView(new Vector2(actorX, 2f)), this))
            {
                Assert.That(stack.Current.Center.x, Is.EqualTo(4f));
                using (stack.Push(new CameraView(Vector2.one), this))
                {
                    actorX = 8f;
                    Assert.That(stack.Current.Center, Is.EqualTo(Vector2.one));
                }
                Assert.That(stack.Current.Center.x, Is.EqualTo(actorX));
            }
            Assert.That(stack.HasOverride, Is.False);
        }

        [Test]
        public void Overrides_NeedAnOwner_AndOwnerCleanupPopsThem()
        {
            var stack = new CameraOverrideStack();
            Assert.Throws<ArgumentNullException>(() => stack.Push(new CameraView(Vector2.zero), null));
            var owner = new object();
            stack.Push(new CameraView(Vector2.zero), owner);
            stack.Push(new CameraView(Vector2.one), this);
            Assert.That(stack.PopAllOwnedBy(owner), Is.EqualTo(1));
            Assert.That(stack.Current.Center, Is.EqualTo(Vector2.one));
        }
    }
}
