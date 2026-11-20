using System;
using UnityEngine;

namespace CongQuaExpress.Core
{
    /// <summary>
    /// ID of a Story Flag. Only the approved flag list may be used (DL-114 plus D1_KHANH_CONNECTED, DL-215); StoryState (P1-26) rejects unknown IDs.
    /// <para>P1-06 shared contract (PROPOSED). IDs are ordinal, case-sensitive strings wrapped in a type, so that
    /// different kinds of ID cannot be mixed up. <c>default</c> is the "no ID" value (<see cref="IsValid"/> is false).</para>
    /// </summary>
    [Serializable]
    public struct StoryFlagId : IEquatable<StoryFlagId>
    {
        [SerializeField] private string _value;

        /// <exception cref="ArgumentException">The value is null, empty or whitespace.</exception>
        public StoryFlagId(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("StoryFlagId must not be null, empty or whitespace.", nameof(value));
            }

            _value = value;
        }

        public string Value => _value ?? string.Empty;

        public bool IsValid => !string.IsNullOrWhiteSpace(_value);

        public bool Equals(StoryFlagId other) => string.Equals(Value, other.Value, StringComparison.Ordinal);

        public override bool Equals(object obj) => obj is StoryFlagId other && Equals(other);

        public override int GetHashCode() => StringComparer.Ordinal.GetHashCode(Value);

        public override string ToString() => IsValid ? Value : "<none>";

        public static bool operator ==(StoryFlagId left, StoryFlagId right) => left.Equals(right);

        public static bool operator !=(StoryFlagId left, StoryFlagId right) => !left.Equals(right);
    }
}
