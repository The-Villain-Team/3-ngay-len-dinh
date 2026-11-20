using System;
using CongQuaExpress.Core;

namespace CongQuaExpress.Systems
{
    /// <summary>One recorded award in <see cref="IMeritLedger.Breakdown"/>.</summary>
    public readonly struct MeritEntry : IEquatable<MeritEntry>
    {
        public MeritEntry(MeritAwardId award, int value)
        {
            Award = award;
            Value = value;
        }

        public MeritAwardId Award { get; }

        /// <summary>The value recorded at award time (positive = earned, negative = lost).</summary>
        public int Value { get; }

        public bool Equals(MeritEntry other) => Award == other.Award && Value == other.Value;

        public override bool Equals(object obj) => obj is MeritEntry other && Equals(other);

        public override int GetHashCode() => (Award.GetHashCode() * 397) ^ Value;

        public override string ToString() => $"{Award}: {(Value >= 0 ? "+" : string.Empty)}{Value}";
    }
}
