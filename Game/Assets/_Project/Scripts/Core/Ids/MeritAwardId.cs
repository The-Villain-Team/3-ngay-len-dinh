using System;
using UnityEngine;

namespace CongQuaExpress.Core
{
    /// <summary>
    /// ID of a one-time Merit award (P1-27). Each award ID applies at most once. The ID strings are PROPOSED (no source defines them); values live in configuration (DL-213, DL-303).
    /// <para>P1-06 shared contract (PROPOSED). IDs are ordinal, case-sensitive strings wrapped in a type, so that
    /// different kinds of ID cannot be mixed up. <c>default</c> is the "no ID" value (<see cref="IsValid"/> is false).</para>
    /// </summary>
    [Serializable]
    public struct MeritAwardId : IEquatable<MeritAwardId>
    {
        [SerializeField] private string _value;

        /// <exception cref="ArgumentException">The value is null, empty or whitespace.</exception>
        public MeritAwardId(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("MeritAwardId must not be null, empty or whitespace.", nameof(value));
            }

            _value = value;
        }

        public string Value => _value ?? string.Empty;

        public bool IsValid => !string.IsNullOrWhiteSpace(_value);

        public bool Equals(MeritAwardId other) => string.Equals(Value, other.Value, StringComparison.Ordinal);

        public override bool Equals(object obj) => obj is MeritAwardId other && Equals(other);

        public override int GetHashCode() => StringComparer.Ordinal.GetHashCode(Value);

        public override string ToString() => IsValid ? Value : "<none>";

        public static bool operator ==(MeritAwardId left, MeritAwardId right) => left.Equals(right);

        public static bool operator !=(MeritAwardId left, MeritAwardId right) => !left.Equals(right);
    }
}
