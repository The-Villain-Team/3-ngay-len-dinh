namespace CongQuaExpress.Dialogue
{
    /// <summary>
    /// One validation finding of <see cref="DialogueLoader"/>. <see cref="Path"/> points at the field, for example
    /// <c>nodes[3].choices[1].next</c>. Errors reject the dialogue; warnings do not.
    /// </summary>
    public readonly struct DialogueIssue
    {
        public DialogueIssue(bool isError, string source, string path, string message)
        {
            IsError = isError;
            Source = source;
            Path = path;
            Message = message;
        }

        public bool IsError { get; }

        /// <summary>The file or asset name the loader was given.</summary>
        public string Source { get; }

        public string Path { get; }

        public string Message { get; }

        public override string ToString() =>
            $"[{(IsError ? "Error" : "Warning")}] {Source}{(string.IsNullOrEmpty(Path) ? string.Empty : ": " + Path)}: {Message}";
    }
}
