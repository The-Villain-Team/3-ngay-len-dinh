using System;
using CongQuaExpress.Core;

namespace CongQuaExpress.Train
{
    /// <summary>
    /// Who sits on (or has reserved) a seat: nobody, the protagonist, or one NPC by <see cref="NpcId"/>.
    /// A value type, so seat data never holds references to scene objects (P1-06: "không phụ thuộc trực tiếp vào scene object name").
    /// </summary>
    public readonly struct SeatOccupant : IEquatable<SeatOccupant>
    {
        private SeatOccupant(SeatOccupantKind kind, NpcId npc)
        {
            Kind = kind;
            Npc = npc;
        }

        public static SeatOccupant None => default;

        public static SeatOccupant Player => new SeatOccupant(SeatOccupantKind.Player, default);

        public SeatOccupantKind Kind { get; }

        /// <summary>The NPC when <see cref="Kind"/> is <see cref="SeatOccupantKind.Npc"/>; otherwise <c>default</c>.</summary>
        public NpcId Npc { get; }

        public bool IsNone => Kind == SeatOccupantKind.None;

        /// <exception cref="ArgumentException"><paramref name="npc"/> is not a valid ID.</exception>
        public static SeatOccupant ForNpc(NpcId npc)
        {
            if (!npc.IsValid)
            {
                throw new ArgumentException("An NPC occupant needs a valid NpcId.", nameof(npc));
            }

            return new SeatOccupant(SeatOccupantKind.Npc, npc);
        }

        public bool Equals(SeatOccupant other) => Kind == other.Kind && Npc.Equals(other.Npc);

        public override bool Equals(object obj) => obj is SeatOccupant other && Equals(other);

        public override int GetHashCode() => ((int)Kind * 397) ^ Npc.GetHashCode();

        public override string ToString() => Kind == SeatOccupantKind.Npc ? $"Npc({Npc})" : Kind.ToString();

        public static bool operator ==(SeatOccupant left, SeatOccupant right) => left.Equals(right);

        public static bool operator !=(SeatOccupant left, SeatOccupant right) => !left.Equals(right);
    }
}
