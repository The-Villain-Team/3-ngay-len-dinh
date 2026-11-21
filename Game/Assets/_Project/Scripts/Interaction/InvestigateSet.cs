using System;
using System.Collections.Generic;
using CongQuaExpress.Core;

namespace CongQuaExpress.Interaction
{
    /// <summary>The investigate spots of one NPC (one JSON file per set, DL-477), read-only. Built by <see cref="SpotSetLoader"/>.</summary>
    public sealed class InvestigateSet
    {
        private readonly Dictionary<string, SpotDefinition> _byId = new Dictionary<string, SpotDefinition>(StringComparer.Ordinal);
        private readonly string[] _spotIds;

        /// <exception cref="ArgumentException">Invalid NPC ID, no spots, or a duplicate spot ID.</exception>
        public InvestigateSet(NpcId npc, IReadOnlyList<SpotDefinition> spots)
        {
            if (!npc.IsValid)
            {
                throw new ArgumentException("NPC ID must be valid.", nameof(npc));
            }

            if (spots == null || spots.Count == 0)
            {
                throw new ArgumentException("An investigate set needs at least one spot.", nameof(spots));
            }

            Npc = npc;
            Spots = spots;
            _spotIds = new string[spots.Count];
            for (int i = 0; i < spots.Count; i++)
            {
                SpotDefinition spot = spots[i] ?? throw new ArgumentException($"Spot {i} is null.", nameof(spots));
                if (_byId.ContainsKey(spot.Id))
                {
                    throw new ArgumentException($"Duplicate spot ID '{spot.Id}'.", nameof(spots));
                }

                _byId.Add(spot.Id, spot);
                _spotIds[i] = spot.Id;
            }
        }

        public NpcId Npc { get; }

        /// <summary>Spots in data order.</summary>
        public IReadOnlyList<SpotDefinition> Spots { get; }

        /// <summary>Spot IDs in data order.</summary>
        public IReadOnlyList<string> SpotIds => _spotIds;

        public bool TryGetSpot(string spotId, out SpotDefinition spot)
        {
            if (spotId == null)
            {
                spot = null;
                return false;
            }

            return _byId.TryGetValue(spotId, out spot);
        }
    }
}
