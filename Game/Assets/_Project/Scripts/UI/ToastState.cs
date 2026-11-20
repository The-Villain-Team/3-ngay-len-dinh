namespace CongQuaExpress.UI
{
    /// <summary>Timing of one toast slot (P1-21), separated from the MonoBehaviour so it can be tested in EditMode.</summary>
    public sealed class ToastState
    {
        public bool IsVisible { get; private set; }

        public float RemainingSeconds { get; private set; }

        /// <summary>Starts (or restarts) the display. A duration of zero or less hides at once.</summary>
        public void Show(float durationSeconds)
        {
            RemainingSeconds = durationSeconds > 0f ? durationSeconds : 0f;
            IsVisible = RemainingSeconds > 0f;
        }

        public void Hide()
        {
            IsVisible = false;
            RemainingSeconds = 0f;
        }

        /// <returns>True when this call hid the toast.</returns>
        public bool Tick(float deltaSeconds)
        {
            if (!IsVisible)
            {
                return false;
            }

            RemainingSeconds -= deltaSeconds;
            if (RemainingSeconds > 0f)
            {
                return false;
            }

            Hide();
            return true;
        }
    }
}
