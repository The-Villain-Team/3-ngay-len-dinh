using System;
using System.Collections.Generic;
using CongQuaExpress.Core;
using CongQuaExpress.Interaction;

namespace CongQuaExpress.Systems
{
    /// <summary>
    /// The Investigate guide (DL-559, user 2026-12-10): the first time the Investigate screen opens (only while <c>shouldPlay</c> holds;
    /// the host: day 1), the "Hệ thống Tích Đức" window (same view as DL-530 / DL-557) explains how to search, instead of the Focus View
    /// tutorial banner, which covered the character. It starts <see cref="StartDelaySeconds"/> after <c>Started</c>, so the Focus View
    /// has taken its blurred backdrop first, and only if Investigate is still open. Holds the Cutscene mode while shown; the Focus View
    /// ignores its input meanwhile (the host sets <c>FocusView.InputBlocked</c>). Plays once per run. Wording PROPOSED.
    /// </summary>
    public sealed class InvestigateGuide : IDisposable
    {
        public const float StartDelaySeconds = 0.35f;

        private readonly OpeningSystemFlow _scene;
        private readonly IInvestigateSession _investigate;
        private readonly Func<bool> _shouldPlay;
        private float _pending = -1f;

        /// <param name="shouldPlay">Whether the guide may play now (the host: day 1). Null = always.</param>
        public InvestigateGuide(IGameState gameState, IOpeningSystemView view, IInvestigateSession investigate, Func<bool> shouldPlay = null)
        {
            if (gameState == null) { throw new ArgumentNullException(nameof(gameState)); }
            if (view == null) { throw new ArgumentNullException(nameof(view)); }

            _investigate = investigate ?? throw new ArgumentNullException(nameof(investigate));
            _shouldPlay = shouldPlay;
            _scene = new OpeningSystemFlow(gameState, view, Script());
            _investigate.Started += OnStarted;
            _investigate.Exited += OnExited;
        }

        /// <summary>False = the guide never starts (PlayMode tests that drive Investigate set it; default true).</summary>
        public bool Enabled { get; set; } = true;

        /// <summary>True while the guide window is on screen.</summary>
        public bool IsPlaying => _scene.IsPlaying;

        /// <summary>True once the guide has started in this run (it never plays again).</summary>
        public bool HasPlayed { get; private set; }

        /// <summary>True while waiting the short delay before the window opens.</summary>
        public bool IsPending => _pending >= 0f;

        /// <summary>The window text (PROPOSED, 2026-12-10; edit here). Each page fits the window's 5 body lines.</summary>
        public static IReadOnlyList<OpeningSystemStep> Script() => new[]
        {
            new OpeningSystemStep(OpeningSystemStepKind.QuickChime),
            new OpeningSystemStep(OpeningSystemStepKind.Window,
                "[Hướng dẫn: Investigate]\n\nDi chuột quanh nhân vật để tìm\nnhững chi tiết bất thường."),
            new OpeningSystemStep(OpeningSystemStepKind.Window,
                "Giữ chuột trái vào điểm nghi vấn\nđể điều tra.\n\nMỗi điểm điều tra xong dùng 1 lượt."),
            new OpeningSystemStep(OpeningSystemStepKind.CloseWindow),
        };

        /// <summary>Counts down the start delay; call every frame.</summary>
        public void Tick(float deltaTime)
        {
            if (_pending < 0f)
            {
                return;
            }

            _pending -= deltaTime > 0f ? deltaTime : 0f;
            if (_pending > 0f)
            {
                return;
            }

            _pending = -1f;
            if (_investigate.IsActive && !HasPlayed)
            {
                HasPlayed = _scene.Start();
            }
        }

        /// <summary>Ends the window at once (tests, dev tools). False when it is not playing.</summary>
        public bool Skip() => _scene.Skip();

        public void Dispose()
        {
            _investigate.Started -= OnStarted;
            _investigate.Exited -= OnExited;
            _scene.Dispose();
        }

        private void OnStarted(NpcId npc)
        {
            if (Enabled && !HasPlayed && (_shouldPlay == null || _shouldPlay()))
            {
                _pending = StartDelaySeconds;
            }
        }

        private void OnExited(NpcId npc)
        {
            _pending = -1f; // left before the window opened: try again on the next Investigate
        }
    }
}
