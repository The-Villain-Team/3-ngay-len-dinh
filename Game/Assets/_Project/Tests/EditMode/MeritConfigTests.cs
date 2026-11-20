using System.Linq;
using CongQuaExpress.Core;
using CongQuaExpress.Systems;
using NUnit.Framework;
using UnityEditor;

namespace CongQuaExpress.Tests.EditMode
{
    /// <summary>
    /// P1-27 with the shared configuration (P1-04 option (b), DL-443): the ledger reads the award table from the project's
    /// TuningConfig → MeritConfig assets. Expected values are read from the asset, never repeated here (single source, DL-122).
    /// </summary>
    public sealed class MeritConfigTests
    {
        private const string TuningConfigPath = "Assets/_Project/Data/TuningConfig.asset";

        private TuningConfig _tuning;

        [SetUp]
        public void SetUp()
        {
            _tuning = AssetDatabase.LoadAssetAtPath<TuningConfig>(TuningConfigPath);
        }

        [Test]
        public void TuningConfig_ExistsAndReferencesMeritConfig()
        {
            Assert.That(_tuning, Is.Not.Null, $"Missing shared configuration at {TuningConfigPath}.");
            Assert.That(_tuning.Merit, Is.Not.Null, "TuningConfig has no Merit section assigned.");
        }

        [Test]
        public void MeritConfig_ContainsExactlyThePrototype1Awards_WithBaselineStatus()
        {
            MeritConfig merit = _tuning.Merit;

            Assert.That(merit.Awards.Select(a => a.Award),
                Is.EquivalentTo(new[] { MeritAwards.BaoSeatGiven, MeritAwards.KhanhEnding1, MeritAwards.KhanhEnding2 }));

            // DL-213: the values are BASELINE FOR TESTING, not final balance; all Prototype 1 awards earn Merit.
            foreach (MeritAwardDefinition definition in merit.Awards)
            {
                Assert.That(definition.Status, Is.EqualTo(ConfigValueStatus.BaselineForTesting), definition.ToString());
                Assert.That(definition.Value, Is.GreaterThan(0), definition.ToString());
            }
        }

        [Test]
        public void Ledger_FromSharedConfig_RecognizesEachAward_AndRejectsDuplicates()
        {
            var ledger = new MeritLedger(_tuning.Merit);
            int expectedTotal = 0;

            foreach (MeritAwardDefinition definition in _tuning.Merit.Awards)
            {
                Assert.That(ledger.Award(definition.Award), Is.EqualTo(MeritAwardResult.Awarded), definition.ToString());
                Assert.That(ledger.Award(definition.Award), Is.EqualTo(MeritAwardResult.AlreadyAwarded), definition.ToString());
                expectedTotal += definition.Value;
            }

            Assert.That(ledger.TotalEarned, Is.EqualTo(expectedTotal));
            Assert.That(ledger.TotalLost, Is.Zero);
            Assert.That(ledger.DailyMerit, Is.EqualTo(expectedTotal));
            Assert.That(ledger.Breakdown.Count, Is.EqualTo(_tuning.Merit.Awards.Count));
        }

        [Test]
        public void Ledger_FromSharedConfig_UsesTheConfiguredValue()
        {
            MeritAwardDefinition khanhEnding1 = _tuning.Merit.Awards.Single(a => a.Award == MeritAwards.KhanhEnding1);
            var ledger = new MeritLedger(_tuning.Merit);

            ledger.Award(MeritAwards.KhanhEnding1);

            Assert.That(ledger.Breakdown.Single(), Is.EqualTo(new MeritEntry(MeritAwards.KhanhEnding1, khanhEnding1.Value)));
        }
    }
}
