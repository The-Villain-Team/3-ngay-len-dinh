using System;
using System.Collections.Generic;
using CongQuaExpress.Core;
using CongQuaExpress.Systems;
using CongQuaExpress.Train;
using NUnit.Framework;
using UnityEngine;

namespace CongQuaExpress.Tests.EditMode
{
    /// <summary>
    /// DL-569: after the day's last seat request, new passengers fill every free seat at the next station (not at the final one);
    /// and "Bỏ qua ngày" (<see cref="DayEndFlow.SkipToEnd"/>) ends the day like the final station.
    /// </summary>
    public sealed class LateBoardingTests
    {
        private static readonly SeatId PlayerSeat = new SeatId("T1-04");
        private static readonly SeatId TakenSeat = new SeatId("T1-05");
        private static readonly SeatId FreeCar2 = new SeatId("T2-04");
        private static readonly SeatId FreeCar4 = new SeatId("T4-03");

        private EventDirector _director;
        private TrainJourney _journey;
        private SeatRegistry _seats;
        private LateBoardingFlow _flow;
        private int _day;
        private List<KeyValuePair<SeatId, SeatOccupant>> _boarded;

        [SetUp]
        public void SetUp()
        {
            _director = new EventDirector();
            _journey = new TrainJourney();
            _seats = new SeatRegistry(new[]
            {
                new KeyValuePair<SeatId, Vector2>(PlayerSeat, new Vector2(12.55f, 0.6f)),
                new KeyValuePair<SeatId, Vector2>(TakenSeat, new Vector2(13.55f, 0.6f)),
                new KeyValuePair<SeatId, Vector2>(FreeCar2, new Vector2(52.55f, 0.6f)),
                new KeyValuePair<SeatId, Vector2>(FreeCar4, new Vector2(131.55f, 0.6f)),
            });
            _seats.PlaceInitial(PlayerSeat, SeatOccupant.Player, false);
            _seats.PlaceInitial(TakenSeat, SeatOccupant.ForNpc(new NpcId("BG_T1_05")), false);
            _day = 2;
            _boarded = null;
            _flow = new LateBoardingFlow(_director, _journey, _seats, () => _day);
            _flow.Boarded += filled => _boarded = new List<KeyValuePair<SeatId, SeatOccupant>>(filled);
            foreach (string id in new[] { EventIds.HanhSeatRequest, EventIds.LanSeatRequest, EventIds.WorkerSeatRequest })
            {
                _director.Register(new EventDefinition(id, () => { }));
            }
        }

        [TearDown]
        public void TearDown()
        {
            _flow.Dispose();
            _director.Dispose();
        }

        private void RunToDone(string eventId)
        {
            Assert.That(_director.Trigger(eventId), Is.True);
            _director.Tick();
            Assert.That(_director.Complete(eventId, "test"), Is.True);
            Assert.That(_director.GetState(eventId), Is.EqualTo(EventRunState.Done));
        }

        [Test]
        public void LastSeatRequestOfEachDay()
        {
            Assert.That(LateBoardingFlow.LastSeatRequestEvent(1), Is.EqualTo(EventIds.WorkerSeatRequest));
            Assert.That(LateBoardingFlow.LastSeatRequestEvent(2), Is.EqualTo(EventIds.LanSeatRequest));
            Assert.That(LateBoardingFlow.LastSeatRequestEvent(3), Is.EqualTo(EventIds.GiaHuySeatRequest)); // DL-623
            Assert.That(LateBoardingFlow.LastSeatRequestEvent(4), Is.Null);
        }

        [Test]
        public void AnEarlierRequest_DoesNotArm()
        {
            RunToDone(EventIds.HanhSeatRequest);
            _journey.Spend(1, "test");
            Assert.That(_flow.IsArmed, Is.False);
            Assert.That(_seats.GetState(FreeCar2), Is.EqualTo(SeatState.Free));
        }

        [Test]
        public void AnotherDaysLastRequest_DoesNotArm()
        {
            RunToDone(EventIds.WorkerSeatRequest); // day 1's last request, but today is day 2
            Assert.That(_flow.IsArmed, Is.False);
        }

        [Test]
        public void AfterTheLastRequest_TheNextStationFillsEveryFreeSeat()
        {
            RunToDone(EventIds.LanSeatRequest);
            Assert.That(_flow.IsArmed, Is.True);
            Assert.That(_seats.GetState(FreeCar2), Is.EqualTo(SeatState.Free), "nobody boards before the next station");

            _journey.Spend(1, "test");

            Assert.That(_flow.HasBoarded, Is.True);
            Assert.That(_seats.GetOccupant(FreeCar2), Is.EqualTo(SeatOccupant.ForNpc(new NpcId("NPC_LATE_T2-04"))));
            Assert.That(_seats.GetOccupant(FreeCar4), Is.EqualTo(SeatOccupant.ForNpc(new NpcId("NPC_LATE_T4-03"))));
            Assert.That(_seats.GetOccupant(PlayerSeat), Is.EqualTo(SeatOccupant.Player), "an occupied seat is left alone");
            Assert.That(_boarded, Has.Count.EqualTo(2));
        }

        [Test]
        public void BoardsOnlyOnce()
        {
            RunToDone(EventIds.LanSeatRequest);
            _journey.Spend(1, "test");
            _seats.Release(FreeCar2, SeatOccupant.ForNpc(new NpcId("NPC_LATE_T2-04")));
            _boarded = null;
            _journey.Spend(1, "test");
            Assert.That(_boarded, Is.Null);
            Assert.That(_seats.GetState(FreeCar2), Is.EqualTo(SeatState.Free));
        }

        [Test]
        public void AtTheFinalStation_NobodyBoards()
        {
            _journey.AdvanceTo(_journey.FinalStationIndex - 1, "test"); // the last request ends one station before the end
            RunToDone(EventIds.LanSeatRequest);
            _journey.Spend(1, "test");
            Assert.That(_journey.IsAtFinalStation, Is.True);
            Assert.That(_flow.HasBoarded, Is.False);
            Assert.That(_seats.GetState(FreeCar2), Is.EqualTo(SeatState.Free));
        }

        [Test]
        public void SkipToEnd_OpensTheSummaryInFreePlay_AndOnlyOnce()
        {
            var gameState = new GameState(new InputLock());
            int shown = 0;
            int finished = 0;
            Action close = null;
            var dayEnd = new DayEndFlow(_journey, gameState, closed =>
            {
                shown++;
                close = closed;
                return true;
            }, () => finished++);
            try
            {
                Assert.That(dayEnd.SkipToEnd(), Is.True);
                Assert.That(dayEnd.SkipToEnd(), Is.False);
                dayEnd.Tick(0f);
                Assert.That(dayEnd.State, Is.EqualTo(DayEndState.Summary));
                Assert.That(shown, Is.EqualTo(1));
                close();
                Assert.That(finished, Is.EqualTo(1));
            }
            finally
            {
                dayEnd.Dispose();
            }
        }
    }
}
