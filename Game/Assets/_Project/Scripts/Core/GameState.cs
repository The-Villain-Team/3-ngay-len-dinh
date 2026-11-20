using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace CongQuaExpress.Core
{
    /// <summary>
    /// Handle-stack game mode owner (P1-07). Plain C# class; see <see cref="IGameState"/> for the rules.
    /// Contains no story content and decides no Story Flag conditions (P1-07 source). Main thread only.
    /// </summary>
    public sealed class GameState : IGameState
    {
        private readonly IInputLock _inputLock;

        // Bottom to top. The top entry is the current mode.
        private readonly List<GameModeHandle> _stack = new List<GameModeHandle>();
        private int _nextId = 1;

        public GameState(IInputLock inputLock)
        {
            _inputLock = inputLock ?? throw new ArgumentNullException(nameof(inputLock));
        }

        public event Action<ModeChangedArgs> ModeChanged;

        public GameMode CurrentMode => _stack.Count == 0 ? GameMode.Gameplay : _stack[_stack.Count - 1].Mode;

        public int ActiveModeCount => _stack.Count;

        public IInputLock InputLock => _inputLock;

        /// <summary>
        /// The input lock reason held while a mode is active (PROPOSED mapping, see SHARED_INTERFACES §2).
        /// </summary>
        /// <exception cref="ArgumentOutOfRangeException">For <see cref="GameMode.Gameplay"/> or an undefined value.</exception>
        public static InputLockReason GetLockReason(GameMode mode)
        {
            switch (mode)
            {
                case GameMode.Dialogue:
                    return InputLockReason.Dialogue;
                case GameMode.FocusView:
                    return InputLockReason.FocusView;
                case GameMode.Cutscene:
                    return InputLockReason.Transition;
                case GameMode.Ending:
                    return InputLockReason.Ending;
                default:
                    throw new ArgumentOutOfRangeException(nameof(mode), mode, "Only requestable modes have a lock reason.");
            }
        }

        public GameModeHandle EnterMode(GameMode mode, object owner)
        {
            if (mode == GameMode.Gameplay)
            {
                throw new ArgumentException("Gameplay is the base mode. Exit the other modes instead of entering Gameplay.", nameof(mode));
            }

            if (!Enum.IsDefined(typeof(GameMode), mode))
            {
                throw new ArgumentOutOfRangeException(nameof(mode), mode, "Unknown game mode.");
            }

            Core.InputLock.ValidateOwner(owner);

            GameMode previous = CurrentMode;
            var handle = new GameModeHandle(this, _nextId++, mode, owner);

            // The lock is owned by the mode request, so only exiting the mode releases it.
            handle.InputLockHandle = _inputLock.Acquire(GetLockReason(mode), handle);
            _stack.Add(handle);

            RaiseIfChanged(previous);
            return handle;
        }

        public bool ExitMode(GameModeHandle handle)
        {
            if (!IsOwnActive(handle))
            {
                return false;
            }

            GameMode previous = CurrentMode;
            Remove(handle);
            RaiseIfChanged(previous);
            return true;
        }

        public int ExitAllOwnedBy(object owner)
        {
            if (owner == null)
            {
                return 0;
            }

            return RemoveWhere(handle => ReferenceEquals(handle.Owner, owner), logAsLeak: false);
        }

        /// <summary>
        /// Safety net for leaked modes: exits requests whose owner is a destroyed Unity object and logs a warning for each.
        /// A warning here means the owner broke the lifecycle rule (exit in OnDisable/OnDestroy). Called by
        /// <see cref="GameStateHost"/>; not part of <see cref="IGameState"/>.
        /// </summary>
        /// <returns>The number of requests exited.</returns>
        public int ExitModesOfDestroyedOwners()
        {
            return RemoveWhere(handle => OwnerUtility.IsDestroyed(handle.Owner), logAsLeak: true);
        }

        public string DescribeActiveModes()
        {
            if (_stack.Count == 0)
            {
                return "(no active modes: Gameplay)";
            }

            var builder = new StringBuilder();
            foreach (GameModeHandle handle in _stack)
            {
                builder.AppendLine(handle.ToString());
            }

            return builder.ToString().TrimEnd();
        }

        private bool IsOwnActive(GameModeHandle handle) => handle != null && handle.Issuer == this && handle.IsActive;

        private void Remove(GameModeHandle handle)
        {
            _stack.Remove(handle);
            handle.MarkExited();
            _inputLock.Release(handle.InputLockHandle);
        }

        private int RemoveWhere(Predicate<GameModeHandle> match, bool logAsLeak)
        {
            GameMode previous = CurrentMode;
            int removed = 0;

            for (int i = _stack.Count - 1; i >= 0; i--)
            {
                GameModeHandle handle = _stack[i];
                if (!match(handle))
                {
                    continue;
                }

                if (logAsLeak)
                {
                    Debug.LogWarning($"[GameState] Exited leaked mode: {handle}. Its owner was destroyed without exiting it.");
                }

                Remove(handle);
                removed++;
            }

            if (removed > 0)
            {
                RaiseIfChanged(previous);
            }

            return removed;
        }

        // State is fully updated before this runs. Each subscriber is isolated, so one failing consumer cannot stop
        // the others (for example the Timer) from seeing the change.
        private void RaiseIfChanged(GameMode previous)
        {
            GameMode current = CurrentMode;
            if (current == previous)
            {
                return;
            }

            Action<ModeChangedArgs> handlers = ModeChanged;
            if (handlers == null)
            {
                return;
            }

            var args = new ModeChangedArgs(previous, current);
            foreach (Delegate subscriber in handlers.GetInvocationList())
            {
                try
                {
                    ((Action<ModeChangedArgs>)subscriber).Invoke(args);
                }
                catch (Exception exception)
                {
                    Debug.LogException(exception);
                }
            }
        }
    }
}
