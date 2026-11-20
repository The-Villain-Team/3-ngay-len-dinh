namespace CongQuaExpress.UI
{
    /// <summary>
    /// Toast / notification presentation (P1-21; shared contract, SHARED_INTERFACES v1.3, frozen, DL-453). Logic systems send the text; the view only shows it
    /// for the configured duration and hides itself. It never decides range, flags or Merit (P1-21 boundary).
    /// Consumers: the interaction router's rejection handling (P1-20, Too Far), information-unlocked and action-result messages
    /// (P1-30, P1-33 and later).
    /// </summary>
    public interface INotificationView
    {
        /// <summary>
        /// Shows the text exactly as given. One active toast at a time: a new message replaces the current one and restarts the
        /// duration (DL-458). The duration value comes from <c>UiConfig</c> and stays PROPOSED.
        /// </summary>
        void Show(string message);
    }
}
