using System;
using CongQuaExpress.Core;

namespace CongQuaExpress.Systems
{
    /// <summary>
    /// Day End (DL-519, built by DL-534, user 2026-12-09): when the train reaches the final station (Bến xe Suối Tiên), the flow waits
    /// until the player is back in free play (a running dialogue, Investigate or mini game is never cut), waits
    /// <see cref="DelaySeconds"/> more, then opens the end-of-day Merit summary (DL-531). When the player closes it, <c>finishDay</c>
    /// runs (the host changes to the next day, or shows the end screen after the last day). Once per day (the scene reloads for a new
    /// day). Plain C#; the story host owns and ticks it.
    /// </summary>
    public sealed class DayEndFlow : IDisposable
    {
        /// <summary>Seconds of free play at the final station before the summary opens (PROPOSED).</summary>
        public const float DelaySeconds = 1.5f;

        private readonly TrainJourney _journey;
        private readonly IGameState _gameState;
        private readonly Func<Action, bool> _showSummary;
        private readonly Action _finishDay;
        private float _waited;

        /// <param name="showSummary">Opens the summary and calls the given action once it is closed; false when it could not open.</param>
        /// <param name="finishDay">Runs once after the summary was closed.</param>
        public DayEndFlow(TrainJourney journey, IGameState gameState, Func<Action, bool> showSummary, Action finishDay)
        {
            _journey = journey ?? throw new ArgumentNullException(nameof(journey));
            _gameState = gameState ?? throw new ArgumentNullException(nameof(gameState));
            _showSummary = showSummary ?? throw new ArgumentNullException(nameof(showSummary));
            _finishDay = finishDay ?? throw new ArgumentNullException(nameof(finishDay));
            _journey.StationArrived += OnStationArrived;
            if (_journey.IsAtFinalStation)
            {
                State = DayEndState.Pending;
            }
        }

        public DayEndState State { get; private set; } = DayEndState.Travelling;

        public void Dispose() => _journey.StationArrived -= OnStationArrived;

        /// <summary>
        /// DL-569 "Bỏ qua ngày": ends the day as if the final station were reached; the summary opens as soon as the player is in free
        /// play (no extra delay). False when the day end has already begun.
        /// </summary>
        public bool SkipToEnd()
        {
            if (State != DayEndState.Travelling)
            {
                return false;
            }

            State = DayEndState.Pending;
            _waited = DelaySeconds;
            return true;
        }

        public void Tick(float deltaTime)
        {
            if (State != DayEndState.Pending)
            {
                return;
            }

            if (_gameState.CurrentMode != GameMode.Gameplay)
            {
                _waited = 0f; // the delay counts free play only
                return;
            }

            _waited += deltaTime > 0f ? deltaTime : 0f;
            if (_waited < DelaySeconds)
            {
                return;
            }

            if (_showSummary(OnSummaryClosed))
            {
                State = DayEndState.Summary;
            }
        }

        private void OnStationArrived(int index)
        {
            if (State == DayEndState.Travelling && index >= _journey.FinalStationIndex)
            {
                State = DayEndState.Pending;
                _waited = 0f;
            }
        }

        private void OnSummaryClosed()
        {
            if (State != DayEndState.Summary)
            {
                return;
            }

            State = DayEndState.Finished;
            _finishDay();
        }
    }

    public enum DayEndState
    {
        /// <summary>The final station is not reached yet.</summary>
        Travelling = 0,

        /// <summary>At the final station, waiting for free play and the delay.</summary>
        Pending = 1,

        /// <summary>The summary is open.</summary>
        Summary = 2,

        /// <summary>The summary was closed and the day was handed on.</summary>
        Finished = 3,
    }
}
