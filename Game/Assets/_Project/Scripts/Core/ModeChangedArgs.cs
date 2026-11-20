using System;

namespace CongQuaExpress.Core
{
    /// <summary>Payload of <see cref="IGameState.ModeChanged"/>. <see cref="Previous"/> is never equal to <see cref="Current"/>.</summary>
    public readonly struct ModeChangedArgs : IEquatable<ModeChangedArgs>
    {
        public ModeChangedArgs(GameMode previous, GameMode current)
        {
            Previous = previous;
            Current = current;
        }

        public GameMode Previous { get; }

        public GameMode Current { get; }

        public bool Equals(ModeChangedArgs other) => Previous == other.Previous && Current == other.Current;

        public override bool Equals(object obj) => obj is ModeChangedArgs other && Equals(other);

        public override int GetHashCode() => ((int)Previous * 397) ^ (int)Current;

        public override string ToString() => $"{Previous} -> {Current}";
    }
}
