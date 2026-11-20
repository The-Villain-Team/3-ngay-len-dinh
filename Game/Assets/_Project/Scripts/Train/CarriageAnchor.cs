using UnityEngine;

namespace CongQuaExpress.Train
{
    /// <summary>
    /// A fixed point in the standard carriage (P1-08): Door Anchor, window marker or connector end. Its ID is derived from the
    /// parent <see cref="Carriage"/>, so copies of the prefab never need renumbering: <c>T1-D2</c> (door 2), <c>T1-W3</c>
    /// (window 3), <c>T1-C1</c> / <c>T1-C2</c> (left / right connector end). ID format PROVISIONAL (DL-466).
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class CarriageAnchor : MonoBehaviour
    {
        [SerializeField] private CarriageAnchorKind _kind;
        [SerializeField] [Min(1)] private int _number = 1;

        public CarriageAnchorKind Kind => _kind;

        public int Number => _number;

        public string Id
        {
            get
            {
                Carriage carriage = GetComponentInParent<Carriage>();
                int car = carriage != null ? carriage.CarIndex : 0;
                char letter = _kind == CarriageAnchorKind.Door ? 'D' : _kind == CarriageAnchorKind.Window ? 'W' : 'C';
                return $"T{car}-{letter}{_number}";
            }
        }

        public Vector2 Position => transform.position;

        private void OnDrawGizmos()
        {
            Gizmos.color = _kind == CarriageAnchorKind.Door ? Color.cyan : _kind == CarriageAnchorKind.Window ? Color.white : Color.yellow;
            Gizmos.DrawWireSphere(transform.position, 0.15f);
        }
    }
}
