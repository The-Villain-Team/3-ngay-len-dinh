namespace CongQuaExpress.Interaction
{
    /// <summary>What a left press does (DL-565 / DL-566: the mouse interacts; walking is on the keyboard).</summary>
    public enum PointerPressKind
    {
        /// <summary>Nothing more (press on UI, an NPC / prop click, empty space, the standing player's own body).</summary>
        None,

        /// <summary>Click on the seated player: stand up at once.</summary>
        Stand,

        /// <summary>Click on a seat while standing: ask "sit here?", then walk there and sit.</summary>
        Seat,
    }

    /// <summary>
    /// Mouse rules (DL-565, DL-566), plain C# so they are EditMode-testable. The mouse interacts: NPC / prop clicks, a click on the seated
    /// protagonist stands up, a click on a seat while standing asks to sit. Walking is A/D (DL-566, user 2026-12-10), so empty space does nothing.
    /// </summary>
    public static class PointerGesture
    {
        /// <summary>
        /// What a press does. <paramref name="hitNonSeat"/>: an NPC or prop is under the pointer (it is interacted with, as before).
        /// <paramref name="hitSeat"/>: a seat is under the pointer. <paramref name="onPlayer"/>: the pointer is on the protagonist.
        /// </summary>
        public static PointerPressKind Classify(bool hitNonSeat, bool hitSeat, bool onPlayer, bool playerSeated)
        {
            if (hitNonSeat)
            {
                return PointerPressKind.None;
            }

            if (playerSeated)
            {
                // Seated: only a click on the protagonist does something (stand up); other seats do nothing (user 2026-12-10).
                return onPlayer ? PointerPressKind.Stand : PointerPressKind.None;
            }

            return hitSeat ? PointerPressKind.Seat : PointerPressKind.None;
        }
    }
}
