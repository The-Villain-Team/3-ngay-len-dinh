using System.Collections.Generic;
using UnityEngine;

namespace CongQuaExpress.Interaction
{
    /// <summary>
    /// Target priority when several pick colliders are under the pointer (P1-19 "thứ tự ưu tiên khi vùng NPC và collider ghế
    /// chồng nhau"). Rule (BASELINE FOR TESTING, DL-462, resolves GD-05 item 4; no source defines one beyond "clicking the seated girl is not a seat click"):
    /// <b>NPC before Prop before Seat</b>; between targets of the same kind, the one whose position is closest to the pointer.
    /// Prop before Seat (user 2026-12-13, DL-618): the clickable side passengers (<c>DialogueProp</c>) sit on seats, and the seat collider
    /// used to win over most of their body (the football kid was not clickable at all). Every pixel of a passenger now opens their line.
    /// Only targets actually under the pointer are considered, so this never selects the nearest NPC to the player (DL-106).
    /// Not part of the shared contract (SHARED_INTERFACES §4 leaves pick priority out of the interface).
    /// </summary>
    public static class PickRules
    {
        public static int Rank(InteractableKind kind) => kind switch
        {
            InteractableKind.Npc => 0,
            InteractableKind.Prop => 1,
            _ => 2,
        };

        /// <summary>The target to report for a pointer at <paramref name="pointer"/>; null when the list is empty.</summary>
        public static IInteractable Select(IReadOnlyList<IInteractable> underPointer, Vector2 pointer)
        {
            IInteractable best = null;
            int bestRank = int.MaxValue;
            float bestDistance = float.MaxValue;
            for (int i = 0; i < underPointer.Count; i++)
            {
                IInteractable candidate = underPointer[i];
                if (candidate == null)
                {
                    continue;
                }

                int rank = Rank(candidate.Kind);
                float distance = (candidate.Position - pointer).sqrMagnitude;
                if (rank < bestRank || (rank == bestRank && distance < bestDistance))
                {
                    best = candidate;
                    bestRank = rank;
                    bestDistance = distance;
                }
            }

            return best;
        }
    }
}
