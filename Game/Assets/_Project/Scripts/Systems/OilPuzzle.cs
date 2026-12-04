using System;
using System.Collections.Generic;
using UnityEngine;

namespace CongQuaExpress.Systems
{
    /// <summary>One oil hole of <see cref="OilPuzzle"/>: fixed, or on a turning wheel (it moves in a circle).</summary>
    [Serializable]
    public sealed class OilPoint
    {
        public OilPoint(Vector2 centre, int bandMin, int bandMax, float orbitRadius = 0f, float orbitDegreesPerSecond = 0f, float phaseDegrees = 0f)
        {
            Centre = centre;
            BandMin = Mathf.Max(1, bandMin);
            BandMax = Mathf.Max(BandMin, bandMax);
            OrbitRadius = Mathf.Max(0f, orbitRadius);
            OrbitDegreesPerSecond = orbitDegreesPerSecond;
            PhaseDegrees = phaseDegrees;
        }

        /// <summary>Hole position (fixed hole) or wheel centre (moving hole), UI units.</summary>
        public Vector2 Centre { get; }

        /// <summary>Drops needed: the level must end between these (inclusive).</summary>
        public int BandMin { get; }

        public int BandMax { get; }

        /// <summary>0 = fixed hole.</summary>
        public float OrbitRadius { get; }

        /// <summary>Positive = counter-clockwise.</summary>
        public float OrbitDegreesPerSecond { get; }

        public float PhaseDegrees { get; }

        public bool Moves => OrbitRadius > 0f;

        public Vector2 PositionAt(float time)
        {
            if (!Moves)
            {
                return Centre;
            }

            float angle = (PhaseDegrees + OrbitDegreesPerSecond * time) * Mathf.Deg2Rad;
            return Centre + new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * OrbitRadius;
        }
    }

    /// <summary>Tunable values of <see cref="OilPuzzle"/> (DL-522, PROPOSED).</summary>
    [Serializable]
    public sealed class OilSettings
    {
        /// <summary>A drop counts for a hole within this distance of the spout.</summary>
        public float CatchRadius = 32f;

        /// <summary>Holding starts the flow: the first drop after this delay…</summary>
        public float FirstDropDelay = 0.35f;

        /// <summary>…then drops come faster and faster (oil warms up in the spout).</summary>
        public float StartInterval = 0.38f;

        public float IntervalStep = 0.04f;

        public float MinInterval = 0.14f;

        /// <summary>A hole whose level is in its band and gets no drop for this long is done.</summary>
        public float SettleSeconds = 0.6f;

        /// <summary>An overfilled hole spills; wiping it takes this long, then it is empty again.</summary>
        public float WipeSeconds = 1.4f;
    }

    /// <summary>What one <see cref="OilPuzzle.Tick"/> produced.</summary>
    public struct OilTickEvents
    {
        /// <summary>A drop left the spout this tick.</summary>
        public bool DropFell;

        /// <summary>Hole that caught the drop, or −1 (missed).</summary>
        public int DropLandedOn;

        /// <summary>Hole that overflowed this tick, or −1.</summary>
        public int Spilled;

        /// <summary>Hole that became done this tick, or −1.</summary>
        public int Done;

        public bool JustSolved;
    }

    /// <summary>
    /// Stage 2 of Anh Hưng's clock repair: oiling (user 2026-11-29: replaces the pendulum, DL-522). Plain C#, no Unity objects.
    /// <list type="bullet">
    /// <item>The movement squeaks: every oil hole needs a number of drops within its band (a gauge shows it).</item>
    /// <item>Holding the mouse button pours: the first drop after a short delay, then faster and faster. Drops fall at the spout; a
    /// hole within <see cref="OilSettings.CatchRadius"/> catches it, otherwise it is wasted.</item>
    /// <item>Some holes sit on turning wheels: they only catch while passing under the spout.</item>
    /// <item>A hole whose level is in the band and that gets no drop for a moment is done. One drop over the band spills: the hole
    /// is wiped clean (empty, unusable for a moment) and must be filled again.</item>
    /// </list>
    /// No time limit. Solved when every hole is done.
    /// </summary>
    public sealed class OilPuzzle
    {
        private readonly OilPoint[] _points;
        private readonly int[] _levels;
        private readonly bool[] _done;
        private readonly float[] _wipe;
        private readonly float[] _sinceDrop;
        private float _nextDrop;
        private int _dropsThisPour;
        private bool _wasPouring;

        public OilPuzzle(IReadOnlyList<OilPoint> points, OilSettings settings = null)
        {
            if (points == null || points.Count == 0) throw new ArgumentException("At least one oil hole is needed.", nameof(points));
            _points = new OilPoint[points.Count];
            for (int i = 0; i < points.Count; i++)
            {
                _points[i] = points[i] ?? throw new ArgumentException("Null oil hole.", nameof(points));
            }

            Settings = settings ?? new OilSettings();
            _levels = new int[_points.Length];
            _done = new bool[_points.Length];
            _wipe = new float[_points.Length];
            _sinceDrop = new float[_points.Length];
            for (int i = 0; i < _sinceDrop.Length; i++)
            {
                _sinceDrop[i] = float.MaxValue;
            }
        }

        /// <summary>Pitch radius of a turning wheel = its hole's orbit + this rim (the view draws the wheel this size).</summary>
        public const float WheelRim = 38f;

        /// <summary>Radius of the movement plate the default holes sit on (UI units, centred on 0, 0).</summary>
        public const float PlateRadius = 345f;

        /// <summary>
        /// The clock movement (PROPOSED, DL-523 / DL-524): two fixed pivots and three holes on a train of meshed wheels. Big wheel A
        /// drives B, B drives C; meshed wheels turn the opposite way, the smaller one faster (speed × radius is the same along the
        /// train).
        /// </summary>
        public static OilPuzzle CreateDefault(OilSettings settings = null)
        {
            const float speedA = 36f;
            const float rA = 135f, rB = 85f, rC = 72f;
            Vector2 a = new Vector2(-70f, 50f);
            Vector2 b = a + Polar(rA + rB, -35f);
            Vector2 c = b + Polar(rB + rC, 55f);
            float speedB = -speedA * rA / rB;
            float speedC = -speedB * rB / rC;
            return new OilPuzzle(new[]
            {
                new OilPoint(new Vector2(-210f, -150f), 3, 4),
                new OilPoint(new Vector2(-10f, 245f), 5, 6),
                new OilPoint(a, 2, 3, rA - WheelRim, speedA, 90f),
                new OilPoint(b, 4, 5, rB - WheelRim, speedB, 200f),
                new OilPoint(c, 3, 4, rC - WheelRim, speedC, 0f),
            }, settings);
        }

        private static Vector2 Polar(float length, float degrees)
        {
            float radians = degrees * Mathf.Deg2Rad;
            return new Vector2(Mathf.Cos(radians), Mathf.Sin(radians)) * length;
        }

        public OilSettings Settings { get; }

        public int PointCount => _points.Length;

        /// <summary>Seconds since the start (moves the wheels).</summary>
        public float Time { get; private set; }

        public bool IsSolved { get; private set; }

        public OilPoint Point(int index) => _points[index];

        public int Level(int index) => _levels[index];

        public bool IsDone(int index) => _done[index];

        /// <summary>Spilled and being wiped.</summary>
        public bool IsWiping(int index) => _wipe[index] > 0f;

        public int DoneCount
        {
            get
            {
                int count = 0;
                foreach (bool done in _done)
                {
                    count += done ? 1 : 0;
                }

                return count;
            }
        }

        public Vector2 PositionOf(int index) => _points[index].PositionAt(Time);

        /// <param name="pouring">The mouse button is held over the work area.</param>
        /// <param name="spout">Where the drops fall (UI units, same space as the holes).</param>
        public OilTickEvents Tick(float deltaTime, bool pouring, Vector2 spout)
        {
            var events = new OilTickEvents { DropLandedOn = -1, Spilled = -1, Done = -1 };
            if (deltaTime <= 0f || float.IsNaN(deltaTime) || IsSolved)
            {
                return events;
            }

            Time += deltaTime;
            for (int i = 0; i < _points.Length; i++)
            {
                _sinceDrop[i] += deltaTime;
                if (_wipe[i] > 0f)
                {
                    _wipe[i] -= deltaTime;
                    if (_wipe[i] <= 0f)
                    {
                        _wipe[i] = 0f;
                        _levels[i] = 0;
                    }
                }
            }

            if (pouring && !_wasPouring)
            {
                _nextDrop = Settings.FirstDropDelay;
                _dropsThisPour = 0;
            }

            _wasPouring = pouring;
            if (pouring)
            {
                _nextDrop -= deltaTime;
                if (_nextDrop <= 0f)
                {
                    events.DropFell = true;
                    _dropsThisPour++;
                    _nextDrop += Mathf.Max(Settings.MinInterval, Settings.StartInterval - Settings.IntervalStep * _dropsThisPour);
                    int hole = HoleUnder(spout);
                    if (hole >= 0)
                    {
                        events.DropLandedOn = hole;
                        _sinceDrop[hole] = 0f;
                        _levels[hole]++;
                        if (_levels[hole] > _points[hole].BandMax)
                        {
                            _wipe[hole] = Settings.WipeSeconds;
                            events.Spilled = hole;
                        }
                    }
                }
            }

            for (int i = 0; i < _points.Length; i++)
            {
                if (!_done[i] && _wipe[i] <= 0f && _sinceDrop[i] >= Settings.SettleSeconds && _levels[i] >= _points[i].BandMin
                    && _levels[i] <= _points[i].BandMax)
                {
                    _done[i] = true;
                    events.Done = i;
                }
            }

            if (DoneCount == _points.Length)
            {
                IsSolved = true;
                events.JustSolved = true;
            }

            return events;
        }

        /// <summary>The nearest open hole (not done, not being wiped) within the catch radius of <paramref name="spout"/>, or −1: where
        /// a drop would land now.</summary>
        public int HoleUnder(Vector2 spout)
        {
            int best = -1;
            float bestDistance = Settings.CatchRadius;
            for (int i = 0; i < _points.Length; i++)
            {
                if (_done[i] || _wipe[i] > 0f)
                {
                    continue;
                }

                float distance = Vector2.Distance(PositionOf(i), spout);
                if (distance <= bestDistance)
                {
                    best = i;
                    bestDistance = distance;
                }
            }

            return best;
        }
    }
}
