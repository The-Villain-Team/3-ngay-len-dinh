using System;

namespace CongQuaExpress.Systems
{
    /// <summary>
    /// One event registered with the <see cref="EventDirector"/> (P1-28 "event ID, trigger, điều kiện, … command handler").
    /// The director owns its run state; the definition only describes when it may start and what starts it.
    /// </summary>
    public sealed class EventDefinition
    {
        /// <param name="id">Unique event ID (see <see cref="EventIds"/>).</param>
        /// <param name="start">Called once when the event starts (state Running). The event ends with
        /// <see cref="EventDirector.Complete"/>.</param>
        /// <param name="triggerStation">Station index whose arrival triggers the event; -1 = manual trigger only.</param>
        /// <param name="condition">Optional story-flag condition (SHARED_INTERFACES §6 syntax), evaluated with the director's
        /// <see cref="IConditionEvaluator"/>; empty = always true.</param>
        /// <param name="canStart">Optional gameplay precondition (e.g. "the player is seated and the mode is Gameplay"). While it or
        /// <paramref name="condition"/> is false, a triggered event waits (state stays NotRun).</param>
        /// <exception cref="ArgumentException">Empty ID.</exception>
        public EventDefinition(string id, Action start, int triggerStation = -1, string condition = null, Func<bool> canStart = null)
        {
            if (string.IsNullOrWhiteSpace(id))
            {
                throw new ArgumentException("Event ID must not be empty.", nameof(id));
            }

            Id = id;
            Start = start ?? throw new ArgumentNullException(nameof(start));
            TriggerStation = triggerStation;
            Condition = condition ?? string.Empty;
            CanStart = canStart;
        }

        public string Id { get; }

        public Action Start { get; }

        public int TriggerStation { get; }

        public string Condition { get; }

        public Func<bool> CanStart { get; }
    }
}
