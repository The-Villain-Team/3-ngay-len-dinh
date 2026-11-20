using System.Collections.Generic;
using System.Linq;

namespace CongQuaExpress.Dialogue
{
    /// <summary>Result of <see cref="DialogueLoader.Load"/>: a definition when there is no error, plus every issue found.</summary>
    public sealed class DialogueLoadResult
    {
        internal DialogueLoadResult(DialogueDefinition definition, IReadOnlyList<DialogueIssue> issues)
        {
            Definition = definition;
            Issues = issues;
        }

        /// <summary>The loaded dialogue, or null when there is at least one error.</summary>
        public DialogueDefinition Definition { get; }

        public IReadOnlyList<DialogueIssue> Issues { get; }

        public bool Succeeded => Definition != null;

        public IEnumerable<DialogueIssue> Errors => Issues.Where(issue => issue.IsError);

        public IEnumerable<DialogueIssue> Warnings => Issues.Where(issue => !issue.IsError);

        /// <summary>All issues, one per line, for logs and the debug console.</summary>
        public string Describe() => Issues.Count == 0 ? "(no issues)" : string.Join("\n", Issues);
    }
}
