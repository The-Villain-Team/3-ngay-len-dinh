using System;
using System.Collections.Generic;
using System.Linq;
using CongQuaExpress.Core;
using CongQuaExpress.Systems;
using NUnit.Framework;

namespace CongQuaExpress.Tests.EditMode
{
    /// <summary>
    /// Day 2 plan (user 2026-12-13, Documentation/Design/DAY2_PLAN.md): Anh Hưng's "+1 ga" (a station hold on day 2, day 3 from
    /// Tân Cảng) and the day 2 opening system window by yesterday's Merit.
    /// </summary>
    public sealed class Day2PlanTests
    {
        // ---------- Station hold (TrainJourney) ----------

        [Test]
        public void Hold_TakesOneStationOffTheNextCharge_ThenTheTrainMovesAgain()
        {
            var journey = new TrainJourney();
            var held = new List<int>();
            journey.StationHeld += held.Add;
            journey.AdvanceTo(2, "test");
            journey.GrantHold();

            Assert.That(journey.Spend(1, "talk"), Is.EqualTo(JourneySpendResult.Held));
            Assert.That(journey.CurrentStationIndex, Is.EqualTo(2), "the train waits for a signal");
            Assert.That(held, Is.EqualTo(new[] { 2 }));
            Assert.That(journey.HeldStations, Is.EqualTo(0));

            Assert.That(journey.Spend(1, "talk again"), Is.EqualTo(JourneySpendResult.Advanced));
            Assert.That(journey.CurrentStationIndex, Is.EqualTo(3));
        }

        [Test]
        public void Hold_OnATwoStationCharge_MovesOnlyOne()
        {
            var journey = new TrainJourney();
            journey.GrantHold();
            Assert.That(journey.Spend(2, "big choice"), Is.EqualTo(JourneySpendResult.Advanced));
            Assert.That(journey.CurrentStationIndex, Is.EqualTo(1));
        }

        [Test]
        public void Hold_KeepsTheOnceKey_SoTheSameChargeIsNotTakenLater()
        {
            var journey = new TrainJourney();
            journey.GrantHold();
            journey.Spend(1, "refusal", "EV_X");
            Assert.That(journey.Spend(1, "refusal", "EV_X"), Is.EqualTo(JourneySpendResult.AlreadySpent));
            Assert.That(journey.CurrentStationIndex, Is.EqualTo(0));
        }

        [Test]
        public void Hold_StopsTheSeatedClockMove_ButNotScriptedMoves()
        {
            var journey = new TrainJourney();
            journey.GrantHold();
            Assert.That(journey.AdvanceTo(1, "dev panel"), Is.True, "scripted moves are never held");
            Assert.That(journey.HeldStations, Is.EqualTo(1));

            Assert.That(journey.AdvanceTo(2, "seated clock", holdable: true), Is.False);
            Assert.That(journey.CurrentStationIndex, Is.EqualTo(1));
            Assert.That(journey.HeldStations, Is.EqualTo(0));
            Assert.That(journey.AdvanceTo(2, "seated clock", holdable: true), Is.True);
        }

        // ---------- Anh Hưng's reward ----------

        [Test]
        public void ClockFixedOnDayTwo_GrantsOneHold_OnlyOnce_AndNotOnOtherDays()
        {
            var story = new StoryState();
            var journey = new TrainJourney();
            int day = 2;
            using (var reward = new ClockStationReward(story, journey, () => day))
            {
                story.Set(StoryFlags.HungClockFixed, true);
                Assert.That(reward.HoldGranted, Is.True);
                Assert.That(journey.HeldStations, Is.EqualTo(1));
                story.Set(StoryFlags.HungClockFixed, false);
                story.Set(StoryFlags.HungClockFixed, true);
                Assert.That(journey.HeldStations, Is.EqualTo(1), "once");
            }

            var dayThree = new TrainJourney();
            day = 3;
            var story3 = new StoryState();
            using (new ClockStationReward(story3, dayThree, () => day))
            {
                story3.Set(StoryFlags.HungClockFixed, true);
                Assert.That(dayThree.HeldStations, Is.EqualTo(0), "day 3 gets its station at the start instead");
            }
        }

        [Test]
        public void DayThree_StartsAtTanCang_AfterTheClock_TenStations()
        {
            Assert.That(ClockStationReward.BonusStationOn(3, true), Is.True);
            Assert.That(ClockStationReward.BonusStationOn(3, false), Is.False);
            Assert.That(ClockStationReward.BonusStationOn(2, true), Is.False);

            IReadOnlyList<string> stations = TrainJourney.StationsFor(true);
            Assert.That(stations.Count, Is.EqualTo(10));
            Assert.That(stations[0], Is.EqualTo("Tân Cảng"));
            Assert.That(stations[1], Is.EqualTo("Thảo Điền"));
            Assert.That(stations.Last(), Is.EqualTo("Bến xe Suối Tiên"));
            Assert.That(TrainJourney.StationsFor(false), Is.EqualTo(TrainJourney.Day1Stations));
            Assert.That(new TrainJourney(stations).FinalStationIndex, Is.EqualTo(9));

            Assert.That(DayRules.Subtitle(3, true), Does.Contain("Tân Cảng → Suối Tiên"));
            Assert.That(DayRules.Subtitle(3, false), Does.Contain("Thảo Điền → Suối Tiên"));
            Assert.That(DayRules.Subtitle(3), Is.EqualTo(DayRules.Subtitle(3, false)));
        }

        // ---------- Day 2 opening window ----------

        [TestCase(9, "Chúc mừng Ký chủ đã tìm được người yêu")]
        [TestCase(7, "Chúc mừng Ký chủ đã tìm được người yêu")]
        [TestCase(6, "Chia buồn vì cô gái tối qua")]
        [TestCase(1, "Chia buồn vì cô gái tối qua")]
        [TestCase(0, "Cảnh báo! Cảnh báo!")]
        [TestCase(-3, "Cảnh báo! Cảnh báo!")]
        public void Greeting_PicksTheLineByYesterdaysMerit(int merit, string expected)
        {
            IReadOnlyList<OpeningSystemStep> steps = DayGreeting.Script(2, merit);
            Assert.That(steps.First().Kind, Is.EqualTo(OpeningSystemStepKind.QuickChime));
            Assert.That(steps.Last().Kind, Is.EqualTo(OpeningSystemStepKind.CloseWindow));
            Assert.That(steps.First(s => s.Kind == OpeningSystemStepKind.Window).Text, Does.Contain(expected));
        }

        [TestCase(8, "Chúc mừng Ký chủ đạt điểm cao")]
        [TestCase(7, "Hôm nay là ngày cuối")]
        [TestCase(4, "Điểm thi không như ý nhỉ")]
        [TestCase(0, "Cảnh báo! Cảnh báo!")]
        public void DayThreeGreeting_PicksTheLineByDayTwosMerit(int merit, string expected)
        {
            IReadOnlyList<OpeningSystemStep> steps = DayGreeting.Script(3, merit);
            Assert.That(steps, Is.Not.Null, "DL-623: day 3 opens with the system too");
            Assert.That(string.Join("\n", steps.Where(s => s.Kind == OpeningSystemStepKind.Window).Select(s => s.Text)), Does.Contain(expected));
        }

        [Test]
        public void CarryOver_KeepsYesterdaysMerit_ApartFromTheTotals()
        {
            DayCarryOver.Store(3, new string[0], 12, 2, 4);
            DayCarryOver.Snapshot snapshot = DayCarryOver.Take();
            Assert.That(snapshot.YesterdayMerit, Is.EqualTo(4), "day 2 alone, not days 1 + 2");
            DayCarryOver.Store(2, new string[0], 6, 1);
            Assert.That(DayCarryOver.Take().YesterdayMerit, Is.EqualTo(5), "without it: the totals' difference (day 2 after day 1)");
            DayCarryOver.Clear();
        }

        [Test]
        public void Greeting_Warning_HasTheSecondWindow()
        {
            string[] windows = DayGreeting.Script(2, -1).Where(s => s.Kind == OpeningSystemStepKind.Window).Select(s => s.Text).ToArray();
            Assert.That(windows.Length, Is.EqualTo(2));
            Assert.That(windows[1], Does.Contain("không phải hệ thống phản diện"));
        }

        [Test]
        public void Greeting_OnlyOnDayTwo_AfterADayChange_InFreePlay()
        {
            Assert.That(DayGreeting.Script(1, 5), Is.Null);
            Assert.That(DayGreeting.Script(4, 5), Is.Null);

            var gameState = new GameState(new InputLock());
            var view = new FakeView();
            bool free = false;
            using (var fresh = new DayGreeting(2, false, 5, gameState, view, () => true))
            {
                fresh.Tick();
                Assert.That(fresh.HasPlayed, Is.False, "a fresh run (dev / test) has no yesterday");
            }

            using (var greeting = new DayGreeting(2, true, 5, gameState, view, () => free))
            {
                greeting.Tick();
                Assert.That(greeting.HasPlayed, Is.False, "waits for free play");
                free = true;
                greeting.Tick();
                Assert.That(greeting.HasPlayed, Is.True);
                Assert.That(view.Played, Is.EqualTo(1));
                view.Finish();
                greeting.Tick();
                Assert.That(view.Played, Is.EqualTo(1), "once");
            }
        }

        private sealed class FakeView : IOpeningSystemView
        {
            private Action<bool> _finished;

            public int Played { get; private set; }

            public void Play(IReadOnlyList<OpeningSystemStep> steps, Action<bool> finished)
            {
                Played++;
                _finished = finished;
            }

            public void Stop() => _finished = null;

            public void Finish() => _finished?.Invoke(false);
        }
    }
}
