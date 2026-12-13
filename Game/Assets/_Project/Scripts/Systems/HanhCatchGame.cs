using System;
using System.Collections.Generic;
using UnityEngine;

namespace CongQuaExpress.Systems
{
    /// <summary>What falls in Cô Hạnh's catch game (DL-610). The first three are hers (catch them); the rest must not be caught.</summary>
    public enum HanhCatchKind
    {
        RiceBox,
        Fruit,
        WaterBottle,
        BananaPeel,
        EmptyCan,
        Slipper,

        /// <summary>A mouse that wriggles as it falls and now and then dashes sideways; catching it makes Cô Hạnh scream (user 2026-12-13).</summary>
        Rat,
    }

    /// <summary>One falling item (field units).</summary>
    public sealed class HanhCatchItem
    {
        internal HanhCatchItem(int id, HanhCatchKind kind, Vector2 position, float speed)
        {
            Id = id;
            Kind = kind;
            Position = position;
            Speed = speed;
        }

        public int Id { get; }
        public HanhCatchKind Kind { get; }
        public Vector2 Position { get; internal set; }
        public float Speed { get; }

        /// <summary>Sideways drift from a train jolt (units / s), fading out.</summary>
        public float DriftX { get; internal set; }

        /// <summary>Mouse only: seconds until its next sudden dash, seconds left of the current dash, and its direction.</summary>
        internal float NextDashIn;
        internal float DashLeft;
        internal float DashDirection;

        /// <summary>True while a mouse dashes sideways.</summary>
        public bool Dashing => DashLeft > 0f;

        public bool IsHers => HanhCatchGame.IsHers(Kind);
    }

    /// <summary>
    /// Cô Hạnh's catch game (DL-610, user 2026-12-13: a short, symbolic "hứng đồ rớt" with things that must NOT be caught). Plain C#;
    /// <c>UI/HanhCatchView</c> draws it and feeds the mouse x. Field <see cref="FieldWidth"/> × <see cref="FieldHeight"/>, origin
    /// bottom-left; the bag slides along the bottom under the mouse.
    /// <list type="bullet">
    /// <item><see cref="Duration"/> s, items fall faster over time. Her things (rice box, fruit, water bottle): <see cref="HerItemCount"/>;
    /// catch at least <see cref="CatchToWin"/>. Litter (banana peel, empty can) and a stranger's slipper come from
    /// <see cref="LitterFrom"/> s on; catching one costs a heart, <see cref="StartHearts"/> hearts, none left = lost at once.</item>
    /// <item>In the last seconds (<see cref="DenseFrom"/>) items come in pairs close together. <see cref="RatCount"/> mice wriggle
    /// sideways as they fall; catching one also costs a heart (and Cô Hạnh screams).</item>
    /// <item>Train jolts at random moments, NO warning (user 2026-12-13: "giật nhiều hơn", "không cảnh báo"), every
    /// <see cref="JoltGapMin"/> – <see cref="JoltGapMax"/> s, random direction, push every falling item sideways. Mice dash sideways
    /// without notice every <see cref="RatDashGapMin"/> – <see cref="RatDashGapMax"/> s.</item>
    /// </list>
    /// All numbers PROPOSED (tune after a playtest).
    /// </summary>
    public sealed class HanhCatchGame
    {
        public const float FieldWidth = 16f;
        public const float FieldHeight = 9f;
        public const float Duration = 20f;
        public const int HerItemCount = 14;
        public const int LitterCount = 10;
        public const int RatCount = 3;
        public const int CatchToWin = 11;
        public const int StartHearts = 3;
        public const float LitterFrom = 5f;
        public const float DenseFrom = 15f;
        /// <summary>Seconds between jolts (random in this range; the first after the first gap).</summary>
        public const float JoltGapMin = 1.4f;
        public const float JoltGapMax = 2.6f;
        public const float JoltDrift = 4f;
        public const float DriftFade = 2.5f;

        public const float BagY = 1f;
        public const float BagHalfWidth = 0.95f;
        public const float ItemRadius = 0.4f;
        public const float SpawnY = FieldHeight + 0.5f;
        public const float StartSpeed = 4.2f;
        public const float EndSpeed = 7.6f;

        /// <summary>Sideways wriggle of a falling mouse: amplitude (units / s) and rate (rad / s).</summary>
        public const float RatWiggleSpeed = 3.2f;
        public const float RatWiggleRate = 5f;

        /// <summary>A mouse's sudden dash: speed (units / s), length (s) and the random gap before each one (s).</summary>
        public const float RatDashSpeed = 9f;
        public const float RatDashSeconds = 0.25f;
        public const float RatDashGapMin = 0.5f;
        public const float RatDashGapMax = 1.3f;

        /// <summary>The last item leaves the top this long before the end, so it can still land.</summary>
        private const float LastSpawnBeforeEnd = 2f;

        private readonly System.Random _random;
        private readonly List<HanhCatchItem> _falling = new List<HanhCatchItem>();
        private readonly List<(float at, HanhCatchKind kind, float x)> _schedule = new List<(float, HanhCatchKind, float)>();
        private readonly List<float> _jolts = new List<float>();
        private int _nextId;

        /// <param name="spawning">False = nothing falls on its own (tests use <see cref="Drop"/>).</param>
        public HanhCatchGame(int seed, bool spawning = true)
        {
            _random = new System.Random(seed);
            BagX = FieldWidth / 2f;
            Hearts = StartHearts;
            for (float at = NextJoltGap(); at < Duration - 0.5f; at += NextJoltGap())
            {
                _jolts.Add(at);
            }

            if (spawning)
            {
                BuildSchedule();
            }
        }

        public float Elapsed { get; private set; }
        public float TimeLeft => Mathf.Max(0f, Duration - Elapsed);
        public float BagX { get; private set; }
        public int Hearts { get; private set; }
        public int Caught { get; private set; }
        public int Missed { get; private set; }
        public int LitterCaught { get; private set; }
        public int RatsCaught { get; private set; }
        public IReadOnlyList<HanhCatchItem> Falling => _falling;
        public bool Won { get; private set; }
        public bool Lost { get; private set; }
        public bool IsOver => Won || Lost;

        /// <summary>Why the game was lost; empty otherwise.</summary>
        public string LoseReason { get; private set; } = string.Empty;

        /// <summary>When the jolts come (seconds from the start), in order. Random per game; nothing announces them.</summary>
        public IReadOnlyList<float> JoltSchedule => _jolts;

        /// <summary>Jolts so far.</summary>
        public int Jolts { get; private set; }

        public event Action<HanhCatchItem> ItemCaught;
        public event Action<HanhCatchItem> ItemMissed;
        public event Action Jolted;

        public static bool IsHers(HanhCatchKind kind) =>
            kind == HanhCatchKind.RiceBox || kind == HanhCatchKind.Fruit || kind == HanhCatchKind.WaterBottle;

        /// <summary>Fall speed at a moment of the game (faster later).</summary>
        public static float SpeedAt(float elapsed) => Mathf.Lerp(StartSpeed, EndSpeed, Mathf.Clamp01(elapsed / Duration));

        /// <summary>Puts an item in the air (tests).</summary>
        public HanhCatchItem Drop(HanhCatchKind kind, float x, float y = SpawnY, float? speed = null)
        {
            var item = new HanhCatchItem(_nextId++, kind, new Vector2(x, y), speed ?? SpeedAt(Elapsed));
            if (kind == HanhCatchKind.Rat)
            {
                item.NextDashIn = DashGap();
            }

            _falling.Add(item);
            return item;
        }

        public void GiveUp()
        {
            if (!IsOver)
            {
                Lose("Bỏ cuộc rồi...");
            }
        }

        /// <param name="pointerX">The mouse x in field units (the bag follows it at once, clamped to the field).</param>
        public void Tick(float deltaTime, float pointerX)
        {
            if (IsOver || !(deltaTime > 0f))
            {
                return;
            }

            BagX = Mathf.Clamp(pointerX, BagHalfWidth, FieldWidth - BagHalfWidth);
            Elapsed += deltaTime;
            SpawnDue();
            UpdateJolts();

            for (int i = _falling.Count - 1; i >= 0; i--)
            {
                HanhCatchItem item = _falling[i];
                float previousY = item.Position.y;
                float wriggle = item.Kind == HanhCatchKind.Rat ? RatSideways(item, deltaTime) : 0f;
                float x = Mathf.Clamp(item.Position.x + (item.DriftX + wriggle) * deltaTime, ItemRadius, FieldWidth - ItemRadius);
                item.DriftX = Mathf.MoveTowards(item.DriftX, 0f, DriftFade * deltaTime);
                item.Position = new Vector2(x, previousY - item.Speed * deltaTime);

                // Caught when it crosses the bag's mouth this frame while above the bag.
                if (previousY >= BagY && item.Position.y <= BagY && Mathf.Abs(item.Position.x - BagX) <= BagHalfWidth + ItemRadius * 0.5f)
                {
                    _falling.RemoveAt(i);
                    Catch(item);
                    if (IsOver)
                    {
                        return;
                    }

                    continue;
                }

                if (item.Position.y < -ItemRadius)
                {
                    _falling.RemoveAt(i);
                    if (item.IsHers)
                    {
                        Missed++;
                    }

                    ItemMissed?.Invoke(item);
                }
            }

            if (Elapsed >= Duration)
            {
                if (Caught >= CatchToWin)
                {
                    Won = true;
                }
                else
                {
                    Lose("Rơi mất nhiều đồ của cô quá...");
                }

                _falling.Clear();
            }
        }

        private void Catch(HanhCatchItem item)
        {
            if (item.IsHers)
            {
                Caught++;
                ItemCaught?.Invoke(item);
                return;
            }

            LitterCaught++;
            if (item.Kind == HanhCatchKind.Rat)
            {
                RatsCaught++;
            }

            Hearts--;
            ItemCaught?.Invoke(item);
            if (Hearts <= 0)
            {
                Lose("Hứng toàn rác thôi...");
                _falling.Clear();
            }
        }

        private void UpdateJolts()
        {
            while (_jolts.Count > Jolts && Elapsed >= _jolts[Jolts])
            {
                Jolts++;
                float direction = _random.NextDouble() < 0.5 ? -1f : 1f;
                foreach (HanhCatchItem item in _falling)
                {
                    item.DriftX += direction * JoltDrift;
                }

                Jolted?.Invoke();
            }
        }

        private float NextJoltGap() => JoltGapMin + (float)_random.NextDouble() * (JoltGapMax - JoltGapMin);

        private float DashGap() => RatDashGapMin + (float)_random.NextDouble() * (RatDashGapMax - RatDashGapMin);

        /// <summary>A mouse's sideways speed this frame: a wriggle, and now and then a sudden dash (no warning).</summary>
        private float RatSideways(HanhCatchItem rat, float deltaTime)
        {
            if (rat.DashLeft > 0f)
            {
                rat.DashLeft -= deltaTime;
                if (rat.DashLeft <= 0f)
                {
                    rat.NextDashIn = DashGap();
                }

                return rat.DashDirection * RatDashSpeed;
            }

            rat.NextDashIn -= deltaTime;
            if (rat.NextDashIn <= 0f)
            {
                rat.DashLeft = RatDashSeconds;
                // Toward the open side when near a wall, else random.
                rat.DashDirection = rat.Position.x < 3f ? 1f : rat.Position.x > FieldWidth - 3f ? -1f : (_random.NextDouble() < 0.5 ? -1f : 1f);
            }

            return Mathf.Sin(Elapsed * RatWiggleRate + rat.Id) * RatWiggleSpeed;
        }

        private void SpawnDue()
        {
            while (_schedule.Count > 0 && _schedule[0].at <= Elapsed)
            {
                (float _, HanhCatchKind kind, float x) = _schedule[0];
                _schedule.RemoveAt(0);
                Drop(kind, x);
            }
        }

        private void BuildSchedule()
        {
            float lastSpawn = Duration - LastSpawnBeforeEnd;
            var hers = new List<float>();
            // Her things: spread over the whole game; from DenseFrom on, some come in pairs with litter.
            for (int i = 0; i < HerItemCount; i++)
            {
                hers.Add(Mathf.Lerp(0.6f, lastSpawn, i / (float)(HerItemCount - 1)) + (float)(_random.NextDouble() * 0.3 - 0.15));
            }

            var litter = new List<float>();
            for (int i = 0; i < LitterCount; i++)
            {
                litter.Add(Mathf.Lerp(LitterFrom, lastSpawn, i / (float)(LitterCount - 1)) + (float)(_random.NextDouble() * 0.4 - 0.2));
            }

            float previousX = FieldWidth / 2f;
            foreach (float at in hers)
            {
                float x = RandomX(previousX, 3f, 8f);
                previousX = x;
                _schedule.Add((at, (HanhCatchKind)_random.Next(0, 3), x));
            }

            foreach (float at in litter)
            {
                // Litter falls near the last item of hers before it (a real choice); in the dense end exactly beside it.
                (float at, HanhCatchKind kind, float x) near = _schedule[0];
                foreach ((float at, HanhCatchKind kind, float x) entry in _schedule)
                {
                    if (IsHers(entry.kind) && entry.at <= at)
                    {
                        near = entry;
                    }
                }

                float gap = at >= DenseFrom ? 1.6f : 2.6f + (float)_random.NextDouble() * 2f;
                float side = _random.NextDouble() < 0.5 ? -1f : 1f;
                float x = near.x + side * gap;
                if (x < 1f || x > FieldWidth - 1f)
                {
                    x = near.x - side * gap;
                }

                HanhCatchKind kind = (HanhCatchKind)_random.Next(3, 6); // banana peel, can, slipper
                float when = at >= DenseFrom ? near.at + 0.05f : at;
                _schedule.Add((Mathf.Max(LitterFrom, when), kind, Mathf.Clamp(x, 1f, FieldWidth - 1f)));
            }

            for (int i = 0; i < RatCount; i++)
            {
                float at = Mathf.Lerp(LitterFrom + 2f, lastSpawn - 1f, (i + 0.5f) / RatCount) + (float)(_random.NextDouble() - 0.5);
                _schedule.Add((at, HanhCatchKind.Rat, 2f + (float)_random.NextDouble() * (FieldWidth - 4f)));
            }

            _schedule.Sort((a, b) => a.at.CompareTo(b.at));
        }

        private float RandomX(float previous, float minJump, float maxJump)
        {
            for (int tries = 0; tries < 8; tries++)
            {
                float jump = minJump + (float)_random.NextDouble() * (maxJump - minJump);
                float x = previous + (_random.NextDouble() < 0.5 ? -jump : jump);
                if (x >= 1.2f && x <= FieldWidth - 1.2f)
                {
                    return x;
                }
            }

            return 1.2f + (float)_random.NextDouble() * (FieldWidth - 2.4f);
        }

        private void Lose(string reason)
        {
            Lost = true;
            LoseReason = reason;
        }
    }
}
