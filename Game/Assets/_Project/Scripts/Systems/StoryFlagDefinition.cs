using System;
using System.Collections.Generic;
using CongQuaExpress.Core;

namespace CongQuaExpress.Systems
{
    /// <summary>
    /// One entry of the Story Flag catalogue. A flag is either <b>stored</b> (set through <see cref="IStoryState.Set"/>) or
    /// <b>composite</b>: true when any of its source flags is true (DL-123), computed and read-only.
    /// </summary>
    public sealed class StoryFlagDefinition
    {
        private static readonly StoryFlagId[] NoSources = new StoryFlagId[0];

        private StoryFlagDefinition(StoryFlagId id, StoryFlagCategory category, StoryFlagId[] anyOf)
        {
            if (!id.IsValid)
            {
                throw new ArgumentException("A Story Flag needs a valid ID.", nameof(id));
            }

            Id = id;
            Category = category;
            AnyOf = anyOf;
        }

        public StoryFlagId Id { get; }

        public StoryFlagCategory Category { get; }

        /// <summary>Source flags of a composite flag (OR); empty for a stored flag.</summary>
        public IReadOnlyList<StoryFlagId> AnyOf { get; }

        public bool IsComposite => AnyOf.Count > 0;

        public static StoryFlagDefinition Stored(StoryFlagId id, StoryFlagCategory category) =>
            new StoryFlagDefinition(id, category, NoSources);

        /// <exception cref="ArgumentException">No sources are given.</exception>
        public static StoryFlagDefinition CompositeAnyOf(StoryFlagId id, StoryFlagCategory category, params StoryFlagId[] anyOf)
        {
            if (anyOf == null || anyOf.Length == 0)
            {
                throw new ArgumentException("A composite flag needs at least one source flag.", nameof(anyOf));
            }

            return new StoryFlagDefinition(id, category, (StoryFlagId[])anyOf.Clone());
        }

        public override string ToString() => IsComposite ? $"{Id} = {string.Join(" || ", AnyOf)}" : Id.ToString();
    }
}
