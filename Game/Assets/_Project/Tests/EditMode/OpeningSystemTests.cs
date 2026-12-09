using System;
using System.Collections.Generic;
using System.Linq;
using CongQuaExpress.Core;
using CongQuaExpress.Systems;
using CongQuaExpress.UI;
using NUnit.Framework;

namespace CongQuaExpress.Tests.EditMode
{
    /// <summary>
    /// DL-530 opening "Hệ thống Tích Đức" scene: plays only on a fresh day 1, holds the Cutscene mode (so Báo's event waits), ends once
    /// on finish or skip, and its script follows the approved draft.
    /// </summary>
    public sealed class OpeningSystemTests
    {
        private GameState _gameState;
        private FakeView _view;
        private OpeningSystemFlow _flow;

        [SetUp]
        public void SetUp()
        {
            _gameState = new GameState(new InputLock());
            _view = new FakeView();
            _flow = new OpeningSystemFlow(_gameState, _view);
        }

        [TearDown]
        public void TearDown()
        {
            _flow.Dispose();
        }

        [Test]
        public void ShouldPlay_OnlyOnAFreshDayOne()
        {
            Assert.That(OpeningSystemFlow.ShouldPlay(1, false), Is.True);
            Assert.That(OpeningSystemFlow.ShouldPlay(1, true), Is.False, "a day change reloads the scene with a carried day");
            Assert.That(OpeningSystemFlow.ShouldPlay(2, false), Is.False);
            Assert.That(OpeningSystemFlow.ShouldPlay(3, true), Is.False);
        }

        [Test]
        public void Start_HoldsCutsceneUntilTheViewFinishes()
        {
            int finished = 0;
            _flow.Finished += () => finished++;

            Assert.That(_flow.Start(), Is.True);
            Assert.That(_flow.Start(), Is.False, "already playing");
            Assert.That(_gameState.CurrentMode, Is.EqualTo(GameMode.Cutscene));
            Assert.That(_view.Steps, Is.Not.Empty);

            _view.Finish(false);
            Assert.That(_gameState.CurrentMode, Is.EqualTo(GameMode.Gameplay));
            Assert.That(_flow.IsPlaying, Is.False);
            Assert.That(_flow.HasPlayed, Is.True);
            Assert.That(_flow.WasSkipped, Is.False);
            Assert.That(finished, Is.EqualTo(1));

            _view.Finish(false);
            Assert.That(finished, Is.EqualTo(1), "a second callback is ignored");
        }

        [Test]
        public void Skip_EndsAtOnceAndStopsTheView()
        {
            _flow.Start();
            Assert.That(_flow.Skip(), Is.True);
            Assert.That(_view.Stopped, Is.True);
            Assert.That(_flow.WasSkipped, Is.True);
            Assert.That(_gameState.CurrentMode, Is.EqualTo(GameMode.Gameplay));
            Assert.That(_flow.Skip(), Is.False);
        }

        [Test]
        public void Dispose_WhilePlaying_ReleasesTheMode()
        {
            _flow.Start();
            _flow.Dispose();
            Assert.That(_view.Stopped, Is.True);
            Assert.That(_gameState.ActiveModeCount, Is.EqualTo(0));
            Assert.That(_gameState.CurrentMode, Is.EqualTo(GameMode.Gameplay));
        }

        [Test]
        public void AStationEventNeedingGameplay_WaitsUntilTheSceneEnds()
        {
            var director = new EventDirector(new ConditionEvaluator(new StoryState()));
            bool started = false;
            director.Register(new EventDefinition("TEST_BAO", () => started = true, 1,
                canStart: () => _gameState.CurrentMode == GameMode.Gameplay));

            _flow.Start();
            director.NotifyStationArrived(1); // the opening departure stub fires during the scene
            director.Tick();
            Assert.That(started, Is.False);

            _view.Finish(true);
            director.Tick();
            Assert.That(started, Is.True);
            director.Dispose();
        }

        [Test]
        public void DefaultScript_FollowsTheApprovedDraft()
        {
            IReadOnlyList<OpeningSystemStep> steps = OpeningSystemFlow.DefaultScript();
            Assert.That(steps[0].Kind, Is.EqualTo(OpeningSystemStepKind.Chime), "starts with the system chimes");
            Assert.That(steps.Count(s => s.Kind == OpeningSystemStepKind.Activation), Is.EqualTo(1));
            Assert.That(steps.Last().Kind, Is.EqualTo(OpeningSystemStepKind.Thought));
            string all = string.Join("\n", steps.Select(s => s.Text + "\n" + s.After));
            StringAssert.Contains("Tiếng gì vậy?", all);
            StringAssert.Contains("Phát hiện Ký chủ phù hợp.", all);
            StringAssert.Contains("Chào mừng Ký chủ!", all);
            StringAssert.Contains("tích Công đức", all);
            StringAssert.Contains("Phần thưởng", all);
            StringAssert.Contains("Hình phạt", all);
            StringAssert.Contains("Mình bị ảo giác à?", all);
            foreach (OpeningSystemStep step in steps)
            {
                bool needsText = step.Kind == OpeningSystemStepKind.Thought || step.Kind == OpeningSystemStepKind.Window
                    || step.Kind == OpeningSystemStepKind.Activation;
                Assert.That(string.IsNullOrWhiteSpace(step.Text), Is.EqualTo(!needsText), $"step {step.Kind}");
            }

            int close = steps.ToList().FindIndex(s => s.Kind == OpeningSystemStepKind.CloseWindow);
            int lastWindow = steps.ToList().FindLastIndex(s => s.Kind == OpeningSystemStepKind.Window);
            Assert.That(close, Is.GreaterThan(lastWindow), "the window closes after its last page");
        }

        [Test]
        public void Sounds_AreShortAndInRange()
        {
            foreach (SystemSound sound in Enum.GetValues(typeof(SystemSound)))
            {
                float[] samples = SystemSounds.Samples(sound);
                Assert.That(samples.Length, Is.GreaterThan(0).And.LessThan(SystemSounds.SampleRate), sound.ToString());
                Assert.That(samples.All(v => v >= -1f && v <= 1f && !float.IsNaN(v)), Is.True, sound.ToString());
                Assert.That(samples.Max(Math.Abs), Is.GreaterThan(0.05f), $"{sound} is audible");
            }
        }

        private sealed class FakeView : IOpeningSystemView
        {
            private Action<bool> _finished;

            public IReadOnlyList<OpeningSystemStep> Steps { get; private set; } = Array.Empty<OpeningSystemStep>();

            public bool Stopped { get; private set; }

            public void Play(IReadOnlyList<OpeningSystemStep> steps, Action<bool> finished)
            {
                Steps = steps;
                _finished = finished;
            }

            public void Stop() => Stopped = true;

            public void Finish(bool skipped) => _finished?.Invoke(skipped);
        }
    }
}
