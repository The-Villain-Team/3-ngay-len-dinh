using System;
using System.Collections.Generic;
using CongQuaExpress.Core;
using UnityEngine;

namespace CongQuaExpress.Dialogue
{
    /// <summary>
    /// The loaded dialogues, looked up by <see cref="DialogueId"/> (P1-24). Built from JSON TextAssets with a
    /// <see cref="DialogueLoader"/>; a dialogue with errors, or a second dialogue with an ID already used, is left out and reported.
    /// The runner (P1-25) reads from here. Which TextAssets belong to the game is decided with the first real data (P1-32/P1-34).
    /// </summary>
    public sealed class DialogueLibrary
    {
        private readonly Dictionary<DialogueId, DialogueDefinition> _dialogues = new Dictionary<DialogueId, DialogueDefinition>();

        private DialogueLibrary()
        {
        }

        public int Count => _dialogues.Count;

        public IEnumerable<DialogueId> Ids => _dialogues.Keys;

        /// <param name="loader">The loader with the approved flags and configured Merit awards.</param>
        /// <param name="files">Dialogue JSON files, one dialogue per file.</param>
        /// <param name="issues">Every error and warning found, across all files.</param>
        public static DialogueLibrary Build(DialogueLoader loader, IEnumerable<TextAsset> files, out IReadOnlyList<DialogueIssue> issues)
        {
            if (loader == null)
            {
                throw new ArgumentNullException(nameof(loader));
            }

            if (files == null)
            {
                throw new ArgumentNullException(nameof(files));
            }

            var library = new DialogueLibrary();
            var allIssues = new List<DialogueIssue>();
            var sources = new Dictionary<DialogueId, string>();

            int index = 0;
            foreach (TextAsset file in files)
            {
                if (file == null)
                {
                    allIssues.Add(new DialogueIssue(true, $"files[{index}]", null, "Missing TextAsset reference."));
                    index++;
                    continue;
                }

                DialogueLoadResult result = loader.Load(file.text, file.name);
                allIssues.AddRange(result.Issues);

                if (result.Succeeded)
                {
                    DialogueId id = result.Definition.Id;
                    if (sources.TryGetValue(id, out string firstSource))
                    {
                        allIssues.Add(new DialogueIssue(true, file.name, "dialogueId",
                            $"Duplicate dialogue ID '{id}' (already used by '{firstSource}'). This file was not loaded."));
                    }
                    else
                    {
                        sources.Add(id, file.name);
                        library._dialogues.Add(id, result.Definition);
                    }
                }

                index++;
            }

            issues = allIssues;
            return library;
        }

        public bool Contains(DialogueId id) => _dialogues.ContainsKey(id);

        public bool TryGet(DialogueId id, out DialogueDefinition dialogue) => _dialogues.TryGetValue(id, out dialogue);
    }
}
