using System;
using CongQuaExpress.Core;
using CongQuaExpress.Train;

namespace CongQuaExpress.Interaction
{
    /// <summary>
    /// Seat handler for accepted seat clicks (P1-20 dispatch; GDD §4.1 / §5.6 "Chuột trái vào ghế trống → ngồi"). Asks the
    /// player to sit on that seat through the Seat System. Details BASELINE FOR TESTING (DL-463, GD-10 items 2–3): the click works only while the
    /// player is standing and the seat is in range (the router already checked range; no auto-walk); a seated player must stand
    /// first. The result is kept for the debug view. A null result means the sit hook took the request over (seat-change confirmation, DL-492).
    /// </summary>
    public sealed class SeatClickHandler : IDisposable
    {
        private readonly IInteractionRouter _router;
        private readonly Func<SeatId, SeatRequestResult?> _trySit;

        public SeatClickHandler(IInteractionRouter router, Func<SeatId, SeatRequestResult?> trySit)
        {
            _router = router ?? throw new ArgumentNullException(nameof(router));
            _trySit = trySit ?? throw new ArgumentNullException(nameof(trySit));
            _router.InteractionRequested += OnRequested;
        }

        public SeatRequestResult? LastResult { get; private set; }

        public void Dispose()
        {
            _router.InteractionRequested -= OnRequested;
        }

        private void OnRequested(InteractionRequest request)
        {
            if (request.Target != null && request.Target.Kind == InteractableKind.Seat)
            {
                LastResult = _trySit(request.Target.Seat);
            }
        }
    }
}
