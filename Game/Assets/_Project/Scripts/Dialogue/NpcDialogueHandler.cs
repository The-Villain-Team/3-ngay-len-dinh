using System;
using System.Collections.Generic;
using CongQuaExpress.Core;
using CongQuaExpress.Interaction;
using UnityEngine;

namespace CongQuaExpress.Dialogue
{
    /// <summary>
    /// NPC handler for accepted NPC clicks (SHARED_INTERFACES §4 "Interaction → Dialogue"): starts the clicked NPC's dialogue with
    /// <c>StartDialogue(dialogueId, new DialogueContext(npc, PlayerInteraction))</c>. The NPC → dialogue mapping is data passed in
    /// by the owner. An NPC without a mapping only logs a warning (its content belongs to a later task).
    /// </summary>
    public sealed class NpcDialogueHandler : IDisposable
    {
        private readonly IInteractionRouter _router;
        private readonly IDialogueRunner _runner;
        private readonly IReadOnlyDictionary<NpcId, DialogueId> _dialogues;

        public NpcDialogueHandler(IInteractionRouter router, IDialogueRunner runner, IReadOnlyDictionary<NpcId, DialogueId> dialogues)
        {
            _router = router ?? throw new ArgumentNullException(nameof(router));
            _runner = runner ?? throw new ArgumentNullException(nameof(runner));
            _dialogues = dialogues ?? throw new ArgumentNullException(nameof(dialogues));
            _router.InteractionRequested += OnRequested;
        }

        public DialogueStartResult? LastResult { get; private set; }

        public void Dispose()
        {
            _router.InteractionRequested -= OnRequested;
        }

        private void OnRequested(InteractionRequest request)
        {
            if (request.Target == null || request.Target.Kind != InteractableKind.Npc)
            {
                return;
            }

            NpcId npc = request.Target.Npc;
            if (!_dialogues.TryGetValue(npc, out DialogueId dialogue))
            {
                Debug.LogWarning($"[NpcDialogueHandler] No dialogue is assigned to NPC '{npc}'.");
                LastResult = null;
                return;
            }

            LastResult = _runner.StartDialogue(dialogue, new DialogueContext(npc, DialogueStartSource.PlayerInteraction));
        }
    }
}
