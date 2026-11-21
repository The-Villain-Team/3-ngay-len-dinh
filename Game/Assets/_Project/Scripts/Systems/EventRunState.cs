namespace CongQuaExpress.Systems
{
    /// <summary>
    /// Run state of one event, per run (P1-28). <c>NotRun → Running → Done</c>; never back, so an event runs at most once
    /// (P1-28 acceptance 1). A trigger that arrives while the event cannot start yet leaves the state <see cref="NotRun"/>; the
    /// waiting is logged, not a fourth state.
    /// <para>Shared contract v1.4, approved and frozen (DL-480; SHARED_INTERFACES §12). Changes need the user's approval.</para>
    /// </summary>
    public enum EventRunState
    {
        NotRun = 0,
        Running = 1,
        Done = 2,
    }
}
