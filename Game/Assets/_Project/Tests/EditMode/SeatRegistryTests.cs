using System.Collections.Generic;
using CongQuaExpress.Core;
using CongQuaExpress.Train;
using NUnit.Framework;
using UnityEngine;

namespace CongQuaExpress.Tests.EditMode
{
    /// <summary>P1-18 Seat System core: states, atomic requests, transfer order (DL-208), events, PlayerFirstSit once.</summary>
    public sealed class SeatRegistryTests
    {
        private static readonly SeatId A = new SeatId("T1-04");
        private static readonly SeatId B = new SeatId("T1-05");
        private static readonly SeatId C = new SeatId("T1-06");
        private static readonly SeatOccupant Npc1 = SeatOccupant.ForNpc(new NpcId("NPC_1"));
        private static readonly SeatOccupant Npc2 = SeatOccupant.ForNpc(new NpcId("NPC_2"));

        private SeatRegistry _seats;
        private List<SeatChangedArgs> _changes;
        private List<SeatId> _firstSits;

        [SetUp]
        public void SetUp()
        {
            _seats = new SeatRegistry(new[]
            {
                new KeyValuePair<SeatId, Vector2>(A, new Vector2(10.75f, 0f)),
                new KeyValuePair<SeatId, Vector2>(B, new Vector2(11.75f, 0f)),
                new KeyValuePair<SeatId, Vector2>(C, new Vector2(12.75f, 0f)),
            });
            _changes = new List<SeatChangedArgs>();
            _firstSits = new List<SeatId>();
            _seats.SeatChanged += _changes.Add;
            _seats.PlayerFirstSit += _firstSits.Add;
        }

        [Test]
        public void NewSeats_AreFree_AndAnchorsAreKnown()
        {
            Assert.That(_seats.Count, Is.EqualTo(3));
            Assert.That(_seats.GetState(A), Is.EqualTo(SeatState.Free));
            Assert.That(_seats.GetOccupant(A).IsNone, Is.True);
            Assert.That(_seats.TryGetAnchorPosition(B, out Vector2 anchor), Is.True);
            Assert.That(anchor, Is.EqualTo(new Vector2(11.75f, 0f)));
            Assert.That(_seats.IsRegistered(new SeatId("T9-99")), Is.False);
        }

        [Test]
        public void DuplicateSeatIds_AreRejected()
        {
            Assert.Throws<System.ArgumentException>(() => new SeatRegistry(new[]
            {
                new KeyValuePair<SeatId, Vector2>(A, Vector2.zero), new KeyValuePair<SeatId, Vector2>(A, Vector2.one),
            }));
        }

        [Test]
        public void FreeSeat_CanBeOccupied_AndRaisesSeatChanged()
        {
            Assert.That(_seats.TryOccupy(A, SeatOccupant.Player), Is.EqualTo(SeatRequestResult.Accepted));
            Assert.That(_seats.GetState(A), Is.EqualTo(SeatState.OccupiedByPlayer));
            Assert.That(_seats.TryGetPlayerSeat(out SeatId seat), Is.True);
            Assert.That(seat, Is.EqualTo(A));
            Assert.That(_changes.Count, Is.EqualTo(1));
            Assert.That(_changes[0].OldState, Is.EqualTo(SeatState.Free));
            Assert.That(_changes[0].NewOccupant, Is.EqualTo(SeatOccupant.Player));
        }

        [Test]
        public void OccupiedSeat_RejectsAnotherOccupant_WithoutChange()
        {
            _seats.TryOccupy(A, Npc1);
            _changes.Clear();
            Assert.That(_seats.TryOccupy(A, SeatOccupant.Player), Is.EqualTo(SeatRequestResult.RejectedOccupied));
            Assert.That(_seats.TryOccupy(A, Npc2), Is.EqualTo(SeatRequestResult.RejectedOccupied));
            Assert.That(_seats.GetOccupant(A), Is.EqualTo(Npc1));
            Assert.That(_changes, Is.Empty);
        }

        [Test]
        public void OneOccupant_CannotHoldTwoSeats()
        {
            _seats.TryOccupy(A, SeatOccupant.Player);
            Assert.That(_seats.TryOccupy(B, SeatOccupant.Player), Is.EqualTo(SeatRequestResult.RejectedAlreadySeated));
            Assert.That(_seats.TryOccupy(A, SeatOccupant.Player), Is.EqualTo(SeatRequestResult.RejectedAlreadySeated));
            Assert.That(_seats.GetState(B), Is.EqualTo(SeatState.Free));
        }

        [Test]
        public void ReservedSeat_RejectsOthers_AndAcceptsItsHolder()
        {
            Assert.That(_seats.Reserve(B, Npc1), Is.EqualTo(SeatRequestResult.Accepted));
            Assert.That(_seats.GetState(B), Is.EqualTo(SeatState.Reserved));
            Assert.That(_seats.TryOccupy(B, SeatOccupant.Player), Is.EqualTo(SeatRequestResult.RejectedReserved));
            Assert.That(_seats.TryOccupy(B, Npc2), Is.EqualTo(SeatRequestResult.RejectedReserved));
            Assert.That(_seats.TryOccupy(B, Npc1), Is.EqualTo(SeatRequestResult.Accepted));
            Assert.That(_seats.GetState(B), Is.EqualTo(SeatState.OccupiedByNpc));
        }

        [Test]
        public void Release_ByOccupant_FreesTheSeat_OthersAreRejected()
        {
            _seats.TryOccupy(A, SeatOccupant.Player);
            Assert.That(_seats.Release(A, Npc1), Is.EqualTo(SeatRequestResult.RejectedNotOccupant));
            Assert.That(_seats.Release(B, SeatOccupant.Player), Is.EqualTo(SeatRequestResult.RejectedNotOccupant));
            Assert.That(_seats.Release(new SeatId("T9-99"), SeatOccupant.Player), Is.EqualTo(SeatRequestResult.RejectedUnknownSeat));
            Assert.That(_seats.Release(A, SeatOccupant.Player), Is.EqualTo(SeatRequestResult.Accepted));
            Assert.That(_seats.GetState(A), Is.EqualTo(SeatState.Free));
            Assert.That(_seats.TryGetPlayerSeat(out _), Is.False);
            Assert.That(_seats.TryOccupy(B, SeatOccupant.Player), Is.EqualTo(SeatRequestResult.Accepted));
        }

        [Test]
        public void Transfer_PlayerStandsFirst_ThenNpcSits()
        {
            _seats.TryOccupy(A, SeatOccupant.Player);
            Assert.That(_seats.BeginTransfer(A, Npc1), Is.EqualTo(SeatRequestResult.Accepted));
            Assert.That(_seats.GetState(A), Is.EqualTo(SeatState.OccupiedByPlayer), "the player still sits until stand-up completes");
            Assert.That(_seats.CompleteTransfer(A, Npc1), Is.EqualTo(SeatRequestResult.RejectedOccupied), "NPC cannot sit before the player stood up");

            Assert.That(_seats.Release(A, SeatOccupant.Player), Is.EqualTo(SeatRequestResult.Accepted)); // stand-up completed
            Assert.That(_seats.GetState(A), Is.EqualTo(SeatState.Reserved));
            Assert.That(_seats.GetOccupant(A), Is.EqualTo(Npc1));
            Assert.That(_seats.TryOccupy(A, SeatOccupant.Player), Is.EqualTo(SeatRequestResult.RejectedReserved));

            Assert.That(_seats.CompleteTransfer(A, Npc2), Is.EqualTo(SeatRequestResult.RejectedNotOccupant));
            Assert.That(_seats.CompleteTransfer(A, Npc1), Is.EqualTo(SeatRequestResult.Accepted));
            Assert.That(_seats.GetState(A), Is.EqualTo(SeatState.OccupiedByNpc));
            Assert.That(_seats.GetOccupant(A), Is.EqualTo(Npc1));
        }

        [Test]
        public void BeginTransfer_RequiresThePlayerOnTheSeat_AndAnNpc()
        {
            Assert.That(_seats.BeginTransfer(A, Npc1), Is.EqualTo(SeatRequestResult.RejectedNotOccupant));
            _seats.TryOccupy(A, SeatOccupant.Player);
            Assert.That(_seats.BeginTransfer(A, SeatOccupant.Player), Is.EqualTo(SeatRequestResult.RejectedNotOccupant));
            _seats.TryOccupy(B, Npc2);
            Assert.That(_seats.BeginTransfer(A, Npc2), Is.EqualTo(SeatRequestResult.RejectedAlreadySeated));
            Assert.That(_seats.BeginTransfer(A, Npc1), Is.EqualTo(SeatRequestResult.Accepted));
            Assert.That(_seats.BeginTransfer(A, SeatOccupant.ForNpc(new NpcId("NPC_3"))), Is.EqualTo(SeatRequestResult.RejectedReserved));
        }

        [Test]
        public void PlayerFirstSit_FiresExactlyOnce()
        {
            _seats.TryOccupy(A, SeatOccupant.Player);
            _seats.Release(A, SeatOccupant.Player);
            _seats.TryOccupy(B, SeatOccupant.Player);
            Assert.That(_firstSits, Is.EqualTo(new[] { A }));
            Assert.That(_seats.HasPlayerFirstSit, Is.True);
        }

        [Test]
        public void NpcSits_DoNotFirePlayerFirstSit()
        {
            _seats.TryOccupy(A, Npc1);
            Assert.That(_firstSits, Is.Empty);
        }

        [TestCase(false)]
        [TestCase(true)]
        public void InitialPlayerSeat_FiresFirstSitOnlyWhenConfigured(bool counts)
        {
            Assert.That(_seats.PlaceInitial(A, SeatOccupant.Player, counts), Is.EqualTo(SeatRequestResult.Accepted));
            Assert.That(_firstSits.Count, Is.EqualTo(counts ? 1 : 0));
            _seats.Release(A, SeatOccupant.Player);
            _seats.TryOccupy(B, SeatOccupant.Player);
            Assert.That(_firstSits.Count, Is.EqualTo(1), "fires once per run either way");
        }

        [Test]
        public void ThrowingSubscriber_IsLogged_AndStateIsKept()
        {
            _seats.SeatChanged += _ => throw new System.InvalidOperationException("seat subscriber failure");
            UnityEngine.TestTools.LogAssert.Expect(LogType.Exception, "InvalidOperationException: seat subscriber failure");
            Assert.That(_seats.TryOccupy(A, Npc1), Is.EqualTo(SeatRequestResult.Accepted));
            Assert.That(_seats.GetState(A), Is.EqualTo(SeatState.OccupiedByNpc));
            Assert.That(_changes.Count, Is.EqualTo(1));
        }

        [Test]
        public void NoneOccupant_IsRejected()
        {
            Assert.That(_seats.TryOccupy(A, SeatOccupant.None), Is.EqualTo(SeatRequestResult.RejectedNotOccupant));
            Assert.That(_seats.GetState(A), Is.EqualTo(SeatState.Free));
        }
    }
}
