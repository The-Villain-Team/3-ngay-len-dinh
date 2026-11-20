using System.Collections.Generic;
using CongQuaExpress.Core;
using UnityEngine;

namespace CongQuaExpress.Train
{
    /// <summary>
    /// Initial seat occupancy for Day 1 (P1-18, DL-206, DL-207; ScriptableObject data per DL-303 / ARCHITECTURE §2.5).
    /// The player start seat T1-04 is CONFIRMED (DL-206). The free/occupied layout is BASELINE FOR TESTING (DL-464, resolves GD-13);
    /// the entries carry their own status. Whether the seated start counts as the first sit is TBD until P1-39 (GD-09, DL-465).
    /// </summary>
    [CreateAssetMenu(fileName = "SeatSetup", menuName = "Cong Qua Express/Data/Seat Setup")]
    public sealed class SeatSetupConfig : ScriptableObject
    {
        [SerializeField] private SeatId _playerStartSeat;
        [SerializeField] private ConfigValueStatus _playerStartStatus;
        [SerializeField] private TunedBool _initialSeatCountsAsPlayerFirstSit;
        [SerializeField] private List<SeatSetupEntry> _entries = new List<SeatSetupEntry>();

        public SeatId PlayerStartSeat => _playerStartSeat;

        public ConfigValueStatus PlayerStartStatus => _playerStartStatus;

        public TunedBool InitialSeatCountsAsPlayerFirstSit => _initialSeatCountsAsPlayerFirstSit;

        public IReadOnlyList<SeatSetupEntry> Entries => _entries;
    }
}
