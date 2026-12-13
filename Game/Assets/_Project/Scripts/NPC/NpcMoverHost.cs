using System.Collections.Generic;
using CongQuaExpress.Core;
using CongQuaExpress.Train;
using UnityEngine;

namespace CongQuaExpress.NPC
{
    /// <summary>
    /// Scene wrapper of the NPC mover (P1-29). Builds the <see cref="NpcMover"/> in <c>Awake</c> from the NPCs listed in the Inspector
    /// (each with its current position; an inactive NPC starts not present), clamps moves to the <see cref="TrainLayout"/> extent,
    /// ticks the mover every frame and applies position and presence to the NPC transforms. Other systems use <see cref="Mover"/>
    /// (<see cref="INpcMover"/>). Speed: <c>TuningConfig.Npc.WalkSpeed</c>.
    /// </summary>
    [DisallowMultipleComponent]
    [DefaultExecutionOrder(-90)]
    public sealed class NpcMoverHost : MonoBehaviour
    {
        [SerializeField] private TuningConfig _tuning;
        [SerializeField] private TrainLayout _train;
        [SerializeField] private NpcActor[] _npcs = new NpcActor[0];

        private readonly Dictionary<NpcId, NpcActor> _actors = new Dictionary<NpcId, NpcActor>();

        private NpcMover _mover;

        public INpcMover Mover
        {
            get
            {
                EnsureBuilt();
                return _mover;
            }
        }

        /// <summary>The concrete mover (debug view).</summary>
        public NpcMover Implementation
        {
            get
            {
                EnsureBuilt();
                return _mover;
            }
        }

        private void Awake()
        {
            EnsureBuilt();
        }

        private void Update()
        {
            _mover?.Tick(Time.deltaTime);
        }

        private void OnDestroy()
        {
            if (_mover != null)
            {
                _mover.NpcChanged -= Apply;
            }
        }

        private void EnsureBuilt()
        {
            if (_mover != null)
            {
                return;
            }

            if (_tuning == null || _tuning.Npc == null)
            {
                Debug.LogError("[NpcMoverHost] TuningConfig with an Npc section is not assigned; NPCs will not move.", this);
            }

            _mover = new NpcMover(() => _tuning != null && _tuning.Npc != null ? _tuning.Npc.WalkSpeed.Value : 0f);
            if (_train != null)
            {
                _mover.SetBounds(_train.MinX, _train.MaxX);
            }
            else
            {
                Debug.LogWarning("[NpcMoverHost] TrainLayout is not assigned; NPC moves are not clamped.", this);
            }

            foreach (NpcActor actor in _npcs)
            {
                if (actor == null)
                {
                    continue;
                }

                NpcId id = actor.Npc;
                if (!_mover.Register(id, actor.transform.position, actor.gameObject.activeSelf, actor.WalkSpeedScale))
                {
                    Debug.LogError($"[NpcMoverHost] NPC '{id}' has no ID or is listed twice.", actor);
                    continue;
                }

                _actors.Add(id, actor);
            }

            _mover.NpcChanged += Apply;
        }

        private void Apply(NpcId npc)
        {
            if (!_actors.TryGetValue(npc, out NpcActor actor) || actor == null)
            {
                return;
            }

            bool present = _mover.TryGetPosition(npc, out Vector2 position);
            if (present)
            {
                Vector3 current = actor.transform.position;
                actor.transform.position = new Vector3(position.x, position.y, current.z);
            }

            if (actor.gameObject.activeSelf != present)
            {
                actor.gameObject.SetActive(present);
            }
        }
    }
}
