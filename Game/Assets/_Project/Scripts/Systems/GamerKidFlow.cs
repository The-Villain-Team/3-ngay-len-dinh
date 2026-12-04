using System;
using CongQuaExpress.Core;
using CongQuaExpress.Dialogue;
using CongQuaExpress.NPC;
using UnityEngine;

namespace CongQuaExpress.Systems
{
    /// <summary>Screen of the phone game (DL-527). Presentation and input only.</summary>
    public interface IPhoneGameView
    {
        /// <summary>Shows the phone and runs <paramref name="game"/>; calls <paramref name="finished"/> once, after the screen closed:
        /// true = survived, false = lost or gave up.</summary>
        void Play(PhoneSwordGame game, Action<bool> finished);

        /// <summary>Closes the screen at once without calling any callback.</summary>
        void Stop();
    }

    /// <summary>
    /// Day 3: the kid playing a game on his phone (user 2026-11-30, DL-527). Plain C#, same shape as <see cref="ClockMinigameFlow"/> plus
    /// the walk-in start of <see cref="KhangScamFlow"/>.
    /// <list type="bullet">
    /// <item><b>Bump:</b> the first time the player walks within range of the kid while nothing else runs, <c>D3_GAMER_KID</c> starts on
    /// its own; its <c>firstNode</c> is the bump ("you made me lose") and the choice "Xin lỗi" / "Đâu, để anh chơi cho". Until it ended
    /// the kid cannot be clicked.</item>
    /// <item><b>Game:</b> the choice runs <see cref="CommandIds.StartPhoneGame"/> after the dialogue; mode Cutscene while it runs.
    /// Won: <c>D3_GAMER_KID_WON</c> + <see cref="WinDialogue"/> (thanks; he will introduce his sister at the station). Lost / gave up:
    /// <c>D3_GAMER_KID_LOST</c> + <see cref="LoseDialogue"/> ("gà"). Clicking him again offers another try until a win. No Merit
    /// (user: meeting his sister is the reward).</item>
    /// </list>
    /// </summary>
    public sealed class GamerKidFlow : IDisposable
    {
        public static readonly NpcId Kid = NpcIds.Of(NpcIds.GamerKid);
        public static readonly DialogueId Dialogue = new DialogueId("D3_GAMER_KID");
        public static readonly DialogueId WinDialogue = new DialogueId("D3_GAMER_KID_WIN");
        public static readonly DialogueId LoseDialogue = new DialogueId("D3_GAMER_KID_LOSE");

        private readonly IDialogueRunner _runner;
        private readonly IStoryState _story;
        private readonly IGameState _gameState;
        private readonly IPhoneGameView _view;
        private readonly INpcMover _mover;
        private readonly Func<bool> _canStartScene;
        private readonly Func<Vector2?> _playerPosition;
        private readonly float _rangeX;
        private readonly Func<int> _seed;
        private GameModeHandle _mode;
        private bool _sceneRunning;

        /// <param name="mover">Where the kid is; null = no walk-in scene (<see cref="IntroDone"/> is true from the start).</param>
        /// <param name="canStartScene">Extra start gate for the walk-in scene (day 3, Gameplay mode, …). Null = always.</param>
        public GamerKidFlow(EventDirector director, IDialogueRunner runner, IStoryState story, IGameState gameState, IPhoneGameView view,
            INpcMover mover = null, Func<bool> canStartScene = null, Func<Vector2?> playerPosition = null,
            float rangeX = EventConfig.DefaultGamerKidRangeX, Func<int> seed = null)
        {
            if (director == null) throw new ArgumentNullException(nameof(director));
            _runner = runner ?? throw new ArgumentNullException(nameof(runner));
            _story = story ?? throw new ArgumentNullException(nameof(story));
            _gameState = gameState ?? throw new ArgumentNullException(nameof(gameState));
            _view = view ?? throw new ArgumentNullException(nameof(view));
            _mover = mover;
            _canStartScene = canStartScene ?? (() => true);
            _playerPosition = playerPosition ?? (() => null);
            _rangeX = Mathf.Max(0f, rangeX);
            _seed = seed ?? (() => Environment.TickCount);
            IntroDone = mover == null;
            director.RegisterDeferredCommand(new CommandId(CommandIds.StartPhoneGame), _ => Begin(), false);
            _runner.DialogueEnded += OnDialogueEnded;
        }

        /// <summary>The running game, or null.</summary>
        public PhoneSwordGame Current { get; private set; }

        public bool IsPlaying => Current != null;

        /// <summary>True once the bump scene has ended; until then the kid cannot be clicked.</summary>
        public bool IntroDone { get; private set; }

        public void Dispose()
        {
            _runner.DialogueEnded -= OnDialogueEnded;
            if (IsPlaying)
            {
                _view.Stop();
            }

            Current = null;
            ReleaseMode();
        }

        /// <summary>Starts the bump scene once the player is in range and nothing else runs (the host calls it every frame).</summary>
        public void Tick()
        {
            if (IntroDone || _sceneRunning || IsPlaying || _runner.IsRunning || !_canStartScene() || !PlayerInRange())
            {
                return;
            }

            if (_runner.StartDialogue(Dialogue, new DialogueContext(Kid, DialogueStartSource.EventDirector)) == DialogueStartResult.Started)
            {
                _sceneRunning = true;
                Debug.Log("[GamerKid] The player bumped into the kid.");
            }
        }

        /// <summary>Dev tools: starts the game now (also after a win). False when it is already open.</summary>
        public bool StartForDebug()
        {
            if (IsPlaying)
            {
                return false;
            }

            Start();
            return IsPlaying;
        }

        private bool PlayerInRange()
        {
            Vector2? player = _playerPosition();
            return player.HasValue && _mover.TryGetPosition(Kid, out Vector2 at) && Mathf.Abs(at.x - player.Value.x) <= _rangeX;
        }

        private void OnDialogueEnded(DialogueEndedArgs args)
        {
            if (_sceneRunning && args.Dialogue == Dialogue)
            {
                _sceneRunning = false;
                IntroDone = true;
            }
        }

        private void Begin()
        {
            if (IsPlaying || _story.Get(StoryFlags.GamerKidWon))
            {
                Debug.LogWarning("[GamerKid] Ignored: already playing or already won.");
                return;
            }

            Start();
        }

        private void Start()
        {
            IntroDone = true;
            _mode = _gameState.EnterMode(GameMode.Cutscene, this);
            Current = new PhoneSwordGame(_seed());
            _view.Play(Current, OnFinished);
        }

        private void OnFinished(bool won)
        {
            if (!IsPlaying)
            {
                return;
            }

            Current = null;
            ReleaseMode();
            _story.Set(won ? StoryFlags.GamerKidWon : StoryFlags.GamerKidLost, true);
            DialogueId next = won ? WinDialogue : LoseDialogue;
            DialogueStartResult result = _runner.StartDialogue(next, new DialogueContext(Kid, DialogueStartSource.EventDirector));
            if (result != DialogueStartResult.Started)
            {
                Debug.LogWarning($"[GamerKid] '{next}' did not start: {result}.");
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
