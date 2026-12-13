using CongQuaExpress.Core;

namespace CongQuaExpress.Systems
{
    /// <summary>
    /// Day order (user 2026-11-28, DL-517): days 1 – 3 follow each other; day 4 is a secret day that opens only when the player both
    /// talked to Chú Trần on day 2 (<c>D2_CHU_TRAN_TALKED</c>) and picked up Ánh Dương's notebook on day 3
    /// (<c>D3_ANH_DUONG_NOTEBOOK_PICKED</c>). Without both, day 3 is the last day (the Day 3 notebook event and day 4's content are
    /// not built yet).
    /// </summary>
    public static class DayRules
    {
        public const int FirstDay = 1;

        /// <summary>The last ordinary day.</summary>
        public const int LastRegularDay = 3;

        /// <summary>The secret day.</summary>
        public const int SecretDay = 4;

        /// <summary>
        /// False while day 4 has no content (user 2026-12-13, DL-623, option A): day 3 then always ends the journey; when the day 4
        /// conditions are met, the end screen only hints at it (<see cref="SecretDayHint"/>). Set true once day 4 is built.
        /// </summary>
        public static bool SecretDayPlayable = false;

        /// <summary>Line under "Kết thúc hành trình" when the day 4 conditions are met but day 4 is not playable (PROPOSED).</summary>
        public const string SecretDayHint = "Hệ thống phát hiện một ngày không có trong lịch trình...";

        public static bool SecretDayUnlocked(IStoryState story) =>
            story != null && story.Get(StoryFlags.ChuTranTalked) && story.Get(StoryFlags.AnhDuongNotebookPicked);

        /// <summary>The day after <paramref name="current"/>, or <paramref name="current"/> itself when there is no next day.</summary>
        public static int NextDay(int current, IStoryState story)
        {
            if (current < LastRegularDay)
            {
                return current < FirstDay ? FirstDay : current + 1;
            }

            return current == LastRegularDay && SecretDayPlayable && SecretDayUnlocked(story) ? SecretDay : current;
        }

        /// <summary>Big text of the day transition screen (PROPOSED wording).</summary>
        public static string Title(int day) => "Ngày " + day;

        /// <summary>Small text under the title (PROPOSED wording).</summary>
        public static string Subtitle(int day) => Subtitle(day, false);

        /// <summary>
        /// Small text under the title; <paramref name="bonusStart"/>: the day starts one station earlier, at
        /// <see cref="TrainJourney.BonusStartStation"/> (Anh Hưng's reward on day 3, DAY2_PLAN §3.4).
        /// </summary>
        public static string Subtitle(int day, bool bonusStart) =>
            day == SecretDay ? "Một ngày không có trong lịch trình"
            : "Tuyến Metro số 1 · " + (bonusStart ? TrainJourney.BonusStartStation : "Thảo Điền") + " → Suối Tiên";
    }
}
