using System.Collections.Generic;
using CongQuaExpress.Core;
using CongQuaExpress.Dialogue;
using CongQuaExpress.Interaction;
using CongQuaExpress.Player;
using CongQuaExpress.Train;
using CongQuaExpress.UI;
using NUnit.Framework;
using UnityEngine;

namespace CongQuaExpress.Tests.EditMode
{
    /// <summary>P1-19 pick priority and P1-20 router: lock, interactable, range from origin / Seat Anchor, Too Far, dispatch.</summary>
    public sealed class InteractionTests
    {
        private const float Standing = 1.5f;
        private const float Seated = 3.4f;

        private InputLock _lock;
        private FakePlayer _player;
        private InteractionRouter _router;
        private List<InteractionRequest> _accepted;
        private List<InteractionRequest> _rejected;

        [SetUp]
        public void SetUp()
        {
            _lock = new InputLock();
            _player = new FakePlayer { Origin = new Vector2(10f, 0f) };
            _router = new InteractionRouter(_lock, _player, seated => seated ? Seated : Standing);
            _accepted = new List<InteractionRequest>();
            _rejected = new List<InteractionRequest>();
            _router.InteractionRequested += _accepted.Add;
            _router.InteractionRejected += _rejected.Add;
        }

        [Test]
        public void InRange_IsAccepted_AndDispatchedOnce()
        {
            var npc = FakeTarget.ForNpc("NPC_A", 11.4f);
            Assert.That(_router.TryInteract(npc), Is.EqualTo(InteractionResult.Accepted));
            Assert.That(_accepted.Count, Is.EqualTo(1));
            Assert.That(_accepted[0].Target, Is.SameAs(npc));
            Assert.That(_rejected, Is.Empty);
        }

        [Test]
        public void OutOfRange_IsTooFar_AndNoOtherTargetIsChosen()
        {
            var far = FakeTarget.ForNpc("NPC_FAR", 12f);
            Assert.That(_router.TryInteract(far), Is.EqualTo(InteractionResult.RejectedTooFar));
            Assert.That(_accepted, Is.Empty);
            Assert.That(_rejected.Count, Is.EqualTo(1));
            Assert.That(_rejected[0].Target, Is.SameAs(far));
        }

        [Test]
        public void Seated_UsesTheSeatAnchorAndTheSeatedRange()
        {
            _player.Seat = new SeatId("T1-04");
            _player.Origin = new Vector2(10.75f, 0f);
            Assert.That(_router.TryInteract(FakeTarget.ForNpc("NPC_A", 12.75f)), Is.EqualTo(InteractionResult.Accepted));
            Assert.That(_accepted[0].PlayerSeat, Is.EqualTo(new SeatId("T1-04")));
            Assert.That(_router.TryInteract(FakeTarget.ForNpc("NPC_B", 21.25f)), Is.EqualTo(InteractionResult.RejectedTooFar));
        }

        [Test]
        public void LockedInput_RejectsEveryClick_IncludingStandingUp()
        {
            InputLockHandle handle = _lock.Acquire(InputLockReason.StandingUp, this);
            Assert.That(_router.TryInteract(FakeTarget.ForNpc("NPC_A", 10f)), Is.EqualTo(InteractionResult.RejectedInputLocked));
            handle.Dispose();
            Assert.That(_router.TryInteract(FakeTarget.ForNpc("NPC_A", 10f)), Is.EqualTo(InteractionResult.Accepted));
        }

        [Test]
        public void NonInteractable_OrMissing_IsRejected()
        {
            var cameo = FakeTarget.ForNpc("NPC_CAMEO", 10f);
            cameo.Interactable = false;
            Assert.That(_router.TryInteract(cameo), Is.EqualTo(InteractionResult.RejectedNotInteractable));
            Assert.That(_router.TryInteract(null), Is.EqualTo(InteractionResult.RejectedNotInteractable));
        }

        [Test]
        public void TooFar_ShowsTheExactToastText_OtherRejectionsShowNothing()
        {
            var view = new FakeNotification();
            using (new TooFarToastRelay(_router, view))
            {
                _router.TryInteract(FakeTarget.ForNpc("NPC_FAR", 30f));
                var cameo = FakeTarget.ForNpc("NPC_CAMEO", 10f);
                cameo.Interactable = false;
                _router.TryInteract(cameo);
            }

            Assert.That(view.Messages, Is.EqualTo(new[] { "Nhân vật đang ở quá xa." }));
        }

        [Test]
        public void SeatClick_AsksThePlayerToSit_NpcClickDoesNot()
        {
            var asked = new List<SeatId>();
            using (new SeatClickHandler(_router, seat => { asked.Add(seat); return SeatRequestResult.Accepted; }))
            {
                _router.TryInteract(FakeTarget.ForSeat("T1-05", 10.5f));
                _router.TryInteract(FakeTarget.ForNpc("NPC_A", 10.5f));
            }

            Assert.That(asked, Is.EqualTo(new[] { new SeatId("T1-05") }));
        }

        [Test]
        public void NpcClick_StartsTheMappedDialogue_WithPlayerInteractionContext()
        {
            var runner = new FakeRunner();
            var map = new Dictionary<NpcId, DialogueId> { [new NpcId("NPC_A")] = new DialogueId("D_A") };
            using (var handler = new NpcDialogueHandler(_router, runner, map))
            {
                _router.TryInteract(FakeTarget.ForNpc("NPC_A", 10f));
                Assert.That(handler.LastResult, Is.EqualTo(DialogueStartResult.Started));
            }

            Assert.That(runner.Started, Is.EqualTo(new DialogueId("D_A")));
            Assert.That(runner.Context.Npc, Is.EqualTo(new NpcId("NPC_A")));
            Assert.That(runner.Context.Source, Is.EqualTo(DialogueStartSource.PlayerInteraction));
        }

        [Test]
        public void NpcClick_WithoutMapping_StartsNothing()
        {
            var runner = new FakeRunner();
            using (new NpcDialogueHandler(_router, runner, new Dictionary<NpcId, DialogueId>()))
            {
                UnityEngine.TestTools.LogAssert.Expect(LogType.Warning, "[NpcDialogueHandler] No dialogue is assigned to NPC 'NPC_X'.");
                _router.TryInteract(FakeTarget.ForNpc("NPC_X", 10f));
            }

            Assert.That(runner.Started.IsValid, Is.False);
        }

        [Test]
        public void PropClick_OpensThePropsDialogue_NpcClickDoesNot()
        {
            var go = new GameObject("RulesSign");
            try
            {
                go.transform.position = new Vector3(10.5f, 0f, 0f);
                DialogueProp prop = go.AddComponent<DialogueProp>();
                var runner = new FakeRunner();
                using (var handler = new PropDialogueHandler(_router, runner))
                {
                    _router.TryInteract(FakeTarget.ForNpc("NPC_A", 10f));
                    Assert.That(runner.Started.IsValid, Is.False);

                    Assert.That(prop.Kind, Is.EqualTo(InteractableKind.Prop));
                    Assert.That(_router.TryInteract(prop), Is.EqualTo(InteractionResult.Accepted));
                    Assert.That(handler.LastResult, Is.EqualTo(DialogueStartResult.Started));
                }

                Assert.That(runner.Started, Is.EqualTo(new DialogueId("D0_METRO_RULES")));
                Assert.That(runner.Context.Source, Is.EqualTo(DialogueStartSource.PlayerInteraction));
            }
            finally
            {
                Object.DestroyImmediate(go);
            }
        }

        [Test]
        public void PickPriority_NpcBeforeSeat_EvenWhenTheSeatIsCloser()
        {
            var seat = FakeTarget.ForSeat("T1-05", 11.75f);
            var npc = FakeTarget.ForNpc("NPC_GIRL", 11.9f);
            Assert.That(PickRules.Select(new IInteractable[] { seat, npc }, new Vector2(11.75f, 1f)), Is.SameAs(npc));
            Assert.That(PickRules.Select(new IInteractable[] { seat }, new Vector2(11.75f, 1f)), Is.SameAs(seat));
            Assert.That(PickRules.Select(new IInteractable[0], Vector2.zero), Is.Null);
        }

        [Test]
        public void PickPriority_SidePassengerBeforeTheSeatUnderIt()
        {
            // User 2026-12-13 (DL-618): a side passenger (prop) sitting on a seat is clickable over its whole body.
            var seat = FakeTarget.ForSeat("T1-07", 22.85f);
            var prop = FakeTarget.ForProp(23.4f);
            Assert.That(PickRules.Select(new IInteractable[] { seat, prop }, new Vector2(22.85f, 1f)), Is.SameAs(prop));
            var npc = FakeTarget.ForNpc("NPC_GIRL", 23f);
            Assert.That(PickRules.Select(new IInteractable[] { seat, prop, npc }, new Vector2(22.85f, 1f)), Is.SameAs(npc), "a story NPC still wins");
        }

        [Test]
        public void PickPriority_SameKind_ClosestToThePointer()
        {
            var a = FakeTarget.ForNpc("NPC_A", 10f);
            var b = FakeTarget.ForNpc("NPC_B", 10.6f);
            Assert.That(PickRules.Select(new IInteractable[] { a, b }, new Vector2(10.5f, 0f)), Is.SameAs(b));
        }

        private sealed class FakePlayer : IPlayer
        {
            public Vector2 Origin;
            public SeatId? Seat;

            public SeatId? CurrentSeat => Seat;

            public Vector2 InteractionOrigin => Origin;

            public void RequestStandUp()
            {
            }
        }

        private sealed class FakeTarget : IInteractable
        {
            public bool Interactable = true;

            private FakeTarget(InteractableKind kind, NpcId npc, SeatId seat, float x)
            {
                Kind = kind;
                Npc = npc;
                Seat = seat;
                Position = new Vector2(x, 0f);
            }

            public InteractableKind Kind { get; }

            public bool IsInteractable => Interactable;

            public NpcId Npc { get; }

            public SeatId Seat { get; }

            public Vector2 Position { get; }

            public static FakeTarget ForNpc(string id, float x) => new FakeTarget(InteractableKind.Npc, new NpcId(id), default, x);

            public static FakeTarget ForSeat(string id, float x) => new FakeTarget(InteractableKind.Seat, default, new SeatId(id), x);

            public static FakeTarget ForProp(float x) => new FakeTarget(InteractableKind.Prop, default, default, x);
        }

        private sealed class FakeNotification : INotificationView
        {
            public readonly List<string> Messages = new List<string>();

            public void Show(string message) => Messages.Add(message);
        }

        private sealed class FakeRunner : IDialogueRunner
        {
            public DialogueId Started;
            public DialogueContext Context;

            public event System.Action<DialogueEndedArgs> DialogueEnded
            {
                add { }
                remove { }
            }

            public bool IsRunning => false;

            public DialogueStartResult StartDialogue(DialogueId dialogue, DialogueContext context)
            {
                Started = dialogue;
                Context = context;
                return DialogueStartResult.Started;
            }

            public void Abort()
            {
            }
        }
    }
}
