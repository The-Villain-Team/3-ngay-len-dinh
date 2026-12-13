using System;
using UnityEngine;

namespace CongQuaExpress.Systems
{
    /// <summary>What the cat is doing in <see cref="CatRedLightGame"/>.</summary>
    public enum CatLight
    {
        /// <summary>Green light: the cat looks away, the player may walk.</summary>
        Green,

        /// <summary>Short warning: the cat is turning round (still safe to move, time to stop).</summary>
        Turning,

        /// <summary>Red light: the cat watches; any step now is seen.</summary>
        Red,

        /// <summary>The cat saw the player move and is running farther away.</summary>
        Fleeing,
    }

    /// <summary>
    /// Day 3, Mướp the cat in car 4: "đèn xanh, đèn đỏ" (red light, green light; user 2026-12-14). Plain C#, no Unity objects: the flow
    /// feeds the player's x every frame. The player comes from the left (lower x) toward the cat.
    /// <list type="bullet">
    /// <item>Green (the cat looks away) for a random time, a short <see cref="CatLight.Turning"/> warning, then Red (the cat watches)
    /// for a random time, again and again.</item>
    /// <item>On Red, after <see cref="GraceSeconds"/>, a move of more than <see cref="MoveTolerance"/> from where the player stood is
    /// seen: one heart lost and the cat runs <see cref="FleeDistance"/> farther (never beyond the car end). No hearts left = lost.</item>
    /// <item>Within <see cref="CatchRange"/> of the cat (and not seen moving) = caught, won.</item>
    /// </list>
    /// Numbers are PROPOSED (player walk speed 1.5 u/s).
    /// </summary>
    public sealed class CatRedLightGame
    {
        public const int StartHearts = 3;
        public const float FirstGreenSeconds = 2.5f;
        public const float GreenMinSeconds = 1.8f;
        public const float GreenMaxSeconds = 4.2f;
        public const float TurningSeconds = 0.6f;
        public const float RedMinSeconds = 1.5f;
        public const float RedMaxSeconds = 3f;
        public const float GraceSeconds = 0.2f;
        public const float MoveTolerance = 0.12f;
        public const float FleeDistance = 4f;
        public const float FleeSeconds = 0.7f;
        public const float CatchRange = 1f;

        private readonly System.Random _random;
        private readonly float _catMaxX;
        private float _phaseLeft;
        private float _redElapsed;
        private float _anchorX;
        private bool _hasAnchor;
        private float _fleeFrom;
        private float _fleeTo;
        private float _fleeElapsed;
        private bool _lostAfterFlee;

        public CatRedLightGame(int seed, float catX, float catMaxX)
        {
            _random = new System.Random(seed);
            CatX = catX;
            _catMaxX = Mathf.Max(catX, catMaxX);
            Hearts = StartHearts;
            Phase = CatLight.Green;
            _phaseLeft = FirstGreenSeconds;
        }

        /// <summary>Raised when the cat sees the player move (a heart is lost).</summary>
        public event Action Spotted;

        public CatLight Phase { get; private set; }

        public int Hearts { get; private set; }

        public float CatX { get; private set; }

        public bool IsOver { get; private set; }

        public bool Won { get; private set; }

        /// <summary>True while the cat looks toward the player (Turning counts: it is turning toward them).</summary>
        public bool FacesPlayer => Phase == CatLight.Turning || Phase == CatLight.Red;

        /// <summary>Seconds left in the current phase (Fleeing: until the cat stops).</summary>
        public float PhaseSecondsLeft => Phase == CatLight.Fleeing ? Mathf.Max(0f, FleeSeconds - _fleeElapsed) : Mathf.Max(0f, _phaseLeft);

        /// <summary>Forget where the player stood (after a pause): the next Red measures from the player's position then.</summary>
        public void ForgetStance() => _hasAnchor = false;

        /// <summary>Ends the game as lost at once (the player walked out of the car).</summary>
        public void GiveUp()
        {
            if (!IsOver)
            {
                IsOver = true;
                Won = false;
            }
        }

        public void Tick(float deltaTime, float playerX)
        {
            if (IsOver)
            {
                return;
            }

            float dt = Mathf.Max(0f, deltaTime);
            if (Phase == CatLight.Fleeing)
            {
                TickFlee(dt);
                return;
            }

            if (Phase == CatLight.Red)
            {
                _redElapsed += dt;
                if (!_hasAnchor || _redElapsed <= GraceSeconds)
                {
                    _anchorX = playerX; // still allowed to come to a stop
                    _hasAnchor = true;
                }
                else if (Mathf.Abs(playerX - _anchorX) > MoveTolerance)
                {
                    Spot();
                    return;
                }
            }

            if (playerX >= CatX - CatchRange)
            {
                IsOver = true;
                Won = true;
                return;
            }

            _phaseLeft -= dt;
            if (_phaseLeft > 0f)
            {
                return;
            }

            switch (Phase)
            {
                case CatLight.Green:
                    Phase = CatLight.Turning;
                    _phaseLeft = TurningSeconds;
                    break;
                case CatLight.Turning:
                    Phase = CatLight.Red;
                    _phaseLeft = Range(RedMinSeconds, RedMaxSeconds);
                    _redElapsed = 0f;
                    _hasAnchor = false;
                    break;
                default:
                    StartGreen();
                    break;
            }
        }

        private void Spot()
        {
            Hearts = Mathf.Max(0, Hearts - 1);
            _lostAfterFlee = Hearts == 0;
            Phase = CatLight.Fleeing;
            _fleeFrom = CatX;
            _fleeTo = Mathf.Min(CatX + FleeDistance, _catMaxX);
            _fleeElapsed = 0f;
            Spotted?.Invoke();
        }

        private void TickFlee(float dt)
        {
            _fleeElapsed += dt;
            float k = Mathf.Clamp01(_fleeElapsed / FleeSeconds);
            CatX = Mathf.Lerp(_fleeFrom, _fleeTo, 1f - (1f - k) * (1f - k));
            if (k < 1f)
            {
                return;
            }

            if (_lostAfterFlee)
            {
                IsOver = true;
                Won = false;
                return;
            }

            StartGreen();
        }

        private void StartGreen()
        {
            Phase = CatLight.Green;
            _phaseLeft = Range(GreenMinSeconds, GreenMaxSeconds);
            _hasAnchor = false;
        }

        private float Range(float min, float max) => min + (float)_random.NextDouble() * (max - min);
    }
}
