using System;

namespace CongQuaExpress.Systems
{
    /// <summary>
    /// The wait between two seat requests (DL-581, user 2026-12-12: "stations must match the time on the train, not a separate timer").
    /// Once one of the <c>after</c> events ends (Done), the next requester may start only after the train has reached a <b>new station</b>
    /// (normally the seated station clock, <see cref="SeatedStationClock"/>, which restarts when a seat request ends). A station reached in
    /// the same step as the end (e.g. the charge made by the event's own outcome) does not count. Every later end of one of those events
    /// waits again. While none of them has ended, there is no wait. Plain C#; the owning flow calls <see cref="Tick"/> every frame and checks
    /// <see cref="Passed"/> in its start condition.
    /// </summary>
    public sealed class SeatRequestGap : IDisposable
    {
        private readonly EventDirector _director;
        private readonly TrainJourney _journey;
        private readonly string[] _after;
        private bool _armed;

        /// <param name="journey">The train journey; null = no wait (no stations).</param>
        /// <param name="after">The seat events whose end starts (or restarts) the wait.</param>
        public SeatRequestGap(EventDirector director, TrainJourney journey, params string[] after)
        {
            _director = director ?? throw new ArgumentNullException(nameof(director));
            _journey = journey;
            _after = after ?? Array.Empty<string>();
            _director.EventStateChanged += OnEventStateChanged;
            if (_journey != null)
            {
                _journey.StationArrived += OnStationArrived;
            }
        }

        /// <summary>True while the next request waits for a new station (debug / tests).</summary>
        public bool WaitingForStation { get; private set; }

        /// <summary>True when the next request may start: no earlier seat event has ended, or a station has been reached since.</summary>
        public bool Passed => !WaitingForStation;

        /// <summary>Called every frame by the owning flow: from now on a station arrival ends the wait.</summary>
        public void Tick(float deltaTime) => _armed = true;

        public void Dispose()
        {
            _director.EventStateChanged -= OnEventStateChanged;
            if (_journey != null)
            {
                _journey.StationArrived -= OnStationArrived;
            }
        }

        private void OnEventStateChanged(string eventId, EventRunState previous, EventRunState next)
        {
            if (_journey != null && next == EventRunState.Done && Array.IndexOf(_after, eventId) >= 0)
            {
                WaitingForStation = true;
                _armed = false; // a station reached in this same step (the outcome's own charge) does not count
            }
        }

        private void OnStationArrived(int index)
        {
            if (_armed)
            {
                WaitingForStation = false;
            }
        }
    }
}
