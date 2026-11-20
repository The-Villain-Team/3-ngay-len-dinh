using System;
using CongQuaExpress.Core;

namespace CongQuaExpress.Systems
{
    /// <summary>
    /// Single source of truth for Story Flags (P1-26). Only approved flag IDs exist (DL-114 plus D1_KHANH_CONNECTED, DL-215);
    /// all flags are booleans (INFERRED); session-only storage in Prototype 1. Composite flags follow DL-123 (stored or
    /// computed: implementation detail of P1-26).
    /// </summary>
    public interface IStoryState
    {
        /// <summary>Raised when a flag's value actually changes.</summary>
        event Action<StoryFlagChangedArgs> FlagChanged;

        bool IsKnown(StoryFlagId flag);

        /// <summary>False for unknown flags.</summary>
        bool Get(StoryFlagId flag);

        /// <returns>False (and logs an error) for an unknown flag; the state is unchanged.</returns>
        bool Set(StoryFlagId flag, bool value);
    }
}
