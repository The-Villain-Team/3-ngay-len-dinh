using System;
using System.Collections.Generic;
using CongQuaExpress.Core;

namespace CongQuaExpress.Systems
{
    /// <summary>
    /// "No more seat requests" notice (user 2026-12-13, wording given by the user, timings PROPOSED): once today's last seat request
    /// (<see cref="LateBoardingFlow.LastSeatRequestEvent"/>: day 1 the worker, day 2 Cô Lan, day 3 Chị Xuân) is over and the player is
    /// seated in free play for <see cref="DelaySeconds"/>, the "Hệ thống Tích Đức" window tells the player that nobody will ask for the
    /// seat any more. It plays fast (<see cref="OpeningSystemStepKind.FastChime"/>), once per day (a day change reloads the scene).
    /// Plain C#; built and ticked by the <see cref="StorySystemsHost"/>.
    /// </summary>
    public sealed class NoMoreSeatRequestsNotice : IDisposable
    {
        public const float DelaySeconds = 1.0f;

        public const string Message =
            "Có vẻ hôm nay sẽ không còn ai đến xin ghế nữa,\nKý chủ vui lòng hãy tìm cách khác\nđể tích thêm Công đức.";

        private readonly EventDirector _director;
        private readonly Func<int> _day;
        private readonly Func<bool> _playerSeated;
        private readonly Func<bool> _isFree;
        private readonly OpeningSystemFlow _scene;
        private float _seatedFor;

        /// <param name="playerSeated">True while the protagonist sits on a seat.</param>
        /// <param name="isFree">True in free play (the host: Gameplay mode, no input lock, no dialogue, no Investigate, day still running).</param>
        public NoMoreSeatRequestsNotice(EventDirector director, IGameState gameState, IOpeningSystemView view, Func<int> currentDay,
            Func<bool> playerSeated, Func<bool> isFree)
        {
            if (gameState == null) { throw new ArgumentNullException(nameof(gameState)); }
            if (view == null) { throw new ArgumentNullException(nameof(view)); }

            _director = director ?? throw new ArgumentNullException(nameof(director));
            _day = currentDay ?? throw new ArgumentNullException(nameof(currentDay));
            _playerSeated = playerSeated ?? throw new ArgumentNullException(nameof(playerSeated));
            _isFree = isFree ?? throw new ArgumentNullException(nameof(isFree));
            _scene = new OpeningSystemFlow(gameState, view, Script());
        }

        /// <summary>True once the notice has started today (it never plays again).</summary>
        public bool HasPlayed { get; private set; }

        public bool IsPlaying => _scene.IsPlaying;

        /// <summary>True when today's last seat request is over (false on a day without seat requests).</summary>
        public bool RequestsOver
        {
            get
            {
                string last = LateBoardingFlow.LastSeatRequestEvent(_day());
                return last != null && _director.GetState(last) == EventRunState.Done;
            }
        }

        public static IReadOnlyList<OpeningSystemStep> Script() => new[]
        {
            new OpeningSystemStep(OpeningSystemStepKind.FastChime),
            new OpeningSystemStep(OpeningSystemStepKind.Window, Message),
            new OpeningSystemStep(OpeningSystemStepKind.CloseWindow),
        };

        public void Tick(float deltaTime)
        {
            if (HasPlayed)
            {
                return;
            }

            if (!RequestsOver || !_playerSeated() || !_isFree())
            {
                _seatedFor = 0f;
                return;
            }

            _seatedFor += deltaTime > 0f ? deltaTime : 0f;
            if (_seatedFor >= DelaySeconds)
            {
                HasPlayed = _scene.Start();
            }
        }

        /// <summary>Ends the window at once (tests, dev tools). False when it is not playing.</summary>
        public bool Skip() => _scene.Skip();

        public void Dispose() => _scene.Dispose();
    }
}
