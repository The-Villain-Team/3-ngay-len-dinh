using CongQuaExpress.Core;
using CongQuaExpress.Interaction;
using UnityEngine;

namespace CongQuaExpress.NPC
{
    /// <summary>
    /// Greybox NPC in the scene (P1-10 placeholder, layer <c>NPC</c>, DL-418) and its pick target (P1-19). It only describes
    /// itself: interactive NPCs are highlighted on hover and can be clicked; cameo and background NPCs set
    /// <see cref="IsInteractable"/> false (GDD §5.2). Position for the range check = the NPC's floor point (its seat anchor when
    /// seated). Which dialogue an NPC opens is data held by the dialogue handler, not by the NPC.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class NpcActor : MonoBehaviour, IInteractable
    {
        [SerializeField] private string _npcId;
        [SerializeField] private bool _interactable;

        public InteractableKind Kind => InteractableKind.Npc;

        public bool IsInteractable => _interactable && isActiveAndEnabled;

        /// <summary>The interactable switch alone, also while the GameObject is hidden (a day-only NPC before the roster shows it).</summary>
        public bool InteractableSetting => _interactable;

        /// <summary>Runtime switch, e.g. Quân becomes clickable while the girl's confrontation waits for the player (DL-502).</summary>
        public void SetInteractable(bool value) => _interactable = value;

        public NpcId Npc => string.IsNullOrWhiteSpace(_npcId) ? default : new NpcId(_npcId);

        public SeatId Seat => default;

        public Vector2 Position => transform.position;

        private void Awake()
        {
            DebugVisuals.ApplyToChildLabel(transform); // hides the "NPC_..." ID label in the game view
        }
    }
}
