using CongQuaExpress.Core;
using UnityEngine;

namespace CongQuaExpress.NPC
{
    /// <summary>
    /// NPC section of the shared tuning configuration (P1-04 / P1-29, DL-443, DL-484). Holds the NPC walk speed used by
    /// <see cref="NpcMover"/>. The value lives only in the asset, with its status and source.
    /// </summary>
    [CreateAssetMenu(fileName = "NpcConfig", menuName = "Cong Qua Express/Config/Npc Config")]
    public sealed class NpcConfig : ScriptableObject
    {
        [Tooltip("NPC walk speed along the aisle, units per second (no source value; DL-484 keeps it configurable).")]
        [SerializeField] private TunedFloat _walkSpeed;

        public TunedFloat WalkSpeed => _walkSpeed;
    }
}
