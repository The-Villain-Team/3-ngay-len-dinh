using System;
using System.Collections.Generic;
using UnityEngine;

namespace CongQuaExpress.Systems
{
    /// <summary>What flies at the hero in the phone game (DL-521).</summary>
    public enum PhoneGameObjectKind
    {
        /// <summary>The monster's fireball, aimed at the hero. A swinging sword cuts it.</summary>
        Skill,

        /// <summary>A falling rock. The sword passes through it: dodge with A / D.</summary>
        Rock,
    }

    /// <summary>The difficulty band of the 20 s run (user 2026-11-30: 5 s easy, 10 s harder, 5 s "quỷ dữ").</summary>
    public enum PhoneGamePhase
    {
        Easy,
        Hard,
        Hell,
    }

    /// <summary>One thing in flight. Positions are field units (see <see cref="PhoneSwordGame"/>).</summary>
    public sealed class PhoneGameObject
    {
        internal PhoneGameObject(int id, PhoneGameObjectKind kind, Vector2 position, Vector2 velocity, float radius)
        {
            Id = id;
            Kind = kind;
            Position = position;
            Velocity = velocity;
            Radius = radius;
        }

        public int Id { get; }
        public PhoneGameObjectKind Kind { get; }
        public Vector2 Position { get; internal set; }
        public Vector2 Velocity { get; }
        public float Radius { get; }
        public bool Cuttable => Kind == PhoneGameObjectKind.Skill;
    }

    /// <summary>
    /// The game on the kid's phone (Day 3, user 2026-11-30, DL-521). Plain C# so it can be tested; <c>UI/PhoneGameView</c> draws it and
    /// feeds the input. The field is <see cref="FieldWidth"/> × <see cref="FieldHeight"/> units, origin bottom-left. The hero stands on
    /// the ground and moves left / right (A / D); the sword hand points from <see cref="SwordPivot"/> toward the mouse. A monster at the
    /// top throws fireballs (cut them with a swing) and drops rocks (dodge them). Three lives (user), a short invulnerability after a hit;
    /// surviving <see cref="Duration"/> seconds wins. All numbers below are PROPOSED (OPEN_QUESTIONS ST-20).
    /// </summary>
    public sealed class PhoneSwordGame
    {
        public const float FieldWidth = 16f;
        public const float FieldHeight = 9f;
        public const float Duration = 20f;
        public const float EasyEnd = 5f;
        public const float HardEnd = 15f;
        public const int StartLives = 3;

        public const float HeroSpeed = 8.5f;
        public const float HeroBodyY = 1.2f;
        public const float HeroRadius = 0.55f;
        public const float HeroMinX = 0.7f;
        public const float HeroMaxX = FieldWidth - 0.7f;
        public const float SwordLength = 2.6f;
        public const float SwordHandY = 1.7f;

        /// <summary>The sword tip must move at least this fast (units / s) to cut; a sword held still does not block.</summary>
        public const float MinCutTipSpeed = 4f;

        /// <summary>Extra reach around the blade when testing a cut.</summary>
        public const float BladeThickness = 0.2f;

        public const float InvulnerableSeconds = 1f;
        public const float MonsterY = 7.9f;

        private const float StepSeconds = 1f / 120f;
        private const float SkillRadius = 0.38f;
        private const float RockRadius = 0.5f;

        private readonly System.Random _random;
        private readonly List<PhoneGameObject> _objects = new List<PhoneGameObject>();
        private Vector2 _lastTip;
        private float _nextSkill;
        private float _nextRock;
        private int _nextId;
        private float _monsterPhase;

        /// <param name="seed">Spawn randomness.</param>
        /// <param name="spawning">False = nothing spawns on its own (tests use <see cref="Spawn"/>).</param>
        public PhoneSwordGame(int seed, bool spawning = true)
        {
            _random = new System.Random(seed);
            Spawning = spawning;
            HeroX = FieldWidth / 2f;
            Lives = StartLives;
            Aim = new Vector2(HeroX + 1f, SwordHandY + 1f);
            _lastTip = SwordTip;
            _nextSkill = 0.8f;
            _nextRock = 1.6f;
            _monsterPhase = (float)_random.NextDouble() * Mathf.PI * 2f;
            MonsterX = FieldWidth / 2f;
        }

        public bool Spawning { get; }
        public float Elapsed { get; private set; }
        public float TimeLeft => Mathf.Max(0f, Duration - Elapsed);
        public int Lives { get; private set; }
        public float HeroX { get; private set; }
        public float MonsterX { get; private set; }
        public Vector2 Aim { get; private set; }
        public float InvulnerableLeft { get; private set; }
        public int Cuts { get; private set; }
        public int Hits { get; private set; }
        public bool IsOver => Won || Lost;
        public bool Won { get; private set; }
        public bool Lost => Lives <= 0;
        public IReadOnlyList<PhoneGameObject> Objects => _objects;

        /// <summary>Raised for each object the sword cuts (the view shows a slash).</summary>
        public event Action<PhoneGameObject> ObjectCut;

        /// <summary>Raised when the hero is hit.</summary>
        public event Action HeroHit;

        public PhoneGamePhase Phase => PhaseAt(Elapsed);

        public Vector2 HeroBody => new Vector2(HeroX, HeroBodyY);

        public Vector2 SwordPivot => new Vector2(HeroX, SwordHandY);

        public Vector2 SwordTip
        {
            get
            {
                Vector2 direction = Aim - SwordPivot;
                if (direction.sqrMagnitude < 0.0001f)
                {
                    direction = Vector2.up;
                }

                return SwordPivot + direction.normalized * SwordLength;
            }
        }

        public static PhoneGamePhase PhaseAt(float elapsed) =>
            elapsed < EasyEnd ? PhoneGamePhase.Easy : elapsed < HardEnd ? PhoneGamePhase.Hard : PhoneGamePhase.Hell;

        /// <summary>Seconds between fireballs (in "quỷ dữ" some come as a spread of three).</summary>
        public static float SkillInterval(PhoneGamePhase phase) => phase == PhoneGamePhase.Easy ? 1.3f : phase == PhoneGamePhase.Hard ? 0.75f : 0.45f;

        public static float SkillSpeed(PhoneGamePhase phase) => phase == PhoneGamePhase.Easy ? 5f : phase == PhoneGamePhase.Hard ? 7f : 9.5f;

        /// <summary>Seconds between rocks.</summary>
        public static float RockInterval(PhoneGamePhase phase) => phase == PhoneGamePhase.Easy ? 2f : phase == PhoneGamePhase.Hard ? 1.15f : 0.65f;

        public static float RockSpeed(PhoneGamePhase phase) => phase == PhoneGamePhase.Easy ? 6f : phase == PhoneGamePhase.Hard ? 8f : 10.5f;

        /// <summary>Advances the game.</summary>
        /// <param name="deltaTime">Seconds (split into small steps so fast objects cannot skip the blade).</param>
        /// <param name="move">-1 = left (A), +1 = right (D), 0 = stand.</param>
        /// <param name="aim">The mouse in field units (may be outside the field).</param>
        public void Tick(float deltaTime, float move, Vector2 aim)
        {
            if (IsOver || deltaTime <= 0f)
            {
                return;
            }

            move = Mathf.Clamp(move, -1f, 1f);
            int steps = Mathf.Max(1, Mathf.CeilToInt(deltaTime / StepSeconds));
            float dt = deltaTime / steps;
            Vector2 startAim = Aim;
            for (int i = 0; i < steps && !IsOver; i++)
            {
                Aim = Vector2.Lerp(startAim, aim, (i + 1f) / steps);
                Step(dt, move);
            }
        }

        /// <summary>Puts an object in flight (tests; the game spawns its own when <see cref="Spawning"/>).</summary>
        public PhoneGameObject Spawn(PhoneGameObjectKind kind, Vector2 position, Vector2 velocity)
        {
            var spawned = new PhoneGameObject(_nextId++, kind, position, velocity, kind == PhoneGameObjectKind.Skill ? SkillRadius : RockRadius);
            _objects.Add(spawned);
            return spawned;
        }

        private void Step(float dt, float move)
        {
            Elapsed += dt;
            HeroX = Mathf.Clamp(HeroX + move * HeroSpeed * dt, HeroMinX, HeroMaxX);
            InvulnerableLeft = Mathf.Max(0f, InvulnerableLeft - dt);
            MoveMonster(dt);

            Vector2 tip = SwordTip;
            bool swinging = (tip - _lastTip).magnitude / dt >= MinCutTipSpeed;
            _lastTip = tip;

            for (int i = _objects.Count - 1; i >= 0; i--)
            {
                PhoneGameObject current = _objects[i];
                current.Position += current.Velocity * dt;
                if (current.Cuttable && swinging && DistanceToBlade(current.Position) <= current.Radius + BladeThickness)
                {
                    _objects.RemoveAt(i);
                    Cuts++;
                    ObjectCut?.Invoke(current);
                    continue;
                }

                if ((current.Position - HeroBody).magnitude <= current.Radius + HeroRadius)
                {
                    _objects.RemoveAt(i);
                    if (InvulnerableLeft <= 0f)
                    {
                        Lives--;
                        Hits++;
                        InvulnerableLeft = InvulnerableSeconds;
                        HeroHit?.Invoke();
                    }

                    continue;
                }

                if (current.Position.y < -1f || current.Position.x < -2f || current.Position.x > FieldWidth + 2f)
                {
                    _objects.RemoveAt(i);
                }
            }

            if (Lost)
            {
                _objects.Clear();
                return;
            }

            if (Elapsed >= Duration)
            {
                Won = true;
                _objects.Clear();
                return;
            }

            if (Spawning)
            {
                SpawnByTime();
            }
        }

        private void MoveMonster(float dt)
        {
            float speed = Phase == PhoneGamePhase.Easy ? 0.9f : Phase == PhoneGamePhase.Hard ? 1.5f : 2.3f;
            _monsterPhase += speed * dt;
            MonsterX = FieldWidth / 2f + Mathf.Sin(_monsterPhase) * (FieldWidth / 2f - 2f);
        }

        private void SpawnByTime()
        {
            PhoneGamePhase phase = Phase;
            if (Elapsed >= _nextSkill)
            {
                float speed = SkillSpeed(phase);
                Vector2 from = new Vector2(MonsterX, MonsterY - 0.8f);
                Vector2 toHero = (HeroBody - from).normalized;
                Spawn(PhoneGameObjectKind.Skill, from, toHero * speed);
                if (phase == PhoneGamePhase.Hell && _random.NextDouble() < 0.35)
                {
                    Spawn(PhoneGameObjectKind.Skill, from, Rotate(toHero, 18f) * speed);
                    Spawn(PhoneGameObjectKind.Skill, from, Rotate(toHero, -18f) * speed);
                }

                _nextSkill = Elapsed + SkillInterval(phase);
            }

            if (Elapsed >= _nextRock)
            {
                float speed = RockSpeed(phase);
                // Half of the rocks fall near the hero, so standing still is never safe.
                float x = _random.NextDouble() < 0.5
                    ? HeroX + (float)(_random.NextDouble() * 3.0 - 1.5)
                    : (float)(_random.NextDouble() * (FieldWidth - 2f) + 1f);
                Spawn(PhoneGameObjectKind.Rock, new Vector2(Mathf.Clamp(x, 0.8f, FieldWidth - 0.8f), FieldHeight + 0.6f), Vector2.down * speed);
                _nextRock = Elapsed + RockInterval(phase);
            }
        }

        private float DistanceToBlade(Vector2 point)
        {
            Vector2 a = SwordPivot;
            Vector2 b = SwordTip;
            Vector2 ab = b - a;
            float t = Mathf.Clamp01(Vector2.Dot(point - a, ab) / ab.sqrMagnitude);
            return (point - (a + ab * t)).magnitude;
        }

        private static Vector2 Rotate(Vector2 v, float degrees)
        {
            float r = degrees * Mathf.Deg2Rad;
            float c = Mathf.Cos(r);
            float s = Mathf.Sin(r);
            return new Vector2(v.x * c - v.y * s, v.x * s + v.y * c);
        }
    }
}
