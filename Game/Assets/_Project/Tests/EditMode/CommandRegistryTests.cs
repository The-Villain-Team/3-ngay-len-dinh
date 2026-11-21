using System;
using System.Text.RegularExpressions;
using CongQuaExpress.Core;
using CongQuaExpress.Systems;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace CongQuaExpress.Tests.EditMode
{
    /// <summary>P1-28 command registry, implementing the v1 <see cref="ICommandRegistry"/> unchanged.</summary>
    public sealed class CommandRegistryTests
    {
        private static readonly CommandId Cmd = new CommandId("TEST_CMD");

        [Test]
        public void Register_Execute_Unregister()
        {
            var registry = new CommandRegistry();
            string received = null;
            Action<string> handler = arg => received = arg;
            Assert.That(registry.Register(Cmd, handler), Is.True);
            Assert.That(registry.IsRegistered(Cmd), Is.True);
            Assert.That(registry.Execute(Cmd, "NPC_BAO"), Is.EqualTo(CommandResult.Executed));
            Assert.That(received, Is.EqualTo("NPC_BAO"));

            Assert.That(registry.Unregister(Cmd, _ => { }), Is.False, "only the registered handler unregisters");
            Assert.That(registry.Unregister(Cmd, handler), Is.True);
            LogAssert.Expect(LogType.Warning, new Regex("Unknown command"));
            Assert.That(registry.Execute(Cmd, ""), Is.EqualTo(CommandResult.UnknownCommand));
        }

        [Test]
        public void Register_RejectsInvalidNullAndDuplicate()
        {
            var registry = new CommandRegistry();
            LogAssert.Expect(LogType.Error, new Regex("invalid command ID or handler"));
            Assert.That(registry.Register(default, _ => { }), Is.False);
            LogAssert.Expect(LogType.Error, new Regex("invalid command ID or handler"));
            Assert.That(registry.Register(Cmd, null), Is.False);
            Assert.That(registry.Register(Cmd, _ => { }), Is.True);
            LogAssert.Expect(LogType.Error, new Regex("already registered"));
            Assert.That(registry.Register(Cmd, _ => { }), Is.False);
        }

        [Test]
        public void Execute_ThrowingHandler_IsFailed_AndLogged()
        {
            var registry = new CommandRegistry();
            registry.Register(Cmd, _ => throw new InvalidOperationException("command failed"));
            LogAssert.Expect(LogType.Exception, new Regex("command failed"));
            Assert.That(registry.Execute(Cmd, ""), Is.EqualTo(CommandResult.Failed));
        }

        [Test]
        public void Execute_InvalidId_IsUnknown()
        {
            LogAssert.Expect(LogType.Warning, new Regex("Unknown command"));
            Assert.That(new CommandRegistry().Execute(default, ""), Is.EqualTo(CommandResult.UnknownCommand));
        }
    }
}
