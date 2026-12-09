namespace CongQuaExpress.Interaction
{
    /// <summary>What a left press started (mouse-only control, DL-529).</summary>
    public enum PointerPressKind
    {
        /// <summary>Nothing to keep doing (press on UI, an NPC / prop click, the standing player's own body).</summary>
        None,

        /// <summary>Press on empty space: walk toward the pointer's side of the player while held.</summary>
        Walk,

        /// <summary>Press on the seated player: hold to stand up (the pose machine times the hold).</summary>
        Stand,

        /// <summary>Press on a seat: hold for the hold threshold, then ask to sit there.</summary>
        Seat,
    }

    /// <summary>One frame of pointer intent for the player.</summary>
    public struct PointerGestureStep
    {
        /// <summary>-1 left, 0 none, 1 right.</summary>
        public int MoveAxis;

        /// <summary>The stand-up hold is still held.</summary>
        public bool StandHeld;

        /// <summary>The seat hold reached the threshold this frame (fires once per press).</summary>
        public bool SeatHoldCompleted;
    }

    /// <summary>
    /// Mouse-only control rules (DL-529), plain C# so they are EditMode-testable. A press starts one gesture
    /// (<see cref="Begin"/>); it lasts until the button is released or gameplay input is locked (<see cref="Cancel"/>).
    /// <list type="bullet">
    /// <item><b>Walk:</b> pointer right of the player (on screen) = right, left of the player = left, re-read every frame; within
    /// <see cref="WalkDeadZonePixels"/> of the player the walk pauses, so the player stops under the pointer instead of jittering.</item>
    /// <item><b>Stand:</b> reports the hold; the existing pose machine counts <c>HoldToStandSeconds</c>.</item>
    /// <item><b>Seat:</b> counts the same threshold, then reports completion once; range is checked afterwards by the router.</item>
    /// </list>
    /// </summary>
    public sealed class PointerGesture
    {
        /// <summary>Horizontal screen distance (pixels) from the player inside which a held walk pauses. PROPOSED (DL-529).</summary>
        public const float WalkDeadZonePixels = 8f;

        public PointerPressKind Active { get; private set; }

        /// <summary>Seconds the current seat hold has lasted.</summary>
        public float SeatHoldSeconds { get; private set; }

        public void Begin(PointerPressKind kind)
        {
            Active = kind;
            SeatHoldSeconds = 0f;
        }

        public void Cancel() => Begin(PointerPressKind.None);

        /// <param name="pointerX">Pointer screen x.</param>
        /// <param name="playerScreenX">The player's screen x (the left / right reference).</param>
        public PointerGestureStep Tick(float deltaTime, bool held, float pointerX, float playerScreenX, float holdThreshold)
        {
            var step = new PointerGestureStep();
            if (!held)
            {
                Cancel();
                return step;
            }

            switch (Active)
            {
                case PointerPressKind.Walk:
                    float offset = pointerX - playerScreenX;
                    step.MoveAxis = offset > WalkDeadZonePixels ? 1 : offset < -WalkDeadZonePixels ? -1 : 0;
                    break;

                case PointerPressKind.Stand:
                    step.StandHeld = true;
                    break;

                case PointerPressKind.Seat:
                    SeatHoldSeconds += deltaTime;
                    if (SeatHoldSeconds >= holdThreshold)
                    {
                        step.SeatHoldCompleted = true;
                        Cancel();
                    }

                    break;
            }

            return step;
        }
    }
}
