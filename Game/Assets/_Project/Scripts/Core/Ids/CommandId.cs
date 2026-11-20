using System;
using UnityEngine;

namespace CongQuaExpress.Core
{
    /// <summary>
    /// ID of a registered command that a dialogue effect can call (P1-28). The list of command IDs is TBD (P1-28/P1-33/P1-35).
    /// <para>P1-06 shared contract (PROPOSED). IDs are ordinal, case-sensitive strings wrapped in a type, so that
    /// different kinds of ID cannot be mixed up. <c>default</c> is the "no ID" value (<see cref="IsValid"/> is false).</para>
    /// </summary>
    [Serializable]
    public struct CommandId : IEquatable<CommandId>
    {
        [SerializeField] private string _value;

        /// <exception cref="ArgumentException">The value is null, empty or whitespace.</exception>
        public CommandId(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("CommandId must not be null, empty or whitespace.", nameof(value));
            }

            _value = value;
        }

        public string Value => _value ?? string.Empty;

        public bool IsValid => !string.IsNullOrWhiteSpace(_value);

        public bool Equals(CommandId other) => string.Equals(Value, other.Value, StringComparison.Ordinal);

        public override bool Equals(object obj) => obj is CommandId other && Equals(other);

        public override int GetHashCode() => StringComparer.Ordinal.GetHashCode(Value);

        public override string ToString() => IsValid ? Value : "<none>";

        public static bool operator ==(CommandId left, CommandId right) => left.Equals(right);

        public static bool operator !=(CommandId left, CommandId right) => !left.Equals(right);
    }
}
