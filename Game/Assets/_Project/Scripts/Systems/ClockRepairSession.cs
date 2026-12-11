using System;

namespace CongQuaExpress.Systems
{
    /// <summary>The three stages of Anh Hưng's clock repair, in order (user 2026-11-29).</summary>
    public enum ClockRepairStage
    {
        Gears = 0,
        Oil = 1,
        Hands = 2,
        Done = 3,
    }

    /// <summary>Tunable values of the clock repair (user 2026-11-29); defaults as approved, kept in one place for balancing.</summary>
    [Serializable]
    public sealed class ClockRepairSettings
    {
        /// <summary>Stage 2 (oiling, DL-522).</summary>
        public OilSettings Oil = new OilSettings();

        /// <summary>Stage 3 countdown in seconds (0 = none).</summary>
        public float HandsTimeLimitSeconds = ClockPuzzle.DefaultTimeLimitSeconds;

        /// <summary>Stage 3 tolerance in minutes (user 2026-12-11, DL-574: a little looser, ±1; was the exact minute, DL-524).</summary>
        public float HandsToleranceMinutes = 1f;

        /// <summary>Hands linkage (user 2026-12-11, DL-574: an odd amount instead of DL-525's 1/3 and −2×; both hands turn the same
        /// way; values PROPOSED): dragging the minute hand turns the hour hand 0.45 as far (5 minutes = 30° → 13.5°, no round step);
        /// dragging the hour hand turns the minute hand 1.6× as far. Just alternating the hands takes about 17 drags (was 11). The
        /// product must not be 1 (the hands would lock).</summary>
        public float HandsMinuteDragMovesHour = 0.45f;

        /// <summary>See <see cref="HandsMinuteDragMovesHour"/>.</summary>
        public float HandsHourDragMovesMinute = 1.6f;

        /// <summary>Stage 3: how far the hour hand may stand from its place on a win (PROPOSED, DL-525: 6° = one minute tick).</summary>
        public float HandsHourToleranceDegrees = 8f; // DL-574: a bit looser (12° was too easy), was 6° (ClockPuzzle.DefaultHourToleranceDegrees)
    }

    /// <summary>
    /// One run of the clock repair: gear assembly (<see cref="GearLevelCount"/> levels) → oiling → clock
    /// hands, then the result. Every puzzle is created up front; <see cref="CompleteStage"/> moves on once the current one is solved.
    /// Plain C#, no Unity objects.
    /// </summary>
    public sealed class ClockRepairSession
    {
        private readonly GearPuzzle[] _gearLevels;

        public ClockRepairSession(GearPuzzle[] gearLevels, OilPuzzle oil, ClockPuzzle hands,
            ClockRepairStage start = ClockRepairStage.Gears, int startGearLevel = 0)
        {
            if (gearLevels == null || gearLevels.Length == 0 || Array.IndexOf(gearLevels, null) >= 0)
            {
                throw new ArgumentException("At least one gear level is needed.", nameof(gearLevels));
            }

            _gearLevels = gearLevels;
            Oil = oil ?? throw new ArgumentNullException(nameof(oil));
            Hands = hands ?? throw new ArgumentNullException(nameof(hands));
            Stage = start < ClockRepairStage.Gears || start > ClockRepairStage.Hands ? ClockRepairStage.Gears : start;
            GearLevel = Stage == ClockRepairStage.Gears ? Math.Max(0, Math.Min(startGearLevel, gearLevels.Length - 1)) : 0;
            FirstStage = Stage;
        }

        /// <summary>A session with the three gear levels, the oiling and a random clock start.</summary>
        public static ClockRepairSession Create(int seed, ClockRepairSettings settings = null, ClockRepairStage start = ClockRepairStage.Gears,
            int startGearLevel = 0)
        {
            settings = settings ?? new ClockRepairSettings();
            var levels = new GearPuzzle[GearPuzzle.LevelCount];
            for (int i = 0; i < levels.Length; i++)
            {
                levels[i] = GearPuzzle.CreateLevel(i);
            }

            return new ClockRepairSession(levels, OilPuzzle.CreateDefault(settings.Oil),
                ClockPuzzle.Random(seed, settings.HandsToleranceMinutes, settings.HandsTimeLimitSeconds,
                    settings.HandsMinuteDragMovesHour, settings.HandsHourDragMovesMinute, settings.HandsHourToleranceDegrees), start, startGearLevel);
        }

        /// <summary>The current gear level's puzzle.</summary>
        public GearPuzzle Gears => _gearLevels[GearLevel];

        /// <summary>0-based gear level.</summary>
        public int GearLevel { get; private set; }

        public int GearLevelCount => _gearLevels.Length;

        public OilPuzzle Oil { get; }

        public ClockPuzzle Hands { get; }

        public ClockRepairStage Stage { get; private set; }

        /// <summary>The stage this run started at (later stages when earlier ones were cleared on a previous try).</summary>
        public ClockRepairStage FirstStage { get; }

        public bool IsComplete => Stage == ClockRepairStage.Done;

        /// <summary>1-based number of the current stage for the header ("Bước 2/3").</summary>
        public int StageNumber => Math.Min((int)Stage + 1, 3);

        public bool IsCurrentStageSolved
        {
            get
            {
                switch (Stage)
                {
                    case ClockRepairStage.Gears: return Gears.IsSolved;
                    case ClockRepairStage.Oil: return Oil.IsSolved;
                    case ClockRepairStage.Hands: return Hands.IsSolved;
                    default: return true;
                }
            }
        }

        /// <summary>Moves on when the current puzzle is solved: the next gear level, else the next stage. True when it moved.</summary>
        public bool CompleteStage()
        {
            if (IsComplete || !IsCurrentStageSolved)
            {
                return false;
            }

            if (Stage == ClockRepairStage.Gears && GearLevel < _gearLevels.Length - 1)
            {
                GearLevel++;
                return true;
            }

            Stage++;
            return true;
        }
    }
}
