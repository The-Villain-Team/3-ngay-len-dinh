using System;
using CongQuaExpress.Core;
using UnityEngine;

namespace CongQuaExpress.Systems
{
    /// <summary>
    /// One row of the Merit award table (P1-27 "Bảng award ID/value"): an award ID, its value and the value's design status.
    /// Rows live in <see cref="MeritConfig"/>, the single source of the values (DL-122, DL-213 BASELINE FOR TESTING); never in code.
    /// </summary>
    [Serializable]
    public struct MeritAwardDefinition
    {
        [SerializeField] private MeritAwardId _award;
        [SerializeField] private int _value;
        [SerializeField] private ConfigValueStatus _status;

        public MeritAwardDefinition(MeritAwardId award, int value, ConfigValueStatus status = ConfigValueStatus.Tbd)
        {
            _award = award;
            _value = value;
            _status = status;
        }

        public MeritAwardId Award => _award;

        /// <summary>Positive = earned, negative = lost, zero = recorded without changing Merit.</summary>
        public int Value => _value;

        /// <summary>Design status of <see cref="Value"/> (P1-04, DL-122).</summary>
        public ConfigValueStatus Status => _status;

        public override string ToString() => $"{Award} = {Value} ({Status})";
    }
}
