using System;
using UnityEngine;

namespace CongQuaExpress.Systems
{
    /// <summary>
    /// Model of Anh Hưng's clock mini game (user 2026-11-28, DL-517). Plain C#, no Unity objects.
    /// <list type="bullet">
    /// <item>Both hands show one time (<see cref="Minutes"/>, 0 – 720 on a 12-hour dial). Dragging the minute hand moves the hour hand
    /// with it; dragging the hour hand moves the minute hand 12× as fast (a real clock's linkage).</item>
    /// <item>Goal: set the time Anh Hưng asks for (<see cref="TargetMinutes"/>). It counts when the hands are released within
    /// <see cref="ToleranceMinutes"/> of it (PROPOSED: 2 minutes; the time is rounded to a whole minute on release).</item>
    /// </list>
    /// Angles are degrees clockwise from 12 o'clock.
    /// </summary>
    public sealed class ClockPuzzle
    {
        public const float MinutesPerDial = 720f;

        /// <summary>Times Anh Hưng may ask for (PROPOSED).</summary>
        public static readonly int[] RequestTimes = { 10 * 60 + 10, 3 * 60 + 45, 7 * 60 + 25, 4 * 60 + 50, 8 * 60 + 35, 1 * 60 + 20 };

        public ClockPuzzle(int targetMinutes, float startMinutes, float toleranceMinutes = 2f)
        {
            TargetMinutes = (int)Wrap(targetMinutes);
            Minutes = Wrap(startMinutes);
            ToleranceMinutes = Mathf.Max(0f, toleranceMinutes);
        }

        /// <summary>A puzzle with a requested time from <see cref="RequestTimes"/> and a start time at least 2 hours away from it.</summary>
        public static ClockPuzzle Random(int seed)
        {
            var random = new System.Random(seed);
            int target = RequestTimes[random.Next(RequestTimes.Length)];
            int start = target + 120 + random.Next(0, 8 * 60);
            return new ClockPuzzle(target, start);
        }

        public int TargetMinutes { get; }

        public float Minutes { get; private set; }

        public float ToleranceMinutes { get; }

        public bool IsSolved { get; private set; }

        public float MinuteHandAngle => Minutes % 60f / 60f * 360f;

        public float HourHandAngle => Minutes / MinutesPerDial * 360f;

        /// <summary>Turns the minute hand by <paramref name="degrees"/> (clockwise positive); the hour hand follows at 1/12 speed.</summary>
        public void TurnMinuteHand(float degrees)
        {
            if (!IsSolved && !float.IsNaN(degrees))
            {
                Minutes = Wrap(Minutes + degrees / 360f * 60f);
            }
        }

        /// <summary>Turns the hour hand by <paramref name="degrees"/>; the minute hand moves 12× as far.</summary>
        public void TurnHourHand(float degrees)
        {
            if (!IsSolved && !float.IsNaN(degrees))
            {
                Minutes = Wrap(Minutes + degrees / 360f * MinutesPerDial);
            }
        }

        /// <summary>The player let go of a hand: rounds to a whole minute and checks the goal. True when solved.</summary>
        public bool Release()
        {
            if (IsSolved)
            {
                return true;
            }

            Minutes = Wrap(Mathf.Round(Minutes));
            IsSolved = DistanceToTarget() <= ToleranceMinutes;
            return IsSolved;
        }

        /// <summary>Minutes between the shown time and the target, around the dial (0 – 360).</summary>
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

        private static float Wrap(float minutes)
        {
            float wrapped = minutes % MinutesPerDial;
            return wrapped < 0f ? wrapped + MinutesPerDial : wrapped;
        }
    }
}
