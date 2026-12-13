using CongQuaExpress.Core;
using CongQuaExpress.NPC;
using CongQuaExpress.Systems;
using NUnit.Framework;
using UnityEngine;

namespace CongQuaExpress.Tests.EditMode
{
    /// <summary>Thiên Ân walks back and forth near Thiên Bảo on day 3 and stands still outside Gameplay (user 2026-12-05).</summary>
    public sealed class Day3AnWanderTests
    {
        private NpcMover _mover;
        private GameState _gameState;
        private bool _active;
        private Day3AnWander _wander;

        [SetUp]
        public void SetUp()
        {
            _mover = new NpcMover(() => 2f);
            _mover.Register(Day3AnWander.An, new Vector2(30f, 0f), true);
            _gameState = new GameState(new InputLock());
            _active = true;
            _wander = new Day3AnWander(_mover, _gameState, () => _active, 24f, 50f, 1f);
        }

        [Test]
        public void WalksToTheFartherEnd_WaitsThere_ThenWalksBack()
        {
            _wander.Tick(0.1f);
            Assert.That(_wander.IsWalking, Is.True);
            RunMover();
            Assert.That(X(), Is.EqualTo(50f).Within(0.01f));

            _wander.Tick(0.1f); // arrived: the pause starts
            _wander.Tick(0.5f);
            Assert.That(_mover.IsMoving(Day3AnWander.An), Is.False, "he waits a moment at the end");
            _wander.Tick(0.6f);
            _wander.Tick(0.1f);
            Assert.That(_wander.IsWalking, Is.True);
            RunMover();
            Assert.That(X(), Is.EqualTo(24f).Within(0.01f));
        }

        [Test]
        public void StopsDuringADialogue_AndWalksOnAfterIt()
        {
            _wander.Tick(0.1f);
            _mover.Tick(1f);
            float stoppedAt = X();
            GameModeHandle dialogue = _gameState.EnterMode(GameMode.Dialogue, this);
            _wander.Tick(0.1f);
            _mover.Tick(1f);
            Assert.That(X(), Is.EqualTo(stoppedAt).Within(0.001f), "he stands still to talk");

            dialogue.Dispose();
            _wander.Tick(0.1f);
            Assert.That(_wander.IsWalking, Is.True);
        }

        [Test]
        public void DefaultRange_IsInCar3_AwayFromThePickpockets_AndHeIsMovedThereFirst()
        {
            Assert.That(Day3AnWander.DefaultMinX, Is.GreaterThan(80f), "car 3 starts at about x 80 (DL-620)");
            Assert.That(Day3AnWander.DefaultMaxX, Is.LessThan(117f));
            var mover = new NpcMover(() => 2f);
            mover.Register(Day3AnWander.An, new Vector2(46.3f, 0f), true); // where the scene puts him, near Thiên Bảo (x 43)
            var wander = new Day3AnWander(mover, _gameState, () => true);
            wander.Tick(0.1f);
            Assert.That(mover.TryGetPosition(Day3AnWander.An, out Vector2 at), Is.True);
            Assert.That(at.x, Is.EqualTo(Day3AnWander.DefaultMaxX).Within(0.01f), "placed in car 3 at once, not walked through car 2");
        }

        [Test]
        public void DoesNothingOnOtherDays()
        {
            _active = false;
            _wander.Tick(0.1f);
            Assert.That(_mover.IsMoving(Day3AnWander.An), Is.False);
        }

        private float X() => _mover.TryGetPosition(Day3AnWander.An, out Vector2 position) ? position.x : float.NaN;

        private void RunMover()
        {
            for (int i = 0; i < 400 && _mover.IsMoving(Day3AnWander.An); i++)
            {
                _mover.Tick(0.1f);
            }
        }
    }
}
