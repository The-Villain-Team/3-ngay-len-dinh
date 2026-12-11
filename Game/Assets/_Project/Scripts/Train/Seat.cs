using CongQuaExpress.Core;
using CongQuaExpress.Interaction;
using TMPro;
using UnityEngine;

namespace CongQuaExpress.Train
{
    /// <summary>
    /// One gameplay seat in a carriage (P1-08): Seat Anchor, pick collider (layer <c>Interactable</c>, DL-418) and greybox
    /// visuals. Its ID is <c>T&lt;car&gt;-&lt;seat&gt;</c> (DL-109, numbering 01–12 left to right, DL-205) from the parent
    /// <see cref="Carriage"/> and <see cref="Number"/>. It never stores occupancy: state comes from <see cref="SeatSystemHost"/>
    /// (P1-18). As a pick target it is interactable only while Free (BASELINE FOR TESTING, DL-462 / DL-463).
    /// The decorative opposite row has no Seat component (DL-201).
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class Seat : MonoBehaviour, IInteractable
    {
        [SerializeField] [Range(1, 12)] private int _number = 1;
        [SerializeField] private Transform _anchor;
        [SerializeField] private SpriteRenderer _body;
        [SerializeField] private GameObject _silhouette;
        [SerializeField] private TMP_Text _label;

        private static readonly Color FreeColor = new Color(0.62f, 0.70f, 0.76f);
        private static readonly Color PlayerColor = new Color(0.35f, 0.72f, 0.45f);
        private static readonly Color NpcColor = new Color(0.45f, 0.48f, 0.52f);
        private static readonly Color ReservedColor = new Color(0.85f, 0.70f, 0.30f);

        private SeatSystemHost _host;
        private Carriage _carriage;

        public int Number => _number;

        public SeatId Id => new SeatId($"T{CarIndex}-{_number:00}");

        public int CarIndex
        {
            get
            {
                if (_carriage == null)
                {
                    _carriage = GetComponentInParent<Carriage>();
                }

                return _carriage != null ? _carriage.CarIndex : 0;
            }
        }

        public Vector2 AnchorPosition => _anchor != null ? (Vector2)_anchor.position : (Vector2)transform.position;

        public InteractableKind Kind => InteractableKind.Seat;

        public bool IsInteractable => _host != null && _host.Seats.GetState(Id) == SeatState.Free;

        public NpcId Npc => default;

        SeatId IInteractable.Seat => Id;

        public Vector2 Position => AnchorPosition;

        /// <summary>Called by the seat host when the registry is built.</summary>
        public void Bind(SeatSystemHost host)
        {
            _host = host;
            Refresh();
        }

        /// <summary>Updates the greybox debug colours, label and background-passenger silhouette from the registry.</summary>
        public void Refresh()
        {
            if (_host == null)
            {
                return;
            }

            SeatId id = Id;
            SeatState state = _host.Seats.GetState(id);
            SeatOccupant occupant = _host.Seats.GetOccupant(id);

            if (_body != null)
            {
                _body.color = state switch
                {
                    SeatState.OccupiedByPlayer => PlayerColor,
                    SeatState.OccupiedByNpc => NpcColor,
                    SeatState.Reserved => ReservedColor,
                    _ => FreeColor,
                };
            }

            if (_silhouette != null)
            {
                _silhouette.SetActive(state == SeatState.OccupiedByNpc && _host.IsBackgroundPassenger(occupant.Npc));
            }

            if (_label != null)
            {
                if (Application.isPlaying && !DebugVisuals.Show)
                {
                    _label.enabled = false; // seat ID / state text is for the team only
                }

                _label.text = state == SeatState.Free ? id.Value : $"{id.Value}\n{ShortState(state)}";
            }
        }

        private static string ShortState(SeatState state) => state switch
        {
            SeatState.OccupiedByPlayer => "P",
            SeatState.OccupiedByNpc => "NPC",
            SeatState.Reserved => "RES",
            _ => string.Empty,
        };
    }
}
