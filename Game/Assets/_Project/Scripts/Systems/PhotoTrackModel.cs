using System;

namespace CongQuaExpress.Systems
{
    /// <summary>
    /// Second shot of the photo mini game (DL-514, DL-515; values PROPOSED). Plain C#.
    /// <list type="bullet">
    /// <item>A small icon of the girl moves up and down by itself (<see cref="IconY"/>, −1 … 1).</item>
    /// <item>The player has <b>one button</b> (DL-515; the left mouse button since DL-516): holding it pushes the blurry frame up (<see cref="Lift"/>);
    /// released, the frame falls (<see cref="Gravity"/>). Its speed is capped at <see cref="MaxSpeed"/> and stops at the edges.</item>
    /// <item>While the icon is inside the frame, <see cref="Fill"/> grows; it fills in <see cref="FillTime"/> seconds in total.
    /// It does not drop while the icon is outside.</item>
    /// <item>Full bar before <see cref="TimeLimit"/> = sharp shot; time out first = blurry shot. No click is needed.</item>
    /// </list>
    /// </summary>
    public sealed class PhotoTrackModel
    {
        public const float DefaultTimeLimit = 7f;
        public const float DefaultFillTime = 2.5f;
        public const float DefaultFrameHalfHeight = 0.2f;
        public const float DefaultLift = 4.5f;
        public const float DefaultGravity = 3.5f;
        public const float DefaultMaxSpeed = 1.6f;
        public const float DefaultIconSpeed = 1f;

        private const float IconRange = 0.85f;

        private readonly float _phaseA;
        private readonly float _phaseB;

        public PhotoTrackModel(int seed, float timeLimit = DefaultTimeLimit, float fillTime = DefaultFillTime,
            float frameHalfHeight = DefaultFrameHalfHeight, float lift = DefaultLift, float gravity = DefaultGravity,
            float maxSpeed = DefaultMaxSpeed, float iconSpeed = DefaultIconSpeed)
        {
            var random = new Random(seed);
            _phaseA = (float)(random.NextDouble() * Math.PI * 2.0);
            _phaseB = (float)(random.NextDouble() * Math.PI * 2.0);
            TimeLimit = Math.Max(0.1f, timeLimit);
            FillTime = Math.Max(0.1f, fillTime);
            FrameHalfHeight = Math.Max(0.01f, frameHalfHeight);
            Lift = Math.Max(0f, lift);
            Gravity = Math.Max(0f, gravity);
            MaxSpeed = Math.Max(0.01f, maxSpeed);
            IconSpeed = Math.Max(0.01f, iconSpeed);
            IconY = IconAt(0f);
        }

        public float TimeLimit { get; }

        public float FillTime { get; }

        /// <summary>Half the height of the frame, in the same −1 … 1 units as the icon.</summary>
        public float FrameHalfHeight { get; }

        /// <summary>Upward acceleration while the button is held (units/s²).</summary>
        public float Lift { get; }

        /// <summary>Downward acceleration while it is released (units/s²).</summary>
        public float Gravity { get; }

        public float MaxSpeed { get; }

        public float IconSpeed { get; }

        public float Time { get; private set; }

        public float TimeLeft => Math.Max(0f, TimeLimit - Time);

        /// <summary>The icon's height, −1 (bottom) … 1 (top).</summary>
        public float IconY { get; private set; }

        /// <summary>The frame's centre, −1 … 1. Starts in the middle.</summary>
        public float FrameY { get; private set; }

        /// <summary>The frame's vertical speed (units/s, + = up).</summary>
        public float FrameVelocity { get; private set; }

        /// <summary>0 … 1.</summary>
        public float Fill { get; private set; }

        public bool IconInFrame => Math.Abs(IconY - FrameY) <= FrameHalfHeight;

        public bool IsDone { get; private set; }

        /// <summary>True once the bar was filled in time.</summary>
        public bool IsSharp => Fill >= 1f;

        /// <summary>One step; <paramref name="holdUp"/> = the button is held.</summary>
        public void Advance(float deltaTime, bool holdUp)
        {
            if (IsDone || deltaTime <= 0f)
            {
                return;
            }

            Time += deltaTime;
            float velocity = FrameVelocity + (holdUp ? Lift : -Gravity) * deltaTime;
            velocity = Math.Max(-MaxSpeed, Math.Min(MaxSpeed, velocity));
            float y = FrameY + velocity * deltaTime;
            if (y <= -1f || y >= 1f)
            {
                y = Math.Max(-1f, Math.Min(1f, y));
                velocity = 0f;
            }

            FrameY = y;
            FrameVelocity = velocity;
            IconY = IconAt(Time);
            if (IconInFrame)
            {
                Fill = Math.Min(1f, Fill + deltaTime / FillTime);
            }

            if (Fill >= 1f || Time >= TimeLimit)
            {
                IsDone = true;
            }
        }

        /// <summary>The icon's height at a given time.</summary>
        public float IconAt(float time)
        {
            double t = time * IconSpeed;
            double wave = 0.65 * Math.Sin(1.3 * t + _phaseA) + 0.35 * Math.Sin(2.9 * t + _phaseB);
            return (float)(IconRange * wave);
        }
    }
}
