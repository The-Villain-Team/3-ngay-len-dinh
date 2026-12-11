using TMPro;
using UnityEngine;

namespace CongQuaExpress.Core
{
    /// <summary>
    /// One switch for the team-only texts drawn in the game view while it runs: seat labels ("T1-04 / P"), the "P" above the
    /// protagonist, the NPC ID labels ("NPC_KHANH") and the "DEV" button (F1 still opens the Dev Panel). Off by default so the
    /// game view is clean (user request 2026-12-11, teaser video). Set <see cref="Show"/> to true (e.g. from a debugger or a
    /// test) before the scene loads to see them again. Edit Mode is not affected.
    /// </summary>
    public static class DebugVisuals
    {
        public static bool Show;

        /// <summary>Hides the direct child text called "Label" of <paramref name="owner"/> while the game runs, unless <see cref="Show"/>.</summary>
        public static void ApplyToChildLabel(Transform owner)
        {
            if (Show || owner == null || !Application.isPlaying)
            {
                return;
            }

            Transform label = owner.Find("Label");
            if (label != null && label.TryGetComponent(out TMP_Text text))
            {
                text.enabled = false;
            }
        }
    }
}
