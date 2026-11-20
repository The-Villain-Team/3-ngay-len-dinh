using System;
using CongQuaExpress.UI;

namespace CongQuaExpress.Interaction
{
    /// <summary>
    /// P1-20 → P1-21 connection: when the router rejects a click as too far, asks the notification UI to show exactly
    /// "Nhân vật đang ở quá xa." (<see cref="UiMessages.TooFar"/>, GDD §5.1). Other rejections show nothing.
    /// </summary>
    public sealed class TooFarToastRelay : IDisposable
    {
        private readonly IInteractionRouter _router;
        private readonly INotificationView _notification;

        public TooFarToastRelay(IInteractionRouter router, INotificationView notification)
        {
            _router = router ?? throw new ArgumentNullException(nameof(router));
            _notification = notification ?? throw new ArgumentNullException(nameof(notification));
            _router.InteractionRejected += OnRejected;
        }

        public void Dispose()
        {
            _router.InteractionRejected -= OnRejected;
        }

        private void OnRejected(InteractionRequest request)
        {
            if (request.Result == InteractionResult.RejectedTooFar)
            {
                _notification.Show(UiMessages.TooFar);
            }
        }
    }
}
