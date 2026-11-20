using System.Collections.Generic;
using System.Text;
using CongQuaExpress.Core;
using CongQuaExpress.Dialogue;
using CongQuaExpress.Systems;
using CongQuaExpress.UI;
using TMPro;
using UnityEngine;

namespace CongQuaExpress.DevTools
{
    /// <summary>
    /// Wires the dialogue system for the UI test scene only (not gameplay integration): StoryState, MeritLedger from the shared
    /// configuration, a logging command registry (EventDirector P1-28 does not exist yet), the dialogue library, the runner and the views.
    /// On-screen buttons call the public methods. The texts it shows are placeholder test data, not story content.
    /// </summary>
    public sealed class DialogueUiTestHarness : MonoBehaviour
    {
        [SerializeField] private GameStateHost _gameStateHost;
        [SerializeField] private TuningConfig _tuning;
        [SerializeField] private TextAsset[] _dialogueFiles = new TextAsset[0];
        [SerializeField] private string _dialogueId = "TEST_SAMPLE_DIALOGUE";
        [SerializeField] private DialogueBoxView _dialogueView;
        [SerializeField] private ToastView _toast;
        [SerializeField] private ThoughtView _thought;
        [SerializeField] private WorldClickProbe _probe;
        [SerializeField] private TMP_Text _status;
        [SerializeField] [TextArea] private string _sampleThought = "Suy nghĩ mẫu để kiểm thử… không phải nội dung cốt truyện.";

        private StoryState _storyState;
        private MeritLedger _merit;
        private LoggingCommandRegistry _commands;
        private DialogueRunner _runner;
        private string _lastResult = "-";

        public DialogueRunner Runner => _runner;

        public StoryState StoryState => _storyState;

        public MeritLedger Merit => _merit;

        public LoggingCommandRegistry Commands => _commands;

        public DialogueStartResult StartSampleDialogue()
        {
            DialogueStartResult result = _runner.StartDialogue(
                new DialogueId(_dialogueId), new DialogueContext(new NpcId("TEST_NPC"), DialogueStartSource.PlayerInteraction));
            _lastResult = "Start: " + result;
            return result;
        }

        /// <summary>For a UI button (UnityEvent listeners must return void).</summary>
        public void StartSampleDialogueFromButton() => StartSampleDialogue();

        public void ShowTooFarToast() => _toast.ShowTooFar();

        public void ShowSampleThought() => _thought.ShowThought(_sampleThought);

        private void Awake()
        {
            _storyState = new StoryState();
            _merit = new MeritLedger(_tuning.Merit);
            _commands = new LoggingCommandRegistry();

            DialogueLibrary library = DialogueLibrary.Build(
                DialogueLoader.CreateDefault(_tuning.Merit), _dialogueFiles, out IReadOnlyList<DialogueIssue> issues);
            foreach (DialogueIssue issue in issues)
            {
                if (issue.IsError)
                {
                    Debug.LogError("[DialogueUiTestHarness] " + issue, this);
                }
                else
                {
                    Debug.LogWarning("[DialogueUiTestHarness] " + issue, this);
                }
            }

            _runner = new DialogueRunner(library, _gameStateHost.GameState, _dialogueView, _storyState,
                new ConditionEvaluator(_storyState), _merit, _commands);
            _runner.DialogueEnded += args => _lastResult = "Ended: " + args;
        }

        private void OnDestroy()
        {
            _runner?.Dispose();
        }

        private void Update()
        {
            if (_status == null)
            {
                return;
            }

            var text = new StringBuilder();
            text.Append("Mode: ").Append(_gameStateHost.GameState.CurrentMode)
                .Append(" | Input locked: ").Append(_gameStateHost.InputLock.IsLocked)
                .Append(" | Dialogue running: ").Append(_runner.IsRunning)
                .Append(" | Daily Merit: ").Append(_merit.DailyMerit)
                .Append('\n').Append(_lastResult);
            if (_probe != null)
            {
                text.Append("\nWorld clicks: ").Append(_probe.WorldClicks)
                    .Append(" | blocked by UI: ").Append(_probe.BlockedByUi)
                    .Append(" | blocked by lock: ").Append(_probe.BlockedByLock);
            }

            _status.text = text.ToString();
        }
    }
}
