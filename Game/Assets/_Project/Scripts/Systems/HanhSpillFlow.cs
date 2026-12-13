using System;
using CongQuaExpress.Core;
using CongQuaExpress.Dialogue;
using CongQuaExpress.NPC;
using UnityEngine;

namespace CongQuaExpress.Systems
{
    /// <summary>Screen of Cô Hạnh's catch game. Presentation and input only.</summary>
    public interface IHanhCatchView
    {
        /// <summary>Shows the screen and runs <paramref name="game"/>; calls <paramref name="finished"/> once, after it closed: true = won.</summary>
        void Play(HanhCatchGame game, Action<bool> finished);

        /// <summary>Closes the screen at once without calling any callback.</summary>
        void Stop();
    }

    /// <summary>How the player notices the spill (user 2026-12-13).</summary>
    public enum HanhSpillNotice
    {
        /// <summary>She is in the camera view: the player sees it happen.</summary>
        Seen,

        /// <summary>Out of view but near enough: only the sound, from her side.</summary>
        Heard,

        /// <summary>Too far: nothing; the player can still find her later.</summary>
        None,
    }

    /// <summary>The spilled things on the floor beside Cô Hạnh and the sound of the spill (scene side; greybox).</summary>
    public interface IHanhSpillStage
    {
        void ShowSpill();

        void HideSpill();

        /// <summary>Whether the player sees, hears or misses the spill right now (camera view, distance).</summary>
        HanhSpillNotice Notice();

        /// <summary>The spill sound, panned toward her side of the player.</summary>
        void PlaySpillSound();
    }

    /// <summary>
    /// Day 2, Cô Hạnh after a refusal (DAY2_PLAN §3.2; DL-610, user 2026-12-13). Plain C#.
    /// <list type="number">
    /// <item>Refused: she walks to a free spot out of view and stands there (<see cref="Day2SeatRequestFlow.RefusalStandX"/>).
    /// <see cref="SpillDelaySeconds"/> of free play later her things spill (<c>D2_HANH_SPILLED</c>, mess at her feet). How the player
    /// notices it (user 2026-12-13, <see cref="IHanhSpillStage.Notice"/>): in the camera view = sees it (<see cref="SeenDialogue"/>);
    /// out of view but near = the sound from her side + <see cref="HeardDialogue"/> ("Bên kia có tiếng động gì vậy nhỉ?" / "Thôi kệ, khi
    /// nào rảnh mình qua xem thử"); too far = nothing. Nothing else waits for it (Nguyên comes on his own schedule).</item>
    /// <item>Clicking her opens <see cref="Dialogue"/> (openings follow the flags): "Để cháu giúp cô" runs
    /// <see cref="CommandIds.StartHanhCatch"/> and <c>SPEND_STATIONS 1</c> (every try costs a station). Won: <c>D2_HANH_CLEANED</c>,
    /// +1 once, mess gone, thanks. Lost: <c>D2_HANH_CLEAN_LOST</c>, retry or leave it. "Thôi, cô tự dọn nhé" sets
    /// <c>D2_HANH_SPILL_SKIPPED</c> in data (no extra loss); the mess is gone after the next station.</item>
    /// </list>
    /// </summary>
    public sealed class HanhSpillFlow : IDisposable
    {
        public static readonly NpcId Hanh = NpcIds.Of(NpcIds.CoHanh);
        public static readonly DialogueId Dialogue = new DialogueId("D2_HANH_SPILL");
        public static readonly DialogueId HeardDialogue = new DialogueId("D2_HANH_SPILL_HEARD");
        public static readonly DialogueId SeenDialogue = new DialogueId("D2_HANH_SPILL_SEEN");

        /// <summary>Seconds of free play after she has stopped before her things spill (PROPOSED; user: "không lâu").</summary>
        public const float SpillDelaySeconds = 3f;

        private readonly IDialogueRunner _runner;
        private readonly IStoryState _story;
        private readonly IMeritLedger _merit;
        private readonly IGameState _gameState;
        private readonly IHanhCatchView _view;
        private readonly IHanhSpillStage _stage;
        private readonly TrainJourney _journey;
        private readonly Func<bool> _hanhStanding;
        private readonly Func<bool> _freePlay;
        private readonly Func<int> _seed;
        private GameModeHandle _mode;
        private float _standingWait;
        private DialogueId? _noticeQueued;
        private bool _resultQueued;
        private bool _hideAtNextStation;

        /// <param name="hanhStanding">True while Cô Hạnh stands at her spot after a refusal.</param>
        /// <param name="freePlay">Gameplay mode, no lock, no dialogue, no Investigate, the right day.</param>
        public HanhSpillFlow(EventDirector director, IDialogueRunner runner, IStoryState story, IMeritLedger merit, IGameState gameState,
            IHanhCatchView view, IHanhSpillStage stage, TrainJourney journey, Func<bool> hanhStanding, Func<bool> freePlay,
            Func<int> seed = null)
        {
            if (director == null) throw new ArgumentNullException(nameof(director));
            _runner = runner ?? throw new ArgumentNullException(nameof(runner));
            _story = story ?? throw new ArgumentNullException(nameof(story));
            _merit = merit;
            _gameState = gameState ?? throw new ArgumentNullException(nameof(gameState));
            _view = view ?? throw new ArgumentNullException(nameof(view));
            _stage = stage;
            _journey = journey;
            _hanhStanding = hanhStanding ?? (() => false);
            _freePlay = freePlay ?? (() => true);
            _seed = seed ?? (() => Environment.TickCount);
            director.RegisterDeferredCommand(new CommandId(CommandIds.StartHanhCatch), _ => Begin(), false);
            if (_journey != null)
            {
                _journey.StationArrived += OnStationArrived;
            }
        }

        /// <summary>The running game, or null.</summary>
        public HanhCatchGame Current { get; private set; }

        public bool IsPlaying => Current != null;

        public bool Spilled => _story.Get(StoryFlags.HanhSpilled);

        /// <summary>How the player noticed the spill (valid once <see cref="Spilled"/>).</summary>
        public HanhSpillNotice Notice { get; private set; } = HanhSpillNotice.None;

        public void Dispose()
        {
            if (_journey != null)
            {
                _journey.StationArrived -= OnStationArrived;
            }

            if (IsPlaying)
            {
                _view.Stop();
            }

            Current = null;
            ReleaseMode();
        }

        public void Tick(float deltaTime)
        {
            if (!Spilled && !IsPlaying && _story.Get(StoryFlags.HanhRefused) && _hanhStanding() && _freePlay() && !_runner.IsRunning)
            {
                _standingWait += Mathf.Max(0f, deltaTime);
                if (_standingWait >= SpillDelaySeconds)
                {
                    Spill();
                }
            }

            if (_noticeQueued.HasValue && !_runner.IsRunning && _freePlay() && TryStart(_noticeQueued.Value))
            {
                _noticeQueued = null;
            }

            if (_resultQueued && !IsPlaying && !_runner.IsRunning)
            {
                _resultQueued = !TryStart(Dialogue);
            }
        }

        /// <summary>
        /// Click on Cô Hạnh while she stands after a refusal: opens <see cref="Dialogue"/> and consumes the click. Other clicks pass.
        /// </summary>
        public bool TryHandleClick(NpcId npc)
        {
            if (npc != Hanh || !_story.Get(StoryFlags.HanhRefused) || !_hanhStanding() || IsPlaying || _runner.IsRunning)
            {
                return false;
            }

            TryStart(Dialogue);
            return true;
        }

        /// <summary>Dev tools: spills now (needs no refusal; the sound and the two thoughts play).</summary>
        public void SpillForDebug() => Spill();

        /// <summary>Dev tools: starts the game now (no station cost). False when one is already open.</summary>
        public bool StartForDebug()
        {
            if (IsPlaying)
            {
                return false;
            }

            Start();
            return IsPlaying;
        }

        private void OnStationArrived(int index)
        {
            if (_hideAtNextStation)
            {
                _hideAtNextStation = false;
                _stage?.HideSpill(); // she has picked it all up herself
            }

            if (Spilled && _story.Get(StoryFlags.HanhSpillSkipped) && !_story.Get(StoryFlags.HanhCleaned))
            {
                _hideAtNextStation = true;
            }
        }

        private void Spill()
        {
            if (Spilled)
            {
                return;
            }

            _story.Set(StoryFlags.HanhSpilled, true);
            _stage?.ShowSpill();
            Notice = _stage != null ? _stage.Notice() : HanhSpillNotice.Heard;
            Debug.Log($"[HanhSpill] Cô Hạnh's things spilled; the player: {Notice}.");
            if (Notice == HanhSpillNotice.None)
            {
                return; // too far away: no sound, no thought (user 2026-12-13); she can still be found
            }

            _stage?.PlaySpillSound();
            DialogueId dialogue = Notice == HanhSpillNotice.Seen ? SeenDialogue : HeardDialogue;
            _noticeQueued = !_runner.IsRunning && _freePlay() && TryStart(dialogue) ? (DialogueId?)null : dialogue;
        }

        private bool TryStart(DialogueId dialogue)
        {
            DialogueStartResult result = _runner.StartDialogue(dialogue, new DialogueContext(Hanh, DialogueStartSource.EventDirector));
            if (result == DialogueStartResult.Started)
            {
                return true;
            }

            if (result != DialogueStartResult.RejectedAlreadyRunning)
            {
                Debug.LogWarning($"[HanhSpill] '{dialogue}' did not start: {result}.");
                return true; // do not retry a dialogue that cannot start
            }

            return false;
        }

        private void Begin()
        {
            if (IsPlaying || _story.Get(StoryFlags.HanhCleaned))
            {
                Debug.LogWarning("[HanhSpill] Ignored: already playing or already done.");
                return;
            }

            Start();
        }

        private void Start()
        {
            _mode = _gameState.EnterMode(GameMode.Cutscene, this);
            Current = new HanhCatchGame(_seed());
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
            if (won)
            {
                _story.Set(StoryFlags.HanhCleaned, true);
                _merit?.Award(MeritAwards.HanhCleaned); // once per run
                _stage?.HideSpill();
            }
            else
            {
                _story.Set(StoryFlags.HanhCleanLost, true);
            }

            _resultQueued = !TryStart(Dialogue);
        }

        private void ReleaseMode()
        {
            GameModeHandle mode = _mode;
            _mode = null;
            mode?.Dispose();
        }
    }
}
