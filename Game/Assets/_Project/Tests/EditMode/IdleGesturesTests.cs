using System.Linq;
using CongQuaExpress.Systems;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace CongQuaExpress.Tests.EditMode
{
    /// <summary>Idle gestures (team feedback 2026-12-13): timing, giving way to other systems and dialogue, and the configured data.</summary>
    public sealed class IdleGesturesTests
    {
        private GameObject _go;
        private SpriteRenderer _renderer;
        private Sprite _base;
        private Sprite _a;
        private Sprite _b;
        private Sprite _other;

        [SetUp]
        public void SetUp()
        {
            _go = new GameObject("Body");
            _renderer = _go.AddComponent<SpriteRenderer>();
            _base = Make("Base");
            _a = Make("A");
            _b = Make("B");
            _other = Make("Other");
            _renderer.sprite = _base;
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(_go);
            foreach (Sprite sprite in new[] { _base, _a, _b, _other })
            {
                Object.DestroyImmediate(sprite.texture);
                Object.DestroyImmediate(sprite);
            }
        }

        [Test]
        public void Pause_StaysInTheRange()
        {
            Assert.That(IdleGesturePlayer.Pause(0f, 4f, 7f), Is.EqualTo(4f));
            Assert.That(IdleGesturePlayer.Pause(1f, 4f, 7f), Is.EqualTo(7f));
            Assert.That(IdleGesturePlayer.Pause(0.5f, 7f, 4f), Is.EqualTo(5.5f), "min and max swapped");
        }

        [Test]
        public void Gesture_PlaysItsFramesAfterThePause_ThenTheBaseReturns()
        {
            IdleGesturePlayer player = Player(new IdleGesture(_base, new IdleGestureStep(_a, 0.2f), new IdleGestureStep(_b, 0.5f)));
            player.Tick(3.9f, false, 0f);
            Assert.That(_renderer.sprite, Is.EqualTo(_base), "still waiting (4 s)");
            player.Tick(0.2f, false, 0f);
            Assert.That(_renderer.sprite, Is.EqualTo(_a));
            player.Tick(0.25f, false, 0f);
            Assert.That(_renderer.sprite, Is.EqualTo(_b));
            player.Tick(0.5f, false, 0f);
            Assert.That(_renderer.sprite, Is.EqualTo(_base));
            Assert.That(player.IsPlaying, Is.False);
        }

        [Test]
        public void Gesture_OnlyFromItsBaseSprite()
        {
            IdleGesturePlayer player = Player(new IdleGesture(_base, new IdleGestureStep(_a, 0.2f)));
            _renderer.sprite = _other; // e.g. seated, walking or an expression
            player.Tick(5f, false, 0f);
            Assert.That(_renderer.sprite, Is.EqualTo(_other));
            Assert.That(player.IsPlaying, Is.False);
        }

        [Test]
        public void AnotherSystemChangingTheSprite_StopsTheGesture_AndKeepsItsSprite()
        {
            IdleGesturePlayer player = Player(new IdleGesture(_base, new IdleGestureStep(_a, 1f)));
            player.Tick(4.1f, false, 0f);
            Assert.That(_renderer.sprite, Is.EqualTo(_a));
            _renderer.sprite = _other;
            player.Tick(0.1f, false, 0f);
            Assert.That(player.IsPlaying, Is.False);
            Assert.That(_renderer.sprite, Is.EqualTo(_other));
        }

        [Test]
        public void ADialogue_PutsTheBaseBack_AndNothingStartsDuringIt()
        {
            IdleGesturePlayer player = Player(new IdleGesture(_base, new IdleGestureStep(_a, 1f)));
            player.Tick(4.1f, false, 0f);
            Assert.That(_renderer.sprite, Is.EqualTo(_a));
            player.Tick(0.1f, true, 0f);
            Assert.That(_renderer.sprite, Is.EqualTo(_base));
            player.Tick(20f, true, 0f);
            Assert.That(player.IsPlaying, Is.False);
            Assert.That(_renderer.sprite, Is.EqualTo(_base));
        }

        [Test]
        public void ConfiguredGestures_UseTheirOwnPoseFrames()
        {
            var set = AssetDatabase.LoadAssetAtPath<TalkExpressionSet>("Assets/_Project/Data/TalkExpressions.asset");
            Assert.That(set, Is.Not.Null);
            Assert.That(set.IdleGestures.Select(g => g.Base != null ? g.Base.name : null),
                Is.EquivalentTo(new[] { "NPC_GAMER_KID_Stand", "NPC_CHUONG_Stand", "NPC_KHANH_GIRLFRIEND_Sit", "NPC_KHANH_Sit", "NPC_KHANH_Sit" }));
            foreach (IdleGesture gesture in set.IdleGestures)
            {
                Assert.That(gesture.Steps, Is.Not.Empty);
                foreach (IdleGestureStep step in gesture.Steps)
                {
                    Assert.That(step.Sprite, Is.Not.Null, gesture.Base.name);
                    if (gesture.Base.name == "NPC_GAMER_KID_Stand")
                        Assert.That(step.Sprite.name, Is.EqualTo("NPC_GAMER_KID_Stand_Focus"));
                    else
                        Assert.That(step.Sprite.name, Does.StartWith(gesture.Base.name + "_Idle_"), "frames belong to the gesture's pose");
                    Assert.That(step.Seconds, Is.GreaterThan(0f));
                }
            }

            Assert.That(set.IdleMinPause, Is.EqualTo(4f));
            Assert.That(set.IdleMaxPause, Is.EqualTo(7f));
        }

        private IdleGesturePlayer Player(IdleGesture gesture) => new IdleGesturePlayer(_renderer, new[] { gesture }, 4f, 7f, 0f);

        private static Sprite Make(string name)
        {
            var texture = new Texture2D(2, 2);
            Sprite sprite = Sprite.Create(texture, new Rect(0, 0, 2, 2), Vector2.zero);
            sprite.name = name;
            return sprite;
        }
    }
}
