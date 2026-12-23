using System;
using CongQuaExpress.Core;
using CongQuaExpress.Dialogue;
using CongQuaExpress.NPC;
using UnityEngine;

namespace CongQuaExpress.Systems
{
    /// <summary>The on-screen part of the cat chase (light, hearts, banners). Presentation only; it must not block world clicks.</summary>
    public interface ICatChaseView
    {
        void Show(CatRedLightGame game);

        /// <summary>The end banner (caught / ran away) while the flow waits a moment before it closes.</summary>
        void ShowResult(bool won);

        void Hide();
    }

    /// <summary>The cat in the world (scene side; greybox).</summary>
    public interface ICatChaseStage
    {
        /// <summary>Puts the cat at <paramref name="x"/> in car 4 and turns it toward (or away from) the player.</summary>
        void ShowCat(float x, CatLight phase);

        /// <summary>The player holds the cat: it is no longer in car 4.</summary>
        void HideCat();

        /// <summary>The cat is back with the old woman.</summary>
        void PlaceCatWithGranny();

        /// <summary>While the game runs: the camera keeps both the player and the cat in view (called every frame).</summary>
        void FrameChase(float playerX, float catX);

        /// <summary>The camera follows the player again.</summary>
        void ReleaseFrame();
    }

    /// <summary>
    /// Day 3: the old woman in car 3 cannot catch her cat Mướp, which ran off to car 4; the player goes over and catches it by playing
    /// "đèn xanh, đèn đỏ" (user 2026-12-14). Plain C#.
    /// <list type="number">
    /// <item>Clicking her opens <see cref="GrannyDialogue"/> (openings by flag). "Để cháu bắt giúp bà" / "Để cháu thử lại" run
    /// <see cref="CommandIds.StartCatChase"/> + <c>SPEND_STATIONS 1</c> (every try costs a station, user): the chase is armed.</item>
    /// <item>Armed, the first free-play moment the player is inside car 4 (x ≥ <c>carLeft</c>) plays <see cref="RulesDialogue"/>, then
    /// the game runs in the world: the player walks with the normal controls, <see cref="CatRedLightGame"/> watches. It pauses while
    /// anything else holds the screen (dialogue, Investigate, a prompt). Leaving car 4 to the left = the cat runs away (lost).</item>
    /// <item>Won: <c>D3_CAT_CAUGHT</c>, the cat leaves car 4 with the player, <see cref="CaughtDialogue"/>. Clicking the old woman then
    /// offers "Trả mèo cho bà" (<c>D3_CAT_RETURNED</c> + Merit +1 in data) and the cat appears beside her. Lost: <c>D3_CAT_ESCAPED</c>,
    /// <see cref="EscapedDialogue"/>; she offers another try.</item>
    /// </list>
    /// </summary>
    public sealed class CatChaseFlow : IDisposable
    {
        public static readonly NpcId Granny = NpcIds.Of(NpcIds.CatGranny);
        public static readonly NpcId Cat = NpcIds.Of(NpcIds.Cat);
        public static readonly DialogueId GrannyDialogue = new DialogueId("D3_CAT_GRANNY");
        public static readonly DialogueId RulesDialogue = new DialogueId("D3_CAT_RULES");
        public static readonly DialogueId CaughtDialogue = new DialogueId("D3_CAT_CAUGHT");
        public static readonly DialogueId EscapedDialogue = new DialogueId("D3_CAT_ESCAPED");

        /// <summary>How far into car 4 the player must be before the chase begins (PROPOSED).</summary>
        public const float EntryMargin = 0.6f;

        /// <summary>How far back out of car 4 counts as leaving the chase (PROPOSED).</summary>
        public const float LeaveMargin = 0.5f;

        /// <summary>The end banner stays this long before the result dialogue.</summary>
        public const float ResultSeconds = 1.3f;

        private readonly IDialogueRunner _runner;
        private readonly IStoryState _story;
        private readonly ICatChaseView _view;
        private readonly ICatChaseStage _stage;
        private readonly Func<float?> _playerX;
        private readonly Func<bool> _freePlay;
        private readonly Func<int> _seed;
        private readonly float _carLeft;
        private readonly float _catStartX;
        private readonly float _catMaxX;
        private float _resultLeft;
        private bool _paused;
        private bool _catWithGranny;
        private DialogueId? _queued;

        /// <param name="playerX">The player's x, or null when unknown.</param>
        /// <param name="freePlay">Gameplay mode, no lock, no Investigate, day 3, no day change.</param>
        /// <param name="carLeft">The inner left edge of car 4.</param>
        /// <param name="catStartX">Where the cat waits at the start of every try.</param>
        /// <param name="catMaxX">How far the cat may run (the car's far end, minus a margin).</param>
        public CatChaseFlow(EventDirector director, IDialogueRunner runner, IStoryState story, ICatChaseView view, ICatChaseStage stage,
            Func<float?> playerX, Func<bool> freePlay, float carLeft, float catStartX, float catMaxX, Func<int> seed = null)
        {
            if (director == null) throw new ArgumentNullException(nameof(director));
            _runner = runner ?? throw new ArgumentNullException(nameof(runner));
            _story = story ?? throw new ArgumentNullException(nameof(story));
            _view = view ?? throw new ArgumentNullException(nameof(view));
            _stage = stage;
            _playerX = playerX ?? (() => null);
            _freePlay = freePlay ?? (() => true);
            _seed = seed ?? (() => Environment.TickCount);
            _carLeft = carLeft;
            _catStartX = catStartX;
            _catMaxX = Mathf.Max(catStartX, catMaxX);
            director.RegisterDeferredCommand(new CommandId(CommandIds.StartCatChase), _ => Arm(), false);
            _runner.DialogueEnded += OnDialogueEnded;
        }

        /// <summary>A try was accepted; waiting for the player to step into car 4.</summary>
        public bool IsArmed { get; private set; }

        /// <summary>The rules thought is on screen; the game starts when it ends.</summary>
        public bool IsBriefing { get; private set; }

        /// <summary>The running game, or null.</summary>
        public CatRedLightGame Current { get; private set; }

        public bool IsPlaying => Current != null;

        // The handoff happens after the thank-you dialogue, a little later than the return flag.
        public bool IsCarryingCat => !_catWithGranny && _story.Get(StoryFlags.CatCaught);

        /// <summary>True while the game waits for the screen to be free again (a dialogue, Investigate, …).</summary>
        public bool IsPaused => IsPlaying && _paused;

        public float CatStartX => _catStartX;

        public void Dispose()
        {
            _runner.DialogueEnded -= OnDialogueEnded;
            if (IsPlaying)
            {
                _view.Hide();
            }

            Current = null;
            _stage?.ReleaseFrame();
        }

        public void Tick(float deltaTime)
        {
            if (!_catWithGranny && _story.Get(StoryFlags.CatReturned) && !_runner.IsRunning)
            {
                _catWithGranny = true; // after the thank-you lines
                _stage?.PlaceCatWithGranny();
            }

            if (_queued.HasValue && !_runner.IsRunning && TryStart(_queued.Value))
            {
                _queued = null;
            }

            if (IsArmed && !IsBriefing && !IsPlaying)
            {
                float? x = _playerX();
                if (x.HasValue && x.Value >= _carLeft + EntryMargin && _freePlay() && !_runner.IsRunning)
                {
                    IsBriefing = TryStart(RulesDialogue);
                    if (!IsBriefing)
                    {
                        StartGame(); // no rules text available: play anyway
                    }
                }

                return;
            }

            if (!IsPlaying)
            {
                return;
            }

            if (Current.IsOver)
            {
                _resultLeft -= Mathf.Max(0f, deltaTime);
                if (_resultLeft <= 0f)
                {
                    Finish(Current.Won);
                }

                return;
            }

            float? player = _playerX();
            if (!player.HasValue || !_freePlay() || _runner.IsRunning)
            {
                if (!_paused)
                {
                    _stage?.ReleaseFrame(); // whatever holds the screen frames its own scene
                }

                _paused = true;
                return;
            }

            if (_paused)
            {
                _paused = false;
                Current.ForgetStance(); // the player may have been moved by something else meanwhile
            }

            if (player.Value < _carLeft - LeaveMargin)
            {
                Debug.Log("[CatChase] The player left car 4: the cat runs off.");
                EndRound(false);
                return;
            }

            Current.Tick(deltaTime, player.Value);
            _stage?.ShowCat(Current.CatX, Current.Phase);
            _stage?.FrameChase(player.Value, Current.CatX);
            if (Current.IsOver)
            {
                EndRound(Current.Won);
            }
        }

        /// <summary>Dev tools: starts a try at once (needs the player in car 4 to be fair, but does not check it).</summary>
        public bool StartForDebug()
        {
            if (IsPlaying)
            {
                return false;
            }

            IsArmed = true;
            StartGame();
            return true;
        }

        private void Arm()
        {
            if (IsPlaying || _story.Get(StoryFlags.CatCaught))
            {
                Debug.LogWarning("[CatChase] Ignored: already playing or the cat is already caught.");
                return;
            }

            _story.Set(StoryFlags.CatHelpAccepted, true);
            _story.Set(StoryFlags.CatEscaped, false);
            IsArmed = true;
            _stage?.ShowCat(_catStartX, CatLight.Green);
            Debug.Log("[CatChase] Armed: waiting for the player in car 4.");
        }

        private void OnDialogueEnded(DialogueEndedArgs args)
        {
            if (IsBriefing && args.Dialogue == RulesDialogue)
            {
                IsBriefing = false;
                StartGame();
            }
        }

        private void StartGame()
        {
            Current = new CatRedLightGame(_seed(), _catStartX, _catMaxX);
            _paused = false;
            _stage?.ShowCat(_catStartX, Current.Phase);
            _view.Show(Current);
            Debug.Log("[CatChase] Red light, green light: go.");
        }

        private void EndRound(bool won)
        {
            if (!Current.IsOver)
            {
                Current.GiveUp(); // left the car
            }

            _view.ShowResult(won);
            _resultLeft = ResultSeconds;
        }

        private void Finish(bool won)
        {
            Current = null;
            IsArmed = false;
            _view.Hide();
            _stage?.ReleaseFrame();
            if (won)
            {
                _story.Set(StoryFlags.CatCaught, true);
                _stage?.HideCat();
            }
            else
            {
                _story.Set(StoryFlags.CatEscaped, true);
                _stage?.ShowCat(_catStartX, CatLight.Green); // it creeps back to its corner for the next try
            }

            DialogueId next = won ? CaughtDialogue : EscapedDialogue;
            _queued = TryStart(next) ? (DialogueId?)null : next;
        }

        private bool TryStart(DialogueId dialogue)
        {
            DialogueStartResult result = _runner.StartDialogue(dialogue, new DialogueContext(Cat, DialogueStartSource.EventDirector));
            if (result == DialogueStartResult.Started)
            {
                return true;
            }

            if (result != DialogueStartResult.RejectedAlreadyRunning)
            {
                Debug.LogWarning($"[CatChase] '{dialogue}' did not start: {result}.");
                return dialogue != RulesDialogue; // do not retry a result dialogue that cannot start
            }

            return false;
        }
    }
}
