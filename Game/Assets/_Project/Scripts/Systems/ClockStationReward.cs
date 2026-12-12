using System;
using System.Collections.Generic;
using CongQuaExpress.Core;

namespace CongQuaExpress.Systems
{
    /// <summary>
    /// Anh Hưng's reward "+1 ga" (user 2026-12-13, DAY2_PLAN §3.4; how it plays PROPOSED, after the real Metro line 1):
    /// <list type="bullet">
    /// <item><b>Day 2:</b> winning the clock game (<c>D2_HUNG_CLOCK_FIXED</c> set on day 2) grants one station hold
    /// (<see cref="TrainJourney.GrantHold"/>): the next time the train would move on, it "waits for a signal" instead. When the hold is
    /// used, the "Hệ thống Tích Đức" window says so (fast, in the next free play).</item>
    /// <item><b>Day 3:</b> with the flag the day starts one station earlier, at <see cref="TrainJourney.BonusStartStation"/>
    /// (<see cref="BonusStationOn"/>; the host builds the journey with <see cref="TrainJourney.StationsFor"/>).</item>
    /// </list>
    /// Plain C#; built and ticked by the <see cref="StorySystemsHost"/>.
    /// </summary>
    public sealed class ClockStationReward : IDisposable
    {
        public const string HeldMessage = "Tàu dừng chờ tín hiệu.\n\nNhờ chiếc đồng hồ của Anh Hưng,\nKý chủ có thêm 1 ga. (+1 ga)";

        private readonly IStoryState _story;
        private readonly TrainJourney _journey;
        private readonly Func<int> _day;
        private readonly Func<bool> _isFree;
        private readonly OpeningSystemFlow _notice;
        private bool _noticePending;

        /// <param name="isFree">True in free play (the host: Gameplay mode, no input lock, no dialogue, no Investigate).</param>
        /// <param name="view">The system window; null = no notice (tests).</param>
        public ClockStationReward(IStoryState story, TrainJourney journey, Func<int> currentDay, IGameState gameState = null,
            IOpeningSystemView view = null, Func<bool> isFree = null)
        {
            _story = story ?? throw new ArgumentNullException(nameof(story));
            _journey = journey ?? throw new ArgumentNullException(nameof(journey));
            _day = currentDay ?? throw new ArgumentNullException(nameof(currentDay));
            _isFree = isFree ?? (() => true);
            if (gameState != null && view != null)
            {
                _notice = new OpeningSystemFlow(gameState, view, Script());
            }

            _story.FlagChanged += OnFlagChanged;
            _journey.StationHeld += OnStationHeld;
        }

        /// <summary>True when the day starts at <see cref="TrainJourney.BonusStartStation"/>: day 3 after the clock was fixed.</summary>
        public static bool BonusStationOn(int day, bool clockFixed) => day == 3 && clockFixed;

        /// <summary>True once the day 2 hold has been granted.</summary>
        public bool HoldGranted { get; private set; }

        public static IReadOnlyList<OpeningSystemStep> Script() => new[]
        {
            new OpeningSystemStep(OpeningSystemStepKind.FastChime),
            new OpeningSystemStep(OpeningSystemStepKind.Window, HeldMessage),
            new OpeningSystemStep(OpeningSystemStepKind.CloseWindow),
        };

        public void Tick()
        {
            if (_noticePending && _notice != null && !_notice.IsPlaying && _isFree())
            {
                _noticePending = !_notice.Start();
            }
        }

        public void Dispose()
        {
            _story.FlagChanged -= OnFlagChanged;
            _journey.StationHeld -= OnStationHeld;
            _notice?.Dispose();
        }

        private void OnFlagChanged(StoryFlagChangedArgs args)
        {
            if (HoldGranted || args.Flag != StoryFlags.HungClockFixed || !args.NewValue || _day() != 2)
            {
                return;
            }

            HoldGranted = true;
            _journey.GrantHold(1);
        }

        private void OnStationHeld(int station) => _noticePending = true;
    }
}
