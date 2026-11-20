using System.Collections.Generic;
using UnityEngine;

namespace CongQuaExpress.Train
{
    /// <summary>
    /// Root of the reusable standard carriage prefab (P1-08). Local x = 0 is the inner left wall; the inner length and the seat,
    /// door and window positions are the Rev B BASELINE FOR TESTING values (DL-204, DL-205), held in the prefab's anchors so they
    /// can be moved in the Editor without code changes. Each instance only sets <see cref="CarIndex"/> (P1-09).
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class Carriage : MonoBehaviour
    {
        public const int SeatsPerCar = 12;
        public const int DoorsPerCar = 3;

        [SerializeField] [Range(1, 4)] private int _carIndex = 1;
        [SerializeField] [Min(1f)] private float _innerLength;
        [SerializeField] [Min(0f)] private float _connectorStub;
        [SerializeField] private GameObject _leftConnector;
        [SerializeField] private GameObject _rightConnector;
        [SerializeField] private GameObject _leftEndWall;
        [SerializeField] private GameObject _rightEndWall;

        public int CarIndex => _carIndex;

        public float InnerLength => _innerLength;

        public float ConnectorStub => _connectorStub;

        /// <summary>World x of the inner left wall.</summary>
        public float InnerLeft => transform.position.x;

        /// <summary>World x of the inner right wall.</summary>
        public float InnerRight => transform.position.x + _innerLength;

        public GameObject LeftConnector => _leftConnector;

        public GameObject RightConnector => _rightConnector;

        public GameObject LeftEndWall => _leftEndWall;

        public GameObject RightEndWall => _rightEndWall;

        public Seat[] GetSeats() => GetComponentsInChildren<Seat>(true);

        public CarriageAnchor[] GetAnchors() => GetComponentsInChildren<CarriageAnchor>(true);

        /// <summary>Structure check (P1-08 acceptance: 12 seats, 3 doors, numbers unique). Returns the problems found.</summary>
        public List<string> Validate()
        {
            var issues = new List<string>();
            Seat[] seats = GetSeats();
            if (seats.Length != SeatsPerCar)
            {
                issues.Add($"T{_carIndex}: {seats.Length} seats, expected {SeatsPerCar}.");
            }

            var numbers = new HashSet<int>();
            foreach (Seat seat in seats)
            {
                if (!numbers.Add(seat.Number))
                {
                    issues.Add($"T{_carIndex}: seat number {seat.Number} used twice.");
                }
            }

            int doors = 0;
            var doorNumbers = new HashSet<int>();
            foreach (CarriageAnchor anchor in GetAnchors())
            {
                if (anchor.Kind == CarriageAnchorKind.Door)
                {
                    doors++;
                    if (!doorNumbers.Add(anchor.Number))
                    {
                        issues.Add($"T{_carIndex}: door number {anchor.Number} used twice.");
                    }
                }
            }

            if (doors != DoorsPerCar)
            {
                issues.Add($"T{_carIndex}: {doors} doors, expected {DoorsPerCar}.");
            }

            return issues;
        }
    }
}
