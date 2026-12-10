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
    /// options a clue unlocks are offered at once (Báo, Quân and the worker re-open their own requests).
    /// DL-526: only when Investigate was opened from that click dialogue; one opened from another dialogue (e.g. Cô Hạnh's seat
    /// request) is left to the event that owns it, so the click dialogue does not jump in before the request.</para>
    /// </summary>
    public sealed class NpcDialogueHandler : IDisposable
    {
        private readonly IInteractionRouter _router;
        private readonly IDialogueRunner _runner;
        private readonly IReadOnlyDictionary<NpcId, DialogueId> _dialogues;
        private readonly IInvestigateSession _investigate;
        private DialogueId? _lastEnded;
        private DialogueId? _openedFrom;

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
                _investigate.Started += OnInvestigateStarted;
                _runner.DialogueEnded += OnDialogueEnded;
            }
        }

        public DialogueStartResult? LastResult { get; private set; }

        /// <summary>Optional: an event that takes over a click first (returns true = handled, no click dialogue). DL-502.</summary>
        public Func<NpcId, bool> Intercept { get; set; }

        /// <summary>
        /// Optional: true = an event re-opens this NPC's dialogue after Investigate itself, so this handler does not (a Day 3 seat
        /// request whose request dialogue is also the click dialogue; opening it twice repeated the request, user 2026-12-05).
        /// </summary>
        public Func<NpcId, bool> SkipReopenAfterInvestigate { get; set; }

        public void Dispose()
        {
            _router.InteractionRequested -= OnRequested;
            if (_investigate != null)
            {
                _investigate.Exited -= OnInvestigateExited;
                _investigate.Started -= OnInvestigateStarted;
                _runner.DialogueEnded -= OnDialogueEnded;
            }
        }

        private void OnDialogueEnded(DialogueEndedArgs args) => _lastEnded = args.Dialogue;

        // The OPEN_INVESTIGATE command runs after the dialogue with that choice ended, so the last ended dialogue is the opener.
        private void OnInvestigateStarted(NpcId npc) => _openedFrom = _lastEnded;

        private void OnInvestigateExited(NpcId npc)
        {
            DialogueId? openedFrom = _openedFrom;
            _openedFrom = null;
            if (SkipReopenAfterInvestigate != null && SkipReopenAfterInvestigate(npc))
            {
                return;
            }

            if (!_runner.IsRunning && _dialogues.TryGetValue(npc, out DialogueId dialogue) && (!openedFrom.HasValue || openedFrom.Value == dialogue))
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
