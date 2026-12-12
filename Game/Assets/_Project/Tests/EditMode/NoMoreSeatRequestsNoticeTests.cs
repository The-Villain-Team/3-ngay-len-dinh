using System;
using System.Collections.Generic;
using CongQuaExpress.Core;
using CongQuaExpress.Systems;
using NUnit.Framework;

namespace CongQuaExpress.Tests.EditMode
{
    /// <summary>
    /// User 2026-12-13: once today's last seat request is over and the player sits in free play, the system window (fast) says that
    /// nobody will ask for the seat any more. Once per day.
    /// </summary>
    public sealed class NoMoreSeatRequestsNoticeTests
    {
        private EventDirector _director;
        private GameState _gameState;
        private FakeView _view;
        private NoMoreSeatRequestsNotice _notice;
        private int _day;
        private bool _seated;
        private bool _free;

        [SetUp]
        public void SetUp()
        {
            _director = new EventDirector();
            _gameState = new GameState(new InputLock());
            _view = new FakeView();
            _day = 1;
            _seated = true;
            _free = true;
            foreach (string id in new[] { EventIds.WorkerSeatRequest, EventIds.LanSeatRequest })
            {
                _director.Register(new EventDefinition(id, () => { }));
            }

            _notice = new NoMoreSeatRequestsNotice(_director, _gameState, _view, () => _day, () => _seated, () => _free);
        }

        [TearDown]
        public void TearDown()
        {
            _notice.Dispose();
            _director.Dispose();
        }

        [Test]
        public void Script_PlaysFast_WithTheUsersMessage()
        {
            IReadOnlyList<OpeningSystemStep> steps = NoMoreSeatRequestsNotice.Script();
            Assert.That(steps[0].Kind, Is.EqualTo(OpeningSystemStepKind.FastChime));
            Assert.That(steps[1].Kind, Is.EqualTo(OpeningSystemStepKind.Window));
            Assert.That(steps[1].Text, Does.Contain("không còn ai đến xin ghế nữa"));
            Assert.That(steps[1].Text, Does.Contain("tích thêm Công đức"));
        }

        [Test]
        public void NothingBeforeTheLastSeatRequestIsOver()
        {
            Tick(5f);
            Assert.That(_view.Played, Is.False);
            Assert.That(_notice.HasPlayed, Is.False);
        }

        [Test]
        public void AfterTheLastRequest_SeatedInFreePlay_ShowsOnce()
        {
            RunToDone(EventIds.WorkerSeatRequest);
            _notice.Tick(NoMoreSeatRequestsNotice.DelaySeconds * 0.5f);
            Assert.That(_view.Played, Is.False, "a short moment seated first");
            _notice.Tick(NoMoreSeatRequestsNotice.DelaySeconds);
            Assert.That(_view.Played, Is.True);
            Assert.That(_notice.IsPlaying, Is.True);
            Assert.That(_gameState.CurrentMode, Is.EqualTo(GameMode.Cutscene));

            _view.Finish();
            Assert.That(_gameState.CurrentMode, Is.EqualTo(GameMode.Gameplay));
            _view.Played = false;
            Tick(5f);
            Assert.That(_view.Played, Is.False, "once per day");
        }

        [Test]
        public void WaitsWhileStandingOrBusy()
        {
            RunToDone(EventIds.WorkerSeatRequest);
            _seated = false;
            Tick(5f);
            Assert.That(_view.Played, Is.False, "standing");
            _seated = true;
            _free = false;
            Tick(5f);
            Assert.That(_view.Played, Is.False, "a dialogue or another window");
            _free = true;
            Tick(5f);
            Assert.That(_view.Played, Is.True);
        }

        [Test]
        public void UsesTheDaysOwnLastRequest()
        {
            _day = 2;
            RunToDone(EventIds.WorkerSeatRequest);
            Tick(5f);
            Assert.That(_view.Played, Is.False, "day 2 ends with Cô Lan, not the worker");
            RunToDone(EventIds.LanSeatRequest);
            Tick(5f);
            Assert.That(_view.Played, Is.True);
        }

        [Test]
        public void NoNoticeOnADayWithoutSeatRequests()
        {
            _day = 4;
            Tick(5f);
            Assert.That(_notice.RequestsOver, Is.False);
            Assert.That(_view.Played, Is.False);
        }

        private void Tick(float seconds)
        {
            for (float t = 0f; t < seconds; t += 0.25f)
            {
                _notice.Tick(0.25f);
            }
        }

        private void RunToDone(string eventId)
        {
            Assert.That(_director.Trigger(eventId), Is.True);
            _director.Tick();
            Assert.That(_director.Complete(eventId, "test"), Is.True);
        }

        private sealed class FakeView : IOpeningSystemView
        {
            private Action<bool> _finished;

            public bool Played { get; set; }

            public void Play(IReadOnlyList<OpeningSystemStep> steps, Action<bool> finished)
            {
                Played = true;
                _finished = finished;
            }

            public void Stop() => _finished = null;

            public void Finish()
            {
                Action<bool> finished = _finished;
                _finished = null;
                finished?.Invoke(false);
            }
        }
    }
}
