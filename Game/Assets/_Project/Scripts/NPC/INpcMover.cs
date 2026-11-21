using System;
using CongQuaExpress.Core;
using UnityEngine;

namespace CongQuaExpress.NPC
{
    /// <summary>
    /// NPC movement (P1-29). Moves greybox NPCs horizontally along the aisle (DL-202, INFERRED for NPCs). Never decides WHEN an NPC
    /// moves (the EventDirector does) and never changes seat occupancy (<c>ISeatSystem</c> does). One mover for all scene NPCs,
    /// looked up by <see cref="NpcId"/>.
    /// <para>Shared contract v1.4, approved and frozen (DL-480; SHARED_INTERFACES §12). Changes need the user's approval.</para>
    /// </summary>
    public interface INpcMover
    {
        /// <summary>
        /// Raised only for the NPC's CURRENT move, once, after its position has reached the target x. A move is cancelled by a newer
        /// <see cref="MoveTo"/>, <see cref="Stop"/>, <see cref="Place"/> or <see cref="Remove"/> for the same NPC; a cancelled move
        /// never raises Arrived later (no stale event). Arrived is never raised inside <see cref="MoveTo"/> itself, even when the NPC
        /// is already at the target: it comes on a later update. A handler may call <see cref="MoveTo"/> again (that starts a new move).
        /// </summary>
        event Action<NpcId> Arrived;

        bool IsMoving(NpcId npc);

        /// <returns>False for unknown or removed NPCs.</returns>
        bool TryGetPosition(NpcId npc, out Vector2 position);

        /// <summary>Snap the NPC to <paramref name="position"/> and make it present; cancels a running move.</summary>
        /// <returns>False for an unknown NPC.</returns>
        bool Place(NpcId npc, Vector2 position);

        /// <summary>
        /// Walk on the floor line at the configured speed, clamped to the train's inner extent; cancels and replaces a running move.
        /// </summary>
        /// <returns>False for an unknown or not present NPC (nothing changes).</returns>
        bool MoveTo(NpcId npc, float targetX);

        /// <summary>Cancels the running move; the NPC stays where it is. No-op if not moving.</summary>
        void Stop(NpcId npc);

        /// <summary>Hide the NPC (it left the area); cancels a running move.</summary>
        /// <returns>False for an unknown NPC.</returns>
        bool Remove(NpcId npc);
    }
}
