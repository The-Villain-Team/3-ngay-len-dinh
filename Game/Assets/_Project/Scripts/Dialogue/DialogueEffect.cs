using System;
using CongQuaExpress.Core;
using UnityEngine;

namespace CongQuaExpress.Dialogue
{
    /// <summary>
    /// One effect of a dialogue choice, executed by the runner through the owning system:
    /// SetFlag → <c>IStoryState.Set</c>; AwardMerit → <c>IMeritLedger.Award</c>; Command → <c>ICommandRegistry.Execute</c>.
    /// The fields are the minimum from the P1-24 schema; the storage format of dialogue data is TBD (TA-05).
    /// Only the fields that match <see cref="Kind"/> are used.
    /// </summary>
    [Serializable]
    public struct DialogueEffect
    {
        [SerializeField] private DialogueEffectKind _kind;
        [SerializeField] private StoryFlagId _flag;
        [SerializeField] private bool _flagValue;
        [SerializeField] private MeritAwardId _award;
        [SerializeField] private CommandId _command;
        [SerializeField] private string _commandArgument;

        public DialogueEffectKind Kind => _kind;

        public StoryFlagId Flag => _flag;

        public bool FlagValue => _flagValue;

        public MeritAwardId Award => _award;

        public CommandId Command => _command;

        /// <summary>Optional single argument for the command; argument format per command is TBD (P1-28).</summary>
        public string CommandArgument => _commandArgument ?? string.Empty;

        public static DialogueEffect SetFlag(StoryFlagId flag, bool value) =>
            new DialogueEffect { _kind = DialogueEffectKind.SetFlag, _flag = flag, _flagValue = value };

        public static DialogueEffect AwardMerit(MeritAwardId award) =>
            new DialogueEffect { _kind = DialogueEffectKind.AwardMerit, _award = award };

        public static DialogueEffect RunCommand(CommandId command, string argument = null) =>
            new DialogueEffect { _kind = DialogueEffectKind.Command, _command = command, _commandArgument = argument };
    }
}
