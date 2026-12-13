using System;
using System.Collections.Generic;
using CongQuaExpress.Core;
using CongQuaExpress.Systems;
using UnityEngine;

namespace CongQuaExpress.Dialogue
{
    /// <summary>
    /// Runs one dialogue at a time (P1-25), implementing <see cref="IDialogueRunner"/> (SHARED_INTERFACES §5). Plain C#.
    /// <list type="bullet">
    /// <item>Start: rejects a second dialogue and unknown IDs; stores the NPC context; enters <see cref="GameMode.Dialogue"/>
    /// (which locks gameplay input and remembers the previous mode); shows the first node.</item>
    /// <item>Advance and Choose come only from the view's events (<see cref="IDialogueView.AdvanceRequested"/>,
    /// <see cref="IDialogueView.ChoiceSelected"/>), as the frozen contract states. Advance is ignored while choices are shown;
    /// a choice index is ignored unless it names a shown choice.</item>
    /// <item>Choices are filtered with <see cref="IConditionEvaluator"/> when the node is shown. Effects run only when a choice
    /// is picked, in order, through their owners: StoryState, MeritLedger, the command registry. A failing effect is logged and the
    /// remaining effects still run.</item>
    /// <item>End (last node advanced, a choice without <c>next</c>, a click outside the choices on a node that allows it
    /// (<see cref="RequestLeave"/>, DL-506), or <see cref="Abort"/>): hides the view, exits the Dialogue
    /// mode (restoring the previous mode and releasing its lock), then raises <see cref="DialogueEnded"/>. The runner never
    /// touches seats, so a seated player stays seated.</item>
    /// <item>A node whose choices are all filtered out is a terminal node (DL-457): it shows its line, and Advance ends
    /// the dialogue. A warning is logged because this usually means a data or condition error.</item>
    /// </list>
    /// </summary>
    public sealed class DialogueRunner : IDialogueRunner, IDisposable
    {
        private static readonly string[] NoChoiceTexts = new string[0];

        private readonly DialogueLibrary _library;
        private readonly IGameState _gameState;
        private readonly IDialogueView _view;
        private readonly IStoryState _storyState;
        private readonly IConditionEvaluator _conditions;
        private readonly IMeritLedger _merit;
        private readonly ICommandRegistry _commands;

        private readonly List<DialogueChoice> _visibleChoices = new List<DialogueChoice>();
        private readonly HashSet<DialogueId> _startedBefore = new HashSet<DialogueId>();

        // User 2026-12-13: after Investigate the talk goes on from the choices where "Investigate" was picked, not from the start.
        private DialogueId? _resumeDialogue;
        private string _resumeNode;
        private DialogueDefinition _dialogue;
        private DialogueContext _context;
        private DialogueNode _node;
        private GameModeHandle _modeHandle;
        private int _session;

        public DialogueRunner(
            DialogueLibrary library,
            IGameState gameState,
            IDialogueView view,
            IStoryState storyState,
            IConditionEvaluator conditions,
            IMeritLedger merit,
            ICommandRegistry commands)
        {
            _library = library ?? throw new ArgumentNullException(nameof(library));
            _gameState = gameState ?? throw new ArgumentNullException(nameof(gameState));
            _view = view ?? throw new ArgumentNullException(nameof(view));
            _storyState = storyState ?? throw new ArgumentNullException(nameof(storyState));
            _conditions = conditions ?? throw new ArgumentNullException(nameof(conditions));
            _merit = merit ?? throw new ArgumentNullException(nameof(merit));
            _commands = commands ?? throw new ArgumentNullException(nameof(commands));

            _view.AdvanceRequested += OnAdvanceRequested;
            _view.ChoiceSelected += OnChoiceSelected;
            if (_view is IDialogueLeaveSource leaveSource)
            {
                leaveSource.LeaveRequested += OnLeaveRequested;
            }
        }

        public event Action<DialogueEndedArgs> DialogueEnded;

        /// <summary>A shown choice was picked, raised before its effects run (DL-505: <see cref="TalkTimeRule"/> counts topics).</summary>
        public event Action<DialogueChoice> ChoicePicked;

        public bool IsRunning => _dialogue != null;

        /// <summary>
        /// Extra choice visibility rule checked after the choice's condition (the host hides Investigate choices until the skill is
        /// unlocked, <see cref="InvestigateUnlock"/>). Null = every choice whose condition holds is shown.
        /// </summary>
        public Func<DialogueChoice, bool> ChoiceFilter { get; set; }

        /// <summary>
        /// Stations a shown choice will cost (user 2026-12-11; the host resolves the choice's time commands). Passed to a view that
        /// implements <see cref="IDialogueChoiceCostView"/>, which marks those choices. Null = no marks.
        /// </summary>
        public Func<DialogueChoice, int> ChoiceStationCost { get; set; }

        /// <summary>The running dialogue's ID, or <c>default</c> when idle (debug / tests).</summary>
        public DialogueId CurrentDialogueId => _dialogue?.Id ?? default;

        /// <summary>The running dialogue's start context, or <c>default</c> when idle (DL-580: talk time is charged during the talk).</summary>
        public DialogueContext CurrentContext => _context;

        /// <summary>The running dialogue, or null when idle (DL-598: talk acting looks up the next speaker).</summary>
        public DialogueDefinition CurrentDialogue => _dialogue;

        /// <summary>The node being shown, or null when idle (debug / tests).</summary>
        public DialogueNode CurrentNode => _node;

        /// <summary>The choices shown for <see cref="CurrentNode"/> after condition filtering (debug / tests).</summary>
        public IReadOnlyList<DialogueChoice> VisibleChoices => _visibleChoices;

        public DialogueStartResult StartDialogue(DialogueId dialogue, DialogueContext context)
        {
            if (IsRunning)
            {
                return DialogueStartResult.RejectedAlreadyRunning;
            }

            if (!_library.TryGet(dialogue, out DialogueDefinition definition))
            {
                Debug.LogWarning($"[DialogueRunner] Unknown dialogue '{dialogue}'. Nothing was started.");
                return DialogueStartResult.RejectedUnknownDialogue;
            }

            DialogueNode resume = TakeResumeNode(definition);
            _session++;
            _dialogue = definition;
            _context = context;
            _modeHandle = _gameState.EnterMode(GameMode.Dialogue, this);
            ShowNode(resume ?? ChooseOpening(definition));
            return DialogueStartResult.Started;
        }

        /// <summary>
        /// DL-503: the first start in a run uses the file's <c>firstNode</c>; later starts the first opening whose condition holds;
        /// otherwise the start node.
        /// </summary>
        private DialogueNode ChooseOpening(DialogueDefinition definition)
        {
            bool first = _startedBefore.Add(definition.Id);
            if (first && definition.FirstNode != null)
            {
                return definition.FirstNode;
            }

            foreach (KeyValuePair<string, DialogueNode> opening in definition.Openings)
            {
                if (_conditions.Evaluate(opening.Key))
                {
                    return opening.Value;
                }
            }

            return definition.StartNode;
        }

        /// <summary>
        /// User 2026-12-13: the node whose choice opened Investigate (<c>OPEN_INVESTIGATE</c>), when the next start is that same dialogue
        /// (the re-open after Investigate): the talk continues at those choices instead of the opening thought. Used once; any other
        /// dialogue starting first forgets it.
        /// </summary>
        private DialogueNode TakeResumeNode(DialogueDefinition definition)
        {
            DialogueId? dialogue = _resumeDialogue;
            string node = _resumeNode;
            _resumeDialogue = null;
            _resumeNode = null;
            if (!dialogue.HasValue || dialogue.Value != definition.Id || !definition.TryGetNode(node, out DialogueNode resume))
            {
                return null;
            }

            _startedBefore.Add(definition.Id);
            return resume;
        }

        private static bool OpensInvestigate(DialogueChoice choice)
        {
            foreach (DialogueEffect effect in choice.Effects)
            {
                if (effect.Kind == DialogueEffectKind.Command && effect.Command.Value == CommandIds.OpenInvestigate)
                {
                    return true;
                }
            }

            return false;
        }

        public void Abort() => End(DialogueEndReason.Aborted);

        /// <summary>Detaches from the view. Ends a running dialogue first (Aborted). For the owner's OnDisable/OnDestroy.</summary>
        public void Dispose()
        {
            Abort();
            _view.AdvanceRequested -= OnAdvanceRequested;
            _view.ChoiceSelected -= OnChoiceSelected;
            if (_view is IDialogueLeaveSource leaveSource)
            {
                leaveSource.LeaveRequested -= OnLeaveRequested;
            }
        }

        /// <summary>
        /// DL-506: a click outside the choices. Ends the dialogue as Completed (like the old "Mà thôi." choice) when choices are shown
        /// and the node has <see cref="DialogueNode.ClickOutsideToLeave"/>; otherwise ignored. Returns true when the dialogue ended.
        /// </summary>
        public bool RequestLeave()
        {
            if (!IsRunning || _visibleChoices.Count == 0 || !_node.ClickOutsideToLeave)
            {
                return false;
            }

            End(DialogueEndReason.Completed);
            return true;
        }

        private void OnLeaveRequested() => RequestLeave();

        private void ShowNode(DialogueNode node)
        {
            _node = node;
            _visibleChoices.Clear();
            bool anyConditionHolds = false;
            foreach (DialogueChoice choice in node.Choices)
            {
                if (!_conditions.Evaluate(choice.Condition))
                {
                    continue;
                }

                anyConditionHolds = true;
                if (ChoiceFilter == null || ChoiceFilter(choice))
                {
                    _visibleChoices.Add(choice);
                }
            }

            // Only warn when the data's own conditions hide everything; a ChoiceFilter hiding a node's only choice is intended
            // (e.g. a cameo whose only choice is Investigate, before the Investigate unlock, DL-557): the node then acts as a thought.
            if (node.HasChoices && !anyConditionHolds)
            {
                Debug.LogWarning($"[DialogueRunner] '{_dialogue.Id}' node '{node.Id}': every choice is hidden by its condition. " +
                                 "The node is treated as the last node.");
            }

            _view.ShowLine(node.Speaker, node.Text);
            if (_visibleChoices.Count > 0)
            {
                var texts = new string[_visibleChoices.Count];
                for (int i = 0; i < texts.Length; i++)
                {
                    texts[i] = _visibleChoices[i].Text;
                }

                _view.ShowChoices(texts);
                if (ChoiceStationCost != null && _view is IDialogueChoiceCostView costView)
                {
                    var costs = new int[_visibleChoices.Count];
                    for (int i = 0; i < costs.Length; i++)
                    {
                        costs[i] = Math.Max(0, ChoiceStationCost(_visibleChoices[i]));
                    }

                    costView.ShowChoiceCosts(costs);
                }
            }
        }

        private void OnAdvanceRequested()
        {
            if (!IsRunning || _visibleChoices.Count > 0)
            {
                return;
            }

            if (_node.Next != null && _dialogue.TryGetNode(_node.Next, out DialogueNode next))
            {
                ShowNode(next);
            }
            else
            {
                End(DialogueEndReason.Completed);
            }
        }

        private void OnChoiceSelected(int index)
        {
            if (!IsRunning || index < 0 || index >= _visibleChoices.Count)
            {
                return;
            }

            DialogueChoice choice = _visibleChoices[index];
            _visibleChoices.Clear(); // a second click on the same list must not run the effects twice
            int session = _session;
            if (OpensInvestigate(choice))
            {
                _resumeDialogue = _dialogue.Id;
                _resumeNode = _node.Id;
            }

            try
            {
                ChoicePicked?.Invoke(choice);
            }
            catch (Exception exception)
            {
                Debug.LogException(exception);
            }

            RunEffects(choice.Effects);

            // An effect (e.g. a command) may have ended this dialogue or started another one.
            if (session != _session || !IsRunning)
            {
                return;
            }

            if (choice.Next != null && _dialogue.TryGetNode(choice.Next, out DialogueNode next))
            {
                ShowNode(next);
            }
            else
            {
                End(DialogueEndReason.Completed);
            }
        }

        private void RunEffects(IReadOnlyList<DialogueEffect> effects)
        {
            foreach (DialogueEffect effect in effects)
            {
                try
                {
                    switch (effect.Kind)
                    {
                        case DialogueEffectKind.SetFlag:
                            _storyState.Set(effect.Flag, effect.FlagValue);
                            break;
                        case DialogueEffectKind.AwardMerit:
                            _merit.Award(effect.Award);
                            break;
                        case DialogueEffectKind.Command:
                            string argument = effect.CommandArgument;
                            if (effect.Command.Value == CommandIds.OpenInvestigate && argument.Length == 0)
                            {
                                argument = _context.Npc.Value;
                            }

                            CommandResult result = _commands.Execute(effect.Command, argument);
                            if (result != CommandResult.Executed)
                            {
                                Debug.LogWarning($"[DialogueRunner] Command '{effect.Command}' returned {result}.");
                            }

                            break;
                    }
                }
                catch (Exception exception)
                {
                    Debug.LogException(exception);
                }
            }
        }

        private void End(DialogueEndReason reason)
        {
            if (!IsRunning)
            {
                return;
            }

            var args = new DialogueEndedArgs(_dialogue.Id, _context, reason);
            GameModeHandle handle = _modeHandle;

            _session++;
            _dialogue = null;
            _node = null;
            _modeHandle = null;
            _visibleChoices.Clear();
            _context = default;

            try
            {
                _view.Hide();
            }
            finally
            {
                // Always restore the previous mode and release the lock, even if the view throws.
                handle?.Dispose();
            }

            Action<DialogueEndedArgs> handlers = DialogueEnded;
            if (handlers == null)
            {
                return;
            }

            foreach (Delegate subscriber in handlers.GetInvocationList())
            {
                try
                {
                    ((Action<DialogueEndedArgs>)subscriber).Invoke(args);
                }
                catch (Exception exception)
                {
                    Debug.LogException(exception);
                }
            }
        }
    }
}
