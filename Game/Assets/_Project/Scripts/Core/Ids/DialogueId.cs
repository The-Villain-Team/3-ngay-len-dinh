using System;
using UnityEngine;

namespace CongQuaExpress.Core
{
    /// <summary>
    /// ID of one dialogue in the dialogue data (P1-24). Storage format of the data: TBD (TA-05).
    /// <para>P1-06 shared contract (PROPOSED). IDs are ordinal, case-sensitive strings wrapped in a type, so that
    /// different kinds of ID cannot be mixed up. <c>default</c> is the "no ID" value (<see cref="IsValid"/> is false).</para>
    /// </summary>
    [Serializable]
    public struct DialogueId : IEquatable<DialogueId>
    {
        [SerializeField] private string _value;

        /// <exception cref="ArgumentException">The value is null, empty or whitespace.</exception>
        public DialogueId(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("DialogueId must not be null, empty or whitespace.", nameof(value));
            }

            _value = value;
        }

        public string Value => _value ?? string.Empty;

        public bool IsValid => !string.IsNullOrWhiteSpace(_value);

        public bool Equals(DialogueId other) => string.Equals(Value, other.Value, StringComparison.Ordinal);

        public override bool Equals(object obj) => obj is DialogueId other && Equals(other);

        public override int GetHashCode() => StringComparer.Ordinal.GetHashCode(Value);

        public override string ToString() => IsValid ? Value : "<none>";

        public static bool operator ==(DialogueId left, DialogueId right) => left.Equals(right);

        public static bool operator !=(DialogueId left, DialogueId right) => !left.Equals(right);
    }
}
