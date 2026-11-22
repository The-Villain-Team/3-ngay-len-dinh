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
    /// <para>DL-501: when an Investigate session is given, leaving Investigate on a mapped NPC opens that NPC's dialogue again, so the
    /// options a clue unlocks are offered at once (Báo, Quân and the worker re-open their own requests).</para>
    /// </summary>
    public sealed class NpcDialogueHandler : IDisposable
    {
        private readonly IInteractionRouter _router;
        private readonly IDialogueRunner _runner;
        private readonly IReadOnlyDictionary<NpcId, DialogueId> _dialogues;
        private readonly IInvestigateSession _investigate;

        public NpcDialogueHandler(IInteractionRouter router, IDialogueRunner runner, IReadOnlyDictionary<NpcId, DialogueId> dialogues,
            IInvestigateSession investigate = null)
        {
            _router = router ?? throw new ArgumentNullException(nameof(router));
            _runner = runner ?? throw new ArgumentNullException(nameof(runner));
            _dialogues = dialogues ?? throw new ArgumentNullException(nameof(dialogues));
            _router.InteractionRequested += OnRequested;
            _investigate = investigate;
            if (_investigate != null)
            {
                _investigate.Exited += OnInvestigateExited;
            }
        }

        public DialogueStartResult? LastResult { get; private set; }

        /// <summary>Optional: an event that takes over a click first (returns true = handled, no click dialogue). DL-502.</summary>
        public Func<NpcId, bool> Intercept { get; set; }

        public void Dispose()
        {
            _router.InteractionRequested -= OnRequested;
            if (_investigate != null)
            {
                _investigate.Exited -= OnInvestigateExited;
            }
        }

        private void OnInvestigateExited(NpcId npc)
        {
            if (!_runner.IsRunning && _dialogues.TryGetValue(npc, out DialogueId dialogue))
            {
                LastResult = _runner.StartDialogue(dialogue, new DialogueContext(npc, DialogueStartSource.PlayerInteraction));
            }
        }

        private void OnRequested(InteractionRequest request)
        {
            if (request.Target == null || request.Target.Kind != InteractableKind.Npc)
            {
                return;
            }

            NpcId npc = request.Target.Npc;
            if (Intercept != null && Intercept(npc))
            {
                LastResult = null;
                return;
            }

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
