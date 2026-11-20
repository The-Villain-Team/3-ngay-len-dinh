using System;

namespace CongQuaExpress.Systems
{
    /// <summary>
    /// Investigate ↔ Camera (P1-17; "PushOverride/PopOverride hoặc cơ chế tương đương" CONFIRMED).
    /// Same handle rules as game modes: the newest active override wins; disposing the returned handle pops that override
    /// only (any order, idempotent) and restores the previous view. The camera never decides when Focus View or an
    /// Ending happens; the requesting system enters the game mode and pushes the view itself. No Dialogue camera view
    /// in Prototype 1 (DL-217).
    /// </summary>
    public interface ICameraOverride
    {
        /// <param name="view">The viewpoint to show.</param>
        /// <param name="owner">The object responsible for disposing the handle. Not null.</param>
        /// <returns>Dispose to pop this override.</returns>
        IDisposable Push(CameraView view, object owner);
    }
}
