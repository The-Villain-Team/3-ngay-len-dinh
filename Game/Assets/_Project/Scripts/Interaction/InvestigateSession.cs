using System;
using System.Collections.Generic;
using System.Text;
using CongQuaExpress.Core;
using CongQuaExpress.Dialogue;
using CongQuaExpress.NPC;
using CongQuaExpress.Systems;
using UnityEngine;

namespace CongQuaExpress.Interaction
{
    /// <summary>
    /// Investigate logic (P1-30): plain C# implementation of <see cref="IInvestigateSession"/>, independent of Focus View (P1-31). The owner
    /// (the story systems host, P1-33) builds it once per run and calls <see cref="Tick"/> every frame.
    /// <para><b>DL-495 (user, 2026-11-21) replaces the DL-471 / DL-478 attempt rule:</b> attempts come from one shared daily
    /// <see cref="InvestigateBudget"/> (3 completed investigations per in-game day across all NPCs and sessions). Every completed spot,
    /// clue or not, uses one; at zero every spot is blocked. <see cref="RemainingAttempts"/> is the day's remaining budget (also while
    /// inactive). The member list of <see cref="IInvestigateSession"/> is unchanged; its frozen v1.4 comments describing the old rule are
    /// superseded by DL-495 and wait for a documentation update (OPEN_QUESTIONS ST-11).</para>
    /// <list type="bullet">
    /// <item><b>Start:</b> enters <see cref="GameMode.FocusView"/> and pushes a camera view on the NPC (position from <see cref="INpcMover"/>,
    /// size and offset from <see cref="InvestigateConfig"/>), raises <see cref="Started"/>, then makes every Unseen spot Available ("Highlight
    /// các Spot", GDD §10.1). Spot states belong to the NPC's set for the whole run, so a later session continues
    /// where the last one ended.</item>
    /// <item><b>Hold:</b> <see cref="BeginHold"/> starts a hold, <see cref="Tick"/> advances it; when the held time reaches the configured
    /// duration the spot completes once: state Investigated, SetFlag effects through <see cref="IStoryState"/>, attempt counter (DL-478),
    /// then the events. <see cref="CancelHold"/> changes nothing else (INT-09).</item>
    /// <item><b>Attempts (DL-495):</b> every completed spot uses one attempt of the shared daily budget; at zero no spot can be held. No Merit: the session has no ledger and the loader rejects AwardMerit.</item>
    /// <item><b>Exit:</b> cancels the hold, disposes the camera override and the mode handle (restoring the previous mode, camera and the
    /// player's seat and pose, which the session never touches), then raises <see cref="Exited"/>. <see cref="Dispose"/> exits too.</item>
    /// <item>Subscribers are isolated (an exception is logged). If a handler exits the session, the remaining events of that step are not
    /// raised (the data is already updated).</item>
    /// </list>
    /// </summary>
    public sealed class InvestigateSession : IInvestigateSession, IDisposable
    {
        private static readonly IReadOnlyList<string> NoSpots = Array.Empty<string>();

        private readonly Dictionary<NpcId, SetRecord> _sets = new Dictionary<NpcId, SetRecord>();
        private readonly IGameState _gameState;
        private readonly IStoryState _storyState;
        private readonly ConditionEvaluator _conditions;
        private readonly ICameraOverride _camera;
        private readonly INpcMover _npcs;
        private readonly InvestigateConfig _config;
        private readonly InvestigateBudget _budget;
        private bool _consuming;

        private SetRecord _active;
        private GameModeHandle _modeHandle;
        private IDisposable _cameraHandle;
        private string _heldSpotId;
        private float _heldSeconds;
        private float _holdProgress;
        private int _generation;

        /// <param name="sets">The loaded investigate sets (<see cref="SpotSetLoader"/>); one per NPC.</param>
        /// <param name="camera">Camera override stack (<c>CameraRig.Overrides</c>); null = no framing (logged at Start).</param>
        /// <param name="npcs">NPC positions for the camera target; null = no framing (logged at Start).</param>
        /// <param name="budget">The shared daily budget (DL-495); null = a new one from <see cref="InvestigateConfig.DailyInvestigateBudget"/>.</param>
        /// <exception cref="ArgumentException">Two sets for the same NPC.</exception>
        public InvestigateSession(IEnumerable<InvestigateSet> sets, IGameState gameState, IStoryState storyState, ICameraOverride camera,
            INpcMover npcs, InvestigateConfig config, InvestigateBudget budget = null)
        {
            if (sets == null)
            {
                throw new ArgumentNullException(nameof(sets));
            }

            _gameState = gameState ?? throw new ArgumentNullException(nameof(gameState));
            _storyState = storyState ?? throw new ArgumentNullException(nameof(storyState));
            _conditions = new ConditionEvaluator(_storyState);
            _config = config != null ? config : throw new ArgumentNullException(nameof(config));
            _camera = camera;
            _npcs = npcs;
            _budget = budget ?? new InvestigateBudget(BudgetFromConfig());
            _budget.Changed += OnBudgetChanged;

            foreach (InvestigateSet set in sets)
            {
                if (set == null)
                {
                    continue;
                }

                if (_sets.ContainsKey(set.Npc))
                {
                    throw new ArgumentException($"Two investigate sets for '{set.Npc}'.", nameof(sets));
                }

                _sets.Add(set.Npc, new SetRecord(set));
            }
        }

        public event Action<NpcId> Started;

        public event Action<string, SpotState> SpotStateChanged;

        public event Action<string, float> HoldProgressChanged;

        public event Action<SpotResult> SpotCompleted;

        public event Action<int> RemainingAttemptsChanged;

        public event Action<NpcId> Exited;

        public bool IsActive => _active != null;

        public NpcId Npc => _active != null ? _active.Set.Npc : default;

        public IReadOnlyList<string> SpotIds => _active != null ? _active.Set.SpotIds : NoSpots;

        public string HeldSpotId => _heldSpotId;

        public float HoldProgress => _heldSpotId != null ? _holdProgress : 0f;

        /// <summary>Completed investigations left today, shared by every NPC (DL-495); -1 = no limit. Also valid while inactive.</summary>
        public int RemainingAttempts => _budget.Remaining;

        /// <summary>The shared daily budget (DL-495).</summary>
        public InvestigateBudget Budget => _budget;

        /// <summary>True when the NPC has an investigate set (callers can check before offering Investigate).</summary>
        public bool HasSet(NpcId npc) => _sets.ContainsKey(npc);

        /// <summary>Every NPC with an investigate set (dev panel: open any Investigate screen directly).</summary>
        public IReadOnlyCollection<NpcId> NpcsWithSets => _sets.Keys;

        public SpotState GetSpotState(string spotId) =>
            _active != null && spotId != null && _active.States.TryGetValue(spotId, out SpotState state) ? state : SpotState.Unseen;

        public bool CanInvestigate(string spotId)
        {
            if (_active == null || _heldSpotId != null || !_active.Set.TryGetSpot(spotId, out SpotDefinition spot))
            {
                return false;
            }

            if (_active.States[spotId] != SpotState.Available)
            {
                return false;
            }

            // DL-495: every completed investigation uses the daily budget, so at zero no spot can be held (clue included).
            return !_budget.IsExhausted;
        }

        public bool Start(NpcId npc)
        {
            if (_active != null)
            {
                Debug.LogWarning($"[Investigate] Start '{npc}' rejected: a session for '{_active.Set.Npc}' is active.");
                return false;
            }

            if (!_sets.TryGetValue(npc, out SetRecord record))
            {
                Debug.LogWarning($"[Investigate] Start rejected: '{npc}' has no investigate set.");
                return false;
            }

            if (!record.Initialized)
            {
                record.Initialize();
            }

            _modeHandle = _gameState.EnterMode(GameMode.FocusView, this);
            _cameraHandle = PushCamera(npc);
            _active = record;
            int generation = ++_generation;
            Debug.Log($"[Investigate] Started '{npc}' (attempts left today: {DescribeAttempts(_budget.Remaining)}).");

            Raise(Started, npc);
            foreach (string spotId in record.Set.SpotIds)
            {
                if (generation != _generation)
                {
                    return true; // a handler exited the session
                }

                if (record.States[spotId] == SpotState.Unseen)
                {
                    record.States[spotId] = SpotState.Available;
                    Raise(SpotStateChanged, spotId, SpotState.Available);
                }
            }

            return true;
        }

        public bool BeginHold(string spotId)
        {
            if (!CanInvestigate(spotId))
            {
                return false;
            }

            _heldSpotId = spotId;
            _heldSeconds = 0f;
            _holdProgress = 0f;
            Raise(HoldProgressChanged, spotId, 0f);
            return true;
        }

        public void CancelHold()
        {
            if (_heldSpotId == null)
            {
                return;
            }

            string spotId = _heldSpotId;
            ClearHold();
            Raise(HoldProgressChanged, spotId, 0f);
        }

        /// <summary>Advances the running hold; completes the spot when the configured hold time is reached. Negative or NaN time is ignored.</summary>
        public void Tick(float deltaTime)
        {
            if (_heldSpotId == null || !(deltaTime >= 0f))
            {
                return;
            }

            _heldSeconds += deltaTime;
            float duration = _config.SpotHoldSeconds.Value;
            _holdProgress = duration > 0f ? Mathf.Clamp01(_heldSeconds / duration) : 1f;
            if (_holdProgress >= 1f && _budget.IsExhausted)
            {
                // The budget ran out during the hold (another owner used it): the hold ends without an investigation.
                CancelHold();
            }
            else if (_holdProgress >= 1f)
            {
                Complete(_heldSpotId);
            }
            else
            {
                Raise(HoldProgressChanged, _heldSpotId, _holdProgress);
            }
        }

        public void Exit()
        {
            if (_active == null)
            {
                return;
            }

            CancelHold();
            if (_active == null)
            {
                return; // a HoldProgressChanged handler already exited
            }

            NpcId npc = _active.Set.Npc;
            _active = null;
            _generation++;
            try
            {
                _cameraHandle?.Dispose();
            }
            catch (Exception exception)
            {
                Debug.LogException(exception);
            }
            finally
            {
                _cameraHandle = null;
                _modeHandle?.Dispose();
                _modeHandle = null;
            }

            Debug.Log($"[Investigate] Exited '{npc}'.");
            Raise(Exited, npc);
        }

        public void Dispose()
        {
            Exit();
            _budget.Changed -= OnBudgetChanged;
        }

        /// <summary>Active NPC, spot states, hold and attempts. Debug view.</summary>
        public string DescribeSession()
        {
            if (_active == null)
            {
                return "Investigate: inactive";
            }

            var text = new StringBuilder();
            text.Append("Investigate '").Append(_active.Set.Npc).Append("', attempts left today: ").Append(DescribeAttempts(_budget.Remaining));
            if (_heldSpotId != null)
            {
                text.Append(", holding ").Append(_heldSpotId).Append(' ').Append(_holdProgress.ToString("0.00"));
            }

            foreach (string spotId in _active.Set.SpotIds)
            {
                text.AppendLine().Append("  ").Append(spotId).Append(": ").Append(_active.States[spotId]);
            }

            return text.ToString();
        }

        private void Complete(string spotId)
        {
            SetRecord record = _active;
            record.Set.TryGetSpot(spotId, out SpotDefinition spot);
            ClearHold();

            // Text variants are chosen from the flags as they were before this spot's own effects (user 2026-12-12).
            string infoText = spot.InfoText;
            string thoughtText = spot.ThoughtText;
            foreach (SpotVariant variant in spot.Variants)
            {
                if (_conditions.Evaluate(variant.Condition))
                {
                    infoText = variant.InfoText;
                    thoughtText = variant.ThoughtText;
                    break;
                }
            }

            // Data first (SpotResult is display data only: flags and counter are already updated when it is raised).
            record.States[spotId] = SpotState.Investigated;
            foreach (DialogueEffect effect in spot.Effects)
            {
                try
                {
                    if (!_storyState.Set(effect.Flag, effect.FlagValue))
                    {
                        Debug.LogError($"[Investigate] Spot '{spotId}': flag '{effect.Flag}' was not set.");
                    }
                }
                catch (Exception exception)
                {
                    Debug.LogException(exception);
                }
            }

            _consuming = true;
            bool consumed = !_budget.IsUnlimited && _budget.TryConsume();
            _consuming = false;

            Debug.Log($"[Investigate] Completed '{spotId}' ({(spot.IsClue ? "clue" : "no clue")}; attempts left today: " +
                      $"{DescribeAttempts(_budget.Remaining)}).");

            var result = new SpotResult(spotId, spot.IsClue, infoText, thoughtText, consumed);
            int generation = _generation;
            Raise(HoldProgressChanged, spotId, 0f);
            if (generation != _generation)
            {
                return;
            }

            Raise(SpotStateChanged, spotId, SpotState.Investigated);
            if (generation != _generation)
            {
                return;
            }

            if (consumed)
            {
                Raise(RemainingAttemptsChanged, _budget.Remaining);
                if (generation != _generation)
                {
                    return;
                }
            }

            Raise(SpotCompleted, result);
        }

        private IDisposable PushCamera(NpcId npc)
        {
            if (_camera == null || _npcs == null)
            {
                Debug.LogWarning($"[Investigate] No camera override or NPC mover; Focus View for '{npc}' keeps the current camera view.");
                return null;
            }

            if (!_npcs.TryGetPosition(npc, out Vector2 position))
            {
                Debug.LogWarning($"[Investigate] '{npc}' has no position (not placed); Focus View keeps the current camera view.");
                return null;
            }

            var view = new CameraView(position + new Vector2(0f, _config.FocusViewOffsetY.Value), _config.FocusViewSize.Value);
            try
            {
                return _camera.Push(view, this);
            }
            catch (Exception exception)
            {
                // The mode is already entered; a failing camera must not leave it behind, so continue without framing.
                Debug.LogException(exception);
                return null;
            }
        }

        /// <summary>A budget change outside a completion (the day transition) is forwarded at once; a completion raises it in order.</summary>
        private void OnBudgetChanged(int remaining)
        {
            if (!_consuming)
            {
                Raise(RemainingAttemptsChanged, remaining);
            }
        }

        private int BudgetFromConfig()
        {
            float value = _config.DailyInvestigateBudget.Value;
            return float.IsNaN(value) || value < 0f ? -1 : Mathf.RoundToInt(value);
        }

        private void ClearHold()
        {
            _heldSpotId = null;
            _heldSeconds = 0f;
            _holdProgress = 0f;
        }

        private static string DescribeAttempts(int remaining) => remaining < 0 ? "no limit" : remaining.ToString();

        private static void Raise<T>(Action<T> handlers, T value)
        {
            if (handlers == null)
            {
                return;
            }

            foreach (Delegate subscriber in handlers.GetInvocationList())
            {
                try
                {
                    ((Action<T>)subscriber).Invoke(value);
                }
                catch (Exception exception)
                {
                    Debug.LogException(exception);
                }
            }
        }

        private static void Raise<T1, T2>(Action<T1, T2> handlers, T1 first, T2 second)
        {
            if (handlers == null)
            {
                return;
            }

            foreach (Delegate subscriber in handlers.GetInvocationList())
            {
                try
                {
                    ((Action<T1, T2>)subscriber).Invoke(first, second);
                }
                catch (Exception exception)
                {
                    Debug.LogException(exception);
                }
            }
        }

        private sealed class SetRecord
        {
            public SetRecord(InvestigateSet set)
            {
                Set = set;
            }

            public InvestigateSet Set { get; }

            public Dictionary<string, SpotState> States { get; } = new Dictionary<string, SpotState>(StringComparer.Ordinal);

            public bool Initialized { get; private set; }

            /// <summary>First session of the run for this NPC: all spots Unseen.</summary>
            public void Initialize()
            {
                foreach (string spotId in Set.SpotIds)
                {
                    States[spotId] = SpotState.Unseen;
                }

                Initialized = true;
            }
        }
    }
}
