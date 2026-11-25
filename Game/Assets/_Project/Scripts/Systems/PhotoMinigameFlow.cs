using System;
using CongQuaExpress.Core;
using CongQuaExpress.Dialogue;
using CongQuaExpress.NPC;
using UnityEngine;

namespace CongQuaExpress.Systems
{
    /// <summary>
    /// The long-haired girl who asks the player to take her photo (DL-507, user request 2026-11-25; details PROPOSED). Plain C#.
    /// <list type="bullet">
    /// <item>Her click dialogue <see cref="RequestDialogue"/> offers the request; the choice runs the deferred command
    /// <see cref="CommandIds.StartPhotoMinigame"/>, so the game starts after that dialogue has ended (Completed).</item>
    /// <item>While the game runs, the mode is <see cref="GameMode.Cutscene"/> (gameplay input locked).</item>
    /// <item>Result: sets <c>D1_PHOTO_DONE</c> and <c>D1_PHOTO_SHARP_n</c> (n = sharp shots, none for 0), then starts
    /// <see cref="ResultDialogue"/>, whose opening depends on those flags. Played once per run; no Merit and no station cost (user).</item>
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
        private GameModeHandle _mode;

        public PhotoMinigameFlow(EventDirector director, IDialogueRunner runner, IStoryState story, IGameState gameState, IPhotoMinigameView view,
            Func<int> seed = null)
        {
            if (director == null) throw new ArgumentNullException(nameof(director));
            _runner = runner ?? throw new ArgumentNullException(nameof(runner));
            _story = story ?? throw new ArgumentNullException(nameof(story));
            _gameState = gameState ?? throw new ArgumentNullException(nameof(gameState));
            _view = view ?? throw new ArgumentNullException(nameof(view));
            _seed = seed ?? (() => Environment.TickCount);
            director.RegisterDeferredCommand(new CommandId(CommandIds.StartPhotoMinigame), _ => Begin(), true);
        }

        public bool IsPlaying => _mode != null;

        /// <summary>The model of the running game, or null (debug / tests).</summary>
        public PhotoFocusModel Current { get; private set; }

        public void Dispose()
        {
            if (IsPlaying)
            {
                _view.Stop();
            }

            ReleaseMode();
        }

        private void Begin()
        {
            if (IsPlaying || _story.Get(StoryFlags.PhotoDone))
            {
                Debug.LogWarning("[PhotoMinigame] Ignored: already playing or already played in this run.");
                return;
            }

            _mode = _gameState.EnterMode(GameMode.Cutscene, this);
            Current = new PhotoFocusModel(_seed());
            _view.Play(Current, OnFinished);
        }

        private void OnFinished(int sharpShots)
        {
            if (!IsPlaying)
            {
                return;
            }

            ReleaseMode();
            Current = null;
            _story.Set(StoryFlags.PhotoDone, true);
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

            DialogueStartResult result = _runner.StartDialogue(ResultDialogue, new DialogueContext(Girl, DialogueStartSource.EventDirector));
            if (result != DialogueStartResult.Started)
            {
                Debug.LogWarning($"[PhotoMinigame] The result dialogue did not start: {result}.");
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
