namespace CongQuaExpress.Systems
{
    /// <summary>
    /// Groups of Story Flags (P1-26: "Phân biệt flag đã khám phá thông tin với flag kết quả ending").
    /// The grouping is PROPOSED; the flag IDs and their meaning come from GDD §10.4 (DL-114, DL-215).
    /// </summary>
    public enum StoryFlagCategory
    {
        /// <summary>Result of the player's choice or investigation in an event (Báo).</summary>
        EventOutcome = 0,

        /// <summary>The player has discovered a piece of information (Khánh / girlfriend), including the composite "story discovered" flags.</summary>
        Discovery = 1,

        /// <summary>The player has connected Khánh and his girlfriend (D1_KHANH_CONNECTED; trigger TBD, ST-01).</summary>
        Connection = 2,

        /// <summary>An ending has been triggered. Set by Ending logic (P1-36) only, never by discovering information.</summary>
        EndingResult = 3,
    }
}
