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
                Is.EquivalentTo(new[]
                {
                    MeritAwards.BaoSeatGiven, MeritAwards.KhanhEnding1, MeritAwards.KhanhEnding2, MeritAwards.QuanSeatGiven, MeritAwards.GirlWarned,
                    MeritAwards.WorkerSeatGiven, MeritAwards.WorkerRefused, // DL-501
                    MeritAwards.DungConvinced, // DL-512
                    MeritAwards.ThievesAccused, MeritAwards.AnHelped, // DL-513
                    MeritAwards.HanhSeatGiven, MeritAwards.HanhRefused, MeritAwards.NguyenSeatGiven, // DL-517
                    MeritAwards.LanSeatGiven, MeritAwards.LanRefused, MeritAwards.KhangExposed,
                    MeritAwards.WalletTheftReported, MeritAwards.HuyTattooPrejudice, MeritAwards.XuanSeatGiven, MeritAwards.XuanIgnored, // DL-528
                    MeritAwards.PhotoSharp, // user 2026-12-12
                    MeritAwards.NguyenExposed, MeritAwards.KhangBackedOff, // DAY2_PLAN (user 2026-12-13)
                    MeritAwards.HanhCleaned, // DAY2_PLAN §3.2
                    MeritAwards.ThuShipperHelped,
                    MeritAwards.CatReturned, // user 2026-12-14
                }));

            // DL-213: the values are BASELINE FOR TESTING, not final balance. GDD §11.2: giving Quân the seat loses 2, warning the girl earns 3.
            foreach (MeritAwardDefinition definition in merit.Awards)
            {
                Assert.That(definition.Status, Is.EqualTo(ConfigValueStatus.BaselineForTesting), definition.ToString());
                if (definition.Award == MeritAwards.QuanSeatGiven || definition.Award == MeritAwards.WorkerRefused
                    || definition.Award == MeritAwards.HanhRefused || definition.Award == MeritAwards.LanRefused
                    || definition.Award == MeritAwards.NguyenSeatGiven // DAY2_PLAN §3.3: helping the fake collector costs Merit
                    || definition.Award == MeritAwards.HuyTattooPrejudice || definition.Award == MeritAwards.XuanIgnored)
                {
                    Assert.That(definition.Value, Is.LessThan(0), definition.ToString());
                }
                else
                {
                    Assert.That(definition.Value, Is.GreaterThan(0), definition.ToString());
                }
            }

            Assert.That(merit.Awards.Single(a => a.Award == MeritAwards.GirlWarned).Value, Is.EqualTo(3));
            Assert.That(merit.Awards.Single(a => a.Award == MeritAwards.WorkerSeatGiven).Value, Is.EqualTo(2));
            Assert.That(merit.Awards.Single(a => a.Award == MeritAwards.WorkerRefused).Value, Is.EqualTo(-1));
            Assert.That(merit.Awards.Single(a => a.Award == MeritAwards.QuanSeatGiven).Value, Is.EqualTo(-2));
            Assert.That(merit.Awards.Single(a => a.Award == MeritAwards.ThuShipperHelped).Value, Is.EqualTo(1));
        }

        [Test]
        public void Ledger_FromSharedConfig_RecognizesEachAward_AndRejectsDuplicates()
        {
            var ledger = new MeritLedger(_tuning.Merit);
            int earned = 0;
            int lost = 0;

            foreach (MeritAwardDefinition definition in _tuning.Merit.Awards)
            {
                Assert.That(ledger.Award(definition.Award), Is.EqualTo(MeritAwardResult.Awarded), definition.ToString());
                Assert.That(ledger.Award(definition.Award), Is.EqualTo(MeritAwardResult.AlreadyAwarded), definition.ToString());
                if (definition.Value >= 0)
                {
                    earned += definition.Value;
                }
                else
                {
                    lost -= definition.Value; // Quân's −2 (GDD §11.2, DL-489)
                }
            }

            Assert.That(ledger.TotalEarned, Is.EqualTo(earned));
            Assert.That(ledger.TotalLost, Is.EqualTo(lost));
            Assert.That(ledger.DailyMerit, Is.EqualTo(earned - lost));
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
