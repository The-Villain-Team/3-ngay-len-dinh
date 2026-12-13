using CongQuaExpress.Core;
using UnityEngine;

namespace CongQuaExpress.Interaction
{
    /// <summary>
    /// A clickable object that is not an NPC or a seat (<see cref="InteractableKind.Prop"/>), for example the metro rules sign on a car
    /// wall (user 2026-11-29). A click inside the normal interaction range opens <see cref="DialogueId"/> through
    /// <c>Dialogue/PropDialogueHandler</c>. Needs a 2D collider on the "Interactable" layer to be picked.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class DialogueProp : MonoBehaviour, IInteractable
    {
        [Tooltip("Dialogue opened by a click (must be listed in the story host's dialogue files).")]
        [SerializeField] private string _dialogueId = "D0_METRO_RULES";

        [Tooltip("Story Flag set to true when the dialogue opens (user 2026-12-13: reading the rules sign; empty = none).")]
        [SerializeField] private string _flagOnRead = "D0_METRO_RULES_READ";

        [SerializeField] private bool _interactable = true;

        public InteractableKind Kind => InteractableKind.Prop;

        public bool IsInteractable => _interactable && isActiveAndEnabled;

        public NpcId Npc => default;

        public SeatId Seat => default;

        public Vector2 Position => transform.position;

        public string DialogueId => _dialogueId ?? string.Empty;

        /// <summary>Story Flag set when this prop's dialogue starts; empty = none.</summary>
        public string FlagOnRead => _flagOnRead ?? string.Empty;

        /// <summary>Sets up a prop made in code (DL-620: Ánh Dương's sketchbook on the floor).</summary>
        public void Configure(string dialogueId, string flagOnRead = "")
        {
            _dialogueId = dialogueId;
            _flagOnRead = flagOnRead;
            _interactable = true;
        }
    }
}
