using System;
using System.Collections.Generic;
using CongQuaExpress.Core;

namespace CongQuaExpress.Systems
{
    /// <summary>Kind of one beat of the opening "Hệ thống Tích Đức" scene (DL-530).</summary>
    public enum OpeningSystemStepKind
    {
        /// <summary>"Ting! Ting!" system chimes; continues by itself.</summary>
        Chime,

        /// <summary>A protagonist thought at the bottom of the screen; a click continues.</summary>
        Thought,

        /// <summary>The system window (opens with an error sound and a glitch the first time); a click continues.</summary>
        Window,

        /// <summary>A window page with the "Đang kích hoạt..." bar that fills to 100 %, then <see cref="OpeningSystemStep.After"/>.</summary>
        Activation,

        /// <summary>The system window collapses; continues by itself.</summary>
        CloseWindow,

        /// <summary>One short "Ting!" (about 0.4 s); as the first step it also skips the start delay (Investigate unlock, user 2026-12-10).</summary>
        QuickChime,

        /// <summary>
        /// Like <see cref="QuickChime"/>, and the rest of this window plays fast: the mascot leads by a moment only, the text types
        /// quicker (user 2026-12-13: the "no more seat requests" notice shows faster than the first windows).
        /// </summary>
        FastChime,
    }

    /// <summary>One beat of the opening scene.</summary>
    public readonly struct OpeningSystemStep
    {
        public OpeningSystemStep(OpeningSystemStepKind kind, string text = "", string after = "")
        {
            Kind = kind;
            Text = text ?? string.Empty;
            After = after ?? string.Empty;
        }

        public OpeningSystemStepKind Kind { get; }

        public string Text { get; }

        /// <summary><see cref="OpeningSystemStepKind.Activation"/> only: the line shown once the bar is full.</summary>
        public string After { get; }
    }

    /// <summary>Plays the opening steps; calls back once (also after a skip).</summary>
    public interface IOpeningSystemView
    {
        void Play(IReadOnlyList<OpeningSystemStep> steps, Action<bool> finished);

        /// <summary>Hides the view at once without calling back.</summary>
        void Stop();
    }

    /// <summary>
    /// DL-530 (user, 2026-12-05): at the start of Day 1 the seated protagonist hears system chimes and a "Hệ thống Tích Đức" window
    /// (manhwa style) introduces the Merit mission and the reward / punishment at the end of each day. Plays once per run, only on
    /// day 1 and never after a day change (the scene reload). Holds the Cutscene mode, so Báo's event (which needs Gameplay) waits
    /// until it ends. Wording PROPOSED (<see cref="DefaultScript"/>); the end-of-day result itself is not built (ST-05).
    /// </summary>
    public sealed class OpeningSystemFlow : IDisposable
    {
        public const string Title = "HỆ THỐNG TÍCH ĐỨC";

        private readonly IGameState _gameState;
        private readonly IOpeningSystemView _view;
        private readonly IReadOnlyList<OpeningSystemStep> _steps;
        private GameModeHandle _mode;

        public OpeningSystemFlow(IGameState gameState, IOpeningSystemView view, IReadOnlyList<OpeningSystemStep> steps = null)
        {
            _gameState = gameState ?? throw new ArgumentNullException(nameof(gameState));
            _view = view ?? throw new ArgumentNullException(nameof(view));
            _steps = steps ?? DefaultScript();
        }

        public bool IsPlaying { get; private set; }

        public bool HasPlayed { get; private set; }

        /// <summary>True when the player pressed "Bỏ qua".</summary>
        public bool WasSkipped { get; private set; }

        /// <summary>Raised once when the scene ends (finished or skipped).</summary>
        public event Action Finished;

        /// <summary>True for a fresh run on day 1 (no day carried over a scene reload).</summary>
        public static bool ShouldPlay(int day, bool carriedOver) => day == 1 && !carriedOver;

        /// <summary>The scene text (PROPOSED, approved draft 2026-12-05; edit here).</summary>
        public static IReadOnlyList<OpeningSystemStep> DefaultScript() => new[]
        {
            new OpeningSystemStep(OpeningSystemStepKind.Chime),
            new OpeningSystemStep(OpeningSystemStepKind.Thought, "(...Tiếng gì vậy?)"),
            new OpeningSystemStep(OpeningSystemStepKind.Activation, "Phát hiện Ký chủ phù hợp.\nĐang kích hoạt...", "Kích hoạt thành công!"),
            new OpeningSystemStep(OpeningSystemStepKind.Window,
                "[Chào mừng Ký chủ!]\n\nNhiệm vụ: Trong 3 ngày đi metro,\nhãy giúp đỡ người khác để tích Công đức."),
            new OpeningSystemStep(OpeningSystemStepKind.Window,
                "Cuối mỗi ngày, Hệ thống sẽ tổng kết:\n\n• Đủ Công đức  →  Phần thưởng\n• Không đủ  →  Hình phạt"),
            new OpeningSystemStep(OpeningSystemStepKind.CloseWindow),
            new OpeningSystemStep(OpeningSystemStepKind.Thought, "(...Mình bị ảo giác à?)"),
        };

        /// <summary>Starts the scene (Cutscene mode). False while it is already playing.</summary>
        public bool Start()
        {
            if (IsPlaying)
            {
                return false;
            }

            IsPlaying = true;
            WasSkipped = false;
            _mode = _gameState.EnterMode(GameMode.Cutscene, this);
            _view.Play(_steps, OnFinished);
            return true;
        }

        /// <summary>Ends the scene at once, like "Bỏ qua" (tests, dev panel). False when it is not playing.</summary>
        public bool Skip()
        {
            if (!IsPlaying)
            {
                return false;
            }

            _view.Stop();
            OnFinished(true);
            return true;
        }

        public void Dispose()
        {
            if (IsPlaying)
            {
                IsPlaying = false;
                _view.Stop();
            }

            ReleaseMode();
        }

        private void OnFinished(bool skipped)
        {
            if (!IsPlaying)
            {
                return;
            }

            IsPlaying = false;
            HasPlayed = true;
            WasSkipped = skipped;
            ReleaseMode();
            Finished?.Invoke();
        }

        private void ReleaseMode()
        {
            GameModeHandle mode = _mode;
            _mode = null;
            if (mode != null)
            {
                _gameState.ExitMode(mode);
            }
        }
    }
}
