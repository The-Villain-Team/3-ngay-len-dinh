using System;
using CongQuaExpress.Core;
using CongQuaExpress.Dialogue;
using CongQuaExpress.NPC;
using UnityEngine;

namespace CongQuaExpress.Systems
{
    /// <summary>Screen of Anh Hưng's clock mini game (DL-517; three stages since 2026-11-29). Presentation and mouse input only.</summary>
    public interface IClockMinigameView
    {
        /// <summary>Plays the session from its current stage; calls <paramref name="finished"/> once, after the screen closed:
        /// true = all stages solved, false = gave up or the stage 3 countdown ran out.</summary>
        void Play(ClockRepairSession session, Action<bool> finished);

        /// <summary>Closes the screen at once without calling any callback.</summary>
        void Stop();
    }

    /// <summary>
    /// Anh Hưng's clock mini game (user 2026-11-28, DL-517). Plain C#, same shape as <see cref="PhotoMinigameFlow"/>.
    /// <list type="bullet">
    /// <item>His click dialogue <c>D2_ANH_HUNG</c> offers it; the choice runs <see cref="CommandIds.StartClockMinigame"/> after that
    /// dialogue ended. While it runs the mode is Cutscene.</item>
    /// <item>Solved: sets <c>D2_HUNG_CLOCK_FIXED</c> and starts <see cref="WinDialogue"/> (he gives the player a watch; the Achievement
    /// line). The +30 s play time (today and the next day) needs the Timer (P1-39 – P1-41), which does not exist yet: the flag is what
    /// it will read (OPEN_QUESTIONS ST-19). Gave up: <see cref="GiveUpDialogue"/>; it can be tried again. No Merit, no station cost
    /// (PROPOSED).</item>
    /// <item>User 2026-12-11 (DL-574): the story plays only the hands stage (<see cref="StoryStartStage"/>, 40 s countdown); every try
    /// starts there. The gears and oiling stages (DL-520 – DL-522) stay in code, reachable through <see cref="StartForDebug"/>; a debug
    /// run that is lost resumes at the stage / gear level reached, a win returns to <see cref="StoryStartStage"/>.</item>
    /// </list>
    /// </summary>
    public sealed class ClockMinigameFlow : IDisposable
    {
        public static readonly NpcId Hung = NpcIds.Of(NpcIds.AnhHung);
        public static readonly DialogueId WinDialogue = new DialogueId("D2_ANH_HUNG_WIN");
        public static readonly DialogueId GiveUpDialogue = new DialogueId("D2_ANH_HUNG_GIVEUP");

        private readonly IDialogueRunner _runner;
        private readonly IStoryState _story;
        private readonly IGameState _gameState;
        private readonly IClockMinigameView _view;
        private readonly Func<int> _seed;
        private readonly ClockRepairSettings _settings;
        /// <summary>Where the story's clock game starts (DL-574: hands only; was the gears, DL-520).</summary>
        public const ClockRepairStage StoryStartStage = ClockRepairStage.Hands;

        private GameModeHandle _mode;
        private ClockRepairStage _resumeStage = StoryStartStage;
        private int _resumeGearLevel;

        public ClockMinigameFlow(EventDirector director, IDialogueRunner runner, IStoryState story, IGameState gameState,
            IClockMinigameView view, Func<int> seed = null, ClockRepairSettings settings = null)
        {
            if (director == null) throw new ArgumentNullException(nameof(director));
            _runner = runner ?? throw new ArgumentNullException(nameof(runner));
            _story = story ?? throw new ArgumentNullException(nameof(story));
            _gameState = gameState ?? throw new ArgumentNullException(nameof(gameState));
            _view = view ?? throw new ArgumentNullException(nameof(view));
            _seed = seed ?? (() => Environment.TickCount);
            _settings = settings ?? new ClockRepairSettings();
            director.RegisterDeferredCommand(new CommandId(CommandIds.StartClockMinigame), _ => Begin(), false);
        }

        /// <summary>The running repair, or null.</summary>
        public ClockRepairSession Current { get; private set; }

        /// <summary>The stage the next try starts at.</summary>
        public ClockRepairStage ResumeStage => _resumeStage;

        /// <summary>The gear level the next try starts at (when it starts at the gears).</summary>
        public int ResumeGearLevel => _resumeGearLevel;

        public bool IsPlaying => Current != null;

        public void Dispose()
        {
            if (IsPlaying)
            {
                _view.Stop();
            }

            Current = null;
            ReleaseMode();
        }

        /// <summary>Dev tools: starts the game now at <paramref name="stage"/> (also after a win, for testing). False when it is already open.</summary>
        public bool StartForDebug(ClockRepairStage stage = StoryStartStage)
        {
            if (IsPlaying)
            {
                return false;
            }

            _resumeStage = stage;
            _resumeGearLevel = 0;
            Start();
            return IsPlaying;
        }

        private void Begin()
        {
            if (IsPlaying || _story.Get(StoryFlags.HungClockFixed))
            {
                Debug.LogWarning("[ClockMinigame] Ignored: already playing or already solved.");
                return;
            }

            Start();
        }

        private void Start()
        {
            _mode = _gameState.EnterMode(GameMode.Cutscene, this);
            Current = ClockRepairSession.Create(_seed(), _settings, _resumeStage, _resumeGearLevel);
            _view.Play(Current, OnFinished);
        }

        private void OnFinished(bool solved)
        {
            if (!IsPlaying)
            {
                return;
            }

            ClockRepairStage reached = Current.Stage;
            int reachedLevel = Current.GearLevel;
            Current = null;
            ReleaseMode();
            bool restart = solved || reached > ClockRepairStage.Hands;
            _resumeStage = restart ? StoryStartStage : reached;
            _resumeGearLevel = !restart && reached == ClockRepairStage.Gears ? reachedLevel : 0;
            if (solved)
            {
                _story.Set(StoryFlags.HungClockFixed, true);
            }

            DialogueId next = solved ? WinDialogue : GiveUpDialogue;
            DialogueStartResult result = _runner.StartDialogue(next, new DialogueContext(Hung, DialogueStartSource.EventDirector));
            if (result != DialogueStartResult.Started)
            {
                Debug.LogWarning($"[ClockMinigame] '{next}' did not start: {result}.");
            }
        }

        private void ReleaseMode()
        {
            GameModeHandle mode = _mode;
            _mode = null;
            mode?.Dispose();
        }
    }
}
