using System.Collections.Generic;
using UnityEngine;

namespace CongQuaExpress.Train
{
    /// <summary>
    /// The assembled four-car train (P1-09): the carriage instances in order T1 → T4, the walkable extent used by the camera
    /// bounds (P1-16), and a structure check (unique seat IDs, 12 seats and 3 doors per car, cars in order without overlap).
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class TrainLayout : MonoBehaviour
    {
        [SerializeField] private Carriage[] _carriages = new Carriage[0];

        public IReadOnlyList<Carriage> Carriages => _carriages;

        /// <summary>World x of the train's inner left end (closed end of T1).</summary>
        public float MinX => _carriages.Length > 0 && _carriages[0] != null ? _carriages[0].InnerLeft : 0f;

        /// <summary>World x of the train's inner right end (closed end of T4).</summary>
        public float MaxX => _carriages.Length > 0 && _carriages[_carriages.Length - 1] != null ? _carriages[_carriages.Length - 1].InnerRight : 0f;

        public IEnumerable<Seat> GetSeats()
        {
            foreach (Carriage carriage in _carriages)
            {
                if (carriage == null)
                {
                    continue;
                }

                foreach (Seat seat in carriage.GetSeats())
                {
                    yield return seat;
                }
            }
        }

        /// <summary>Returns the problems found; empty when the layout matches P1-08 / P1-09.</summary>
        public List<string> Validate()
        {
            var issues = new List<string>();
            var ids = new HashSet<string>();
            float previousRight = float.NegativeInfinity;
            for (int i = 0; i < _carriages.Length; i++)
            {
                Carriage carriage = _carriages[i];
                if (carriage == null)
                {
                    issues.Add($"Carriage slot {i} is empty.");
                    continue;
                }

                if (carriage.CarIndex != i + 1)
                {
                    issues.Add($"Carriage slot {i} has car index {carriage.CarIndex}, expected {i + 1}.");
                }

                if (carriage.InnerLeft < previousRight)
                {
                    issues.Add($"T{carriage.CarIndex} overlaps the previous car.");
                }

                previousRight = carriage.InnerRight;
                issues.AddRange(carriage.Validate());
                foreach (Seat seat in carriage.GetSeats())
                {
                    if (!ids.Add(seat.Id.Value))
                    {
                        issues.Add($"Duplicate seat ID {seat.Id}.");
                    }
                }

                foreach (CarriageAnchor anchor in carriage.GetAnchors())
                {
                    if (!ids.Add(anchor.Id))
                    {
                        issues.Add($"Duplicate anchor ID {anchor.Id}.");
                    }
                }
            }

            return issues;
        }
    }
}
