using System;
using System.Collections.Generic;
using CongQuaExpress.Core;

namespace CongQuaExpress.Systems
{
    /// <summary>
    /// Day 2 opening (user 2026-12-13, DAY2_PLAN §3.1, lines given by the user): after the "Ngày 2" screen the "Hệ thống Tích Đức"
    /// window cheers or teases the player by yesterday's Merit. Tiers (PROPOSED edges, the user wrote "&gt; 7" and "&lt; 0"):
    /// ≥ <see cref="CheerAtLeast"/> cheers, ≤ <see cref="WarnAtMost"/> warns, anything between commiserates. Day 2 and day 3
    /// (DL-623: day 3 by day 2's Merit). Plays once, in the first free play of the day. Plain C#; built and ticked by the <see cref="StorySystemsHost"/>.
    /// </summary>
    public sealed class DayGreeting : IDisposable
    {
        public const int CheerAtLeast = 7;
        public const int WarnAtMost = 0;

        private readonly Func<bool> _isFree;
        private readonly OpeningSystemFlow _scene;
        private bool _pending;

        /// <param name="day">The day that starts.</param>
        /// <param name="carriedOver">True when the day came from a day change (not a fresh run).</param>
        /// <param name="yesterdayMerit">Yesterday's Merit (the carried totals: earned − lost).</param>
        public DayGreeting(int day, bool carriedOver, int yesterdayMerit, IGameState gameState, IOpeningSystemView view, Func<bool> isFree)
        {
            if (gameState == null) { throw new ArgumentNullException(nameof(gameState)); }
            if (view == null) { throw new ArgumentNullException(nameof(view)); }

            _isFree = isFree ?? (() => true);
            IReadOnlyList<OpeningSystemStep> steps = Script(day, yesterdayMerit);
            _pending = carriedOver && steps != null;
            _scene = new OpeningSystemFlow(gameState, view, steps ?? Array.Empty<OpeningSystemStep>());
        }

        public bool HasPlayed { get; private set; }

        public bool IsPlaying => _scene.IsPlaying;

        /// <summary>The greeting for that day and Merit; null when the day has none.</summary>
        public static IReadOnlyList<OpeningSystemStep> Script(int day, int yesterdayMerit)
        {
            if (day == 3)
            {
                return DayThree(yesterdayMerit);
            }

            if (day != 2)
            {
                return null;
            }

            var steps = new List<OpeningSystemStep> { new OpeningSystemStep(OpeningSystemStepKind.QuickChime) };
            if (yesterdayMerit >= CheerAtLeast)
            {
                steps.Add(new OpeningSystemStep(OpeningSystemStepKind.Window,
                    "Chúc mừng Ký chủ đã tìm được người yêu nhé.\n\nHãy tiếp tục giữ phong độ nào."));
            }
            else if (yesterdayMerit <= WarnAtMost)
            {
                steps.Add(new OpeningSystemStep(OpeningSystemStepKind.Window, "Cảnh báo! Cảnh báo!\n\nĐiểm Công đức hôm qua đang âm."));
                steps.Add(new OpeningSystemStep(OpeningSystemStepKind.Window,
                    "Đây là hệ thống tích đức\nkhông phải hệ thống phản diện,\nđề nghị Ký chủ cố gắng hơn."));
            }
            else
            {
                steps.Add(new OpeningSystemStep(OpeningSystemStepKind.Window,
                    "Chia buồn vì cô gái tối qua nhé Ký chủ...\n\nMà chúc Ký chủ suôn sẻ hơn vào hôm nay."));
            }

            steps.Add(new OpeningSystemStep(OpeningSystemStepKind.CloseWindow));
            return steps;
        }

        /// <summary>
        /// Day 3, the last day (user 2026-12-13, DL-623; Claude's lines, PROPOSED): by day 2's Merit, which also decided day 2's test score
        /// (reached = the high score), plus "today is the last day".
        /// </summary>
        private static IReadOnlyList<OpeningSystemStep> DayThree(int yesterdayMerit)
        {
            var steps = new List<OpeningSystemStep> { new OpeningSystemStep(OpeningSystemStepKind.QuickChime) };
            if (yesterdayMerit >= CheerAtLeast)
            {
                steps.Add(new OpeningSystemStep(OpeningSystemStepKind.Window,
                    "Chúc mừng Ký chủ đạt điểm cao.\n\nHôm nay là ngày cuối,\nhãy về đích thật đẹp nào."));
            }
            else if (yesterdayMerit <= WarnAtMost)
            {
                steps.Add(new OpeningSystemStep(OpeningSystemStepKind.Window, "Cảnh báo! Cảnh báo!\n\nĐiểm Công đức hôm qua đang âm."));
                steps.Add(new OpeningSystemStep(OpeningSystemStepKind.Window,
                    "Hôm nay là ngày cuối rồi,\nđề nghị Ký chủ cố gắng hơn."));
            }
            else
            {
                steps.Add(new OpeningSystemStep(OpeningSystemStepKind.Window,
                    "Điểm thi không như ý nhỉ...\n\nNgày cuối rồi, Ký chủ gỡ lại đi."));
            }

            steps.Add(new OpeningSystemStep(OpeningSystemStepKind.CloseWindow));
            return steps;
        }

        public void Tick()
        {
            if (!_pending || _scene.IsPlaying || !_isFree())
            {
                return;
            }

            _pending = false;
            HasPlayed = _scene.Start();
        }

        /// <summary>Ends the window at once (tests, dev tools). False when it is not playing.</summary>
        public bool Skip() => _scene.Skip();

        public void Dispose() => _scene.Dispose();
    }
}
