using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using CongQuaExpress.Core;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace CongQuaExpress.Tests.EditMode
{
    /// <summary>P1-07 GameState: handle-stack modes, ModeChanged payloads, mode locks and restoration of the previous mode.</summary>
    public sealed class GameStateTests
    {
        private InputLock _inputLock;
        private GameState _state;
        private List<ModeChangedArgs> _changes;
        private object _dialogueRunner;
        private object _investigate;
        private object _endingDirector;

        [SetUp]
        public void SetUp()
        {
            _inputLock = new InputLock();
            _state = new GameState(_inputLock);
            _changes = new List<ModeChangedArgs>();
            _state.ModeChanged += _changes.Add;
            _dialogueRunner = new object();
            _investigate = new object();
            _endingDirector = new object();
        }

        [Test]
        public void InitialState_IsGameplay_AndUnlocked()
        {
            Assert.That(_state.CurrentMode, Is.EqualTo(GameMode.Gameplay));
            Assert.That(_state.ActiveModeCount, Is.Zero);
            Assert.That(_state.InputLock, Is.SameAs(_inputLock));
            Assert.That(_inputLock.IsLocked, Is.False);
            Assert.That(_changes, Is.Empty);
        }

        [Test]
        public void Constructor_WithoutInputLock_Throws()
        {
            Assert.Throws<ArgumentNullException>(() => new GameState(null));
        }

        [Test]
        public void EnterDialogue_ChangesMode_RaisesPayload_AndLocksForDialogue()
        {
            GameModeHandle handle = _state.EnterMode(GameMode.Dialogue, _dialogueRunner);

            Assert.That(handle.IsActive, Is.True);
            Assert.That(handle.Mode, Is.EqualTo(GameMode.Dialogue));
            Assert.That(_state.CurrentMode, Is.EqualTo(GameMode.Dialogue));
            Assert.That(_changes, Is.EqualTo(new[] { new ModeChangedArgs(GameMode.Gameplay, GameMode.Dialogue) }));
            Assert.That(_inputLock.IsLockedBy(InputLockReason.Dialogue), Is.True);
            Assert.That(_inputLock.ActiveLockCount, Is.EqualTo(1));
        }

        [TestCase(GameMode.Dialogue, InputLockReason.Dialogue)]
        [TestCase(GameMode.FocusView, InputLockReason.FocusView)]
        [TestCase(GameMode.Cutscene, InputLockReason.Transition)]
        [TestCase(GameMode.Ending, InputLockReason.Ending)]
        public void EachRequestableMode_LocksWithItsReason_UntilExited(GameMode mode, InputLockReason reason)
        {
            Assert.That(GameState.GetLockReason(mode), Is.EqualTo(reason));

            GameModeHandle handle = _state.EnterMode(mode, _dialogueRunner);
            Assert.That(_inputLock.IsLockedBy(reason), Is.True);

            handle.Dispose();
            Assert.That(_inputLock.IsLocked, Is.False);
        }

        [Test]
        public void EnterGameplay_IsRejected()
        {
            Assert.Throws<ArgumentException>(() => _state.EnterMode(GameMode.Gameplay, _dialogueRunner));
            Assert.Throws<ArgumentOutOfRangeException>(() => GameState.GetLockReason(GameMode.Gameplay));
            Assert.That(_state.ActiveModeCount, Is.Zero);
            Assert.That(_changes, Is.Empty);
        }

        [Test]
        public void EnterUndefinedMode_Throws_AndChangesNothing()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => _state.EnterMode((GameMode)999, _dialogueRunner));
            Assert.That(_state.ActiveModeCount, Is.Zero);
            Assert.That(_inputLock.IsLocked, Is.False);
        }

        [Test]
        public void EnterMode_WithoutOwner_Throws_AndChangesNothing()
        {
            Assert.Throws<ArgumentNullException>(() => _state.EnterMode(GameMode.Dialogue, null));
            Assert.That(_state.CurrentMode, Is.EqualTo(GameMode.Gameplay));
            Assert.That(_inputLock.IsLocked, Is.False);
            Assert.That(_changes, Is.Empty);
        }

        [Test]
        public void ClosingTheInterface_RestoresGameplay_AndUnlocks()
        {
            GameModeHandle dialogue = _state.EnterMode(GameMode.Dialogue, _dialogueRunner);

            Assert.That(_state.ExitMode(dialogue), Is.True);

            Assert.That(dialogue.IsActive, Is.False);
            Assert.That(_state.CurrentMode, Is.EqualTo(GameMode.Gameplay));
            Assert.That(_inputLock.IsLocked, Is.False);
            Assert.That(_changes[1], Is.EqualTo(new ModeChangedArgs(GameMode.Dialogue, GameMode.Gameplay)));
        }

        [Test]
        public void ClosingANestedInterface_RestoresThePreviousMode_NotGameplay()
        {
            GameModeHandle dialogue = _state.EnterMode(GameMode.Dialogue, _dialogueRunner);
            GameModeHandle focus = _state.EnterMode(GameMode.FocusView, _investigate);

            focus.Dispose();

            Assert.That(_state.CurrentMode, Is.EqualTo(GameMode.Dialogue));
            Assert.That(_inputLock.IsLockedBy(InputLockReason.Dialogue), Is.True);
            Assert.That(_inputLock.IsLockedBy(InputLockReason.FocusView), Is.False);
            Assert.That(_changes, Is.EqualTo(new[]
            {
                new ModeChangedArgs(GameMode.Gameplay, GameMode.Dialogue),
                new ModeChangedArgs(GameMode.Dialogue, GameMode.FocusView),
                new ModeChangedArgs(GameMode.FocusView, GameMode.Dialogue),
            }));

            dialogue.Dispose();
            Assert.That(_state.CurrentMode, Is.EqualTo(GameMode.Gameplay));
            Assert.That(_inputLock.IsLocked, Is.False);
        }

        [Test]
        public void ExitingALowerRequest_OutOfOrder_KeepsTheCurrentMode_AndRaisesNothing()
        {
            GameModeHandle dialogue = _state.EnterMode(GameMode.Dialogue, _dialogueRunner);
            GameModeHandle ending = _state.EnterMode(GameMode.Ending, _endingDirector);
            _changes.Clear();

            Assert.That(_state.ExitMode(dialogue), Is.True);

            Assert.That(_state.CurrentMode, Is.EqualTo(GameMode.Ending));
            Assert.That(_changes, Is.Empty);
            Assert.That(_inputLock.IsLockedBy(InputLockReason.Dialogue), Is.False);
            Assert.That(_inputLock.IsLockedBy(InputLockReason.Ending), Is.True);

            ending.Dispose();
            Assert.That(_state.CurrentMode, Is.EqualTo(GameMode.Gameplay));
            Assert.That(_changes, Is.EqualTo(new[] { new ModeChangedArgs(GameMode.Ending, GameMode.Gameplay) }));
            Assert.That(_inputLock.IsLocked, Is.False);
        }

        [Test]
        public void SameModeTwice_RaisesOneChange_AndStaysUntilBothExit()
        {
            GameModeHandle first = _state.EnterMode(GameMode.Cutscene, _dialogueRunner);
            GameModeHandle second = _state.EnterMode(GameMode.Cutscene, _endingDirector);

            Assert.That(_changes.Count, Is.EqualTo(1));

            first.Dispose();
            Assert.That(_state.CurrentMode, Is.EqualTo(GameMode.Cutscene));
            Assert.That(_inputLock.IsLockedBy(InputLockReason.Transition), Is.True);

            second.Dispose();
            Assert.That(_state.CurrentMode, Is.EqualTo(GameMode.Gameplay));
            Assert.That(_changes.Count, Is.EqualTo(2));
        }

        [Test]
        public void RepeatedExit_ReturnsFalse_AndRaisesNoSecondEvent()
        {
            GameModeHandle dialogue = _state.EnterMode(GameMode.Dialogue, _dialogueRunner);
            GameModeHandle focus = _state.EnterMode(GameMode.FocusView, _investigate);

            Assert.That(_state.ExitMode(focus), Is.True);
            int eventsAfterFirstExit = _changes.Count;

            Assert.That(_state.ExitMode(focus), Is.False);
            focus.Dispose();

            Assert.That(_changes.Count, Is.EqualTo(eventsAfterFirstExit));
            Assert.That(dialogue.IsActive, Is.True);
            Assert.That(_state.CurrentMode, Is.EqualTo(GameMode.Dialogue));
        }

        [Test]
        public void ExitingNullOrForeignHandle_ReturnsFalse_AndChangesNothing()
        {
            var otherState = new GameState(new InputLock());
            GameModeHandle foreign = otherState.EnterMode(GameMode.Dialogue, _dialogueRunner);
            GameModeHandle own = _state.EnterMode(GameMode.FocusView, _investigate);
            _changes.Clear();

            Assert.That(_state.ExitMode(null), Is.False);
            Assert.That(_state.ExitMode(foreign), Is.False);

            Assert.That(foreign.IsActive, Is.True);
            Assert.That(own.IsActive, Is.True);
            Assert.That(_state.CurrentMode, Is.EqualTo(GameMode.FocusView));
            Assert.That(_changes, Is.Empty);
        }

        [Test]
        public void IndependentStandingUpLock_SurvivesClosingDialogue()
        {
            InputLockHandle standing = _inputLock.Acquire(InputLockReason.StandingUp, _investigate);
            GameModeHandle dialogue = _state.EnterMode(GameMode.Dialogue, _dialogueRunner);

            dialogue.Dispose();

            Assert.That(_state.CurrentMode, Is.EqualTo(GameMode.Gameplay));
            Assert.That(_inputLock.IsLocked, Is.True);
            Assert.That(_inputLock.IsLockedBy(InputLockReason.StandingUp), Is.True);

            standing.Dispose();
            Assert.That(_inputLock.IsLocked, Is.False);
        }

        [Test]
        public void ModeLock_CannotBeReleasedThroughTheInputLockOwnerCleanup()
        {
            GameModeHandle dialogue = _state.EnterMode(GameMode.Dialogue, _dialogueRunner);

            Assert.That(_inputLock.ReleaseAllOwnedBy(_dialogueRunner), Is.Zero);

            Assert.That(_inputLock.IsLockedBy(InputLockReason.Dialogue), Is.True);
            Assert.That(dialogue.IsActive, Is.True);
        }

        [Test]
        public void ExitAllOwnedBy_ExitsOnlyThatOwner_WithOneEvent()
        {
            _state.EnterMode(GameMode.Dialogue, _dialogueRunner);
            _state.EnterMode(GameMode.FocusView, _investigate);
            _state.EnterMode(GameMode.Cutscene, _investigate);
            _changes.Clear();

            Assert.That(_state.ExitAllOwnedBy(_investigate), Is.EqualTo(2));

            Assert.That(_state.CurrentMode, Is.EqualTo(GameMode.Dialogue));
            Assert.That(_changes, Is.EqualTo(new[] { new ModeChangedArgs(GameMode.Cutscene, GameMode.Dialogue) }));
            Assert.That(_inputLock.ActiveLockCount, Is.EqualTo(1));
            Assert.That(_state.ExitAllOwnedBy(_investigate), Is.Zero);
            Assert.That(_state.ExitAllOwnedBy(null), Is.Zero);
        }

        [Test]
        public void DestroyedUnityOwner_IsExitedBySafetyNet_WithWarning_AndRestoresPreviousMode()
        {
            GameModeHandle dialogue = _state.EnterMode(GameMode.Dialogue, _dialogueRunner);
            var ownerObject = new GameObject("GameStateTests_Owner");
            GameModeHandle leaked = _state.EnterMode(GameMode.FocusView, ownerObject);
            _changes.Clear();

            UnityEngine.Object.DestroyImmediate(ownerObject);

            LogAssert.Expect(LogType.Warning, new Regex(@"\[GameState\] Exited leaked mode: Mode #\d+ FocusView"));
            Assert.That(_state.ExitModesOfDestroyedOwners(), Is.EqualTo(1));

            Assert.That(leaked.IsActive, Is.False);
            Assert.That(dialogue.IsActive, Is.True);
            Assert.That(_state.CurrentMode, Is.EqualTo(GameMode.Dialogue));
            Assert.That(_inputLock.IsLockedBy(InputLockReason.FocusView), Is.False);
            Assert.That(_changes, Is.EqualTo(new[] { new ModeChangedArgs(GameMode.FocusView, GameMode.Dialogue) }));
        }

        [Test]
        public void ThrowingSubscriber_IsLogged_OtherSubscribersStillRun_AndStateIsConsistent()
        {
            var lateSubscriber = new List<ModeChangedArgs>();
            _state.ModeChanged += _ => throw new InvalidOperationException("subscriber failure");
            _state.ModeChanged += lateSubscriber.Add;

            LogAssert.Expect(LogType.Exception, new Regex("subscriber failure"));
            GameModeHandle dialogue = _state.EnterMode(GameMode.Dialogue, _dialogueRunner);

            Assert.That(dialogue.IsActive, Is.True);
            Assert.That(_state.CurrentMode, Is.EqualTo(GameMode.Dialogue));
            Assert.That(_inputLock.IsLockedBy(InputLockReason.Dialogue), Is.True);
            Assert.That(lateSubscriber, Is.EqualTo(new[] { new ModeChangedArgs(GameMode.Gameplay, GameMode.Dialogue) }));
        }

        [Test]
        public void SubscribersSeeTheUpdatedModeAndLock()
        {
            GameMode seenMode = GameMode.Gameplay;
            bool seenLocked = false;
            _state.ModeChanged += _ =>
            {
                seenMode = _state.CurrentMode;
                seenLocked = _inputLock.IsLocked;
            };

            GameModeHandle ending = _state.EnterMode(GameMode.Ending, _endingDirector);
            Assert.That(seenMode, Is.EqualTo(GameMode.Ending));
            Assert.That(seenLocked, Is.True);

            ending.Dispose();
            Assert.That(seenMode, Is.EqualTo(GameMode.Gameplay));
            Assert.That(seenLocked, Is.False);
        }
    }
}
