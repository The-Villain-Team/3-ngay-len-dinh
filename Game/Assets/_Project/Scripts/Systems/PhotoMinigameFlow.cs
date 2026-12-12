using System;
using CongQuaExpress.Core;
using CongQuaExpress.Dialogue;
using CongQuaExpress.NPC;
using UnityEngine;

namespace CongQuaExpress.Systems
{
    /// <summary>
    /// Quỳnh Anh, the girl who lets the player take her photo (DL-507, DL-514; details PROPOSED). Plain C#.
    /// <list type="bullet">
    /// <item>Her click dialogue <see cref="RequestDialogue"/> offers the request; the choice runs the deferred command
    /// <see cref="CommandIds.StartPhotoMinigame"/>, so the game starts after that dialogue has ended (Completed).</item>
    /// <item>While the game runs, the mode is <see cref="GameMode.Cutscene"/> (gameplay input locked).</item>
    /// <item>Result: sets <c>D1_PHOTO_DONE</c> and <c>D1_PHOTO_SHARP_n</c> (n = sharp shots, none for 0), then starts
    /// <see cref="ResultDialogue"/>, whose opening depends on those flags. Replayable (user 2026-12-11): each game clears the previous
    /// result first; each accepting choice costs 1 station (<c>SPEND_STATIONS</c> in the dialogue data).</item>
    /// <item>Merit (user 2026-12-12): a game with at least one sharp shot awards <see cref="MeritAwards.PhotoSharp"/> when it ends, before
    /// the result dialogue. The ledger gives an award once per run, so a replay never adds more.</item>
    /// <item>All three shots sharp: once the result dialogue has ended (Completed), the selfie of the player and her is shown
    /// (<see cref="IPhotoMinigameView.ShowSelfie"/>, DL-514), again in <see cref="GameMode.Cutscene"/>.</item>
    /// </list>
    /// </summary>
    public sealed class PhotoMinigameFlow : IDisposable
    {
        public static readonly NpcId Girl = NpcIds.Of(NpcIds.PhotoGirl);
        public static readonly DialogueId RequestDialogue = new DialogueId("D1_PHOTO_GIRL");
        public static readonly DialogueId ResultDialogue = new DialogueId("D1_PHOTO_GIRL_RESULT");

        private readonly IDialogueRunner _runner;
        private readonly IStoryState _story;
        private readonly IGameState _gameState;
        private readonly IPhotoMinigameView _view;
        private readonly Func<int> _seed;
        private readonly IMeritLedger _merit;
        private GameModeHandle _mode;

        public PhotoMinigameFlow(EventDirector director, IDialogueRunner runner, IStoryState story, IGameState gameState, IPhotoMinigameView view,
            Func<int> seed = null, IMeritLedger merit = null)
        {
            if (director == null) throw new ArgumentNullException(nameof(director));
            _runner = runner ?? throw new ArgumentNullException(nameof(runner));
            _story = story ?? throw new ArgumentNullException(nameof(story));
            _gameState = gameState ?? throw new ArgumentNullException(nameof(gameState));
            _view = view ?? throw new ArgumentNullException(nameof(view));
            _seed = seed ?? (() => Environment.TickCount);
            _merit = merit;
            // Not once-per-run (user 2026-12-11): the game can be played again; Begin() only refuses while one is open.
            director.RegisterDeferredCommand(new CommandId(CommandIds.StartPhotoMinigame), _ => Begin(), false);
            _runner.DialogueEnded += OnDialogueEnded;
        }

        public bool IsPlaying => Current != null;

        /// <summary>The model of the running game, or null (debug / tests).</summary>
        public PhotoShootSession Current { get; private set; }

        /// <summary>True while the selfie screen is open.</summary>
        public bool IsShowingSelfie { get; private set; }

        public void Dispose()
        {
            _runner.DialogueEnded -= OnDialogueEnded;
            if (IsPlaying || IsShowingSelfie)
            {
                _view.Stop();
            }

            ReleaseMode();
        }

        /// <summary>
        /// Dev tools only (DL-515): closes the game or the selfie if open and clears this run's photo result (<c>D1_PHOTO_DONE</c>,
        /// <c>D1_PHOTO_SHARP_1..3</c>), so the request and the game can be played again.
        /// </summary>
        public void ResetForDebug()
        {
            if (IsPlaying || IsShowingSelfie)
            {
                _view.Stop();
            }

            Current = null;
            IsShowingSelfie = false;
            ReleaseMode();
            _story.Set(StoryFlags.PhotoDone, false);
            _story.Set(StoryFlags.PhotoSharp1, false);
            _story.Set(StoryFlags.PhotoSharp2, false);
            _story.Set(StoryFlags.PhotoSharp3, false);
        }

        /// <summary>
        /// Dev tools only (DL-515): starts the game now, without the request dialogue (and without its station cost). False when it
        /// cannot start (already open).
        /// </summary>
        public bool StartForDebug()
        {
            if (IsPlaying || _mode != null)
            {
                return false;
            }

            Begin();
            return IsPlaying;
        }

        private void Begin()
        {
            if (IsPlaying || _mode != null)
            {
                Debug.LogWarning("[PhotoMinigame] Ignored: a game or the selfie is already open.");
                return;
            }

            _mode = _gameState.EnterMode(GameMode.Cutscene, this);
            Current = new PhotoShootSession(_seed());
            _view.Play(Current, OnFinished);
        }

        private void OnFinished(int sharpShots)
        {
            if (!IsPlaying || IsShowingSelfie)
            {
                return;
            }

            ReleaseMode();
            Current = null;
            _story.Set(StoryFlags.PhotoDone, true);
            _story.Set(StoryFlags.PhotoSharp1, false); // a replay replaces the previous result
            _story.Set(StoryFlags.PhotoSharp2, false);
            _story.Set(StoryFlags.PhotoSharp3, false);
            switch (sharpShots)
            {
                case 1:
                    _story.Set(StoryFlags.PhotoSharp1, true);
                    break;
                case 2:
                    _story.Set(StoryFlags.PhotoSharp2, true);
                    break;
                case int n when n >= 3:
                    _story.Set(StoryFlags.PhotoSharp3, true);
                    break;
            }

            if (sharpShots >= 1)
            {
                _merit?.Award(MeritAwards.PhotoSharp); // once per run: a replay returns AlreadyAwarded
            }

            DialogueStartResult result = _runner.StartDialogue(ResultDialogue, new DialogueContext(Girl, DialogueStartSource.EventDirector));
            if (result != DialogueStartResult.Started)
            {
                Debug.LogWarning($"[PhotoMinigame] The result dialogue did not start: {result}.");
            }
        }

        private void OnDialogueEnded(DialogueEndedArgs args)
        {
            if (args.Dialogue != ResultDialogue || args.Reason != DialogueEndReason.Completed || !_story.Get(StoryFlags.PhotoSharp3)
                || IsPlaying || _mode != null)
            {
                return;
            }

            _mode = _gameState.EnterMode(GameMode.Cutscene, this);
            IsShowingSelfie = true;
            _view.ShowSelfie(OnSelfieClosed);
        }

        private void OnSelfieClosed()
        {
            if (!IsShowingSelfie)
            {
                return;
            }

            IsShowingSelfie = false;
            ReleaseMode();
        }

        private void ReleaseMode()
        {
            GameModeHandle mode = _mode;
            _mode = null;
            mode?.Dispose();
        }
    }
}
