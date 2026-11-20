using System;
using System.Collections.Generic;
using CongQuaExpress.Core;
using CongQuaExpress.Systems;
using UnityEngine;

namespace CongQuaExpress.DevTools
{
    /// <summary>
    /// Test double for <see cref="ICommandRegistry"/> used only by test scenes until EventDirector (P1-28) provides the real registry.
    /// Every non-empty command ID is accepted, logged and recorded; registered handlers are called if present.
    /// </summary>
    public sealed class LoggingCommandRegistry : ICommandRegistry
    {
        private readonly Dictionary<CommandId, Action<string>> _handlers = new Dictionary<CommandId, Action<string>>();
        private readonly List<string> _executed = new List<string>();

        public IReadOnlyList<string> Executed => _executed;

        public bool Register(CommandId command, Action<string> handler)
        {
            if (!command.IsValid || handler == null || _handlers.ContainsKey(command))
            {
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
            if (!command.IsValid)
            {
                return CommandResult.UnknownCommand;
            }

            _executed.Add($"{command}({argument})");
            Debug.Log($"[LoggingCommandRegistry] Command '{command}' with argument '{argument}'.");
            if (_handlers.TryGetValue(command, out Action<string> handler))
            {
                try
                {
                    handler(argument);
                }
                catch (Exception exception)
                {
                    Debug.LogException(exception);
                    return CommandResult.Failed;
                }
            }

            return CommandResult.Executed;
        }
    }
}
