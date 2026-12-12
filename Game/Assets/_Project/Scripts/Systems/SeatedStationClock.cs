using System;
using UnityEngine;

namespace CongQuaExpress.Systems
{
    /// <summary>
    /// DL-571 / DL-581: the train reaches the next station every <see cref="Seconds"/> of time on the train, up to the final station.
    /// <b>DL-581</b> (user 2026-12-12: "stations must match the time on the train"): the time counts while <c>counts</c> holds (the host:
    /// on the train, seated or standing, also during a dialogue or Investigate), but the train moves on only while <c>canAdvance</c> holds
    /// (the host: seated, free play). Once the time is up it waits for that moment. Every new station, whatever moved the train, and
    /// <see cref="Restart"/> (the host: a seat request ended) start the count again. Without <c>canAdvance</c> both are <c>counts</c>
    /// (the DL-571 behaviour). Plain C#; the story host ticks it.
    /// </summary>
    public sealed class SeatedStationClock : IDisposable
    {
        public const string Reason = "Ngồi một lúc, tàu tới ga tiếp theo";

        private readonly TrainJourney _journey;
        private readonly Func<bool> _counts;
        private readonly Func<float> _seconds;
        private readonly Func<bool> _canAdvance;

        /// <param name="counts">True while the time counts.</param>
        /// <param name="seconds">Seconds per station; 0 or less switches the clock off.</param>
        /// <param name="canAdvance">True while the train may move on once the time is up; null = <paramref name="counts"/>.</param>
        public SeatedStationClock(TrainJourney journey, Func<bool> counts, Func<float> seconds, Func<bool> canAdvance = null)
        {
            _journey = journey ?? throw new ArgumentNullException(nameof(journey));
            _counts = counts ?? throw new ArgumentNullException(nameof(counts));
            _seconds = seconds ?? throw new ArgumentNullException(nameof(seconds));
            _canAdvance = canAdvance ?? counts;
            _journey.StationArrived += OnStationArrived;
        }

        /// <summary>Seated free-play seconds counted towards the next station.</summary>
        public float Elapsed { get; private set; }

        public float Seconds => _seconds();

        /// <summary>False switches the clock off (scripted Play Mode tests that count stations exactly).</summary>
        public bool Enabled { get; set; } = true;

        public void Dispose() => _journey.StationArrived -= OnStationArrived;

        /// <summary>Starts the count again (DL-581: a seat request has ended).</summary>
        public void Restart() => Elapsed = 0f;

        public void Tick(float deltaTime)
        {
            float seconds = Seconds;
            if (!Enabled || !(deltaTime > 0f) || seconds <= 0f || _journey.IsAtFinalStation)
            {
                return;
            }

            if (Elapsed < seconds && _counts())
            {
                Elapsed = Mathf.Min(seconds, Elapsed + deltaTime);
            }

            if (Elapsed < seconds || !_canAdvance())
            {
                return;
            }

            Debug.Log($"[SeatedStationClock] {seconds:0.#} s seated: the train goes on to the next station.");
            if (!_journey.AdvanceTo(_journey.CurrentStationIndex + 1, Reason, holdable: true))
            {
                Elapsed = 0f; // the train is already moving on (another charge queued), or it waited (a station hold); start again
            }
        }

        private void OnStationArrived(int index) => Elapsed = 0f;
    }
}
