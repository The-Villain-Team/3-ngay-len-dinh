namespace CongQuaExpress.Systems
{
    /// <summary>Where Báo's event (P1-33, <see cref="BaoEventFlow"/>) currently is. Debug view and tests; not a shared contract.</summary>
    public enum BaoEventStep
    {
        /// <summary>Not started: waiting for the station trigger and the start conditions.</summary>
        Waiting = 0,
        Approaching = 1,
        Intro = 2,
        Request = 3,
        /// <summary>A choice was made; its command runs after <c>DialogueEnded</c>.</summary>
        AfterChoice = 4,
        Investigating = 5,
        /// <summary>BAO_GIVE_SEAT: transfer begun, waiting for the player's stand-up.</summary>
        Transfer = 6,
        /// <summary>BAO_GIVE_SEAT: Báo walks to the freed seat.</summary>
        TransferWalk = 7,
        Leaving = 8,
        Done = 9,
        /// <summary>After the intro: the "Hệ thống" window unlocks Investigate (user 2026-12-10); the request follows when it ends.</summary>
        SkillUnlock = 10,
    }
}
