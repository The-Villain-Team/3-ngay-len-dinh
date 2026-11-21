using System.Collections.Generic;
using System.Text.RegularExpressions;
using CongQuaExpress.Systems;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace CongQuaExpress.Tests.EditMode
{
    /// <summary>
    /// Station time (DL-488): the counter, advancing by one or more stations, one arrival per station in order, once-keys against double
    /// charges, invalid costs, the final station, scripted moves (opening departure) and charges made from an arrival handler.
    /// </summary>
    public sealed class TrainJourneyTests
    {
        private TrainJourney _journey;
        private List<int> _arrivals;

        [SetUp]
        public void SetUp()
        {
            _journey = new TrainJourney();
            _arrivals = new List<int>();
            _journey.StationArrived += _arrivals.Add;
        }

        [Test]
        public void StartsAtBenThanh_WithTheFourteenGddStations()
        {
            Assert.That(_journey.CurrentStationIndex, Is.Zero);
            Assert.That(_journey.CurrentStationName, Is.EqualTo("Bến Thành"));
            Assert.That(TrainJourney.Day1Stations.Count, Is.EqualTo(14));
            Assert.That(_journey.GetStationName(6), Is.EqualTo("An Phú"));
            Assert.That(_journey.GetStationName(_journey.FinalStationIndex), Is.EqualTo("Bến xe Suối Tiên"));
            Assert.That(_journey.StationsSpent, Is.Zero);
        }

        [Test]
        public void SpendOne_AdvancesOneStation_AndReportsItOnce()
        {
            Assert.That(_journey.Spend(1, "test"), Is.EqualTo(JourneySpendResult.Advanced));

            Assert.That(_journey.CurrentStationIndex, Is.EqualTo(1));
            Assert.That(_arrivals, Is.EqualTo(new[] { 1 }));
            Assert.That(_journey.StationsSpent, Is.EqualTo(1));
        }

        [Test]
        public void SpendSeveral_ReportsEveryStationInOrder()
        {
            _journey.Spend(1, "first");
            _journey.Spend(3, "three at once");

            Assert.That(_journey.CurrentStationIndex, Is.EqualTo(4));
            Assert.That(_arrivals, Is.EqualTo(new[] { 1, 2, 3, 4 }), "no station is skipped, so station-triggered events never miss theirs");
            Assert.That(_journey.StationsSpent, Is.EqualTo(4));
        }

        [Test]
        public void OnceKey_TheSameActionIsChargedOnlyOnce()
        {
            Assert.That(_journey.Spend(1, "a", "KEY"), Is.EqualTo(JourneySpendResult.Advanced));
            Assert.That(_journey.Spend(1, "a again", "KEY"), Is.EqualTo(JourneySpendResult.AlreadySpent));
            Assert.That(_journey.Spend(1, "b", "OTHER"), Is.EqualTo(JourneySpendResult.Advanced));

            Assert.That(_journey.CurrentStationIndex, Is.EqualTo(2));
            Assert.That(_journey.HasSpent("KEY"), Is.True);
        }

        [Test]
        public void InvalidCost_ChangesNothing()
        {
            LogAssert.Expect(LogType.Warning, new Regex("invalid cost"));
            LogAssert.Expect(LogType.Warning, new Regex("invalid cost"));

            Assert.That(_journey.Spend(0, "zero"), Is.EqualTo(JourneySpendResult.InvalidCost));
            Assert.That(_journey.Spend(-2, "negative"), Is.EqualTo(JourneySpendResult.InvalidCost));
            Assert.That(_journey.CurrentStationIndex, Is.Zero);
            Assert.That(_arrivals, Is.Empty);
        }

        [Test]
        public void NeverPassesTheFinalStation()
        {
            _journey.Spend(20, "far too much");

            Assert.That(_journey.CurrentStationIndex, Is.EqualTo(13));
            Assert.That(_journey.IsAtFinalStation, Is.True);
            Assert.That(_arrivals.Count, Is.EqualTo(13));
            Assert.That(_journey.Spend(1, "after the end"), Is.EqualTo(JourneySpendResult.AtFinalStation));
            Assert.That(_arrivals.Count, Is.EqualTo(13));
        }

        [Test]
        public void ScriptedMove_NeverBackwards_AndNotCountedAsSpentTime()
        {
            Assert.That(_journey.AdvanceTo(1, "departure"), Is.True);
            Assert.That(_journey.AdvanceTo(1, "stub fired again"), Is.False);
            Assert.That(_journey.AdvanceTo(0, "backwards"), Is.False);

            Assert.That(_journey.CurrentStationIndex, Is.EqualTo(1));
            Assert.That(_arrivals, Is.EqualTo(new[] { 1 }));
            Assert.That(_journey.StationsSpent, Is.Zero);
        }

        [Test]
        public void ChargeFromAnArrivalHandler_IsQueued_NotRecursive()
        {
            var order = new List<string>();
            _journey.StationArrived += index =>
            {
                order.Add("arrived " + index);
                if (index == 1)
                {
                    _journey.Spend(1, "charged inside the arrival", "INNER");
                    order.Add("after inner charge");
                }
            };

            _journey.Spend(1, "outer");

            Assert.That(order, Is.EqualTo(new[] { "arrived 1", "after inner charge", "arrived 2" }));
            Assert.That(_arrivals, Is.EqualTo(new[] { 1, 2 }));
            Assert.That(_journey.StationsSpent, Is.EqualTo(2));
        }

        [TestCase("1", 1, null)]
        [TestCase(" 2 ", 2, null)]
        [TestCase("1:D1_KHANH_ASK_OCCASION", 1, "D1_KHANH_ASK_OCCASION")]
        [TestCase("3:", 3, null)]
        public void ParseCost_Valid(string argument, int stations, string key)
        {
            Assert.That(TrainJourney.TryParseCost(argument, out int parsed, out string onceKey), Is.True);
            Assert.That(parsed, Is.EqualTo(stations));
            Assert.That(onceKey, Is.EqualTo(key));
        }

        [TestCase(null)]
        [TestCase("")]
        [TestCase("0")]
        [TestCase("abc")]
        [TestCase(":KEY")]
        public void ParseCost_Invalid(string argument)
        {
            Assert.That(TrainJourney.TryParseCost(argument, out _, out _), Is.False);
        }

        [Test]
        public void SpendCommand_ChargesOncePerKey_AndRejectsBadArguments()
        {
            Assert.That(_journey.SpendCommand("1:K"), Is.EqualTo(JourneySpendResult.Advanced));
            Assert.That(_journey.SpendCommand("1:K"), Is.EqualTo(JourneySpendResult.AlreadySpent));
            LogAssert.Expect(LogType.Error, new Regex("SPEND_STATIONS"));
            Assert.That(_journey.SpendCommand("x"), Is.EqualTo(JourneySpendResult.InvalidCost));
            Assert.That(_journey.CurrentStationIndex, Is.EqualTo(1));
        }
    }
}
