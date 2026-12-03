using System;
using System.Collections.Generic;
using UnityEngine;

namespace CongQuaExpress.Systems
{
    /// <summary>Gear sizes of <see cref="GearPuzzle"/>.</summary>
    public enum GearSize
    {
        Tiny = 0,
        Small = 1,
        Medium = 2,
        Large = 3,
    }

    /// <summary>What the gear train (or one output) is doing right now.</summary>
    public enum GearTestResult
    {
        /// <summary>The output turns the way its pawl allows (all outputs, for the whole train).</summary>
        Engaged,

        /// <summary>An output turns, but the wrong way: its pawl only slips over the ratchet teeth.</summary>
        WrongDirection,

        /// <summary>The output does not turn: no meshed chain reaches it from the crank.</summary>
        NotConnected,

        /// <summary>Nothing turns: two gears overlap, or two meshed paths force a gear both ways.</summary>
        Jammed,
    }

    /// <summary>One shaft: a fixed gear (crank, output) or an empty shaft that takes any loose gear.</summary>
    public readonly struct GearShaft
    {
        public GearShaft(Vector2 position, bool isFixed, GearSize size = GearSize.Medium)
        {
            Position = position;
            IsFixed = isFixed;
            Size = size;
        }

        /// <summary>Layout position (UI units).</summary>
        public Vector2 Position { get; }

        public bool IsFixed { get; }

        /// <summary>Size of a fixed gear (ignored for empty shafts).</summary>
        public GearSize Size { get; }
    }

    /// <summary>State of the train, with each shaft's turn and each output's own state.</summary>
    public readonly struct GearTestReport
    {
        public GearTestReport(GearTestResult result, int[] spin, GearTestResult[] outputs)
        {
            Result = result;
            Spin = spin;
            Outputs = outputs;
        }

        /// <summary>Whole train: Jammed, else Engaged when every output is, else WrongDirection when any output turns the wrong way,
        /// else NotConnected.</summary>
        public GearTestResult Result { get; }

        /// <summary>Per shaft: +1 clockwise, −1 counter-clockwise, 0 still. When jammed, the gears that try to move are marked ±1
        /// (the view shakes them).</summary>
        public int[] Spin { get; }

        /// <summary>Per output (same order as <see cref="GearPuzzle.OutputIndices"/>).</summary>
        public GearTestResult[] Outputs { get; }
    }

    /// <summary>
    /// Stage 1 of Anh Hưng's clock repair (user 2026-11-29; made harder the same day, DL-522). Put loose gears on empty shafts so the
    /// always-turning crank drives every output gear the way its one-way pawl allows. The train is live (<see cref="Report"/> is
    /// re-evaluated on every change) and a level is solved after all outputs ran engaged for <see cref="EngageSeconds"/>.
    /// Geometry decides everything; nothing of it is written on screen:
    /// <list type="bullet">
    /// <item>Two gears mesh when their radii add up to the distance between their shafts; meshed gears turn opposite ways.</item>
    /// <item>Radii that add up to more than the distance overlap and jam the train (if it reaches them); less = no contact.</item>
    /// <item>Two meshed paths that disagree on a gear's direction jam the train.</item>
    /// </list>
    /// So a shaft has no fixed size: the right gear depends on its neighbours. Levels 2 and 3 have two outputs that need opposite
    /// directions. Each level has exactly one working set of gears (checked by <c>ClockRepairTests</c>). Plain C#, no Unity objects.
    /// </summary>
    public sealed class GearPuzzle
    {
        /// <summary>Levels played (user 2026-11-30, DL-524: levels 1 and 2 only). <see cref="CreateLevel"/> still builds level 3 (index 2)
        /// in case it comes back; it is not played and not checked by the tests while this is 2.</summary>
        public const int LevelCount = 2;

        /// <summary>Seconds every output must run engaged before the level counts as solved.</summary>
        public const float EngageSeconds = 1.5f;

        /// <summary>How far (UI units) radii + radii may differ from the shaft distance and still mesh.</summary>
        public const float MeshTolerance = 0.5f;

        /// <summary>Pitch radius per <see cref="GearSize"/> (UI units).</summary>
        public static readonly float[] Radius = { 45f, 60f, 75f, 90f };

        private readonly GearShaft[] _shafts;
        private readonly int[] _outputs;
        private readonly int[] _required;
        private readonly GearSize[] _pieces;
        private readonly int[] _pieceShaft;
        private float _engagedTime;

        /// <param name="shafts">All shafts; index <paramref name="driver"/> is the crank.</param>
        /// <param name="outputs">Fixed shafts with a pawl.</param>
        /// <param name="requiredSpins">Per output: +1 = must turn clockwise, −1 = counter-clockwise.</param>
        /// <param name="pieces">The loose gears.</param>
        /// <param name="driver">The crank shaft (fixed).</param>
        /// <param name="driverSpin">+1 = the crank turns clockwise.</param>
        public GearPuzzle(IReadOnlyList<GearShaft> shafts, IReadOnlyList<int> outputs, IReadOnlyList<int> requiredSpins,
            IReadOnlyList<GearSize> pieces, int driver = 0, int driverSpin = 1)
        {
            if (shafts == null) throw new ArgumentNullException(nameof(shafts));
            if (outputs == null || outputs.Count == 0) throw new ArgumentException("At least one output is needed.", nameof(outputs));
            if (requiredSpins == null || requiredSpins.Count != outputs.Count) throw new ArgumentException("One direction per output.", nameof(requiredSpins));
            if (pieces == null) throw new ArgumentNullException(nameof(pieces));
            _shafts = new GearShaft[shafts.Count];
            for (int i = 0; i < shafts.Count; i++)
            {
                _shafts[i] = shafts[i];
            }

            if (driver < 0 || driver >= _shafts.Length || !_shafts[driver].IsFixed) throw new ArgumentException("Driver must be a fixed shaft.");
            _outputs = new int[outputs.Count];
            _required = new int[outputs.Count];
            for (int i = 0; i < outputs.Count; i++)
            {
                int output = outputs[i];
                if (output < 0 || output >= _shafts.Length || !_shafts[output].IsFixed || output == driver)
                {
                    throw new ArgumentException("Outputs must be fixed shafts other than the crank.");
                }

                _outputs[i] = output;
                _required[i] = requiredSpins[i] >= 0 ? 1 : -1;
            }

            _pieces = new GearSize[pieces.Count];
            _pieceShaft = new int[pieces.Count];
            for (int i = 0; i < pieces.Count; i++)
            {
                _pieces[i] = pieces[i];
                _pieceShaft[i] = -1;
            }

            DriverIndex = driver;
            DriverSpin = driverSpin >= 0 ? 1 : -1;
            Report = Evaluate();
        }

        /// <summary>
        /// The three levels (0 – 2), designed with a solver (PROPOSED): crank on the left turning clockwise.
        /// <list type="number">
        /// <item>One output (clockwise); 5 empty shafts; loose: large, tiny, large, medium, small. Solution: three gears.</item>
        /// <item>Two outputs: minute wheel counter-clockwise, hour wheel clockwise; 6 empty shafts; 6 loose gears. Four gears.</item>
        /// <item>Two outputs: minute wheel clockwise, hour wheel counter-clockwise; 8 empty shafts; 7 loose gears. Five gears.</item>
        /// </list>
        /// </summary>
        public static GearPuzzle CreateLevel(int level)
        {
            switch (level)
            {
                case 0:
                    return new GearPuzzle(
                        Shafts(true, -260f, -7f, false, -136.59f, 47.73f, false, -50.39f, 170.49f, false, -7.69f, 42.42f, true, 80.90f, -38.52f,
                            false, -214.90f, 157.70f, false, -101.91f, -54.26f),
                        new[] { 4 }, new[] { 1 },
                        new[] { GearSize.Large, GearSize.Tiny, GearSize.Large, GearSize.Medium, GearSize.Small });
                case 1:
                    return new GearPuzzle(
                        Shafts(true, -310f, -18.91f, false, -171.54f, 38.78f, false, -106.11f, 156.86f, true, 23.54f, 194.50f,
                            false, -24.65f, -36.39f, false, 28.06f, -160.68f, true, -82.41f, -207.55f, false, -179.88f, -93.54f,
                            false, 88.50f, -39.96f),
                        new[] { 3, 6 }, new[] { -1, 1 },
                        new[] { GearSize.Medium, GearSize.Large, GearSize.Tiny, GearSize.Small, GearSize.Large, GearSize.Medium });
                default:
                    return new GearPuzzle(
                        Shafts(true, -330f, 10.92f, false, -283.22f, 153.44f, false, -151.31f, 182.15f, false, -46.63f, 190.30f,
                            true, 66.24f, 149.55f, false, -147.77f, 47.20f, false, -71.02f, -98.87f, true, -189.29f, -213.92f,
                            false, -1.15f, 15.54f, false, -319.05f, -138.68f, false, 170.18f, 89.57f),
                        new[] { 4, 7 }, new[] { 1, -1 },
                        new[] { GearSize.Medium, GearSize.Small, GearSize.Medium, GearSize.Large, GearSize.Tiny, GearSize.Medium, GearSize.Medium });
            }
        }

        public int ShaftCount => _shafts.Length;

        public int PieceCount => _pieces.Length;

        public int DriverIndex { get; }

        public int DriverSpin { get; }

        public int OutputCount => _outputs.Length;

        public IReadOnlyList<int> OutputIndices => _outputs;

        /// <summary>The direction output <paramref name="output"/> (0-based, not a shaft index) must turn.</summary>
        public int RequiredSpin(int output) => _required[output];

        /// <summary>What the train does with the gears as they are now (updated on every change).</summary>
        public GearTestReport Report { get; private set; }

        public bool IsSolved { get; private set; }

        public GearShaft Shaft(int index) => _shafts[index];

        public GearSize Piece(int index) => _pieces[index];

        public bool IsOutput(int shaft) => Array.IndexOf(_outputs, shaft) >= 0;

        /// <summary>The shaft a loose gear sits on, or −1 (in the tray).</summary>
        public int ShaftOfPiece(int piece) => _pieceShaft[piece];

        /// <summary>The loose gear on an empty shaft, or −1.</summary>
        public int PieceOnShaft(int shaft)
        {
            for (int i = 0; i < _pieceShaft.Length; i++)
            {
                if (_pieceShaft[i] == shaft)
                {
                    return i;
                }
            }

            return -1;
        }

        /// <summary>The size of the gear on a shaft (fixed or placed), or null when it is empty.</summary>
        public GearSize? GearOn(int shaft)
        {
            if (_shafts[shaft].IsFixed)
            {
                return _shafts[shaft].Size;
            }

            int piece = PieceOnShaft(shaft);
            return piece < 0 ? (GearSize?)null : _pieces[piece];
        }

        /// <summary>Puts a loose gear on an empty, free shaft (moving it from where it was). False when not allowed.</summary>
        public bool Place(int piece, int shaft)
        {
            if (IsSolved || piece < 0 || piece >= _pieces.Length || shaft < 0 || shaft >= _shafts.Length || _shafts[shaft].IsFixed)
            {
                return false;
            }

            int occupant = PieceOnShaft(shaft);
            if (occupant >= 0 && occupant != piece)
            {
                return false;
            }

            _pieceShaft[piece] = shaft;
            Changed();
            return true;
        }

        /// <summary>Puts a placed gear back into the tray.</summary>
        public void Remove(int piece)
        {
            if (!IsSolved && piece >= 0 && piece < _pieces.Length && _pieceShaft[piece] >= 0)
            {
                _pieceShaft[piece] = -1;
                Changed();
            }
        }

        /// <summary>Removes every placed gear (back to the tray).</summary>
        public void Clear()
        {
            if (IsSolved)
            {
                return;
            }

            for (int i = 0; i < _pieceShaft.Length; i++)
            {
                _pieceShaft[i] = -1;
            }

            Changed();
        }

        /// <summary>The level is solved once every output stayed engaged for <see cref="EngageSeconds"/>. True on that tick.</summary>
        public bool Tick(float deltaTime)
        {
            if (IsSolved || deltaTime <= 0f || float.IsNaN(deltaTime))
            {
                return false;
            }

            if (Report.Result != GearTestResult.Engaged)
            {
                _engagedTime = 0f;
                return false;
            }

            _engagedTime += deltaTime;
            IsSolved = _engagedTime >= EngageSeconds;
            return IsSolved;
        }

        /// <summary>What the train does with the current gears (pure; <see cref="Report"/> caches it).</summary>
        public GearTestReport Evaluate()
        {
            int count = _shafts.Length;
            var meshes = new List<int>[count];
            var overlaps = new bool[count];
            for (int a = 0; a < count; a++)
            {
                meshes[a] = new List<int>();
            }

            for (int a = 0; a < count; a++)
            {
                GearSize? sizeA = GearOn(a);
                if (sizeA == null)
                {
                    continue;
                }

                for (int b = a + 1; b < count; b++)
                {
                    GearSize? sizeB = GearOn(b);
                    if (sizeB == null)
                    {
                        continue;
                    }

                    float distance = Vector2.Distance(_shafts[a].Position, _shafts[b].Position);
                    float reach = Radius[(int)sizeA.Value] + Radius[(int)sizeB.Value];
                    if (Mathf.Abs(reach - distance) <= MeshTolerance)
                    {
                        meshes[a].Add(b);
                        meshes[b].Add(a);
                    }
                    else if (reach > distance)
                    {
                        overlaps[a] = overlaps[b] = true;
                    }
                }
            }

            var spin = new int[count];
            var queue = new Queue<int>();
            spin[DriverIndex] = DriverSpin;
            queue.Enqueue(DriverIndex);
            bool jammed = false;
            while (queue.Count > 0)
            {
                int current = queue.Dequeue();
                jammed |= overlaps[current];
                foreach (int other in meshes[current])
                {
                    if (spin[other] == 0)
                    {
                        spin[other] = -spin[current];
                        queue.Enqueue(other);
                    }
                    else if (spin[other] == spin[current])
                    {
                        jammed = true;
                    }
                }
            }

            var outputs = new GearTestResult[_outputs.Length];
            bool allEngaged = true, anyWrong = false;
            for (int i = 0; i < _outputs.Length; i++)
            {
                int s = spin[_outputs[i]];
                outputs[i] = jammed ? GearTestResult.Jammed
                    : s == 0 ? GearTestResult.NotConnected
                    : s == _required[i] ? GearTestResult.Engaged : GearTestResult.WrongDirection;
                allEngaged &= outputs[i] == GearTestResult.Engaged;
                anyWrong |= outputs[i] == GearTestResult.WrongDirection;
            }

            GearTestResult result = jammed ? GearTestResult.Jammed
                : allEngaged ? GearTestResult.Engaged
                : anyWrong ? GearTestResult.WrongDirection : GearTestResult.NotConnected;
            return new GearTestReport(result, spin, outputs);
        }

        private void Changed()
        {
            Report = Evaluate();
            _engagedTime = 0f;
        }

        /// <summary>Shafts from (isFixed, x, y) triples; fixed gears are medium.</summary>
        private static GearShaft[] Shafts(params object[] values)
        {
            var shafts = new GearShaft[values.Length / 3];
            for (int i = 0; i < shafts.Length; i++)
            {
                shafts[i] = new GearShaft(new Vector2((float)values[i * 3 + 1], (float)values[i * 3 + 2]), (bool)values[i * 3]);
            }

            return shafts;
        }
    }
}
