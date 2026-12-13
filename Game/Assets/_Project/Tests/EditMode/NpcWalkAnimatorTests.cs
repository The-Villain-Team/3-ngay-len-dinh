using CongQuaExpress.NPC;
using NUnit.Framework;

namespace CongQuaExpress.Tests.EditMode
{
    /// <summary>NPC walk (presentation only): frame timing loops from frame 0; a step is a small sideways move, not stillness or a teleport.</summary>
    public sealed class NpcWalkAnimatorTests
    {
        [Test]
        public void FrameAt_StartsOnFirstFrame_StepsAtRate_AndLoops()
        {
            Assert.AreEqual(0, NpcWalkAnimator.FrameAt(0f, 5f, 4));
            Assert.AreEqual(0, NpcWalkAnimator.FrameAt(0.199f, 5f, 4));
            Assert.AreEqual(1, NpcWalkAnimator.FrameAt(0.2f, 5f, 4));
            Assert.AreEqual(3, NpcWalkAnimator.FrameAt(0.79f, 5f, 4));
            Assert.AreEqual(0, NpcWalkAnimator.FrameAt(0.8f, 5f, 4));
            Assert.AreEqual(-1, NpcWalkAnimator.FrameAt(1f, 5f, 0));
        }

        [Test]
        public void IsStep_IgnoresStillnessAndTeleports_InBothDirections()
        {
            Assert.IsFalse(NpcWalkAnimator.IsStep(0f, 0.0005f, 0.5f), "still");
            Assert.IsTrue(NpcWalkAnimator.IsStep(0.03f, 0.0005f, 0.5f), "walking right");
            Assert.IsTrue(NpcWalkAnimator.IsStep(-0.03f, 0.0005f, 0.5f), "walking left");
            Assert.IsFalse(NpcWalkAnimator.IsStep(3f, 0.0005f, 0.5f), "Place to a far point");
        }

        [Test]
        public void RightFacingArt_IsShownUnmirrored_LeftArtIsMirroredWhenFacingRight()
        {
            Assert.IsTrue(NpcWalkAnimator.MirrorFor(true, false, false), "left-drawn sprite facing right: mirrored");
            Assert.IsFalse(NpcWalkAnimator.MirrorFor(true, false, true), "right-drawn sprite facing right: as drawn");
            Assert.IsFalse(NpcWalkAnimator.MirrorFor(false, false, false), "facing left: as drawn");
            Assert.IsFalse(NpcWalkAnimator.MirrorFor(true, true, false), "seated: never mirrored");
        }

        [Test]
        public void PickFrame_UsesTheRightFrameOnlyWhenFacingRightAndItExists()
        {
            var l0 = UnityEngine.Sprite.Create(UnityEngine.Texture2D.whiteTexture, new UnityEngine.Rect(0, 0, 4, 4), UnityEngine.Vector2.zero);
            var l1 = UnityEngine.Sprite.Create(UnityEngine.Texture2D.whiteTexture, new UnityEngine.Rect(0, 0, 4, 4), UnityEngine.Vector2.zero);
            var r0 = UnityEngine.Sprite.Create(UnityEngine.Texture2D.whiteTexture, new UnityEngine.Rect(0, 0, 4, 4), UnityEngine.Vector2.zero);
            try
            {
                var left = new[] { l0, l1 };
                Assert.AreSame(r0, NpcWalkAnimator.PickFrame(left, new[] { r0, null }, 0, true));
                Assert.AreSame(l1, NpcWalkAnimator.PickFrame(left, new[] { r0, null }, 1, true), "missing right frame: the left one");
                Assert.AreSame(l0, NpcWalkAnimator.PickFrame(left, new[] { r0 }, 0, false), "facing left: the left frame");
                Assert.AreSame(l1, NpcWalkAnimator.PickFrame(left, new UnityEngine.Sprite[0], 1, true), "no right frames: the left one");
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(l0);
                UnityEngine.Object.DestroyImmediate(l1);
                UnityEngine.Object.DestroyImmediate(r0);
            }
        }
    }
}
