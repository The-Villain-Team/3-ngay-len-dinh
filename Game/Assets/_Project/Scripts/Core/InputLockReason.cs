namespace CongQuaExpress.Core
{
    /// <summary>
    /// Reasons for locking gameplay input (P1-07). Dialogue, FocusView, StandingUp and Ending come from the P1-07 source;
    /// <see cref="Transition"/> covers GDD §4.5 "Đang thực hiện sự kiện chuyển cảnh bắt buộc".
    /// The reason is for diagnostics and for <see cref="IInputLock.IsLockedBy"/>. It never identifies a lock on its own:
    /// two locks with the same reason are independent.
    /// </summary>
    public enum InputLockReason
    {
        Dialogue = 0,
        FocusView = 1,
        StandingUp = 2,
        Ending = 3,
        Transition = 4,
        Settings = 5,
    }
}
