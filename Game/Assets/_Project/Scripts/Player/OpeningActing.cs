using CongQuaExpress.Systems;

namespace CongQuaExpress.Player
{
    /// <summary>The protagonist's seated pose during the opening system scene.</summary>
    public enum OpeningActingPose
    {
        /// <summary>The normal seated sprite (no override).</summary>
        Normal,
        Surprised,
        LookLeft,
        LookRight,
    }

    /// <summary>
    /// Plain-C# script of the protagonist's acting in the opening "Hệ thống Tích Đức" scene (DL-530; art user-approved 2026-12-10):
    /// chimes → startled; first thought ("Tiếng gì vậy?") → looks left / right around the car; the system window and the winged
    /// mascot (top right, DL-561) → looks right at them; the window closes → a short startle; the last thought → normal again.
    /// Timings are PROPOSED (user 2026-12-10: "đồng bộ với luồng hệ thống, sao cho hợp lý").
    /// </summary>
    public sealed class OpeningActing
    {
        /// <summary>Seconds per glance while looking around (left, right, left, ...).</summary>
        public const float GlanceSeconds = 0.8f;

        /// <summary>Seconds of the short startle when the window closes.</summary>
        public const float CloseStartleSeconds = 0.6f;

        private enum Phase
        {
            Idle,
            Startled,
            LookingAround,
            WatchingSystem,
            CloseStartle,
            Calm,
        }

        private Phase _phase = Phase.Idle;
        private float _time;
        private bool _windowSeen;

        /// <summary>True from the first step until <see cref="End"/>.</summary>
        public bool IsActive => _phase != Phase.Idle;

        public OpeningActingPose Pose
        {
            get
            {
                switch (_phase)
                {
                    case Phase.Startled:
                        return OpeningActingPose.Surprised;
                    case Phase.LookingAround:
                        return ((int)(_time / GlanceSeconds)) % 2 == 0 ? OpeningActingPose.LookLeft : OpeningActingPose.LookRight;
                    case Phase.WatchingSystem:
                        return OpeningActingPose.LookRight;
                    case Phase.CloseStartle:
                        return _time < CloseStartleSeconds ? OpeningActingPose.Surprised : OpeningActingPose.Normal;
                    default:
                        return OpeningActingPose.Normal;
                }
            }
        }

        /// <summary>A step of the opening scene begins.</summary>
        public void OnStep(OpeningSystemStepKind kind)
        {
            switch (kind)
            {
                case OpeningSystemStepKind.Chime:
                case OpeningSystemStepKind.QuickChime:
                case OpeningSystemStepKind.FastChime:
                    Enter(Phase.Startled);
                    break;
                case OpeningSystemStepKind.Thought:
                    Enter(_windowSeen ? Phase.Calm : Phase.LookingAround);
                    break;
                case OpeningSystemStepKind.Window:
                case OpeningSystemStepKind.Activation:
                    _windowSeen = true;
                    if (_phase != Phase.WatchingSystem)
                    {
                        Enter(Phase.WatchingSystem);
                    }

                    break;
                case OpeningSystemStepKind.CloseWindow:
                    Enter(Phase.CloseStartle);
                    break;
            }
        }

        public void Tick(float deltaTime)
        {
            if (deltaTime > 0f)
            {
                _time += deltaTime;
            }
        }

        /// <summary>The scene ended or was skipped: back to the normal seated pose.</summary>
        public void End()
        {
            _phase = Phase.Idle;
            _time = 0f;
            _windowSeen = false;
        }

        private void Enter(Phase phase)
        {
            _phase = phase;
            _time = 0f;
        }
    }
}
