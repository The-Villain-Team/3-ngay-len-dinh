using System;
using UnityEngine;

namespace CongQuaExpress.Systems
{
    /// <summary>
    /// DL-571 (user 2026-12-11): while the player sits in free play, the train reaches the next station every
    /// <see cref="Seconds"/> (about 10 s), up to the final station. The count pauses while the player stands or while free play is
    /// interrupted (dialogue, Investigate, mini game, system window, day change) and goes on where it was; every new station, whatever
    /// moved the train, restarts it. Sitting down again keeps the DL-492 rule (a seat given away → the "-1 ga" prompt). Plain C#; the
    /// story host ticks it.
    /// </summary>
    public sealed class SeatedStationClock : IDisposable
    {
        public const string Reason = "Ngồi một lúc, tàu tới ga tiếp theo";

        private readonly TrainJourney _journey;
        private readonly Func<bool> _counts;
        private readonly Func<float> _seconds;

        /// <param name="counts">True while the time counts: the player is seated and in free play.</param>
        /// <param name="seconds">Seconds per station; 0 or less switches the clock off.</param>
        public SeatedStationClock(TrainJourney journey, Func<bool> counts, Func<float> seconds)
        {
            _journey = journey ?? throw new ArgumentNullException(nameof(journey));
            _counts = counts ?? throw new ArgumentNullException(nameof(counts));
            _seconds = seconds ?? throw new ArgumentNullException(nameof(seconds));
            _journey.StationArrived += OnStationArrived;
        }

        /// <summary>Seated free-play seconds counted towards the next station.</summary>
        public float Elapsed { get; private set; }

        public float Seconds => _seconds();

        /// <summary>False switches the clock off (scripted Play Mode tests that count stations exactly).</summary>
        public bool Enabled { get; set; } = true;

        public void Dispose() => _journey.StationArrived -= OnStationArrived;

        public void Tick(float deltaTime)
        {
            float seconds = Seconds;
            if (!Enabled || !(deltaTime > 0f) || seconds <= 0f || _journey.IsAtFinalStation || !_counts())
            {
                return;
            }

            Elapsed += deltaTime;
            if (Elapsed < seconds)
            {
                return;
            }

            Debug.Log($"[SeatedStationClock] {seconds:0.#} s seated: the train goes on to the next station.");
            if (!_journey.AdvanceTo(_journey.CurrentStationIndex + 1, Reason))
            {
                Elapsed = 0f; // the train is already moving on (another charge queued); start again
            }
        }

        private void OnStationArrived(int index) => Elapsed = 0f;
    }
}
