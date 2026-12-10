using System;
using CongQuaExpress.Core;
using CongQuaExpress.Systems;
using NUnit.Framework;

namespace CongQuaExpress.Tests.EditMode
{
    /// <summary>Day End (DL-534): the final station opens the summary after free play and the delay; closing it finishes the day once.</summary>
    public sealed class DayEndFlowTests
    {
        private TrainJourney _journey;
        private GameState _gameState;
        private DayEndFlow _flow;
        private Action _closeSummary;
        private int _shown;
        private int _finished;
        private bool _summaryOpens;

        [SetUp]
        public void SetUp()
        {
            _journey = new TrainJourney();
            _gameState = new GameState(new InputLock());
            _summaryOpens = true;
            _shown = 0;
            _finished = 0;
            _closeSummary = null;
            _flow = new DayEndFlow(_journey, _gameState, closed =>
            {
                if (!_summaryOpens)
                {
                    return false;
                }

                _shown++;
                _closeSummary = closed;
                return true;
            }, () => _finished++);
        }

        [TearDown]
        public void TearDown() => _flow.Dispose();

        private void ReachFinalStation() => _journey.AdvanceTo(_journey.FinalStationIndex, "test");

        [Test]
        public void TheRouteHasNineStations_EndingAtSuoiTien()
        {
            Assert.That(TrainJourney.Day1Stations.Count, Is.EqualTo(9));
            Assert.That(_journey.CurrentStationName, Is.EqualTo("Thảo Điền"));
            Assert.That(_journey.GetStationName(_journey.FinalStationIndex), Is.EqualTo("Bến xe Suối Tiên"));
        }

        [Test]
        public void BeforeTheFinalStation_NothingHappens()
        {
            _journey.AdvanceTo(_journey.FinalStationIndex - 1, "test");
            _flow.Tick(10f);
            Assert.That(_flow.State, Is.EqualTo(DayEndState.Travelling));
            Assert.That(_shown, Is.Zero);
        }

        [Test]
        public void AtTheFinalStation_TheSummaryOpensAfterTheDelay_ThenTheDayFinishesOnce()
        {
            ReachFinalStation();
            Assert.That(_flow.State, Is.EqualTo(DayEndState.Pending));
            _flow.Tick(DayEndFlow.DelaySeconds * 0.5f);
            Assert.That(_shown, Is.Zero, "waits the delay");
            _flow.Tick(DayEndFlow.DelaySeconds);
            Assert.That(_shown, Is.EqualTo(1));
            Assert.That(_flow.State, Is.EqualTo(DayEndState.Summary));
            Assert.That(_finished, Is.Zero, "the day goes on until the summary is closed");

            _closeSummary();
            _closeSummary();
            Assert.That(_finished, Is.EqualTo(1));
            Assert.That(_flow.State, Is.EqualTo(DayEndState.Finished));
            _flow.Tick(10f);
            Assert.That(_shown, Is.EqualTo(1), "once per day");
        }

        [Test]
        public void ADialogueAtTheFinalStation_IsNotCut_TheDelayCountsFreePlayOnly()
        {
            object owner = new object();
            GameModeHandle dialogue = _gameState.EnterMode(GameMode.Dialogue, owner);
            ReachFinalStation();
            _flow.Tick(10f);
            Assert.That(_shown, Is.Zero, "waits for the talk to end");

            _gameState.ExitMode(dialogue);
            _flow.Tick(DayEndFlow.DelaySeconds * 0.5f);
            Assert.That(_shown, Is.Zero);
            _flow.Tick(DayEndFlow.DelaySeconds * 0.6f);
            Assert.That(_shown, Is.EqualTo(1));
        }

        [Test]
        public void ASummaryThatCannotOpen_IsTriedAgain()
        {
            _summaryOpens = false;
            ReachFinalStation();
            _flow.Tick(10f);
            Assert.That(_flow.State, Is.EqualTo(DayEndState.Pending));
            _summaryOpens = true;
            _flow.Tick(0.1f);
            Assert.That(_shown, Is.EqualTo(1));
        }
    }
}
