using System;
using CongQuaExpress.Core;

namespace CongQuaExpress.Systems
{
    /// <summary>
    /// Dialogue ↔ EventDirector (P1-28): dialogue choice effects call world actions by command ID; EventDirector (and the
    /// systems it coordinates) register the handlers. Dialogue never contains movement/animation logic, and EventDirector
    /// never contains dialogue text (CONFIRMED). The list of command IDs is TBD (P1-28/P1-33/P1-35).
    /// </summary>
    public interface ICommandRegistry
    {
        /// <returns>False if the ID is invalid or already registered.</returns>
        bool Register(CommandId command, Action<string> handler);

        /// <returns>False if the ID was not registered with exactly this handler.</returns>
        bool Unregister(CommandId command, Action<string> handler);

        CommandResult Execute(CommandId command, string argument);
    }
}
