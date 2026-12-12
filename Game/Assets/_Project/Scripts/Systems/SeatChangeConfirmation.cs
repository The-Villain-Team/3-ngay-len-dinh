using System;
using CongQuaExpress.Core;
using CongQuaExpress.Train;
using CongQuaExpress.UI;
using UnityEngine;

namespace CongQuaExpress.Systems
{
    /// <summary>
    /// Seat-change confirmation (integrated slice, DL-492; DL-572: for every sit, not only after a seat was given away). Sitting down
    /// again after standing up is a deliberate action that costs station time, so the player is asked first:
    /// "Bạn có muốn ngồi ghế này không? / Việc này sẽ khiến chuyến tàu tiến thêm 1 ga." [Ngồi xuống (-1 ga)] [Không].
    /// <list type="bullet">
    /// <item>While the prompt is open the mode is <see cref="GameMode.Dialogue"/> (gameplay input locked, no event starts).</item>
    /// <item><b>Confirm:</b> the prompt closes and the mode is released first, then the player sits through the Seat System. The cost is
    /// charged exactly once per confirmation: at once when the sit is accepted, or (with <c>approach</c>) as soon as the walk to the seat
    /// starts (DL-580). A sit rejected at once (the seat was taken) costs nothing.</item>
    /// <item><b>Cancel</b> (button or Esc): nothing happens; no time, no seat.</item>
    /// <item>For a seat that is not Free the request passes through unchanged (the Seat System rejects it). At the final station a sit costs
    /// nothing (plain prompt with <see cref="AskAlways"/>, else no prompt).</item>
    /// <item><b>DL-565</b> (user 2026-12-10): with <see cref="AskAlways"/> every click on a Free seat asks first; when no time is charged the
    /// prompt is the plain "Bạn có muốn ngồi ghế này không?" [Ngồi xuống] [Không]. With an <c>approach</c> delegate, confirming walks the
    /// player to the seat and sits there. <b>DL-580</b> (user 2026-12-12): the station passes the moment the walk starts, not after the
    /// sit; if the seat is taken meanwhile the charge stays (rare; logged).</item>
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
        private readonly Func<SeatId, Action<SeatRequestResult>, bool> _approach;
        private GameModeHandle _mode;
        private int _pendingCost;

        /// <param name="sit">Sits the player without asking again (PlayerController.TrySit).</param>
        /// <param name="approach">Optional (DL-565): walks the player to the seat, sits, then reports the result (PlayerController.ApproachAndSit).
        /// Returns false when the walk could not start. Null = sit at once with <paramref name="sit"/>.</param>
        public SeatChangeConfirmation(IStoryState story, IGameState gameState, ISeatSystem seats, TrainJourney journey,
            Func<SeatId, SeatRequestResult> sit, IConfirmPromptView view, EventConfig config,
            Func<SeatId, Action<SeatRequestResult>, bool> approach = null)
        {
            _approach = approach;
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

        /// <summary>
        /// DL-572 (user 2026-12-11, replaces DL-492's "only after a seat was given away"): every sit after standing up asks first and costs
        /// station time. Always true; kept for callers and tests.
        /// </summary>
        public bool RequiresConfirmation => true;

        public int Cost => EventConfig.Stations(_config, c => c.SeatChangeStationCost, 1);

        /// <summary>DL-565: ask before every sit on a Free seat, not only after a seat was given away (plain prompt when free of charge).</summary>
        public bool AskAlways { get; set; }

        /// <summary>True when sitting now costs station time (a seat was given away, cost > 0, not at the final station).</summary>
        private bool Charges => RequiresConfirmation && Cost > 0 && !_journey.IsAtFinalStation;

        /// <summary>
        /// Player sit request hook (PlayerController.SitConfirmation). Returns true when the request was taken over (the prompt is shown, or
        /// already open); false lets the sit go ahead unchanged.
        /// </summary>
        public bool Intercept(SeatId seat) => Intercept(seat, AskAlways);

        /// <summary>Like <see cref="Intercept(SeatId)"/>; <paramref name="always"/> also asks when sitting is free of charge (seat click, DL-565).</summary>
        public bool Intercept(SeatId seat, bool always)
        {
            if (IsOpen)
            {
                return true;
            }

            if (_seats.GetState(seat) != SeatState.Free || (!Charges && !always))
            {
                return false;
            }

            PendingSeat = seat;
            _mode = _gameState.EnterMode(GameMode.Dialogue, this);
            _pendingCost = Charges ? Cost : 0;
            if (_pendingCost > 0)
            {
                _view.Show(UiMessages.SeatChangeTitle, string.Format(UiMessages.SeatChangeBodyFormat, _pendingCost),
                    string.Format(UiMessages.SeatChangeConfirmFormat, _pendingCost), UiMessages.SeatChangeCancel, Confirm, Cancel);
            }
            else
            {
                _view.Show(UiMessages.SeatChangeTitle, string.Empty, UiMessages.SitConfirm, UiMessages.SeatChangeCancel, Confirm, Cancel);
            }

            Debug.Log($"[SeatChange] Asking before sitting on {seat} ({_pendingCost} station(s)).");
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
            int cost = _pendingCost;
            Close();
            if (_approach != null && _approach(seat, result => OnSat(seat, 0, result, cost > 0)))
            {
                Charge(seat, cost); // DL-580: the train moves on at once, while the player walks to the seat
                return;
            }

            OnSat(seat, cost, _sit(seat), false);
        }

        private void OnSat(SeatId seat, int cost, SeatRequestResult result, bool alreadyCharged)
        {
            LastResult = result;
            if (result == SeatRequestResult.Accepted)
            {
                Charge(seat, cost);
            }
            else if (alreadyCharged)
            {
                Debug.LogWarning($"[SeatChange] Sitting on {seat} was rejected ({result}) after the station was charged (DL-580).");
            }
            else
            {
                Debug.LogWarning($"[SeatChange] Sitting on {seat} was rejected ({result}); no time is charged.");
            }
        }

        private void Charge(SeatId seat, int cost)
        {
            if (cost > 0)
            {
                _journey.Spend(cost, $"Đổi chỗ ngồi sang {seat}");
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
