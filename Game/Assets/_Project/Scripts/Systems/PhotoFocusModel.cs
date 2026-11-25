using System;

namespace CongQuaExpress.Systems
{
    /// <summary>
    /// Rules of the photo mini game (DL-507, values PROPOSED). Plain C#, so the rules are testable without a scene.
    /// <list type="bullet">
    /// <item>The train shakes, so the camera's blur changes all the time: <see cref="Blur"/> (0 = sharp, 1 = very blurry) is a mix of
    /// two sine waves with random phases. It passes through 0 now and then, for a short moment.</item>
    /// <item>A shot is sharp when <see cref="Blur"/> is at most <see cref="SharpThreshold"/> at the moment of the click.</item>
    /// <item>The game ends after <see cref="ShotCount"/> shots; <see cref="SharpShots"/> is the result.</item>
    /// </list>
    /// </summary>
    public sealed class PhotoFocusModel
    {
        public const int DefaultShotCount = 3;
        public const float DefaultSharpThreshold = 0.2f;
        public const float DefaultSpeed = 0.85f;

        private const float SlowFrequency = 1.7f;
        private const float FastFrequency = 2.9f;
        private const float SlowWeight = 0.6f;
        private const float FastWeight = 0.4f;

        private readonly float _slowPhase;
        private readonly float _fastPhase;
        private readonly float _shakePhase;

        public PhotoFocusModel(int seed, int shotCount = DefaultShotCount, float sharpThreshold = DefaultSharpThreshold,
            float speed = DefaultSpeed)
        {
            var random = new Random(seed);
            _slowPhase = (float)(random.NextDouble() * Math.PI * 2.0);
            _fastPhase = (float)(random.NextDouble() * Math.PI * 2.0);
            _shakePhase = (float)(random.NextDouble() * Math.PI * 2.0);
            ShotCount = Math.Max(1, shotCount);
            SharpThreshold = Math.Max(0f, sharpThreshold);
            Speed = Math.Max(0.01f, speed);
            Blur = BlurAt(0f);
        }

        public int ShotCount { get; }

        public float SharpThreshold { get; }

        public float Speed { get; }

        /// <summary>Seconds since the game started.</summary>
        public float Time { get; private set; }

        /// <summary>0 = sharp … 1 = very blurry.</summary>
        public float Blur { get; private set; }

        public bool IsSharp => Blur <= SharpThreshold;

        public int ShotsTaken { get; private set; }

        public int SharpShots { get; private set; }

        public bool IsFinished => ShotsTaken >= ShotCount;

        /// <summary>Camera shake as an offset in −1…1 on each axis (presentation only).</summary>
        public float ShakeX => (float)(Math.Sin(Time * 7.3f * Speed + _shakePhase) * 0.6 + Math.Sin(Time * 13.1f * Speed) * 0.4) * Blur;

        public float ShakeY => (float)(Math.Sin(Time * 9.7f * Speed + _shakePhase * 0.5f) * 0.7 + Math.Sin(Time * 15.3f * Speed) * 0.3) * Blur;

        public void Advance(float deltaTime)
        {
            if (IsFinished || deltaTime <= 0f)
            {
                return;
            }

            Time += deltaTime;
            Blur = BlurAt(Time);
        }

        /// <summary>Takes a shot now. Returns true when it is sharp. Ignored (false) once the game is finished.</summary>
        public bool TakeShot()
        {
            if (IsFinished)
            {
                return false;
            }

            bool sharp = IsSharp;
            ShotsTaken++;
            if (sharp)
            {
                SharpShots++;
            }

            return sharp;
        }

        /// <summary>The blur at a given time (0…1).</summary>
        public float BlurAt(float time)
        {
            double t = time * Speed;
            double wave = SlowWeight * Math.Sin(SlowFrequency * t + _slowPhase) + FastWeight * Math.Sin(FastFrequency * t + _fastPhase);
            return (float)Math.Min(1.0, Math.Abs(wave));
        }
    }
}
