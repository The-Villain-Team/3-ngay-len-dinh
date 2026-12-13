using System;
using System.Collections.Generic;
using CongQuaExpress.Core;
using CongQuaExpress.Train;
using UnityEngine;

namespace CongQuaExpress.Systems
{
    /// <summary>
    /// DL-569 (user 2026-12-11): once the day's last seat request is over, new passengers board at the next station and take every
    /// seat that is still Free, in every car, so the player stays standing for the rest of the day. The last seat request of a day is
    /// <see cref="LastSeatRequestEvent"/> (day 1 the worker, day 2 Cô Lan, day 3 Gia Huy since DL-620; no boarding on day 4). Nothing happens at the
    /// final station (the day ends there). Plain C#; the story host owns it and draws the passengers (<see cref="Boarded"/>).
    /// </summary>
    public sealed class LateBoardingFlow : IDisposable
    {
        /// <summary>Occupant ID prefix of the new passengers: <c>NPC_LATE_T2-04</c> and so on.</summary>
        public const string PassengerPrefix = "NPC_LATE_";

        private readonly EventDirector _director;
        private readonly TrainJourney _journey;
        private readonly SeatRegistry _seats;
        private readonly Func<int> _day;

        public LateBoardingFlow(EventDirector director, TrainJourney journey, SeatRegistry seats, Func<int> currentDay)
        {
            _director = director ?? throw new ArgumentNullException(nameof(director));
            _journey = journey ?? throw new ArgumentNullException(nameof(journey));
            _seats = seats ?? throw new ArgumentNullException(nameof(seats));
            _day = currentDay ?? throw new ArgumentNullException(nameof(currentDay));
            _director.EventStateChanged += OnEventStateChanged;
            _journey.StationArrived += OnStationArrived;
        }

        /// <summary>Raised once with the seats that were filled and their new passengers.</summary>
        public event Action<IReadOnlyList<KeyValuePair<SeatId, SeatOccupant>>> Boarded;

        /// <summary>True once today's last seat request is done; the passengers board at the next station.</summary>
        public bool IsArmed { get; private set; }

        public bool HasBoarded { get; private set; }

        /// <summary>The event after which the passengers board, or null when the day has no seat requests.</summary>
        public static string LastSeatRequestEvent(int day)
        {
            switch (day)
            {
                case 1: return EventIds.WorkerSeatRequest;
                case 2: return EventIds.LanSeatRequest;
                case 3: return EventIds.GiaHuySeatRequest; // DL-620: Chị Xuân first, Gia Huy last
                default: return null;
            }
        }

        public static NpcId PassengerFor(SeatId seat) => new NpcId(PassengerPrefix + seat.Value);

        public void Dispose()
        {
            _director.EventStateChanged -= OnEventStateChanged;
            _journey.StationArrived -= OnStationArrived;
        }

        /// <summary>Fills every Free seat now (also the dev panel / tests). Returns how many passengers boarded; once per day.</summary>
        public int Board()
        {
            if (HasBoarded)
            {
                return 0;
            }

            HasBoarded = true;
            var filled = new List<KeyValuePair<SeatId, SeatOccupant>>();
            foreach (SeatId seat in _seats.Seats)
            {
                if (_seats.GetState(seat) != SeatState.Free)
                {
                    continue;
                }

                SeatOccupant passenger = SeatOccupant.ForNpc(PassengerFor(seat));
                if (_seats.PlaceInitial(seat, passenger, false) == SeatRequestResult.Accepted)
                {
                    filled.Add(new KeyValuePair<SeatId, SeatOccupant>(seat, passenger));
                }
            }

            Debug.Log($"[LateBoarding] {filled.Count} new passengers boarded at {_journey.CurrentStationName} and took the free seats.");
            if (filled.Count > 0)
            {
                Boarded?.Invoke(filled);
            }

            return filled.Count;
        }

        private void OnEventStateChanged(string eventId, EventRunState previous, EventRunState next)
        {
            if (!HasBoarded && next == EventRunState.Done && eventId != null && eventId == LastSeatRequestEvent(_day()))
            {
                IsArmed = true;
            }
        }

        private void OnStationArrived(int index)
        {
            if (IsArmed && !HasBoarded && index < _journey.FinalStationIndex)
            {
                Board();
            }
        }
    }
}
