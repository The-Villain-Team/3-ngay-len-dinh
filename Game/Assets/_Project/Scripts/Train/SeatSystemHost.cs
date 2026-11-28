using System.Collections.Generic;
using CongQuaExpress.Core;
using UnityEngine;

namespace CongQuaExpress.Train
{
    /// <summary>
    /// Scene wrapper of the Seat System (P1-18): builds the <see cref="SeatRegistry"/> from the seats of the
    /// <see cref="TrainLayout"/> in <c>Awake</c>, applies the <see cref="SeatSetupConfig"/>, keeps the seat debug visuals in sync
    /// and offers seat lookup helpers. Other systems use <see cref="Seats"/> (<see cref="ISeatSystem"/>).
    /// </summary>
    [DisallowMultipleComponent]
    [DefaultExecutionOrder(-100)]
    public sealed class SeatSystemHost : MonoBehaviour
    {
        [SerializeField] private TrainLayout _train;
        [SerializeField] private SeatSetupConfig _setup;
        [Tooltip("Optional per-day seating (element 0 = day 1, DL-517). An empty element or a missing day uses the default setup above.")]
        [SerializeField] private SeatSetupConfig[] _setupsByDay = new SeatSetupConfig[0];

        private readonly Dictionary<SeatId, Seat> _components = new Dictionary<SeatId, Seat>();
        private readonly HashSet<NpcId> _background = new HashSet<NpcId>();
        private SeatRegistry _registry;

        public ISeatSystem Seats
        {
            get
            {
                EnsureBuilt();
                return _registry;
            }
        }

        /// <summary>The concrete registry (debug view, initial placement, reservations).</summary>
        public SeatRegistry Registry
        {
            get
            {
                EnsureBuilt();
                return _registry;
            }
        }

        public bool IsBackgroundPassenger(NpcId npc) => npc.IsValid && _background.Contains(npc);

        public bool TryGetSeat(SeatId id, out Seat seat) => _components.TryGetValue(id, out seat);

        /// <summary>
        /// The Free seat whose anchor is horizontally closest to <paramref name="x"/>, within <paramref name="reach"/> (used by
        /// S / Down arrow; selection rule BASELINE FOR TESTING, DL-463). False when there is none.
        /// </summary>
        public bool TryFindFreeSeatNear(float x, float reach, out SeatId seat)
        {
            EnsureBuilt();
            seat = default;
            float best = float.MaxValue;
            foreach (SeatId id in _registry.Seats)
            {
                if (_registry.GetState(id) != SeatState.Free || !_registry.TryGetAnchorPosition(id, out Vector2 anchor))
                {
                    continue;
                }

                float distance = Mathf.Abs(anchor.x - x);
                if (distance <= reach && distance < best)
                {
                    best = distance;
                    seat = id;
                }
            }

            return seat.IsValid;
        }

        private void Awake()
        {
            EnsureBuilt();
        }

        private void OnDestroy()
        {
            if (_registry != null)
            {
                _registry.SeatChanged -= OnSeatChanged;
            }
        }

        private void EnsureBuilt()
        {
            if (_registry != null)
            {
                return;
            }

            if (_train == null)
            {
                Debug.LogError("[SeatSystemHost] TrainLayout is not assigned.", this);
                _registry = new SeatRegistry(new KeyValuePair<SeatId, Vector2>[0]);
                return;
            }

            foreach (string issue in _train.Validate())
            {
                Debug.LogError("[SeatSystemHost] Layout: " + issue, this);
            }

            var seats = new List<KeyValuePair<SeatId, Vector2>>();
            foreach (Seat seat in _train.GetSeats())
            {
                if (_components.ContainsKey(seat.Id))
                {
                    continue; // reported by Validate
                }

                _components.Add(seat.Id, seat);
                seats.Add(new KeyValuePair<SeatId, Vector2>(seat.Id, seat.AnchorPosition));
            }

            _registry = new SeatRegistry(seats);
            ApplySetup();
            _registry.SeatChanged += OnSeatChanged;
            foreach (Seat seat in _components.Values)
            {
                seat.Bind(this);
            }
        }

        /// <summary>The setup of the day the scene is loading for (<see cref="DayCarryOver.PendingDay"/>), else the default.</summary>
        private SeatSetupConfig SetupForDay()
        {
            int index = DayCarryOver.PendingDay - 1;
            return index >= 0 && index < _setupsByDay.Length && _setupsByDay[index] != null ? _setupsByDay[index] : _setup;
        }

        private void ApplySetup()
        {
            SeatSetupConfig setup = SetupForDay();
            if (setup == null)
            {
                Debug.LogError("[SeatSystemHost] SeatSetupConfig is not assigned; every seat starts Free.", this);
                return;
            }

            foreach (SeatSetupEntry entry in setup.Entries)
            {
                if (!entry.Npc.IsValid)
                {
                    Debug.LogError($"[SeatSystemHost] Setup entry for {entry.Seat} has no NPC ID.", this);
                    continue;
                }

                SeatOccupant npc = SeatOccupant.ForNpc(entry.Npc);
                SeatRequestResult result = entry.Kind == SeatSetupKind.Reserved
                    ? _registry.Reserve(entry.Seat, npc)
                    : _registry.PlaceInitial(entry.Seat, npc, false);
                if (result != SeatRequestResult.Accepted)
                {
                    Debug.LogError($"[SeatSystemHost] Setup entry {entry.Seat} ({entry.Npc}): {result}.", this);
                }
                else if (entry.Kind == SeatSetupKind.BackgroundNpc)
                {
                    _background.Add(entry.Npc);
                }
            }

            if (setup.PlayerStartSeat.IsValid)
            {
                SeatRequestResult result = _registry.PlaceInitial(
                    setup.PlayerStartSeat, SeatOccupant.Player, setup.InitialSeatCountsAsPlayerFirstSit.Value);
                if (result != SeatRequestResult.Accepted)
                {
                    Debug.LogError($"[SeatSystemHost] Player start seat {setup.PlayerStartSeat}: {result}.", this);
                }
            }
        }

        private void OnSeatChanged(SeatChangedArgs args)
        {
            if (_components.TryGetValue(args.Seat, out Seat seat))
            {
                seat.Refresh();
            }
        }
    }
}
