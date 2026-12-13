using System;
using System.Collections.Generic;
using System.Text;
using CongQuaExpress.Core;
using UnityEngine;

namespace CongQuaExpress.NPC
{
    /// <summary>
    /// NPC mover (P1-29), the plain C# implementation of <see cref="INpcMover"/>; wrapped by <see cref="NpcMoverHost"/>.
    /// <list type="bullet">
    /// <item>Horizontal only: a move changes x at the configured speed times the NPC's own speed scale (default 1); y stays where the NPC was placed (DL-202, INFERRED for NPCs).
    /// Targets are clamped to the train's inner extent (<see cref="SetBounds"/>).</item>
    /// <item>Every MoveTo / Stop / Place / Remove gives the NPC a new version. An arrival is raised only if the version is unchanged when
    /// it is delivered, so a cancelled or replaced move never raises a stale <see cref="Arrived"/>, even inside the same
    /// <see cref="Tick"/> (for example when one Arrived handler stops another NPC that also arrived this tick).</item>
    /// <item>Arrived is raised only from <see cref="Tick"/>, never from <see cref="MoveTo"/>; an NPC already at its target arrives on the
    /// next tick. Subscribers are isolated: an exception is logged and the others still run.</item>
    /// <item>The mover never touches seat occupancy and never decides when an NPC moves.</item>
    /// </list>
    /// </summary>
    public sealed class NpcMover : INpcMover
    {
        private const float ArrivalEpsilon = 0.0001f;

        private readonly Dictionary<NpcId, NpcRecord> _npcs = new Dictionary<NpcId, NpcRecord>();
        private readonly List<NpcId> _order = new List<NpcId>();
        private readonly List<(NpcId Npc, int Version)> _arrivals = new List<(NpcId, int)>();
        private readonly Func<float> _speed;
        private float _minX = float.NegativeInfinity;
        private float _maxX = float.PositiveInfinity;

        /// <param name="speed">Walk speed in units per second, read every tick (configuration value; values ≤ 0 do not move).</param>
        public NpcMover(Func<float> speed)
        {
            _speed = speed ?? throw new ArgumentNullException(nameof(speed));
        }

        public event Action<NpcId> Arrived;

        /// <summary>
        /// Raised after an NPC's position or presence changed (Place, Remove, a moving tick). Implementation member for the scene host,
        /// which applies the change to the NPC's transform; not part of the shared contract.
        /// </summary>
        public event Action<NpcId> NpcChanged;

        /// <summary>Registered NPCs in registration order.</summary>
        public IReadOnlyList<NpcId> Npcs => _order;

        /// <summary>
        /// Registers a scene NPC with its current position and presence (a hidden NPC, e.g. Báo before boarding, starts not present).
        /// </summary>
        /// <param name="speedScale">Multiplier on the shared walk speed for this NPC (1 = shared speed; e.g. Cô Lan walks slower,
        /// user 2026-12-13). A NaN, infinite or non-positive value counts as 1.</param>
        /// <returns>False for an invalid or already registered ID.</returns>
        public bool Register(NpcId npc, Vector2 position, bool present, float speedScale = 1f)
        {
            if (!npc.IsValid || _npcs.ContainsKey(npc))
            {
                return false;
            }

            bool validScale = speedScale > 0f && !float.IsInfinity(speedScale);
            _npcs.Add(npc, new NpcRecord { Position = position, Present = present, SpeedScale = validScale ? speedScale : 1f });
            _order.Add(npc);
            return true;
        }

        /// <summary>The inner extent of the train; MoveTo targets are clamped to it.</summary>
        public void SetBounds(float minX, float maxX)
        {
            _minX = Mathf.Min(minX, maxX);
            _maxX = Mathf.Max(minX, maxX);
        }

        public bool IsKnown(NpcId npc) => _npcs.ContainsKey(npc);

        /// <summary>True while the NPC is placed and not removed.</summary>
        public bool IsPresent(NpcId npc) => _npcs.TryGetValue(npc, out NpcRecord record) && record.Present;

        public bool IsMoving(NpcId npc) => _npcs.TryGetValue(npc, out NpcRecord record) && record.Moving;

        public bool TryGetPosition(NpcId npc, out Vector2 position)
        {
            if (_npcs.TryGetValue(npc, out NpcRecord record) && record.Present)
            {
                position = record.Position;
                return true;
            }

            position = default;
            return false;
        }

        public bool Place(NpcId npc, Vector2 position)
        {
            if (!_npcs.TryGetValue(npc, out NpcRecord record))
            {
                Debug.LogWarning($"[NpcMover] Place: unknown NPC '{npc}'.");
                return false;
            }

            Cancel(record);
            record.Position = position;
            record.Present = true;
            Raise(NpcChanged, npc);
            return true;
        }

        public bool MoveTo(NpcId npc, float targetX)
        {
            if (!_npcs.TryGetValue(npc, out NpcRecord record))
            {
                Debug.LogWarning($"[NpcMover] MoveTo: unknown NPC '{npc}'.");
                return false;
            }

            if (!record.Present)
            {
                Debug.LogWarning($"[NpcMover] MoveTo: NPC '{npc}' is not present.");
                return false;
            }

            if (float.IsNaN(targetX) || float.IsInfinity(targetX))
            {
                Debug.LogWarning($"[NpcMover] MoveTo: invalid target {targetX} for '{npc}'.");
                return false;
            }

            Cancel(record);
            record.MoveScale = record.SpeedScale;
            record.TargetX = Mathf.Clamp(targetX, _minX, _maxX);
            record.Moving = true;
            return true;
        }

        /// <summary>Use the leader's pace for this move only, keeping horizontal spacing during an escort.</summary>
        public void MoveAlongside(NpcId npc, float targetX, NpcId leader)
        {
            if (MoveTo(npc, targetX) && _npcs.TryGetValue(leader, out NpcRecord first) && first.Moving)
            {
                _npcs[npc].MoveScale = first.MoveScale;
            }
        }

        public void Stop(NpcId npc)
        {
            if (_npcs.TryGetValue(npc, out NpcRecord record) && record.Moving)
            {
                Cancel(record);
            }
        }

        public bool Remove(NpcId npc)
        {
            if (!_npcs.TryGetValue(npc, out NpcRecord record))
            {
                Debug.LogWarning($"[NpcMover] Remove: unknown NPC '{npc}'.");
                return false;
            }

            Cancel(record);
            if (record.Present)
            {
                record.Present = false;
                Raise(NpcChanged, npc);
            }

            return true;
        }

        /// <summary>Advances every moving NPC, then raises the arrivals that are still current.</summary>
        public void Tick(float deltaTime)
        {
            if (deltaTime < 0f || float.IsNaN(deltaTime))
            {
                return;
            }

            // A NaN or non-positive speed does not move (NaN would otherwise propagate into the positions).
            float speed = _speed();
            float step = speed > 0f ? speed * deltaTime : 0f;
            _arrivals.Clear();
            for (int i = 0; i < _order.Count; i++)
            {
                NpcId npc = _order[i];
                NpcRecord record = _npcs[npc];
                if (!record.Moving)
                {
                    continue;
                }

                float x = Mathf.MoveTowards(record.Position.x, record.TargetX, step * record.MoveScale);
                bool moved = !Mathf.Approximately(x, record.Position.x);
                record.Position = new Vector2(x, record.Position.y);
                if (Mathf.Abs(record.TargetX - x) <= ArrivalEpsilon)
                {
                    // The move stays "running" until its Arrived is delivered below, so a Stop / Place / Remove / MoveTo made by an
                    // earlier Arrived handler in this same tick still cancels it.
                    record.Position = new Vector2(record.TargetX, record.Position.y);
                    _arrivals.Add((npc, record.Version));
                }

                if (moved)
                {
                    Raise(NpcChanged, npc);
                }
            }

            if (_arrivals.Count == 0)
            {
                return;
            }

            // Copy: an Arrived handler may call into the mover (MoveTo, Stop …) which must not disturb this delivery.
            var arrivals = _arrivals.ToArray();
            foreach ((NpcId npc, int version) in arrivals)
            {
                // Delivered only if nothing cancelled or replaced the move since it arrived (no stale Arrived).
                NpcRecord record = _npcs[npc];
                if (record.Version == version && record.Moving)
                {
                    record.Moving = false;
                    Raise(Arrived, npc);
                }
            }
        }

        /// <summary>One line per NPC (present, position, move). Debug view.</summary>
        public string DescribeNpcs()
        {
            var text = new StringBuilder();
            foreach (NpcId npc in _order)
            {
                NpcRecord record = _npcs[npc];
                text.Append(npc).Append(record.Present ? ": present at " : ": removed, last at ").Append(record.Position);
                if (record.Moving)
                {
                    text.Append(" moving to x=").Append(record.TargetX);
                }

                text.AppendLine();
            }

            return text.ToString();
        }

        private static void Cancel(NpcRecord record)
        {
            record.Moving = false;
            record.Version++;
        }

        private static void Raise(Action<NpcId> handlers, NpcId npc)
        {
            if (handlers == null)
            {
                return;
            }

            foreach (Delegate subscriber in handlers.GetInvocationList())
            {
                try
                {
                    ((Action<NpcId>)subscriber).Invoke(npc);
                }
                catch (Exception exception)
                {
                    Debug.LogException(exception);
                }
            }
        }

        private sealed class NpcRecord
        {
            public Vector2 Position;
            public bool Present;
            public bool Moving;
            public float TargetX;
            public int Version;
            public float SpeedScale = 1f;
            public float MoveScale;
        }
    }
}
