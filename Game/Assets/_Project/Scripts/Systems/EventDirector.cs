using System;
using System.Collections.Generic;
using System.Text;
using CongQuaExpress.Core;
using CongQuaExpress.Dialogue;
using UnityEngine;

namespace CongQuaExpress.Systems
{
    /// <summary>
    /// EventDirector (P1-28): decides WHEN gameplay events happen and keeps their run state. It never moves NPCs (P1-29) and never
    /// holds dialogue text (P1-24 data). Plain C#; the scene owner calls <see cref="Tick"/> every frame and wires the dialogue runner.
    /// <list type="bullet">
    /// <item><b>Run state</b> (<see cref="EventRunState"/>): NotRun → Running → Done, never back, so every event runs at most once per run.
    /// Repeated triggers are ignored and logged.</item>
    /// <item><b>Triggers:</b> station arrival (<see cref="NotifyStationArrived"/>; until P1-40 a DevTools stub calls it, DL-474) or a manual
    /// <see cref="Trigger"/>. A triggered event starts when its flag condition and gameplay precondition hold; until then it waits
    /// (NotRun, logged once) and is re-checked every <see cref="Tick"/>.</item>
    /// <item><b>Commands</b> (DL-473, DL-476, DL-479): the director owns the <see cref="CommandRegistry"/>. A deferred command
    /// (<see cref="RegisterDeferredCommand"/>) only records a request when executed. A request recorded during a dialogue waits for
    /// <c>DialogueEnded</c>: <c>Completed</c> makes it ready, <c>Aborted</c> discards it. A request recorded outside a dialogue is ready
    /// at once. Ready requests run in order on the next <see cref="Tick"/>, never synchronously inside the choice. A once-per-run command
    /// runs at most once; a repeated request is ignored with a warning.</item>
    /// <item>Every state change is logged ("[EventDirector] …"); <see cref="DescribeEvents"/> gives the debug view.</item>
    /// </list>
    /// </summary>
    public sealed class EventDirector : IDisposable
    {
        private readonly Dictionary<string, EventRecord> _events = new Dictionary<string, EventRecord>(StringComparer.Ordinal);
        private readonly List<string> _order = new List<string>();
        private readonly Dictionary<CommandId, DeferredCommand> _deferred = new Dictionary<CommandId, DeferredCommand>();
        private readonly List<Request> _pending = new List<Request>();
        private readonly List<Request> _ready = new List<Request>();
        private readonly CommandRegistry _commands;
        private readonly IConditionEvaluator _conditions;
        private IDialogueRunner _runner;
        private int _discardGeneration;

        /// <param name="conditions">Evaluates the events' flag conditions; may be null when no registered event uses one.</param>
        public EventDirector(IConditionEvaluator conditions = null)
        {
            _commands = new CommandRegistry();
            _conditions = conditions;
        }

        /// <summary>Raised after an event's state changed: event ID, previous state, new state.</summary>
        public event Action<string, EventRunState, EventRunState> EventStateChanged;

        /// <summary>The registry the dialogue runner executes Command effects on (SHARED_INTERFACES §6: owned by the EventDirector).</summary>
        public ICommandRegistry Commands => _commands;

        /// <summary>Requests waiting for the current dialogue to end, then requests ready to run. Debug / tests.</summary>
        public int PendingRequestCount => _pending.Count;

        public int ReadyRequestCount => _ready.Count;

        /// <summary>
        /// Connects the dialogue runner whose <c>DialogueEnded</c> releases or discards recorded requests. The runner is built with
        /// <see cref="Commands"/>, so it is bound after construction.
        /// </summary>
        public void BindDialogueRunner(IDialogueRunner runner)
        {
            if (_runner != null)
            {
                _runner.DialogueEnded -= OnDialogueEnded;
            }

            _runner = runner;
            if (_runner != null)
            {
                _runner.DialogueEnded += OnDialogueEnded;
            }
        }

        /// <returns>False for a null definition or an ID that is already registered.</returns>
        public bool Register(EventDefinition definition)
        {
            if (definition == null)
            {
                return false;
            }

            if (_events.ContainsKey(definition.Id))
            {
                Debug.LogError($"[EventDirector] Event '{definition.Id}' is already registered.");
                return false;
            }

            if (definition.Condition.Length > 0 && _conditions == null)
            {
                Debug.LogError($"[EventDirector] Event '{definition.Id}' has a condition but no condition evaluator is set.");
                return false;
            }

            _events.Add(definition.Id, new EventRecord(definition));
            _order.Add(definition.Id);
            return true;
        }

        public bool IsRegistered(string eventId) => eventId != null && _events.ContainsKey(eventId);

        /// <summary>NotRun for unknown IDs.</summary>
        public EventRunState GetState(string eventId) =>
            eventId != null && _events.TryGetValue(eventId, out EventRecord record) ? record.State : EventRunState.NotRun;

        public string OutcomeOf(string eventId) => _events.TryGetValue(eventId, out EventRecord record) ? record.Outcome : string.Empty;

        /// <summary>True once the event has been triggered (it may still be waiting for its conditions).</summary>
        public bool IsTriggered(string eventId) => eventId != null && _events.TryGetValue(eventId, out EventRecord record) && record.Triggered;

        /// <summary>
        /// The train arrived at a station (DL-209). Triggers every NotRun event registered for that station. Until P1-40 exists a DevTools
        /// stub calls this (DL-474); afterwards the journey's <c>StationArrived(int)</c> event does.
        /// </summary>
        public void NotifyStationArrived(int stationIndex)
        {
            Debug.Log($"[EventDirector] Station {stationIndex} arrived.");
            foreach (string id in _order.ToArray())
            {
                if (_events[id].Definition.TriggerStation == stationIndex)
                {
                    TriggerRecord(_events[id], $"station {stationIndex}");
                }
            }
        }

        /// <summary>Manual trigger (tests, debug). Same rules as a station trigger.</summary>
        /// <returns>False for an unknown event or one that was already triggered.</returns>
        public bool Trigger(string eventId)
        {
            if (eventId == null || !_events.TryGetValue(eventId, out EventRecord record))
            {
                Debug.LogWarning($"[EventDirector] Trigger: unknown event '{eventId}'.");
                return false;
            }

            return TriggerRecord(record, "manual");
        }

        /// <summary>Ends a running event (state Done). <paramref name="outcome"/> is logged (e.g. "seat given", "aborted").</summary>
        /// <returns>False when the event is unknown or not Running (a second completion changes nothing).</returns>
        public bool Complete(string eventId, string outcome)
        {
            if (eventId == null || !_events.TryGetValue(eventId, out EventRecord record))
            {
                Debug.LogWarning($"[EventDirector] Complete: unknown event '{eventId}'.");
                return false;
            }

            if (record.State != EventRunState.Running)
            {
                Debug.LogWarning($"[EventDirector] Complete '{eventId}' ignored: state is {record.State}.");
                return false;
            }

            record.Outcome = string.IsNullOrEmpty(outcome) ? "completed" : outcome;
            SetState(record, EventRunState.Done);
            return true;
        }

        /// <summary>
        /// Registers a command that starts a transition (DL-473). Executing it through <see cref="Commands"/> only records a request; the
        /// handler runs later from <see cref="Tick"/> (after <c>DialogueEnded</c> = <c>Completed</c> when recorded during a dialogue).
        /// </summary>
        /// <param name="oncePerRun">True: the handler runs at most once per run; later requests are ignored with a warning (DL-479 (3)).</param>
        /// <returns>False for an invalid ID or handler, or an ID that is already registered.</returns>
        public bool RegisterDeferredCommand(CommandId command, Action<string> handler, bool oncePerRun)
        {
            if (!command.IsValid || handler == null || _deferred.ContainsKey(command))
            {
                Debug.LogError($"[EventDirector] RegisterDeferredCommand: invalid or duplicate command '{command}'.");
                return false;
            }

            var deferred = new DeferredCommand(handler, oncePerRun);
            if (!_commands.Register(command, argument => Record(command, argument)))
            {
                return false;
            }

            _deferred.Add(command, deferred);
            return true;
        }

        /// <summary>Drops every recorded request that has not run yet (event recovery, DL-476).</summary>
        public void DiscardRequests(string reason)
        {
            int count = _pending.Count + _ready.Count;
            _pending.Clear();
            _ready.Clear();
            _discardGeneration++;
            if (count > 0)
            {
                Debug.Log($"[EventDirector] Discarded {count} request(s): {reason}.");
            }
        }

        /// <summary>Starts triggered events whose conditions now hold, then runs the ready requests in order.</summary>
        public void Tick()
        {
            foreach (string id in _order.ToArray())
            {
                EventRecord record = _events[id];
                if (record.Triggered && record.State == EventRunState.NotRun)
                {
                    TryStart(record);
                }
            }

            // Runs only the requests that were ready when this Tick began (one recorded by a handler waits for the next Tick), and
            // stops as soon as a handler discards the queue (DiscardRequests / Dispose), so a discarded request never runs.
            int count = _ready.Count;
            int generation = _discardGeneration;
            while (count-- > 0 && _ready.Count > 0 && generation == _discardGeneration)
            {
                Request request = _ready[0];
                _ready.RemoveAt(0);
                Run(request);
            }
        }

        /// <summary>One line per event (state, triggered, waiting, outcome) and the request queues. Debug view (P1-28 deliverable).</summary>
        public string DescribeEvents()
        {
            var text = new StringBuilder();
            foreach (string id in _order)
            {
                EventRecord record = _events[id];
                text.Append(id).Append(": ").Append(record.State);
                if (record.State == EventRunState.NotRun && record.Triggered)
                {
                    text.Append(" (triggered, waiting for its conditions)");
                }

                if (record.State == EventRunState.Done)
                {
                    text.Append(" (").Append(record.Outcome).Append(')');
                }

                text.AppendLine();
            }

            text.Append("Requests: ").Append(_pending.Count).Append(" waiting for DialogueEnded, ").Append(_ready.Count).Append(" ready");
            return text.ToString();
        }

        public void Dispose()
        {
            BindDialogueRunner(null);
            _pending.Clear();
            _ready.Clear();
            _discardGeneration++;
        }

        private bool TriggerRecord(EventRecord record, string source)
        {
            if (record.Triggered || record.State != EventRunState.NotRun)
            {
                Debug.Log($"[EventDirector] Trigger '{record.Definition.Id}' ({source}) ignored: already triggered, state {record.State}.");
                return false;
            }

            record.Triggered = true;
            Debug.Log($"[EventDirector] '{record.Definition.Id}' triggered ({source}).");
            TryStart(record);
            return true;
        }

        private void TryStart(EventRecord record)
        {
            EventDefinition definition = record.Definition;
            if (!ConditionsHold(definition))
            {
                if (!record.WaitingLogged)
                {
                    record.WaitingLogged = true;
                    Debug.Log($"[EventDirector] '{definition.Id}' waits: its start conditions do not hold yet.");
                }

                return;
            }

            SetState(record, EventRunState.Running);
            try
            {
                definition.Start();
            }
            catch (Exception exception)
            {
                Debug.LogException(exception);
                if (record.State == EventRunState.Running)
                {
                    record.Outcome = "failed to start";
                    SetState(record, EventRunState.Done);
                }
            }
        }

        private bool ConditionsHold(EventDefinition definition)
        {
            try
            {
                if (definition.Condition.Length > 0 && !_conditions.Evaluate(definition.Condition))
                {
                    return false;
                }

                return definition.CanStart == null || definition.CanStart();
            }
            catch (Exception exception)
            {
                Debug.LogException(exception);
                return false;
            }
        }

        private void SetState(EventRecord record, EventRunState state)
        {
            EventRunState previous = record.State;
            record.State = state;
            Debug.Log(state == EventRunState.Done
                ? $"[EventDirector] '{record.Definition.Id}': {previous} -> {state} ({record.Outcome})."
                : $"[EventDirector] '{record.Definition.Id}': {previous} -> {state}.");

            Action<string, EventRunState, EventRunState> handlers = EventStateChanged;
            if (handlers == null)
            {
                return;
            }

            foreach (Delegate subscriber in handlers.GetInvocationList())
            {
                try
                {
                    ((Action<string, EventRunState, EventRunState>)subscriber).Invoke(record.Definition.Id, previous, state);
                }
                catch (Exception exception)
                {
                    Debug.LogException(exception);
                }
            }
        }

        private void Record(CommandId command, string argument)
        {
            DeferredCommand deferred = _deferred[command];
            var request = new Request(command, argument ?? string.Empty);
            if (deferred.OncePerRun && (deferred.HasRun || Contains(_pending, command) || Contains(_ready, command)))
            {
                Debug.LogWarning($"[EventDirector] '{command}' ignored: it runs at most once per run.");
                return;
            }

            if (_pending.Contains(request) || _ready.Contains(request))
            {
                Debug.LogWarning($"[EventDirector] '{command}' ignored: the same request is already queued.");
                return;
            }

            bool inDialogue = _runner != null && _runner.IsRunning;
            (inDialogue ? _pending : _ready).Add(request);
            Debug.Log($"[EventDirector] '{command}' recorded{(inDialogue ? "; runs after the dialogue ends" : "")}.");
        }

        private void Run(Request request)
        {
            DeferredCommand deferred = _deferred[request.Command];
            if (deferred.OncePerRun && deferred.HasRun)
            {
                Debug.LogWarning($"[EventDirector] '{request.Command}' ignored: it already ran in this run.");
                return;
            }

            deferred.HasRun = true;
            Debug.Log($"[EventDirector] Running '{request.Command}'.");
            try
            {
                deferred.Handler(request.Argument);
            }
            catch (Exception exception)
            {
                Debug.LogException(exception);
            }
        }

        private void OnDialogueEnded(DialogueEndedArgs args)
        {
            if (_pending.Count == 0)
            {
                return;
            }

            if (args.Reason == DialogueEndReason.Completed)
            {
                _ready.AddRange(_pending);
                _pending.Clear();
                return;
            }

            int count = _pending.Count;
            _pending.Clear();
            Debug.Log($"[EventDirector] Dialogue '{args.Dialogue}' was aborted: {count} pending request(s) discarded (DL-476).");
        }

        private static bool Contains(List<Request> requests, CommandId command)
        {
            foreach (Request request in requests)
            {
                if (request.Command == command)
                {
                    return true;
                }
            }

            return false;
        }

        private sealed class EventRecord
        {
            public EventRecord(EventDefinition definition)
            {
                Definition = definition;
            }

            public EventDefinition Definition { get; }

            public EventRunState State { get; set; }

            public bool Triggered { get; set; }

            public bool WaitingLogged { get; set; }

            public string Outcome { get; set; } = string.Empty;
        }

        private sealed class DeferredCommand
        {
            public DeferredCommand(Action<string> handler, bool oncePerRun)
            {
                Handler = handler;
                OncePerRun = oncePerRun;
            }

            public Action<string> Handler { get; }

            public bool OncePerRun { get; }

            public bool HasRun { get; set; }
        }

        private readonly struct Request : IEquatable<Request>
        {
            public Request(CommandId command, string argument)
            {
                Command = command;
                Argument = argument;
            }

            public CommandId Command { get; }

            public string Argument { get; }

            public bool Equals(Request other) => Command == other.Command && string.Equals(Argument, other.Argument, StringComparison.Ordinal);

            public override bool Equals(object obj) => obj is Request other && Equals(other);

            public override int GetHashCode() => Command.GetHashCode() ^ StringComparer.Ordinal.GetHashCode(Argument);
        }
    }
}
