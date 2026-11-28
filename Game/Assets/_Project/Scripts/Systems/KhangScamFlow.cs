using System;
using CongQuaExpress.Core;
using CongQuaExpress.NPC;
using UnityEngine;

namespace CongQuaExpress.Systems
{
    /// <summary>
    /// Khang, the fake station employee (user 2026-11-28, DL-517): no longer a seat requester but a scene in another car, where he
    /// argues with a passenger he wants to fine for a trivial "offence" (she carries a sealed cup of milk tea). The argument is ambient
    /// lines in the scene; the talk is his click dialogue <c>D2_KHANG</c>. Only a player who learned on day 1 that real staff codes start
    /// with "LC" (<c>D1_CHUONG_LC_KNOWLEDGE</c>) gets the exposing choice; that choice sets <c>D2_KHANG_EXPOSED</c> and the Merit in the
    /// dialogue data and runs <see cref="CommandIds.KhangFlee"/>: he walks off to the nearest car connector and leaves the train.
    /// Plain C#; the host ticks nothing here (the mover raises the arrival).
    /// </summary>
    public sealed class KhangScamFlow : IDisposable
    {
        public static readonly NpcId Khang = NpcIds.Of(NpcIds.Khang);

        private readonly INpcMover _mover;
        private readonly Func<float, float?> _exitX;
        private bool _leaving;

        public KhangScamFlow(EventDirector director, INpcMover mover, Func<float, float?> exitXFrom)
        {
            if (director == null) throw new ArgumentNullException(nameof(director));
            _mover = mover ?? throw new ArgumentNullException(nameof(mover));
            _exitX = exitXFrom ?? (_ => null);
            director.RegisterDeferredCommand(new CommandId(CommandIds.KhangFlee), _ => Flee(), true);
            _mover.Arrived += OnArrived;
        }

        /// <summary>True once he has left the train.</summary>
        public bool HasFled { get; private set; }

        public void Dispose() => _mover.Arrived -= OnArrived;

        private void Flee()
        {
            if (!_mover.TryGetPosition(Khang, out Vector2 at))
            {
                HasFled = true;
                return;
            }

            float? exit = _exitX(at.x);
            if (exit.HasValue && _mover.MoveTo(Khang, exit.Value))
            {
                _leaving = true;
                return;
            }

            Leave();
        }

        private void OnArrived(NpcId npc)
        {
            if (_leaving && npc == Khang)
            {
                Leave();
            }
        }

        private void Leave()
        {
            _leaving = false;
            _mover.Remove(Khang);
            HasFled = true;
            Debug.Log("[KhangScam] Khang was exposed and left the train.");
        }
    }
}
