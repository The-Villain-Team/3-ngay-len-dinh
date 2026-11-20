using System;
using System.Collections.Generic;
using System.Text;
using CongQuaExpress.Core;
using UnityEngine;

namespace CongQuaExpress.Systems
{
    /// <summary>
    /// Session-only Story Flag store (P1-26). Plain C# class; see <see cref="IStoryState"/>.
    /// <list type="bullet">
    /// <item>Only flags from the catalogue exist; every flag starts false.</item>
    /// <item>Composite flags (DL-123) are computed from their source flags, so they can never disagree with them.
    /// They are read-only: <see cref="Set"/> rejects them.</item>
    /// <item><see cref="FlagChanged"/> is raised for the stored flag first, then for each composite flag whose value changed
    /// as a result. Subscribers are isolated: an exception in one is logged and the others still run.</item>
    /// </list>
    /// Main thread only.
    /// </summary>
    public sealed class StoryState : IStoryState
    {
        private readonly Dictionary<StoryFlagId, StoryFlagDefinition> _definitions = new Dictionary<StoryFlagId, StoryFlagDefinition>();
        private readonly List<StoryFlagDefinition> _ordered = new List<StoryFlagDefinition>();
        private readonly HashSet<StoryFlagId> _trueFlags = new HashSet<StoryFlagId>();

        /// <summary>Uses the approved Prototype 1 catalogue (<see cref="StoryFlags.CreatePrototype1Catalog"/>).</summary>
        public StoryState()
            : this(StoryFlags.CreatePrototype1Catalog())
        {
        }

        /// <exception cref="ArgumentException">Duplicate IDs, or a composite flag whose source is unknown or itself composite.</exception>
        public StoryState(IEnumerable<StoryFlagDefinition> catalog)
        {
            if (catalog == null)
            {
                throw new ArgumentNullException(nameof(catalog));
            }

            foreach (StoryFlagDefinition definition in catalog)
            {
                if (definition == null)
                {
                    throw new ArgumentException("The catalogue contains a null definition.", nameof(catalog));
                }

                if (_definitions.ContainsKey(definition.Id))
                {
                    throw new ArgumentException($"Duplicate Story Flag ID '{definition.Id}'.", nameof(catalog));
                }

                _definitions.Add(definition.Id, definition);
                _ordered.Add(definition);
            }

            foreach (StoryFlagDefinition definition in _ordered)
            {
                foreach (StoryFlagId source in definition.AnyOf)
                {
                    if (!_definitions.TryGetValue(source, out StoryFlagDefinition sourceDefinition) || sourceDefinition.IsComposite)
                    {
                        throw new ArgumentException(
                            $"Composite flag '{definition.Id}' needs stored source flags; '{source}' is unknown or composite.", nameof(catalog));
                    }
                }
            }
        }

        public event Action<StoryFlagChangedArgs> FlagChanged;

        public IReadOnlyList<StoryFlagDefinition> Definitions => _ordered;

        public bool IsKnown(StoryFlagId flag) => _definitions.ContainsKey(flag);

        public bool Get(StoryFlagId flag)
        {
            if (!_definitions.TryGetValue(flag, out StoryFlagDefinition definition))
            {
                return false;
            }

            return definition.IsComposite ? EvaluateComposite(definition) : _trueFlags.Contains(flag);
        }

        public bool Set(StoryFlagId flag, bool value)
        {
            if (!_definitions.TryGetValue(flag, out StoryFlagDefinition definition))
            {
                Debug.LogError($"[StoryState] Unknown Story Flag '{flag}'. Only approved flags can be set.");
                return false;
            }

            if (definition.IsComposite)
            {
                Debug.LogError($"[StoryState] '{flag}' is a composite flag and cannot be set directly. Set one of its sources instead.");
                return false;
            }

            bool oldValue = _trueFlags.Contains(flag);
            if (oldValue == value)
            {
                return true;
            }

            // Remember composite values before the change, so that only real changes are reported.
            List<(StoryFlagDefinition Composite, bool OldValue)> affected = null;
            foreach (StoryFlagDefinition candidate in _ordered)
            {
                if (candidate.IsComposite && Contains(candidate.AnyOf, flag))
                {
                    affected = affected ?? new List<(StoryFlagDefinition, bool)>();
                    affected.Add((candidate, EvaluateComposite(candidate)));
                }
            }

            if (value)
            {
                _trueFlags.Add(flag);
            }
            else
            {
                _trueFlags.Remove(flag);
            }

            Raise(new StoryFlagChangedArgs(flag, oldValue, value));

            if (affected != null)
            {
                foreach ((StoryFlagDefinition composite, bool compositeOld) in affected)
                {
                    bool compositeNew = EvaluateComposite(composite);
                    if (compositeNew != compositeOld)
                    {
                        Raise(new StoryFlagChangedArgs(composite.Id, compositeOld, compositeNew));
                    }
                }
            }

            return true;
        }

        /// <summary>Debug view of every flag (P1-26 acceptance "Có thể debug trạng thái flag"), grouped by category.</summary>
        public string DescribeFlags()
        {
            var builder = new StringBuilder();
            foreach (StoryFlagDefinition definition in _ordered)
            {
                builder.Append(definition.Category).Append(' ')
                    .Append(definition.Id).Append(" = ").Append(Get(definition.Id) ? "true" : "false");
                if (definition.IsComposite)
                {
                    builder.Append(" (composite: ").Append(string.Join(" || ", definition.AnyOf)).Append(')');
                }

                builder.AppendLine();
            }

            return builder.ToString().TrimEnd();
        }

        private bool EvaluateComposite(StoryFlagDefinition definition)
        {
            foreach (StoryFlagId source in definition.AnyOf)
            {
                if (_trueFlags.Contains(source))
                {
                    return true;
                }
            }

            return false;
        }

        private static bool Contains(IReadOnlyList<StoryFlagId> list, StoryFlagId flag)
        {
            for (int i = 0; i < list.Count; i++)
            {
                if (list[i] == flag)
                {
                    return true;
                }
            }

            return false;
        }

        private void Raise(StoryFlagChangedArgs args)
        {
            Action<StoryFlagChangedArgs> handlers = FlagChanged;
            if (handlers == null)
            {
                return;
            }

            foreach (Delegate subscriber in handlers.GetInvocationList())
            {
                try
                {
                    ((Action<StoryFlagChangedArgs>)subscriber).Invoke(args);
                }
                catch (Exception exception)
                {
                    Debug.LogException(exception);
                }
            }
        }
    }
}
