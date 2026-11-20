using System.Collections.Generic;
using CongQuaExpress.Core;
using CongQuaExpress.Player;
using NUnit.Framework;

namespace CongQuaExpress.Tests.EditMode
{
    /// <summary>P1-15 stamina rules (GDD §12.1 values passed in here, as in the config).</summary>
    public sealed class StaminaModelTests
    {
        private static StaminaModel Make(float start = 100f, bool pauseInCutscene = false) =>
            new StaminaModel(new StaminaSettings(100f, start, 0.8f, 0.2f, 1f, 30f, 10f, 1f, 0.8f, 0.6f, pauseInCutscene));

        [Test]
        public void Moving_Standing_Sitting_ChangeAtTheirRates()
        {
            StaminaModel m = Make(50f);
            m.Tick(10f, PlayerPose.Moving, GameMode.Gameplay);
            Assert.That(m.Value, Is.EqualTo(42f).Within(1e-4f));
            m.Tick(10f, PlayerPose.Standing, GameMode.Gameplay);
            Assert.That(m.Value, Is.EqualTo(40f).Within(1e-4f));
            m.Tick(10f, PlayerPose.StandingUp, GameMode.Gameplay);
            Assert.That(m.Value, Is.EqualTo(38f).Within(1e-4f));
            m.Tick(10f, PlayerPose.Sitting, GameMode.Gameplay);
            Assert.That(m.Value, Is.EqualTo(48f).Within(1e-4f));
        }

        [Test]
        public void Value_IsClampedTo0And100()
        {
            StaminaModel m = Make(99f);
            m.Tick(10f, PlayerPose.Sitting, GameMode.Gameplay);
            Assert.That(m.Value, Is.EqualTo(100f));
            StaminaModel low = Make(1f);
            low.Tick(100f, PlayerPose.Moving, GameMode.Gameplay);
            Assert.That(low.Value, Is.EqualTo(0f));
        }

        [TestCase(100f, 1f)]
        [TestCase(31f, 1f)]
        [TestCase(30f, 0.8f)]
        [TestCase(11f, 0.8f)]
        [TestCase(10f, 0.6f)]
        [TestCase(0f, 0.6f)]
        public void SpeedBands_FollowTheThresholds(float value, float expected)
        {
            Assert.That(Make(value).SpeedMultiplier, Is.EqualTo(expected));
        }

        [Test]
        public void ZeroStamina_StillAllowsMovement()
        {
            Assert.That(Make(0f).SpeedMultiplier, Is.GreaterThan(0f));
        }

        [TestCase(GameMode.Dialogue)]
        [TestCase(GameMode.FocusView)]
        [TestCase(GameMode.Ending)]
        public void ConfirmedModes_PauseStamina(GameMode mode)
        {
            StaminaModel m = Make(50f);
            m.Tick(10f, PlayerPose.Moving, mode);
            m.Tick(10f, PlayerPose.Sitting, mode);
            Assert.That(m.Value, Is.EqualTo(50f));
        }

        [TestCase(false, 48f)]
        [TestCase(true, 50f)]
        public void Cutscene_FollowsTheTbdSwitch(bool pause, float expected)
        {
            StaminaModel m = Make(50f, pause);
            m.Tick(10f, PlayerPose.Standing, GameMode.Cutscene);
            Assert.That(m.Value, Is.EqualTo(expected).Within(1e-4f));
        }

        [Test]
        public void Changed_IsRaisedOnlyOnARealChange()
        {
            StaminaModel m = Make(100f);
            var values = new List<float>();
            m.Changed += values.Add;
            m.Tick(1f, PlayerPose.Sitting, GameMode.Gameplay);
            Assert.That(values, Is.Empty);
            m.Tick(1f, PlayerPose.Moving, GameMode.Gameplay);
            Assert.That(values.Count, Is.EqualTo(1));
        }
    }
}
