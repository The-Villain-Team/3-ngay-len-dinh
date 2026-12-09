using System;
using CongQuaExpress.Core;
using CongQuaExpress.NPC;

namespace CongQuaExpress.Systems
{
    /// <summary>
    /// Day 3 (user 2026-12-05): Thiên Ân walks back and forth between two x positions across one or two cars near Thiên Bảo, waiting a
    /// moment at each end. He stands still whenever the game is not in Gameplay (a dialogue, Investigate, a cutscene) and walks on after.
    /// Range and pause are PROPOSED. Plain C#; the story host ticks it.
    /// </summary>
    public sealed class Day3AnWander
    {
        public static readonly NpcId An = new NpcId(NpcIds.ThienAn);

        /// <summary>Default walking range: the right part of car 1 to the middle of car 2 (PROPOSED).</summary>
        public const float DefaultMinX = 24f;

        public const float DefaultMaxX = 50f;

        public const float DefaultPauseSeconds = 2f;

        private readonly INpcMover _mover;
        private readonly IGameState _gameState;
        private readonly Func<bool> _active;
        private readonly float _minX;
        private readonly float _maxX;
        private readonly float _pauseSeconds;
        private float _pause;
        private bool _walking;

        public Day3AnWander(INpcMover mover, IGameState gameState, Func<bool> active, float minX = DefaultMinX, float maxX = DefaultMaxX,
            float pauseSeconds = DefaultPauseSeconds)
        {
            _mover = mover ?? throw new ArgumentNullException(nameof(mover));
            _gameState = gameState ?? throw new ArgumentNullException(nameof(gameState));
            _active = active ?? (() => true);
            _minX = Math.Min(minX, maxX);
            _maxX = Math.Max(minX, maxX);
            _pauseSeconds = Math.Max(0f, pauseSeconds);
        }

        public bool IsWalking => _walking && _mover.IsMoving(An);

        public void Tick(float deltaTime)
        {
            if (!_active() || _gameState.CurrentMode != GameMode.Gameplay || !_mover.TryGetPosition(An, out UnityEngine.Vector2 position))
            {
                if (_walking)
                {
                    _mover.Stop(An); // he stops to talk, to be investigated or during a cutscene
                    _walking = false;
                }

                return;
            }

            if (_walking)
            {
                if (_mover.IsMoving(An))
                {
                    return;
                }

                _walking = false;
                _pause = _pauseSeconds;
            }

            if (_pause > 0f)
            {
                _pause -= deltaTime;
                return;
            }

            // Walk to the end that is farther away (from inside the range this alternates between the two ends).
            float target = Math.Abs(position.x - _minX) >= Math.Abs(position.x - _maxX) ? _minX : _maxX;
            _walking = _mover.MoveTo(An, target);
        }
    }
}
