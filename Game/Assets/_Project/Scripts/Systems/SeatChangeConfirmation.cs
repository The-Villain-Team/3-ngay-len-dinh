using System;
using CongQuaExpress.Core;
using CongQuaExpress.Train;
using CongQuaExpress.UI;
using UnityEngine;

namespace CongQuaExpress.Systems
{
    /// <summary>
    /// Seat-change confirmation (integrated slice, DL-492). Once the player has given their seat away (Báo or Quân), sitting down on
    /// another free seat is a deliberate action that costs station time, so the player is asked first:
    /// "Bạn có muốn ngồi ghế này không? / Việc này sẽ khiến chuyến tàu tiến thêm 1 ga." [Ngồi xuống (-1 ga)] [Không].
    /// <list type="bullet">
    /// <item>While the prompt is open the mode is <see cref="GameMode.Dialogue"/> (gameplay input locked, no event starts).</item>
    /// <item><b>Confirm:</b> the prompt closes and the mode is released first, then the player sits through the Seat System. Only when the
    /// Seat System accepts is the cost charged, exactly once per confirmation. A rejected sit (the seat was taken meanwhile) costs nothing.</item>
    /// <item><b>Cancel</b> (button or Esc): nothing happens; no time, no seat.</item>
    /// <item>Before the player has given a seat away, or for a seat that is not Free, the request passes through unchanged.</item>
    /// </list>
    /// </summary>
    public sealed class SeatChangeConfirmation : IDisposable
    {
        private readonly IStoryState _story;
        private readonly IGameState _gameState;
        private readonly ISeatSystem _seats;
        private readonly TrainJourney _journey;
        private readonly Func<SeatId, SeatRequestResult> _sit;
        private readonly IConfirmPromptView _view;
        private readonly EventConfig _config;
        private GameModeHandle _mode;

        /// <param name="sit">Sits the player without asking again (PlayerController.TrySit).</param>
        public SeatChangeConfirmation(IStoryState story, IGameState gameState, ISeatSystem seats, TrainJourney journey,
            Func<SeatId, SeatRequestResult> sit, IConfirmPromptView view, EventConfig config)
        {
            _story = story ?? throw new ArgumentNullException(nameof(story));
            _gameState = gameState ?? throw new ArgumentNullException(nameof(gameState));
            _seats = seats ?? throw new ArgumentNullException(nameof(seats));
            _journey = journey ?? throw new ArgumentNullException(nameof(journey));
            _sit = sit ?? throw new ArgumentNullException(nameof(sit));
            _view = view ?? throw new ArgumentNullException(nameof(view));
            _config = config;
        }

        /// <summary>The seat waiting for an answer; null when no prompt is open.</summary>
        public SeatId? PendingSeat { get; private set; }

        public bool IsOpen => PendingSeat.HasValue;

        /// <summary>The Seat System's answer to the last confirmed sit (debug view, tests).</summary>
        public SeatRequestResult? LastResult { get; private set; }

        /// <summary>True once the player has given a seat away (DL-492 rule).</summary>
        public bool RequiresConfirmation => _story.Get(StoryFlags.BaoSeatGiven) || _story.Get(StoryFlags.QuanSeatGiven);

        public int Cost => EventConfig.Stations(_config, c => c.SeatChangeStationCost, 1);

        /// <summary>
        /// Player sit request hook (PlayerController.SitConfirmation). Returns true when the request was taken over (the prompt is shown, or
        /// already open); false lets the sit go ahead unchanged.
        /// </summary>
        public bool Intercept(SeatId seat)
        {
            if (IsOpen)
            {
                return true;
            }

            if (!RequiresConfirmation || Cost <= 0 || _seats.GetState(seat) != SeatState.Free || _journey.IsAtFinalStation)
            {
                return false;
            }

            PendingSeat = seat;
            _mode = _gameState.EnterMode(GameMode.Dialogue, this);
            int cost = Cost;
            _view.Show(UiMessages.SeatChangeTitle, string.Format(UiMessages.SeatChangeBodyFormat, cost),
                string.Format(UiMessages.SeatChangeConfirmFormat, cost), UiMessages.SeatChangeCancel, Confirm, Cancel);
            Debug.Log($"[SeatChange] Asking before sitting on {seat} ({cost} station(s)).");
            return true;
        }

        /// <summary>The player confirmed: sit, then charge once if the Seat System accepted.</summary>
        public void Confirm()
        {
            if (!PendingSeat.HasValue)
            {
                return;
            }

            SeatId seat = PendingSeat.Value;
            Close();
            LastResult = _sit(seat);
            if (LastResult == SeatRequestResult.Accepted)
            {
                _journey.Spend(Cost, $"Đổi chỗ ngồi sang {seat}");
            }
            else
            {
                Debug.LogWarning($"[SeatChange] Sitting on {seat} was rejected ({LastResult}); no time is charged.");
            }
        }

        /// <summary>The player declined: nothing happens.</summary>
        public void Cancel()
        {
            if (PendingSeat.HasValue)
            {
                Debug.Log($"[SeatChange] Cancelled; the player stays standing (no time).");
                Close();
            }
        }

        public void Dispose()
        {
            Close();
        }

        private void Close()
        {
            PendingSeat = null;
            if (_view.IsShowing)
            {
                _view.Hide();
            }

            _mode?.Dispose();
            _mode = null;
            _gameState.ExitAllOwnedBy(this);
        }
    }
}
