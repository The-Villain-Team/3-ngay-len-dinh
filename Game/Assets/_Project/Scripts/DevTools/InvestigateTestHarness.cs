using System.Collections.Generic;
using System.Text;
using CongQuaExpress.Core;
using CongQuaExpress.Dialogue;
using CongQuaExpress.Interaction;
using CongQuaExpress.NPC;
using CongQuaExpress.Player;
using CongQuaExpress.Systems;
using CongQuaExpress.UI;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

namespace CongQuaExpress.DevTools
{
    /// <summary>
    /// Test-scene wiring for <c>BaoInvestigate_Test.unity</c> only (P1-30 – P1-32 together; not the Báo event flow, which is P1-33, and
    /// not gameplay integration, P1-44 / P1-45). Builds the real systems with the real data: StoryState, MeritLedger (shared config),
    /// EventDirector + CommandRegistry, DialogueRunner with Báo's dialogue files (P1-32), the Investigate session with Báo's spot file
    /// (P1-30 / P1-32), and binds the Focus View (P1-31) and the Thought UI (P1-23).
    /// <list type="bullet">
    /// <item><b>F6</b>: Báo's complete conversation from the beginning: <c>D1_BAO_INTRO</c> (GDD §8.1 lines 1 – 2), and when it ends with
    /// Completed, <c>D1_BAO_REQUEST</c> (line 3 and the choices) on the next frame (DL-475 split; in the game P1-33 does this chaining).
    /// Choosing "Investigate" records <c>OPEN_INVESTIGATE</c>; after the dialogue ends the test handler starts the session. The other Báo
    /// commands are only logged here (their handlers are P1-33).</item>
    /// <item><b>F8</b>: only <c>D1_BAO_REQUEST</c>, as the game does after returning from Investigate (DL-475). <b>F7</b>: open Báo's
    /// Investigate screen directly.</item>
    /// <item>A status text shows mode, locks, the player's seat and pose, the camera, the session and the Báo flags.</item>
    /// </list>
    /// After leaving Investigate the test returns to gameplay; returning to <c>D1_BAO_REQUEST</c> is P1-33's flow (DL-477).
    /// </summary>
    public sealed class InvestigateTestHarness : MonoBehaviour
    {
        [SerializeField] private GameStateHost _gameStateHost;
        [SerializeField] private TuningConfig _tuning;
        [SerializeField] private CameraRig _camera;
        [SerializeField] private NpcMoverHost _npcs;
        [SerializeField] private PlayerController _player;
        [SerializeField] private DialogueBoxView _dialogueView;
        [SerializeField] private FocusView _focusView;
        [SerializeField] private InvestigateStage _stage;
        [SerializeField] private ThoughtView _thoughtView;
        [SerializeField] private TextAsset[] _dialogueFiles = new TextAsset[0];
        [SerializeField] private TextAsset[] _spotFiles = new TextAsset[0];
        [SerializeField] private TMP_Text _status;

        private static readonly NpcId Bao = new NpcId(NpcIds.Bao);
        private static readonly DialogueId BaoIntro = new DialogueId("D1_BAO_INTRO");
        private static readonly DialogueId BaoRequest = new DialogueId("D1_BAO_REQUEST");

        private StoryState _storyState;
        private EventDirector _director;
        private DialogueRunner _runner;
        private InvestigateSession _session;
        private string _lastEvent = "-";
        private bool _chainRequest;
        private bool _startRequestNextFrame;

        public InvestigateSession Session => _session;

        public DialogueRunner Runner => _runner;

        public EventDirector Director => _director;

        public StoryState StoryState => _storyState;

        /// <summary>F6: the complete conversation (intro, then the request with its choices).</summary>
        public DialogueStartResult StartFullConversation()
        {
            DialogueStartResult result = StartDialogue(BaoIntro);
            _chainRequest = result == DialogueStartResult.Started;
            return result;
        }

        /// <summary>F8: only the request with its choices (as after returning from Investigate).</summary>
        public DialogueStartResult StartRequestDialogue() => StartDialogue(BaoRequest);

        /// <summary>F7.</summary>
        public bool OpenInvestigate() => _session.Start(Bao);

        private void Awake()
        {
            _storyState = new StoryState();
            var merit = new MeritLedger(_tuning.Merit);
            _director = new EventDirector(new ConditionEvaluator(_storyState));

            DialogueLibrary library = DialogueLibrary.Build(DialogueLoader.CreateDefault(_tuning.Merit), _dialogueFiles,
                out IReadOnlyList<DialogueIssue> dialogueIssues);
            Report(dialogueIssues);
            _runner = new DialogueRunner(library, _gameStateHost.GameState, _dialogueView, _storyState,
                new ConditionEvaluator(_storyState), merit, _director.Commands);
            _director.BindDialogueRunner(_runner);
            _runner.DialogueEnded += OnDialogueEnded;

            IReadOnlyList<InvestigateSet> sets = SpotSetLoader.CreateDefault().LoadAll(_spotFiles, out IReadOnlyList<DialogueIssue> spotIssues);
            Report(spotIssues);
            _session = new InvestigateSession(sets, _gameStateHost.GameState, _storyState, _camera.Overrides, _npcs.Mover, _tuning.Investigate);
            _session.SpotCompleted += result => _lastEvent = "Spot completed: " + result;
            _session.Exited += npc => _lastEvent = "Investigate exited: " + npc;
            _focusView.Bind(_session, sets, _stage, _thoughtView);

            // Test glue only: OPEN_INVESTIGATE starts the session after the dialogue ends (DL-473). P1-33 registers the real handlers.
            _director.RegisterDeferredCommand(new CommandId(CommandIds.OpenInvestigate), argument => _session.Start(new NpcId(argument)), false);
            foreach (string command in new[] { CommandIds.BaoGiveSeat, CommandIds.BaoLeave, CommandIds.ShowThought })
            {
                string id = command;
                _director.RegisterDeferredCommand(new CommandId(id),
                    argument => Debug.Log($"[InvestigateTestHarness] '{id}' ({argument}) is handled by the Báo flow (P1-33), not in this test."),
                    false);
            }
        }

        private void OnDestroy()
        {
            _session?.Dispose();
            _runner?.Dispose();
            _director?.Dispose();
        }

        private void Update()
        {
            Keyboard keyboard = Keyboard.current;
            if (keyboard != null && !_session.IsActive && !_runner.IsRunning)
            {
                if (keyboard.f6Key.wasPressedThisFrame)
                {
                    StartFullConversation();
                }
                else if (keyboard.f7Key.wasPressedThisFrame)
                {
                    OpenInvestigate();
                }
                else if (keyboard.f8Key.wasPressedThisFrame)
                {
                    StartRequestDialogue();
                }
            }

            // The intro ended: continue with the request one frame later (no new dialogue inside the DialogueEnded event).
            if (_startRequestNextFrame && !_runner.IsRunning && !_session.IsActive)
            {
                _startRequestNextFrame = false;
                StartRequestDialogue();
            }

            _director.Tick();
            _session.Tick(Time.deltaTime);
            if (_status != null)
            {
                // The debug text is a gameplay-side test aid; the Investigate screen stays clean.
                _status.enabled = !_session.IsActive;
                _status.text = Describe();
            }
        }

        private void OnDialogueEnded(DialogueEndedArgs args)
        {
            _lastEvent = "Dialogue ended: " + args;
            if (_chainRequest && args.Dialogue == BaoIntro)
            {
                _chainRequest = false;
                _startRequestNextFrame = args.Reason == DialogueEndReason.Completed;
            }
        }

        private DialogueStartResult StartDialogue(DialogueId dialogue) =>
            _runner.StartDialogue(dialogue, new DialogueContext(Bao, DialogueStartSource.EventDirector));

        private void Report(IReadOnlyList<DialogueIssue> issues)
        {
            foreach (DialogueIssue issue in issues)
            {
                if (issue.IsError)
                {
                    Debug.LogError("[InvestigateTestHarness] " + issue, this);
                }
                else
                {
                    Debug.LogWarning("[InvestigateTestHarness] " + issue, this);
                }
            }
        }

        private string Describe()
        {
            IGameState state = _gameStateHost.GameState;
            Camera camera = Camera.main;
            var text = new StringBuilder();
            text.Append("Mode: ").Append(state.CurrentMode).Append(" | Locked: ").Append(state.InputLock.IsLocked)
                .Append(" | Player: ").Append(_player.Pose).Append(" on ")
                .Append(_player.CurrentSeat.HasValue ? _player.CurrentSeat.Value.ToString() : "-");
            if (camera != null)
            {
                text.Append(" | Camera: (").Append(camera.transform.position.x.ToString("0.00")).Append(", ")
                    .Append(camera.transform.position.y.ToString("0.00")).Append(") size ").Append(camera.orthographicSize.ToString("0.00"));
            }

            text.Append('\n').Append(_session.DescribeSession().Replace('\n', ' ')).Append('\n');
            text.Append("Flags: WATCH_FOUND=").Append(_storyState.Get(StoryFlags.BaoWatchFound))
                .Append(" EXPOSED=").Append(_storyState.Get(StoryFlags.BaoExposed))
                .Append(" SEAT_REFUSED=").Append(_storyState.Get(StoryFlags.BaoSeatRefused))
                .Append(" | Last: ").Append(_lastEvent).Append('\n');
            text.Append("F6 Báo conversation from the start · F8 Báo choices only · F7 Investigate directly · hold LMB on a spot · Esc close thought / leave");
            return text.ToString();
        }
    }
}
