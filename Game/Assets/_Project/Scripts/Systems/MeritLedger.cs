using System;
using System.Collections.Generic;
using System.Text;
using CongQuaExpress.Core;
using UnityEngine;

namespace CongQuaExpress.Systems
{
    /// <summary>
    /// Session-only Merit ledger (P1-27). Plain C# class; see <see cref="IMeritLedger"/>.
    /// The award table comes from the shared configuration (<see cref="MeritConfig"/> via <c>TuningConfig.Merit</c>, DL-443);
    /// this class holds no values.
    /// Each award ID is recorded at most once, so replaying a dialogue, a scene or an investigation cannot add Merit again.
    /// Only IDs in the table can be awarded (Investigate spots have no award IDs). Main thread only.
    /// </summary>
    public sealed class MeritLedger : IMeritLedger
    {
        private readonly Dictionary<MeritAwardId, int> _values = new Dictionary<MeritAwardId, int>();
        private readonly HashSet<MeritAwardId> _awarded = new HashSet<MeritAwardId>();
        private readonly List<MeritEntry> _breakdown = new List<MeritEntry>();

        /// <summary>Uses the award table of the shared Merit configuration (normal game use).</summary>
        /// <exception cref="ArgumentNullException">No configuration is given.</exception>
        /// <exception cref="ArgumentException">An award ID in the table is invalid or appears twice.</exception>
        public MeritLedger(MeritConfig config)
            : this(config != null ? config.Awards : throw new ArgumentNullException(nameof(config)))
        {
        }

        /// <summary>Uses an explicit award table (tests and tools).</summary>
        /// <exception cref="ArgumentException">An award ID is invalid or appears twice.</exception>
        public MeritLedger(IEnumerable<MeritAwardDefinition> awardTable)
        {
            if (awardTable == null)
            {
                throw new ArgumentNullException(nameof(awardTable));
            }

            foreach (MeritAwardDefinition definition in awardTable)
            {
                if (!definition.Award.IsValid)
                {
                    throw new ArgumentException("The Merit award table contains an empty award ID.", nameof(awardTable));
                }

                if (_values.ContainsKey(definition.Award))
                {
                    throw new ArgumentException($"Duplicate Merit award ID '{definition.Award}'.", nameof(awardTable));
                }

                _values.Add(definition.Award, definition.Value);
            }
        }

        public event Action<int> DailyMeritChanged;

        public int TotalEarned { get; private set; }

        public int TotalLost { get; private set; }

        public int DailyMerit => TotalEarned - TotalLost;

        public IReadOnlyList<MeritEntry> Breakdown => _breakdown;

        public bool IsConfigured(MeritAwardId award) => _values.ContainsKey(award);

        public bool HasAwarded(MeritAwardId award) => _awarded.Contains(award);

        /// <summary>
        /// Carries the totals of the earlier days into a new ledger (scene reload between days, DL-517). Only for a ledger that has
        /// recorded nothing yet; raises no event. Returns false (and changes nothing) otherwise or for negative totals.
        /// </summary>
        public bool RestoreTotals(int earned, int lost)
        {
            if (_breakdown.Count > 0 || TotalEarned != 0 || TotalLost != 0 || earned < 0 || lost < 0)
            {
                return false;
            }

            TotalEarned = earned;
            TotalLost = lost;
            return true;
        }

        public MeritAwardResult Award(MeritAwardId award)
        {
            if (!_values.TryGetValue(award, out int value))
            {
                Debug.LogError($"[MeritLedger] Unknown Merit award ID '{award}'. Only configured awards can be recorded.");
                return MeritAwardResult.UnknownAward;
            }

            if (!_awarded.Add(award))
            {
                return MeritAwardResult.AlreadyAwarded;
            }

            int previousDailyMerit = DailyMerit;
            if (value > 0)
            {
                TotalEarned += value;
            }
            else if (value < 0)
            {
                TotalLost += -value;
            }

            _breakdown.Add(new MeritEntry(award, value));

            if (DailyMerit != previousDailyMerit)
            {
                RaiseDailyMeritChanged();
            }

            return MeritAwardResult.Awarded;
        }

        /// <summary>Debug view: totals and every recorded award.</summary>
        public string DescribeLedger()
        {
            var builder = new StringBuilder();
            builder.Append("Earned ").Append(TotalEarned).Append(", Lost ").Append(TotalLost)
                .Append(", Daily Merit ").Append(DailyMerit);
            foreach (MeritEntry entry in _breakdown)
            {
                builder.AppendLine().Append(entry);
            }

            return builder.ToString();
        }

        private void RaiseDailyMeritChanged()
        {
            Action<int> handlers = DailyMeritChanged;
            if (handlers == null)
            {
                return;
            }

            int dailyMerit = DailyMerit;
            foreach (Delegate subscriber in handlers.GetInvocationList())
            {
                try
                {
                    ((Action<int>)subscriber).Invoke(dailyMerit);
                }
                catch (Exception exception)
                {
                    Debug.LogException(exception);
                }
            }
        }
    }
}
