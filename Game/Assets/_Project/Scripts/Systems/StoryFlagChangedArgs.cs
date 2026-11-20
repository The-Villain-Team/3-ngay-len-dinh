using CongQuaExpress.Core;

namespace CongQuaExpress.Systems
{
    /// <summary>Payload of <see cref="IStoryState.FlagChanged"/>.</summary>
    public readonly struct StoryFlagChangedArgs
    {
        public StoryFlagChangedArgs(StoryFlagId flag, bool oldValue, bool newValue)
        {
            Flag = flag;
            OldValue = oldValue;
            NewValue = newValue;
        }

        public StoryFlagId Flag { get; }

        public bool OldValue { get; }

        public bool NewValue { get; }

        public override string ToString() => $"{Flag}: {OldValue} -> {NewValue}";
    }
}
