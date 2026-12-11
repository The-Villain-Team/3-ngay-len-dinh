using CongQuaExpress.Systems;
using NUnit.Framework;

namespace CongQuaExpress.Tests.EditMode
{
    /// <summary>DL-571: about 10 s seated in free play = next station; standing pauses the count; any new station restarts it.</summary>
    public sealed class SeatedStationClockTests
    {
        private TrainJourney _journey;
        private SeatedStationClock _clock;
        private bool _counts;
        private float _seconds;

        [SetUp]
        public void SetUp()
        {
            _journey = new TrainJourney();
            _counts = true;
            _seconds = 10f;
            _clock = new SeatedStationClock(_journey, () => _counts, () => _seconds);
        }

        [TearDown]
        public void TearDown() => _clock.Dispose();

        private void Run(float seconds, float step = 0.5f)
        {
            for (float t = 0f; t < seconds - 0.0001f; t += step)
            {
                _clock.Tick(step);
            }
        }

        [Test]
        public void TenSecondsSeated_NextStation_AndAgainAfterTenMore()
        {
            Run(9.5f);
            Assert.That(_journey.CurrentStationIndex, Is.EqualTo(0));
            Run(0.5f);
            Assert.That(_journey.CurrentStationIndex, Is.EqualTo(1));
            Assert.That(_clock.Elapsed, Is.Zero);
            Run(10f);
            Assert.That(_journey.CurrentStationIndex, Is.EqualTo(2));
        }

        [Test]
        public void StandingPausesTheCount_SittingAgainGoesOn()
        {
            Run(6f);
            _counts = false; // standing (or a dialogue)
            Run(30f);
            Assert.That(_journey.CurrentStationIndex, Is.EqualTo(0));
            Assert.That(_clock.Elapsed, Is.EqualTo(6f).Within(0.001f));
            _counts = true;
            Run(4f);
            Assert.That(_journey.CurrentStationIndex, Is.EqualTo(1));
        }

        [Test]
        public void AnyNewStation_RestartsTheCount()
        {
            Run(8f);
            _journey.Spend(1, "a choice that costs time");
            Assert.That(_clock.Elapsed, Is.Zero);
            Run(9.5f);
            Assert.That(_journey.CurrentStationIndex, Is.EqualTo(1));
        }

        [Test]
        public void StopsAtTheFinalStation()
        {
            _journey.AdvanceTo(_journey.FinalStationIndex, "test");
            Run(60f);
            Assert.That(_journey.CurrentStationIndex, Is.EqualTo(_journey.FinalStationIndex));
            Assert.That(_clock.Elapsed, Is.Zero);
        }

        [Test]
        public void ZeroSeconds_SwitchesItOff()
        {
            _seconds = 0f;
            Run(60f);
            Assert.That(_journey.CurrentStationIndex, Is.EqualTo(0));
        }

        [Test]
        public void ScriptedMoves_AreNotCountedAsSpentStations()
        {
            Run(10f);
            Assert.That(_journey.CurrentStationIndex, Is.EqualTo(1));
            Assert.That(_journey.StationsSpent, Is.Zero, "not a player charge");
        }
    }
}
