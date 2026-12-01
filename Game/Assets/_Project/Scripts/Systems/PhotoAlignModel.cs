using System;
using UnityEngine;

namespace CongQuaExpress.Systems
{
    /// <summary>
    /// Third shot of the photo mini game (DL-514, DL-516; values PROPOSED). Plain C#.
    /// <list type="bullet">
    /// <item>Two faint white circles: the <see cref="Target"/> (the real focus point) wanders by itself, hard to predict: it heads for
    /// random points that change at random moments, at a varying speed, with a small sway and shake on top (DL-516, user 2026-11-27:
    /// "tâm gốc di chuyển khó đoán hơn").</item>
    /// <item>The <see cref="Reticle"/> is the player's: it follows the mouse (DL-516) with a small lag (<see cref="FollowRate"/>).</item>
    /// <item>A shot (left click) is sharp when the two centres are within <see cref="AlignRadius"/> at that moment.</item>
    /// </list>
    /// Positions are in a −1 … 1 box on both axes. The same seed and the same steps give the same movement.
    /// </summary>
    public sealed class PhotoAlignModel
    {
        public const float DefaultFollowRate = 14f;
        public const float DefaultAlignRadius = 0.09f;
        public const float DefaultTargetSpeed = 0.9f;
        public const float DefaultMinTurnTime = 0.35f;
        public const float DefaultMaxTurnTime = 1.1f;

        private const float RangeX = 0.7f;
        private const float RangeY = 0.5f;
        private const float Steering = 5f;
        private const float Jitter = 0.03f;

        private readonly System.Random _random;
        private readonly float _phase;
        private Vector2 _anchor;
        private Vector2 _anchorVelocity;
        private Vector2 _waypoint;
        private float _speedFactor = 1f;
        private float _turnIn;

        public PhotoAlignModel(int seed, float followRate = DefaultFollowRate, float alignRadius = DefaultAlignRadius,
            float targetSpeed = DefaultTargetSpeed, float minTurnTime = DefaultMinTurnTime, float maxTurnTime = DefaultMaxTurnTime)
        {
            _random = new System.Random(seed);
            _phase = Next(0f, Mathf.PI * 2f);
            FollowRate = Math.Max(0.01f, followRate);
            AlignRadius = Math.Max(0.001f, alignRadius);
            TargetSpeed = Math.Max(0f, targetSpeed);
            MinTurnTime = Math.Max(0.05f, minTurnTime);
            MaxTurnTime = Math.Max(MinTurnTime, maxTurnTime);
            _anchor = new Vector2(Next(-0.3f, 0.3f), Next(-0.2f, 0.2f));
            PickWaypoint();
            Target = _anchor + Wobble(0f);
            Reticle = new Vector2(_random.NextDouble() < 0.5 ? -0.65f : 0.65f, -0.5f);
        }

        /// <summary>How fast the reticle catches up with the mouse (1/s; higher = tighter).</summary>
        public float FollowRate { get; }

        public float AlignRadius { get; }

        /// <summary>The target's top cruising speed (box units/s, before the random speed factor).</summary>
        public float TargetSpeed { get; }

        public float MinTurnTime { get; }

        public float MaxTurnTime { get; }

        public float Time { get; private set; }

        public Vector2 Target { get; private set; }

        public Vector2 Reticle { get; private set; }

        public float Distance => Vector2.Distance(Target, Reticle);

        public bool IsAligned => Distance <= AlignRadius;

        /// <summary>One step: <paramref name="aim"/> is where the mouse points, in the same −1 … 1 box (clamped).</summary>
        public void Advance(float deltaTime, Vector2 aim)
        {
            if (deltaTime <= 0f)
            {
                return;
            }

            Time += deltaTime;
            MoveTarget(deltaTime);

            aim = new Vector2(Mathf.Clamp(aim.x, -1f, 1f), Mathf.Clamp(aim.y, -1f, 1f));
            float t = 1f - Mathf.Exp(-FollowRate * deltaTime);
            Reticle = Vector2.Lerp(Reticle, aim, t);
        }

        private void MoveTarget(float deltaTime)
        {
            _turnIn -= deltaTime;
            Vector2 toWaypoint = _waypoint - _anchor;
            if (_turnIn <= 0f || toWaypoint.magnitude < 0.05f)
            {
                PickWaypoint();
                toWaypoint = _waypoint - _anchor;
            }

            // Steers towards the waypoint, so a change of waypoint bends the path instead of jumping.
            Vector2 wanted = toWaypoint.normalized * (TargetSpeed * _speedFactor);
            _anchorVelocity += (wanted - _anchorVelocity) * Mathf.Min(1f, Steering * deltaTime);
            _anchor += _anchorVelocity * deltaTime;
            _anchor = new Vector2(Mathf.Clamp(_anchor.x, -RangeX, RangeX), Mathf.Clamp(_anchor.y, -RangeY, RangeY));
            Target = _anchor + Wobble(Time);
        }

        private void PickWaypoint()
        {
            _waypoint = new Vector2(Next(-RangeX, RangeX), Next(-RangeY, RangeY));
            _speedFactor = Next(0.45f, 1.3f);
            _turnIn = Next(MinTurnTime, MaxTurnTime);
        }

        /// <summary>A small sway and a fast shake on top of the wandering point.</summary>
        private Vector2 Wobble(float time)
        {
            float x = 0.05f * Mathf.Sin(2.3f * time + _phase) + Jitter * Mathf.Sin(time * 17f);
            float y = 0.04f * Mathf.Sin(1.7f * time + 2f * _phase) + Jitter * Mathf.Sin(time * 23f + 1f);
            return new Vector2(x, y);
        }

        private float Next(float min, float max) => min + (float)_random.NextDouble() * (max - min);
    }
}
