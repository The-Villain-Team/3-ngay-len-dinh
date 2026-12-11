using System;
using UnityEngine;

namespace CongQuaExpress.Systems
{
    /// <summary>
    /// Model of Anh Hưng's clock mini game (user 2026-11-28, DL-517). Plain C#, no Unity objects.
    /// <list type="bullet">
    /// <item>The hour hand stands at <see cref="Minutes"/> (0 – 720 on a 12-hour dial). Dragging one hand turns the other by a fixed
    /// ratio (<see cref="MinuteDragMovesHour"/>, <see cref="HourDragMovesMinute"/>). The default is a real clock's linkage (1/12 and 12×):
    /// both hands always show one time. The clock repair uses a skewed linkage (user 2026-12-11, DL-574: 0.45 and 1.6×, same direction; was 1/3 and −2×), so the two hands
    /// drift apart and both must be set; any ratio pair whose product is not 1 can reach every position, so the puzzle stays winnable.</item>
    /// <item>Goal: set the time Anh Hưng asks for (<see cref="TargetMinutes"/>). It counts when, on release, the minute hand is within
    /// <see cref="ToleranceMinutes"/> of the asked minute and the hour hand within <see cref="HourToleranceDegrees"/> of where it belongs
    /// (PROPOSED: 6°, the gap between two minute ticks). The minute hand snaps to a whole minute on release.</item>
    /// <item>Stage 3 of the clock repair (user 2026-11-29): an optional countdown (<see cref="TimeLimitSeconds"/>, default 40 s,
    /// 0 = none). It starts with <see cref="StartTimer"/> (after the instructions), stops on a win or <see cref="StopTimer"/>, and the
    /// puzzle is lost (<see cref="IsTimedOut"/>, the hands no longer move) when it reaches zero first.</item>
    /// </list>
    /// Angles are degrees clockwise from 12 o'clock.
    /// </summary>
    public sealed class ClockPuzzle
    {
        public const float MinutesPerDial = 720f;

        /// <summary>Hands countdown (user 2026-12-11: about 40 s, was 60 s; configurable through <see cref="ClockRepairSettings"/>).</summary>
        public const float DefaultTimeLimitSeconds = 40f;

        /// <summary>Times Anh Hưng may ask for (PROPOSED).</summary>
        public static readonly int[] RequestTimes = { 10 * 60 + 10, 3 * 60 + 45, 7 * 60 + 25, 4 * 60 + 50, 8 * 60 + 35, 1 * 60 + 20 };

        /// <summary>A real clock: dragging the minute hand turns the hour hand 1/12 as far.</summary>
        public const float RealMinuteDragMovesHour = 1f / 12f;

        /// <summary>A real clock: dragging the hour hand turns the minute hand 12× as far.</summary>
        public const float RealHourDragMovesMinute = 12f;

        /// <summary>Default hour hand tolerance in degrees (PROPOSED, DL-525: one minute tick = 6°, i.e. ±12 minutes of hour hand travel).</summary>
        public const float DefaultHourToleranceDegrees = 6f;

        private const float Epsilon = 0.001f;

        // Degrees the minute hand stands away from where the hour hand says it should be (always 0 with a real linkage).
        private float _minuteOffset;
        private readonly float _offsetPerMinuteDrag;
        private readonly float _offsetPerHourDrag;

        public ClockPuzzle(int targetMinutes, float startMinutes, float toleranceMinutes = 2f, float timeLimitSeconds = 0f,
            float minuteDragMovesHour = RealMinuteDragMovesHour, float hourDragMovesMinute = RealHourDragMovesMinute,
            float hourToleranceDegrees = DefaultHourToleranceDegrees)
        {
            IsRealLinkage = Mathf.Abs(minuteDragMovesHour - RealMinuteDragMovesHour) < 0.0001f
                && Mathf.Abs(hourDragMovesMinute - RealHourDragMovesMinute) < 0.001f;
            if (!IsRealLinkage && Mathf.Abs(1f - minuteDragMovesHour * hourDragMovesMinute) < 0.01f)
            {
                throw new ArgumentException("Hand ratios whose product is 1 lock the hands together; the time could not be set.",
                    nameof(hourDragMovesMinute));
            }

            TargetMinutes = (int)Wrap(targetMinutes);
            Minutes = Wrap(startMinutes);
            ToleranceMinutes = Mathf.Max(0f, toleranceMinutes);
            TimeLimitSeconds = Mathf.Max(0f, timeLimitSeconds);
            RemainingSeconds = TimeLimitSeconds;
            MinuteDragMovesHour = IsRealLinkage ? RealMinuteDragMovesHour : minuteDragMovesHour;
            HourDragMovesMinute = IsRealLinkage ? RealHourDragMovesMinute : hourDragMovesMinute;
            HourToleranceDegrees = Mathf.Max(0f, hourToleranceDegrees);
            // The hour hand turning d degrees turns a real minute hand 12·d; the offset is what the linkage adds on top of that.
            _offsetPerMinuteDrag = IsRealLinkage ? 0f : 1f - 12f * MinuteDragMovesHour;
            _offsetPerHourDrag = IsRealLinkage ? 0f : HourDragMovesMinute - 12f;
        }

        /// <summary>A puzzle with a requested time from <see cref="RequestTimes"/> and a start time at least 2 hours away from it
        /// (both hands start showing that one time, like a normal clock).</summary>
        public static ClockPuzzle Random(int seed, float toleranceMinutes = 2f, float timeLimitSeconds = 0f,
            float minuteDragMovesHour = RealMinuteDragMovesHour, float hourDragMovesMinute = RealHourDragMovesMinute,
            float hourToleranceDegrees = DefaultHourToleranceDegrees)
        {
            var random = new System.Random(seed);
            int target = RequestTimes[random.Next(RequestTimes.Length)];
            var puzzle = new ClockPuzzle(target, target + 120 + random.Next(0, 8 * 60), toleranceMinutes, timeLimitSeconds,
                minuteDragMovesHour, hourDragMovesMinute, hourToleranceDegrees);
            // With a skewed linkage, skip the starts where setting one hand and then the other already wins (DL-525).
            for (int tries = 0; tries < 50 && !puzzle.IsRealLinkage && puzzle.WinsInTwoDrags(); tries++)
            {
                puzzle = new ClockPuzzle(target, target + 120 + random.Next(0, 8 * 60), toleranceMinutes, timeLimitSeconds,
                    minuteDragMovesHour, hourDragMovesMinute, hourToleranceDegrees);
            }

            return puzzle;
        }

        /// <summary>True when one hand alone, or "hour hand right, then minute hand right" (or the other order), would already win
        /// (DL-574: the one-drag case, where the hand that follows lands inside its tolerance, is checked too).</summary>
        private bool WinsInTwoDrags()
        {
            float minuteSlack = ToleranceMinutes * 6f + 3f; // the snap on release forgives up to half a minute
            float hourSlack = HourToleranceDegrees + Mathf.Abs(MinuteDragMovesHour) * 3f;

            float hourFirst = DeltaAngle(HourHandAngle, TargetHourHandAngle);
            float thenMinute = DeltaAngle(MinuteHandAngle + HourDragMovesMinute * hourFirst, TargetMinuteHandAngle);
            if (Mathf.Abs(thenMinute) <= minuteSlack || Mathf.Abs(DeltaAngle(0f, MinuteDragMovesHour * thenMinute)) <= hourSlack)
            {
                return true;
            }

            float minuteFirst = DeltaAngle(MinuteHandAngle, TargetMinuteHandAngle);
            float thenHour = DeltaAngle(HourHandAngle + MinuteDragMovesHour * minuteFirst, TargetHourHandAngle);
            return Mathf.Abs(thenHour) <= hourSlack || Mathf.Abs(DeltaAngle(0f, HourDragMovesMinute * thenHour)) <= minuteSlack; // a 2× turn can come full circle
        }

        /// <summary>Degrees the hour hand turns per degree the minute hand is dragged.</summary>
        public float MinuteDragMovesHour { get; }

        /// <summary>Degrees the minute hand turns per degree the hour hand is dragged.</summary>
        public float HourDragMovesMinute { get; }

        /// <summary>The 1/12 – 12× linkage of a real clock: both hands always show one time.</summary>
        public bool IsRealLinkage { get; }

        /// <summary>How far (degrees) the hour hand may stand from its target angle on a win.</summary>
        public float HourToleranceDegrees { get; }

        public float TargetMinuteHandAngle => TargetMinutes % 60 * 6f;

        public float TargetHourHandAngle => TargetMinutes / MinutesPerDial * 360f;

        public int TargetMinutes { get; }

        public float Minutes { get; private set; }

        public float ToleranceMinutes { get; }

        public bool IsSolved { get; private set; }

        /// <summary>Countdown length in seconds; 0 = no time limit.</summary>
        public float TimeLimitSeconds { get; }

        public float RemainingSeconds { get; private set; }

        public bool IsTimerRunning { get; private set; }

        /// <summary>The countdown reached zero before the clock was set: the puzzle is lost.</summary>
        public bool IsTimedOut { get; private set; }

        /// <summary>Solved or timed out: the hands no longer move.</summary>
        public bool IsOver => IsSolved || IsTimedOut;

        /// <summary>Starts the countdown (call when the player begins, after the instructions). No effect without a limit or when over.</summary>
        public void StartTimer()
        {
            if (TimeLimitSeconds > 0f && !IsOver)
            {
                IsTimerRunning = true;
            }
        }

        /// <summary>Stops the countdown where it is (the player gave up or left).</summary>
        public void StopTimer() => IsTimerRunning = false;

        /// <summary>Runs the countdown. True on the tick it reaches zero (the puzzle is lost).</summary>
        public bool Tick(float deltaTime)
        {
            if (!IsTimerRunning || deltaTime <= 0f || float.IsNaN(deltaTime))
            {
                return false;
            }

            RemainingSeconds = Mathf.Max(0f, RemainingSeconds - deltaTime);
            if (RemainingSeconds > 0f)
            {
                return false;
            }

            IsTimerRunning = false;
            IsTimedOut = true;
            return true;
        }

        public float MinuteHandAngle => WrapDegrees(Minutes % 60f * 6f + _minuteOffset);

        public float HourHandAngle => Minutes / MinutesPerDial * 360f;

        /// <summary>Turns the minute hand by <paramref name="degrees"/> (clockwise positive); the hour hand follows by
        /// <see cref="MinuteDragMovesHour"/>.</summary>
        public void TurnMinuteHand(float degrees)
        {
            if (!IsOver && !float.IsNaN(degrees))
            {
                Minutes = Wrap(Minutes + degrees * MinuteDragMovesHour * 2f);
                _minuteOffset = WrapDegrees(_minuteOffset + degrees * _offsetPerMinuteDrag);
            }
        }

        /// <summary>Turns the hour hand by <paramref name="degrees"/>; the minute hand moves <see cref="HourDragMovesMinute"/>× as far.</summary>
        public void TurnHourHand(float degrees)
        {
            if (!IsOver && !float.IsNaN(degrees))
            {
                Minutes = Wrap(Minutes + degrees * 2f);
                _minuteOffset = WrapDegrees(_minuteOffset + degrees * _offsetPerHourDrag);
            }
        }

        /// <summary>The player let go of a hand: snaps the minute hand to a whole minute and checks the goal. True when solved.</summary>
        public bool Release()
        {
            if (IsSolved)
            {
                return true;
            }

            if (IsTimedOut)
            {
                return false;
            }

            if (IsRealLinkage)
            {
                Minutes = Wrap(Mathf.Round(Minutes));
            }
            else
            {
                TurnMinuteHand(Mathf.Round(MinuteHandAngle / 6f) * 6f - MinuteHandAngle);
            }

            IsSolved = MinuteHandErrorMinutes() <= ToleranceMinutes + Epsilon
                && Mathf.Abs(DeltaAngle(HourHandAngle, TargetHourHandAngle)) <= HourToleranceDegrees + Epsilon;
            if (IsSolved)
            {
                IsTimerRunning = false;
            }

            return IsSolved;
        }

        /// <summary>Minutes between the minute hand and the asked minute, around the dial (0 – 30).</summary>
        public float MinuteHandErrorMinutes() => Mathf.Abs(DeltaAngle(MinuteHandAngle, TargetMinuteHandAngle)) / 6f;

        /// <summary>Minutes between the hour hand's time and the target, around the dial (0 – 360).</summary>
        public float DistanceToTarget()
        {
            float difference = Math.Abs(Minutes - TargetMinutes) % MinutesPerDial;
            return Math.Min(difference, MinutesPerDial - difference);
        }

        /// <summary>"h:mm" on a 12-hour dial (0 shows as 12).</summary>
        public static string Format(float minutes)
        {
            int total = Mathf.RoundToInt(Wrap(minutes)) % (int)MinutesPerDial;
            int hour = total / 60;
            return $"{(hour == 0 ? 12 : hour)}:{total % 60:00}";
        }

        /// <summary>Signed smallest difference <paramref name="to"/> − <paramref name="from"/> in degrees (−180 – 180].</summary>
        public static float DeltaAngle(float from, float to)
        {
            float delta = (to - from) % 360f;
            if (delta > 180f) delta -= 360f;
            if (delta <= -180f) delta += 360f;
            return delta;
        }

        private static float WrapDegrees(float degrees)
        {
            float wrapped = degrees % 360f;
            return wrapped < 0f ? wrapped + 360f : wrapped;
        }

        private static float Wrap(float minutes)
        {
            float wrapped = minutes % MinutesPerDial;
            return wrapped < 0f ? wrapped + MinutesPerDial : wrapped;
        }
    }
}
