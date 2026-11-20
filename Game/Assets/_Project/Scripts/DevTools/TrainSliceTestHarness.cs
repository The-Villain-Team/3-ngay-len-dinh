using System;
using System.Collections.Generic;
using System.Text;
using CongQuaExpress.Core;
using CongQuaExpress.Dialogue;
using CongQuaExpress.Interaction;
using CongQuaExpress.Player;
using CongQuaExpress.Systems;
using CongQuaExpress.Train;
using CongQuaExpress.UI;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

namespace CongQuaExpress.DevTools
{
    /// <summary>
    /// Test-scene wiring for <c>TrainSlice_Test.unity</c> only (not gameplay integration, which is P1-44 / P1-45):
    /// <list type="bullet">
    /// <item>Builds the existing dialogue stack (StoryState, MeritLedger from the shared config, logging command registry,
    /// DialogueLibrary, DialogueRunner with the P1-22 DialogueBoxView) and connects NPC clicks to it with
    /// <see cref="NpcDialogueHandler"/>, using placeholder test data (a test NPC mapped to the sample dialogue).</item>
    /// <item>Seats the test NPC on its seat through the Seat System (replacing the background passenger there).</item>
    /// <item>Placeholder camera overrides (P1-17) for checks: F1 = Focus View on the test target, F2 = Ending view on the
    /// Ending 2 placeholder viewpoint, F3 = close the newest, F4 = Cutscene mode (to observe the TBD stamina switch).
    /// No Investigate or Ending gameplay.</item>
    /// <item>A status text with mode, locks, player state/seat, stamina, hover and the last results.</item>
    /// </list>
    /// </summary>
    public sealed class TrainSliceTestHarness : MonoBehaviour
    {
        [SerializeField] private GameStateHost _gameStateHost;
        [SerializeField] private TuningConfig _tuning;
        [SerializeField] private SeatSystemHost _seatSystem;
        [SerializeField] private PlayerController _player;
        [SerializeField] private PlayerStamina _stamina;
        [SerializeField] private InteractionRouterHost _router;
        [SerializeField] private PointerPicker _picker;
        [SerializeField] private CameraRig _camera;
        [SerializeField] private DialogueBoxView _dialogueView;
        [SerializeField] private TextAsset[] _dialogueFiles = new TextAsset[0];
        [SerializeField] private NpcDialogueEntry[] _npcDialogues = new NpcDialogueEntry[0];
        [SerializeField] private string _testNpcId = "TEST_NPC_T1";
        [SerializeField] private string _testNpcSeat = "T1-06";
        [SerializeField] private Transform _focusTarget;
        [SerializeField] private Transform _endingTarget;
        [SerializeField] private float _focusSize = 1.8f;
        [SerializeField] private TMP_Text _status;

        private readonly List<(GameModeHandle Mode, IDisposable View)> _overrides = new List<(GameModeHandle, IDisposable)>();
        private StoryState _storyState;
        private MeritLedger _merit;
        private DialogueRunner _runner;
        private NpcDialogueHandler _npcHandler;
        private int _firstSitCount;
        private string _lastDialogue = "-";
        private string _lastSeatChange = "-";

        public DialogueRunner Runner => _runner;

        public NpcDialogueHandler NpcHandler => _npcHandler;

        public int PlayerFirstSitCount => _firstSitCount;

        public int OverrideCount => _overrides.Count;

        /// <summary>F1: Focus View placeholder (mode + camera override).</summary>
        public void PushFocusView() => Push(GameMode.FocusView, _focusTarget, _focusSize);

        /// <summary>F2: Ending placeholder (mode + camera override on the Ending 2 placeholder viewpoint).</summary>
        public void PushEndingView() => Push(GameMode.Ending, _endingTarget, 0f);

        /// <summary>F4: Cutscene mode without a camera change.</summary>
        public void PushCutscene()
        {
            _overrides.Add((_gameStateHost.GameState.EnterMode(GameMode.Cutscene, this), null));
        }

        /// <summary>F3: closes the newest placeholder override.</summary>
        public void PopNewest()
        {
            if (_overrides.Count == 0)
            {
                return;
            }

            (GameModeHandle mode, IDisposable view) = _overrides[_overrides.Count - 1];
            _overrides.RemoveAt(_overrides.Count - 1);
            view?.Dispose();
            mode.Dispose();
        }

        private void Push(GameMode mode, Transform target, float size)
        {
            if (target == null)
            {
                Debug.LogWarning($"[TrainSliceTestHarness] No placeholder target for {mode}.", this);
                return;
            }

            GameModeHandle handle = _gameStateHost.GameState.EnterMode(mode, this);
            IDisposable view = _camera.Overrides.Push(new CameraView(target.position, size), this);
            _overrides.Add((handle, view));
        }

        private void Awake()
        {
            _storyState = new StoryState();
            _merit = new MeritLedger(_tuning.Merit);
            DialogueLibrary library = DialogueLibrary.Build(
                DialogueLoader.CreateDefault(_tuning.Merit), _dialogueFiles, out IReadOnlyList<DialogueIssue> issues);
            foreach (DialogueIssue issue in issues)
            {
                if (issue.IsError)
                {
                    Debug.LogError("[TrainSliceTestHarness] " + issue, this);
                }
                else
                {
                    Debug.LogWarning("[TrainSliceTestHarness] " + issue, this);
                }
            }

            _runner = new DialogueRunner(library, _gameStateHost.GameState, _dialogueView, _storyState,
                new ConditionEvaluator(_storyState), _merit, new LoggingCommandRegistry());
            _runner.DialogueEnded += args => _lastDialogue = "Ended: " + args;

            var map = new Dictionary<NpcId, DialogueId>();
            foreach (NpcDialogueEntry entry in _npcDialogues)
            {
                if (!string.IsNullOrWhiteSpace(entry.NpcId) && !string.IsNullOrWhiteSpace(entry.DialogueId))
                {
                    map[new NpcId(entry.NpcId)] = new DialogueId(entry.DialogueId);
                }
            }

            _npcHandler = new NpcDialogueHandler(_router.Router, _runner, map);
            _router.Router.InteractionRequested += request =>
            {
                if (request.Target != null && request.Target.Kind == InteractableKind.Npc && _npcHandler.LastResult.HasValue)
                {
                    _lastDialogue = "Start: " + _npcHandler.LastResult.Value;
                }
            };
        }

        private void Start()
        {
            ISeatSystem seats = _seatSystem.Seats;
            seats.PlayerFirstSit += seat => _firstSitCount++;
            seats.SeatChanged += args => _lastSeatChange = args.ToString();
            SeatTestNpc(seats);
        }

        private void SeatTestNpc(ISeatSystem seats)
        {
            var seat = new SeatId(_testNpcSeat);
            SeatOccupant current = seats.GetOccupant(seat);
            if (seats.GetState(seat) == SeatState.OccupiedByNpc)
            {
                seats.Release(seat, current);
            }

            SeatRequestResult result = seats.TryOccupy(seat, SeatOccupant.ForNpc(new NpcId(_testNpcId)));
            if (result != SeatRequestResult.Accepted)
            {
                Debug.LogError($"[TrainSliceTestHarness] Test NPC could not take {seat}: {result}.", this);
            }
        }

        private void OnDisable()
        {
            while (_overrides.Count > 0)
            {
                PopNewest();
            }
        }

        private void OnDestroy()
        {
            _npcHandler?.Dispose();
            _runner?.Dispose();
        }

        private void Update()
        {
            Keyboard keyboard = Keyboard.current;
            if (keyboard != null)
            {
                if (keyboard.f1Key.wasPressedThisFrame)
                {
                    PushFocusView();
                }

                if (keyboard.f2Key.wasPressedThisFrame)
                {
                    PushEndingView();
                }

                if (keyboard.f3Key.wasPressedThisFrame)
                {
                    PopNewest();
                }

                if (keyboard.f4Key.wasPressedThisFrame)
                {
                    PushCutscene();
                }
            }

            if (_status != null)
            {
                _status.text = Describe();
            }
        }

        private string Describe()
        {
            IGameState state = _gameStateHost.GameState;
            var text = new StringBuilder();
            text.Append("Mode: ").Append(state.CurrentMode)
                .Append(" | Locked: ").Append(state.InputLock.IsLocked)
                .Append(" (").Append(state.InputLock.ActiveLockCount).Append(')')
                .Append(" | Overrides: ").Append(_overrides.Count).Append('\n');
            text.Append("Player: ").Append(_player.State)
                .Append(" | Seat: ").Append(_player.CurrentSeat.HasValue ? _player.CurrentSeat.Value.ToString() : "-")
                .Append(" | Hold: ").Append((_player.HoldProgress * 100f).ToString("0")).Append('%')
                .Append(" | x=").Append(_player.transform.position.x.ToString("0.00")).Append('\n');
            text.Append("Stamina: ").Append(_stamina.Value.ToString("0.0")).Append('/').Append(_stamina.Max.ToString("0"))
                .Append(" | Speed x").Append(_stamina.SpeedMultiplier.ToString("0.0#"))
                .Append(_stamina.IsPaused ? " | PAUSED" : string.Empty).Append('\n');
            IInteractable hover = _picker.HoveredTarget;
            text.Append("Hover: ").Append(Name(hover))
                .Append(" | Last click: ").Append(_router.Router.LastResult?.ToString() ?? "-")
                .Append(" | Seat click: ").Append(_router.SeatClicks.LastResult?.ToString() ?? "-").Append('\n');
            text.Append("Dialogue: ").Append(_lastDialogue).Append(" | PlayerFirstSit: ").Append(_firstSitCount).Append('\n');
            text.Append("Seat change: ").Append(_lastSeatChange).Append('\n');
            text.Append("A/D move · hold W stand · S sit · click NPC/seat · F1 Focus · F2 Ending · F3 close · F4 Cutscene");
            return text.ToString();
        }

        private static string Name(IInteractable target)
        {
            if (target == null)
            {
                return "-";
            }

            return target.Kind == InteractableKind.Seat ? "Seat " + target.Seat : "NPC " + target.Npc;
        }

        [Serializable]
        private struct NpcDialogueEntry
        {
#pragma warning disable 0649 // assigned by Unity serialization
            [SerializeField] private string _npcId;
            [SerializeField] private string _dialogueId;
#pragma warning restore 0649

            public string NpcId => _npcId;

            public string DialogueId => _dialogueId;
        }
    }
}
