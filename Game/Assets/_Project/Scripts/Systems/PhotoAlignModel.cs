using System;
using UnityEngine;

namespace CongQuaExpress.Systems
{
    /// <summary>
    /// Third shot of the photo mini game (DL-514, user request 2026-11-26; values PROPOSED). Plain C#.
    /// <list type="bullet">
    /// <item>Two faint white circles: the <see cref="Target"/> (the real focus point) shakes and sways left and right by itself; the
    /// <see cref="Reticle"/> is the player's, moved with W / A / S / D.</item>
    /// <item>The reticle has inertia (acceleration and drag), so it is a little hard to stop exactly (user: "hơi khó điều khiển").</item>
    /// <item>A shot (click / Space) is sharp when the two centres are within <see cref="AlignRadius"/> at that moment.</item>
    /// </list>
    /// Positions are in a −1 … 1 box on both axes.
    /// </summary>
    public sealed class PhotoAlignModel
    {
        public const float DefaultAcceleration = 4.5f;
        public const float DefaultDrag = 1.1f;
        public const float DefaultMaxSpeed = 1.6f;
        public const float DefaultAlignRadius = 0.09f;
        public const float DefaultSway = 0.45f;
        public const float DefaultSwaySpeed = 1f;

        private const float Jitter = 0.035f;

        private readonly float _phaseX;
        private readonly float _phaseY;

        public PhotoAlignModel(int seed, float acceleration = DefaultAcceleration, float drag = DefaultDrag, float maxSpeed = DefaultMaxSpeed,
            float alignRadius = DefaultAlignRadius, float sway = DefaultSway, float swaySpeed = DefaultSwaySpeed)
        {
            var random = new System.Random(seed);
            _phaseX = (float)(random.NextDouble() * Math.PI * 2.0);
            _phaseY = (float)(random.NextDouble() * Math.PI * 2.0);
            Acceleration = Math.Max(0f, acceleration);
            Drag = Math.Max(0f, drag);
            MaxSpeed = Math.Max(0.01f, maxSpeed);
            AlignRadius = Math.Max(0.001f, alignRadius);
            Sway = Math.Max(0f, Math.Min(0.9f, sway));
            SwaySpeed = Math.Max(0.01f, swaySpeed);
            Target = TargetAt(0f);
            Reticle = new Vector2(random.NextDouble() < 0.5 ? -0.65f : 0.65f, -0.5f);
        }

        public float Acceleration { get; }

        public float Drag { get; }

        public float MaxSpeed { get; }

        public float AlignRadius { get; }

        public float Sway { get; }

        public float SwaySpeed { get; }

        public float Time { get; private set; }

        public Vector2 Target { get; private set; }

        public Vector2 Reticle { get; private set; }

        public Vector2 Velocity { get; private set; }

        public float Distance => Vector2.Distance(Target, Reticle);

        public bool IsAligned => Distance <= AlignRadius;

        /// <summary>One step: <paramref name="input"/> is the W/A/S/D direction (each axis −1 … 1).</summary>
        public void Advance(float deltaTime, Vector2 input)
        {
            if (deltaTime <= 0f)
            {
                return;
            }

            Time += deltaTime;
            Target = TargetAt(Time);

            Vector2 push = Vector2.ClampMagnitude(input, 1f);
            Vector2 velocity = Velocity + push * (Acceleration * deltaTime);
            velocity /= 1f + Drag * deltaTime;
            velocity = Vector2.ClampMagnitude(velocity, MaxSpeed);

            Vector2 position = Reticle + velocity * deltaTime;
            if (position.x < -1f || position.x > 1f)
            {
                position.x = Mathf.Clamp(position.x, -1f, 1f);
                velocity.x = 0f;
            }

            if (position.y < -1f || position.y > 1f)
            {
                position.y = Mathf.Clamp(position.y, -1f, 1f);
                velocity.y = 0f;
            }

            Reticle = position;
            Velocity = velocity;
        }

        /// <summary>Where the target is at a given time: a slow sway left and right, a small bob, and a fast shake.</summary>
        public Vector2 TargetAt(float time)
        {
            float t = time * SwaySpeed;
            float x = Sway * Mathf.Sin(1.1f * t + _phaseX) + Jitter * Mathf.Sin(time * 17f);
            float y = 0.12f * Mathf.Sin(0.7f * t + _phaseY) + Jitter * Mathf.Sin(time * 23f + 1f);
            return new Vector2(x, y);
        }
    }
}
