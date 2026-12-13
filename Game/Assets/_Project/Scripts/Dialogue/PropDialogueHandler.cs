using System;
using CongQuaExpress.Core;
using CongQuaExpress.Interaction;
using CongQuaExpress.Systems;
using UnityEngine;

namespace CongQuaExpress.Dialogue
{
    /// <summary>
    /// Opens the dialogue of a clicked <see cref="DialogueProp"/> (a <see cref="InteractableKind.Prop"/> target, e.g. the metro rules
    /// sign, user 2026-11-29). The router has already checked the input lock and the range. Plain C#; owned by the story host.
    /// </summary>
    public sealed class PropDialogueHandler : IDisposable
    {
        /// <summary>Speaker context of a prop dialogue (no NPC).</summary>
        public static readonly NpcId PropSpeaker = new NpcId("PROP");

        private readonly IInteractionRouter _router;
        private readonly IDialogueRunner _runner;
        private readonly IStoryState _story;

        /// <param name="story">Optional: receives the prop's <see cref="DialogueProp.FlagOnRead"/> when its dialogue starts.</param>
        public PropDialogueHandler(IInteractionRouter router, IDialogueRunner runner, IStoryState story = null)
        {
            _router = router ?? throw new ArgumentNullException(nameof(router));
            _runner = runner ?? throw new ArgumentNullException(nameof(runner));
            _story = story;
            _router.InteractionRequested += OnRequested;
        }

        public DialogueStartResult? LastResult { get; private set; }

        public void Dispose() => _router.InteractionRequested -= OnRequested;

        private void OnRequested(InteractionRequest request)
        {
            if (request.Target == null || request.Target.Kind != InteractableKind.Prop || !(request.Target is DialogueProp prop))
            {
                return;
            }

            if (string.IsNullOrWhiteSpace(prop.DialogueId))
            {
                Debug.LogWarning($"[PropDialogueHandler] '{prop.name}' has no dialogue.");
                LastResult = null;
                return;
            }

            LastResult = _runner.StartDialogue(new DialogueId(prop.DialogueId), new DialogueContext(PropSpeaker, DialogueStartSource.PlayerInteraction));
            if (_story != null && LastResult == DialogueStartResult.Started && !string.IsNullOrWhiteSpace(prop.FlagOnRead))
            {
                _story.Set(new StoryFlagId(prop.FlagOnRead), true);
            }
        }
    }
}
