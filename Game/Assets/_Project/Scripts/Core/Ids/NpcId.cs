using System;
using UnityEngine;

namespace CongQuaExpress.Core
{
    /// <summary>
    /// ID of an NPC that systems refer to (interaction, dialogue context, seat occupant). Background and cameo NPCs need no ID unless a system refers to them.
    /// <para>P1-06 shared contract (PROPOSED). IDs are ordinal, case-sensitive strings wrapped in a type, so that
    /// different kinds of ID cannot be mixed up. <c>default</c> is the "no ID" value (<see cref="IsValid"/> is false).</para>
    /// </summary>
    [Serializable]
    public struct NpcId : IEquatable<NpcId>
    {
        [SerializeField] private string _value;

        /// <exception cref="ArgumentException">The value is null, empty or whitespace.</exception>
        public NpcId(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("NpcId must not be null, empty or whitespace.", nameof(value));
            }

            _value = value;
        }

        public string Value => _value ?? string.Empty;

        public bool IsValid => !string.IsNullOrWhiteSpace(_value);

        public bool Equals(NpcId other) => string.Equals(Value, other.Value, StringComparison.Ordinal);

        public override bool Equals(object obj) => obj is NpcId other && Equals(other);

        public override int GetHashCode() => StringComparer.Ordinal.GetHashCode(Value);

        public override string ToString() => IsValid ? Value : "<none>";

        public static bool operator ==(NpcId left, NpcId right) => left.Equals(right);

        public static bool operator !=(NpcId left, NpcId right) => !left.Equals(right);
    }
}
