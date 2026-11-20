using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using CongQuaExpress.Core;
using CongQuaExpress.Systems;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace CongQuaExpress.Tests.EditMode
{
    /// <summary>
    /// P1-27 Merit Ledger. The award table here is test data with deliberately different values: the real values live
    /// only in the shared configuration (P1-04, DL-213) and are not duplicated in tests.
    /// </summary>
    public sealed class MeritLedgerTests
    {
        private static readonly MeritAwardId Earn2 = new MeritAwardId("TEST_EARN_2");
        private static readonly MeritAwardId Earn5 = new MeritAwardId("TEST_EARN_5");
        private static readonly MeritAwardId Lose3 = new MeritAwardId("TEST_LOSE_3");
        private static readonly MeritAwardId Zero = new MeritAwardId("TEST_ZERO");

        private MeritLedger _ledger;
        private List<int> _changes;

        [SetUp]
        public void SetUp()
        {
            _ledger = new MeritLedger(new[]
            {
                new MeritAwardDefinition(Earn2, 2),
                new MeritAwardDefinition(Earn5, 5),
                new MeritAwardDefinition(Lose3, -3),
                new MeritAwardDefinition(Zero, 0),
            });
            _changes = new List<int>();
            _ledger.DailyMeritChanged += _changes.Add;
        }

        [Test]
        public void NewLedger_IsEmpty()
        {
            Assert.That(_ledger.TotalEarned, Is.Zero);
            Assert.That(_ledger.TotalLost, Is.Zero);
            Assert.That(_ledger.DailyMerit, Is.Zero);
            Assert.That(_ledger.Breakdown, Is.Empty);
            Assert.That(_ledger.HasAwarded(Earn2), Is.False);
        }

        [Test]
        public void Award_RecordsTheConfiguredValue()
        {
            Assert.That(_ledger.Award(Earn5), Is.EqualTo(MeritAwardResult.Awarded));

            Assert.That(_ledger.HasAwarded(Earn5), Is.True);
            Assert.That(_ledger.TotalEarned, Is.EqualTo(5));
            Assert.That(_ledger.DailyMerit, Is.EqualTo(5));
            Assert.That(_ledger.Breakdown, Is.EqualTo(new[] { new MeritEntry(Earn5, 5) }));
            Assert.That(_changes, Is.EqualTo(new[] { 5 }));
        }

        [Test]
        public void SameAwardId_IsRecordedOnlyOnce()
        {
            _ledger.Award(Earn2);

            // Replaying a dialogue or scene calls Award again with the same ID.
            Assert.That(_ledger.Award(Earn2), Is.EqualTo(MeritAwardResult.AlreadyAwarded));
            Assert.That(_ledger.Award(Earn2), Is.EqualTo(MeritAwardResult.AlreadyAwarded));

            Assert.That(_ledger.TotalEarned, Is.EqualTo(2));
            Assert.That(_ledger.Breakdown.Count, Is.EqualTo(1));
            Assert.That(_changes, Is.EqualTo(new[] { 2 }));
        }

        [Test]
        public void EarnedLostAndDailyMerit_FollowTheFormula()
        {
            _ledger.Award(Earn2);
            _ledger.Award(Lose3);
            _ledger.Award(Earn5);

            Assert.That(_ledger.TotalEarned, Is.EqualTo(7));
            Assert.That(_ledger.TotalLost, Is.EqualTo(3));
            Assert.That(_ledger.DailyMerit, Is.EqualTo(4));
            Assert.That(_ledger.Breakdown, Is.EqualTo(new[]
            {
                new MeritEntry(Earn2, 2),
                new MeritEntry(Lose3, -3),
                new MeritEntry(Earn5, 5),
            }));
            Assert.That(_changes, Is.EqualTo(new[] { 2, -1, 4 }));
        }

        [Test]
        public void ZeroValueAward_IsRecorded_WithoutChangingMerit()
        {
            Assert.That(_ledger.Award(Zero), Is.EqualTo(MeritAwardResult.Awarded));

            Assert.That(_ledger.HasAwarded(Zero), Is.True);
            Assert.That(_ledger.DailyMerit, Is.Zero);
            Assert.That(_ledger.Breakdown, Is.EqualTo(new[] { new MeritEntry(Zero, 0) }));
            Assert.That(_changes, Is.Empty);
        }

        [Test]
        public void UnknownAward_IsRejected_AndLogged()
        {
            // An Investigate spot has no award ID, so it cannot add Merit (P1-27, DL-115).
            var spot = new MeritAwardId("D1_SPOT_BAO_WATCH");

            LogAssert.Expect(LogType.Error, new Regex(@"\[MeritLedger\] Unknown Merit award ID 'D1_SPOT_BAO_WATCH'"));
            Assert.That(_ledger.Award(spot), Is.EqualTo(MeritAwardResult.UnknownAward));

            Assert.That(_ledger.HasAwarded(spot), Is.False);
            Assert.That(_ledger.DailyMerit, Is.Zero);
            Assert.That(_ledger.Breakdown, Is.Empty);
        }

        [Test]
        public void InvalidAwardTable_IsRejected()
        {
            Assert.Throws<ArgumentNullException>(() => new MeritLedger((IEnumerable<MeritAwardDefinition>)null));
            Assert.Throws<ArgumentNullException>(() => new MeritLedger((MeritConfig)null));
            Assert.Throws<ArgumentException>(() => new MeritLedger(new[]
            {
                new MeritAwardDefinition(Earn2, 1),
                new MeritAwardDefinition(Earn2, 2),
            }));
            Assert.Throws<ArgumentException>(() => new MeritLedger(new[] { new MeritAwardDefinition(default, 1) }));
        }

        [Test]
        public void ThrowingSubscriber_IsLogged_AndTheAwardIsKept()
        {
            _ledger.DailyMeritChanged += _ => throw new InvalidOperationException("merit subscriber failure");

            LogAssert.Expect(LogType.Exception, new Regex("merit subscriber failure"));
            Assert.That(_ledger.Award(Earn2), Is.EqualTo(MeritAwardResult.Awarded));

            Assert.That(_ledger.DailyMerit, Is.EqualTo(2));
            Assert.That(_changes, Is.EqualTo(new[] { 2 }));
        }

        [Test]
        public void Prototype1AwardIds_AreValidAndDistinct()
        {
            var ids = new HashSet<MeritAwardId> { MeritAwards.BaoSeatGiven, MeritAwards.KhanhEnding1, MeritAwards.KhanhEnding2 };

            Assert.That(ids.Count, Is.EqualTo(3));
            foreach (MeritAwardId id in ids)
            {
                Assert.That(id.IsValid, Is.True);
            }
        }

        [Test]
        public void DescribeLedger_ShowsTotalsAndEntries()
        {
            _ledger.Award(Earn5);
            _ledger.Award(Lose3);

            string description = _ledger.DescribeLedger();

            Assert.That(description, Does.Contain("Earned 5, Lost 3, Daily Merit 2"));
            Assert.That(description, Does.Contain("TEST_EARN_5: +5"));
            Assert.That(description, Does.Contain("TEST_LOSE_3: -3"));
        }
    }
}
