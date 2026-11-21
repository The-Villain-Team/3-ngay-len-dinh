using System;
using System.Collections.Generic;
using CongQuaExpress.Core;
using UnityEngine;

namespace CongQuaExpress.Systems
{
    /// <summary>
    /// The game's command registry (P1-28), implementing the v1 <see cref="ICommandRegistry"/> unchanged. Owned by the
    /// <see cref="EventDirector"/>; the dialogue runner (P1-25) calls <see cref="Execute"/> for Command effects. One handler per
    /// command ID. A throwing handler is logged and reported as <see cref="CommandResult.Failed"/>; the caller continues.
    /// Replaces the <c>LoggingCommandRegistry</c> test double in gameplay.
    /// </summary>
    public sealed class CommandRegistry : ICommandRegistry
    {
        private readonly Dictionary<CommandId, Action<string>> _handlers = new Dictionary<CommandId, Action<string>>();

        /// <summary>True when a handler is registered for <paramref name="command"/>.</summary>
        public bool IsRegistered(CommandId command) => _handlers.ContainsKey(command);

        public bool Register(CommandId command, Action<string> handler)
        {
            if (!command.IsValid || handler == null)
            {
                Debug.LogError($"[CommandRegistry] Register: invalid command ID or handler ('{command}').");
                return false;
            }

            if (_handlers.ContainsKey(command))
            {
                Debug.LogError($"[CommandRegistry] Register: '{command}' is already registered.");
                return false;
            }

            _handlers.Add(command, handler);
            return true;
        }

        public bool Unregister(CommandId command, Action<string> handler)
        {
            if (_handlers.TryGetValue(command, out Action<string> registered) && registered == handler)
            {
                _handlers.Remove(command);
                return true;
            }

            return false;
        }

        public CommandResult Execute(CommandId command, string argument)
        {
            if (!command.IsValid || !_handlers.TryGetValue(command, out Action<string> handler))
            {
                Debug.LogWarning($"[CommandRegistry] Unknown command '{command}' (argument '{argument}').");
                return CommandResult.UnknownCommand;
            }

            try
            {
                handler(argument);
                return CommandResult.Executed;
            }
            catch (Exception exception)
            {
                Debug.LogException(exception);
                return CommandResult.Failed;
            }
        }
    }
}
