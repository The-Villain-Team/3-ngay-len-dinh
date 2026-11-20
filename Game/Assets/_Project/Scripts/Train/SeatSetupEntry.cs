using System;
using CongQuaExpress.Core;
using UnityEngine;

namespace CongQuaExpress.Train
{
    /// <summary>One non-free seat at the start of Day 1, with the design status and source of the choice.</summary>
    [Serializable]
    public struct SeatSetupEntry
    {
        [SerializeField] private SeatId _seat;
        [SerializeField] private SeatSetupKind _kind;
        [SerializeField] private NpcId _npc;
        [SerializeField] private ConfigValueStatus _status;
        [SerializeField] private string _source;

        public SeatSetupEntry(SeatId seat, SeatSetupKind kind, NpcId npc, ConfigValueStatus status, string source)
        {
            _seat = seat;
            _kind = kind;
            _npc = npc;
            _status = status;
            _source = source;
        }

        public SeatId Seat => _seat;

        public SeatSetupKind Kind => _kind;

        /// <summary>The occupant, or the reservation holder for <see cref="SeatSetupKind.Reserved"/>.</summary>
        public NpcId Npc => _npc;

        public ConfigValueStatus Status => _status;

        public string Source => _source ?? string.Empty;
    }
}
