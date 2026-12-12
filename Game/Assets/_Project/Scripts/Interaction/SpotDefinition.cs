using System;
using System.Collections.Generic;
using CongQuaExpress.Dialogue;
using UnityEngine;

namespace CongQuaExpress.Interaction
{
    /// <summary>
    /// One investigate spot, read-only, built by <see cref="SpotSetLoader"/> (P1-30; data format DL-477). Whether it is the clue stays
    /// inside the Investigate logic: <see cref="IInvestigateSession"/> does not expose it before the spot is completed.
    /// </summary>
    public sealed class SpotDefinition
    {
        public SpotDefinition(string id, Rect region, bool isClue, string infoText, string thoughtText, IReadOnlyList<DialogueEffect> effects,
            string image = null, IReadOnlyList<SpotVariant> variants = null)
        {
            Variants = variants ?? Array.Empty<SpotVariant>();
            Image = string.IsNullOrWhiteSpace(image) ? null : image.Trim();
            if (string.IsNullOrEmpty(id))
            {
                throw new ArgumentException("Spot ID must not be empty.", nameof(id));
            }

            Id = id;
            Region = region;
            IsClue = isClue;
            InfoText = infoText ?? string.Empty;
            ThoughtText = thoughtText ?? string.Empty;
            Effects = effects ?? Array.Empty<DialogueEffect>();
        }

        /// <summary>Picture key shown with the thought after the spot is completed (DL-526), or null.</summary>
        public string Image { get; }

        /// <summary>Unique within its set.</summary>
        public string Id { get; }

        /// <summary>Spot area in NPC-local units (x, y = lower-left corner). Used by Focus View (P1-31); the logic ignores it.</summary>
        public Rect Region { get; }

        /// <summary>True = correct investigation (DL-478); false = incorrect: neutral result, no clue, uses an attempt (DL-471).</summary>
        public bool IsClue { get; }

        public string InfoText { get; }

        public string ThoughtText { get; }

        /// <summary>Alternative texts in data order; the first whose condition holds at completion replaces InfoText / ThoughtText.</summary>
        public IReadOnlyList<SpotVariant> Variants { get; }

        /// <summary>SetFlag effects only (DL-477), applied through <c>IStoryState</c> when the spot is completed. Empty for non-clue spots.</summary>
        public IReadOnlyList<DialogueEffect> Effects { get; }
    }
}
