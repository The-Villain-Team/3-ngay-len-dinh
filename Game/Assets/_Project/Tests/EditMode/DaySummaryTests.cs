using System;
using System.Collections.Generic;
using CongQuaExpress.Core;
using CongQuaExpress.Systems;
using NUnit.Framework;

namespace CongQuaExpress.Tests.EditMode
{
    /// <summary>End-of-day Merit summary (user 2026-12-06): totals, the 7 threshold, row labels, and the window flow.</summary>
    public sealed class DaySummaryTests
    {
        private static MeritLedger Ledger(params (MeritAwardId award, int value)[] table)
        {
            var definitions = new List<MeritAwardDefinition>();
            foreach ((MeritAwardId award, int value) in table)
            {
                definitions.Add(new MeritAwardDefinition(award, value));
            }

            return new MeritLedger(definitions);
        }

        [Test]
        public void FromLedger_SumsEarnedLostAndTotal_AndSkipsZeroAwards()
        {
            MeritLedger ledger = Ledger((MeritAwards.BaoSeatGiven, 1), (MeritAwards.QuanSeatGiven, -2), (MeritAwards.GirlWarned, 3), (MeritAwards.WorkerRefused, 0));
            ledger.Award(MeritAwards.BaoSeatGiven);
            ledger.Award(MeritAwards.QuanSeatGiven);
            ledger.Award(MeritAwards.GirlWarned);
            ledger.Award(MeritAwards.WorkerRefused);

            DaySummary summary = DaySummary.FromLedger(1, ledger, 7);

            Assert.That(summary.Rows.Count, Is.EqualTo(3), "a zero-value award changes nothing and is not listed");
            Assert.That(summary.Earned, Is.EqualTo(4));
            Assert.That(summary.Lost, Is.EqualTo(2));
            Assert.That(summary.Total, Is.EqualTo(2));
            Assert.That(summary.Rows[0].Label, Is.EqualTo("Nhường ghế cho Báo"));
        }

        [Test]
        public void Eligible_OnlyAtOrAboveTheThreshold()
        {
            Assert.That(new DaySummary(1, new[] { new DaySummaryRow("a", 6) }, 7).Eligible, Is.False);
            Assert.That(new DaySummary(1, new[] { new DaySummaryRow("a", 7) }, 7).Eligible, Is.True);
            Assert.That(new DaySummary(1, new[] { new DaySummaryRow("a", 9), new DaySummaryRow("b", -3) }, 7).Eligible, Is.False);
        }

        [Test]
        public void Outcome_Day1_QuynhAnhNeedsEnoughMeritAndAllThreePhotos()
        {
            var enough = new[] { new DaySummaryRow("a", 7) };
            var short_ = new[] { new DaySummaryRow("a", 6) };

            Assert.That(new DaySummary(1, enough, 7, 3).Outcome, Is.EqualTo(DayEndOutcome.QuynhAnh));
            Assert.That(new DaySummary(1, enough, 7, 2).Outcome, Is.EqualTo(DayEndOutcome.CrushYes), "two sharp photos are not enough");
            Assert.That(new DaySummary(1, enough, 7).Outcome, Is.EqualTo(DayEndOutcome.CrushYes));
            Assert.That(new DaySummary(1, short_, 7, 3).Outcome, Is.EqualTo(DayEndOutcome.CrushTaken), "photos never make up for Merit");
            Assert.That(new DaySummary(2, enough, 7, 3).Outcome, Is.EqualTo(DayEndOutcome.HighTestScore));
            Assert.That(new DaySummary(2, short_, 7, 3).Outcome, Is.EqualTo(DayEndOutcome.None));
        }

        [Test]
        public void Outcome_Day3_ScholarshipOrLostWallet()
        {
            var enough = new[] { new DaySummaryRow("a", 7) };
            var short_ = new[] { new DaySummaryRow("a", 6) };

            Assert.That(new DaySummary(3, enough, 7).Outcome, Is.EqualTo(DayEndOutcome.Scholarship));
            Assert.That(new DaySummary(3, short_, 7, gamerKidWon: true, anHelped: true).Outcome, Is.EqualTo(DayEndOutcome.WalletLost),
                "helping the kid or Thiên Ân never makes up for Merit");
        }

        [Test]
        public void FromLedger_CarriesPhotosAndPlace()
        {
            DaySummary summary = DaySummary.FromLedger(1, Ledger(), 7, 3, "Bến xe Suối Tiên");

            Assert.That(summary.SharpPhotos, Is.EqualTo(3));
            Assert.That(summary.Place, Is.EqualTo("Bến xe Suối Tiên"));
            Assert.That(new DaySummary(1, null, 7, -2).SharpPhotos, Is.Zero);
            Assert.That(new DaySummary(1, null, 7).Place, Is.Empty);
        }

        [Test]
        public void EmptyDay_IsNotEligibleAndHasNoRows()
        {
            DaySummary summary = DaySummary.FromLedger(2, Ledger(), 7);

            Assert.That(summary.Rows, Is.Empty);
            Assert.That(summary.Total, Is.Zero);
            Assert.That(summary.Eligible, Is.False);
            Assert.That(summary.Day, Is.EqualTo(2));
        }

        [Test]
        public void MeritLabels_FallBackToTheIdForUnknownAwards()
        {
            Assert.That(MeritLabels.For(new MeritAwardId("SOMETHING_NEW")), Is.EqualTo("SOMETHING_NEW"));
        }

        [Test]
        public void MeritLabels_CoverEveryAwardDeclaredInMeritAwards()
        {
            foreach (System.Reflection.FieldInfo field in typeof(MeritAwards).GetFields())
            {
                if (field.FieldType != typeof(MeritAwardId))
                {
                    continue;
                }

                var award = (MeritAwardId)field.GetValue(null);
                Assert.That(MeritLabels.For(award), Is.Not.EqualTo(award.Value), $"no player-facing label for {award}");
            }
        }

        [Test]
        public void Threshold_DefaultsTo7_AndIsNeverNegative()
        {
            var config = UnityEngine.ScriptableObject.CreateInstance<MeritConfig>();
            try
            {
                Assert.That(config.RewardThreshold, Is.EqualTo(7), "DL-116");
                Assert.That(config.RewardThresholdFor(1), Is.EqualTo(5), "user 2026-12-13: day 1 = 5");
                Assert.That(config.RewardThresholdFor(2), Is.EqualTo(7));
                Assert.That(config.RewardThresholdFor(3), Is.EqualTo(7));
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(config);
            }

            Assert.That(new DaySummary(1, null, -5).Threshold, Is.Zero);
        }

        [Test]
        public void Flow_HoldsCutsceneModeWhileOpen_AndReleasesOnClose()
        {
            var gameState = new GameState(new InputLock());
            var view = new FakeView();
            using (var flow = new DaySummaryFlow(gameState, view))
            {
                int closed = 0;
                flow.Closed += () => closed++;
                var summary = new DaySummary(1, Array.Empty<DaySummaryRow>(), 7);

                Assert.That(flow.Show(summary), Is.True);
                Assert.That(flow.IsShowing, Is.True);
                Assert.That(gameState.CurrentMode, Is.EqualTo(GameMode.Cutscene), "events wait while the summary is open");
                Assert.That(flow.Show(summary), Is.False, "already open");

                view.Close();

                Assert.That(flow.IsShowing, Is.False);
                Assert.That(gameState.CurrentMode, Is.EqualTo(GameMode.Gameplay));
                Assert.That(closed, Is.EqualTo(1));
                Assert.That(flow.Close(), Is.False, "nothing left to close");
            }
        }

        [Test]
        public void Flow_CloseFromCode_HidesTheViewAndReleasesTheMode()
        {
            var gameState = new GameState(new InputLock());
            var view = new FakeView();
            using (var flow = new DaySummaryFlow(gameState, view))
            {
                flow.Show(new DaySummary(1, null, 7));

                Assert.That(flow.Close(), Is.True);
                Assert.That(view.Hidden, Is.True);
                Assert.That(gameState.CurrentMode, Is.EqualTo(GameMode.Gameplay));
            }
        }

        private sealed class FakeView : IDaySummaryView
        {
            private Action _closed;

            public bool Hidden { get; private set; }

            public void Show(DaySummary summary, Action closed)
            {
                _closed = closed;
                Hidden = false;
            }

            public void Hide() => Hidden = true;

            public void Close() => _closed?.Invoke();
        }
    }
}
