using System;
using CongQuaExpress.Core;
using CongQuaExpress.Dialogue;
using CongQuaExpress.NPC;
using CongQuaExpress.Train;
using UnityEngine;

namespace CongQuaExpress.Systems
{
    /// <summary>
    /// Khang, the fake station employee (user 2026-11-28, DL-517): no longer a seat requester but a scene in another car, where he
    /// argues with Hoa Mai, a passenger he wants to fine for carrying a sealed cup of milk tea.
    /// <list type="bullet">
    /// <item><b>Opening scene (user 2026-11-29):</b> the first time the player walks within <c>sceneRangeX</c> of Khang or Hoa Mai while
    /// nothing else runs, <c>D2_KHANG</c> starts on its own; its <c>firstNode</c> is the argument plus the protagonist's two thoughts.
    /// Until that scene has ended, <see cref="IntroDone"/> is false and the host keeps both NPCs non-interactive. It plays once (the
    /// runner shows a <c>firstNode</c> only on the first start).</item>
    /// <item><b>Talk:</b> later clicks open the <c>D2_KHANG</c> menu ("Hỏi chuyện...", "Cản đường...", "Thôi, em không xen vào."). Only a
    /// player who learned on day 1 that real staff codes start with "LC" (<c>D1_CHUONG_LC_KNOWLEDGE</c>) gets the exposing choice after
    /// the milk tea talk; it sets <c>D2_KHANG_EXPOSED</c> and the Merit in the dialogue data and runs <see cref="CommandIds.KhangFlee"/>:
    /// he walks off to the nearest car connector and leaves the train.</item>
    /// <item><b>After the argument (user 2026-12-13, DL-602):</b> whatever its outcome (exposed, backed off, lost, paid) the dialogue
    /// data runs <see cref="CommandIds.KhangFlee"/>: he walks off to the car connector and leaves, and Hoa Mai takes the nearest free
    /// seat. <see cref="NpcSeatPose"/> switches her pose on arrival.</item>
    /// </list>
    /// Plain C#; the host calls <see cref="Tick"/> every frame.
    /// </summary>
    public sealed class KhangScamFlow : IDisposable
    {
        public static readonly NpcId Khang = NpcIds.Of(NpcIds.Khang);
        public static readonly NpcId HoaMai = NpcIds.Of(NpcIds.MilkTeaGirl);
        public static readonly DialogueId Dialogue = new DialogueId("D2_KHANG");

        private readonly INpcMover _mover;
        private readonly Func<float, float?> _exitX;
        private readonly IDialogueRunner _runner;
        private readonly Func<bool> _canStartScene;
        private readonly Func<Vector2?> _playerPosition;
        private readonly float _sceneRangeX;
        private readonly SeatRegistry _seats;
        private readonly float _seatRangeX;
        private bool _retrySeatSearch;
        private bool _leaving;
        private bool _sceneRunning;

        /// <param name="runner">Null = no opening scene (<see cref="IntroDone"/> is true from the start).</param>
        /// <param name="canStartScene">Extra start gate (the day, no Investigate, Gameplay mode, no input lock). Null = always.</param>
        /// <param name="playerPosition">The player's position; null result = unknown (no start).</param>
        public KhangScamFlow(EventDirector director, INpcMover mover, Func<float, float?> exitXFrom, IDialogueRunner runner = null,
            Func<bool> canStartScene = null, Func<Vector2?> playerPosition = null, float sceneRangeX = EventConfig.DefaultKhangSceneRangeX,
            SeatRegistry seats = null, float seatRangeX = DefaultSeatRangeX)
        {
            _seats = seats;
            _seatRangeX = Mathf.Max(0f, seatRangeX);
            if (director == null) throw new ArgumentNullException(nameof(director));
            _mover = mover ?? throw new ArgumentNullException(nameof(mover));
            _exitX = exitXFrom ?? (_ => null);
            _runner = runner;
            _canStartScene = canStartScene ?? (() => true);
            _playerPosition = playerPosition ?? (() => null);
            _sceneRangeX = Mathf.Max(0f, sceneRangeX);
            IntroDone = runner == null;
            director.RegisterDeferredCommand(new CommandId(CommandIds.KhangFlee), _ => Flee(), true);
            _mover.Arrived += OnArrived;
            if (_runner != null)
            {
                _runner.DialogueEnded += OnDialogueEnded;
            }
        }

        /// <summary>Search the whole train by default, including adjacent cars when hers is full.</summary>
        public const float DefaultSeatRangeX = float.MaxValue;

        /// <summary>The seat Hoa Mai took after Khang left; null while she stands.</summary>
        public SeatId? HoaMaiSeat { get; private set; }

        /// <summary>True once he has left the train.</summary>
        public bool HasFled { get; private set; }

        /// <summary>True once the opening scene has ended; until then Khang and Hoa Mai cannot be clicked.</summary>
        public bool IntroDone { get; private set; }

        public void Dispose()
        {
            _mover.Arrived -= OnArrived;
            if (_seats != null)
            {
                _seats.SeatChanged -= OnSeatChanged;
            }
            if (_runner != null)
            {
                _runner.DialogueEnded -= OnDialogueEnded;
            }
        }

        private void OnSeatChanged(SeatChangedArgs change)
        {
            // Wait until the next gameplay tick so the current seat transfer can finish.
            if (change.NewState == SeatState.Free)
            {
                _retrySeatSearch = true;
            }
        }

        /// <summary>Starts the opening scene once the player is in range and nothing else runs.</summary>
        public void Tick()
        {
            if (_retrySeatSearch && _canStartScene())
            {
                SeatsHoaMai();
            }

            if (IntroDone || _sceneRunning || _runner.IsRunning || !_canStartScene() || !PlayerInRange())
            {
                return;
            }

            if (_runner.StartDialogue(Dialogue, new DialogueContext(Khang, DialogueStartSource.EventDirector)) == DialogueStartResult.Started)
            {
                _sceneRunning = true;
                Debug.Log("[KhangScam] The player walked into Khang and Hoa Mai's argument.");
            }
        }

        private bool PlayerInRange()
        {
            Vector2? player = _playerPosition();
            if (!player.HasValue)
            {
                return false;
            }

            return InRange(Khang, player.Value.x) || InRange(HoaMai, player.Value.x);
        }

        private bool InRange(NpcId npc, float playerX) =>
            _mover.TryGetPosition(npc, out Vector2 at) && Mathf.Abs(at.x - playerX) <= _sceneRangeX;

        private void OnDialogueEnded(DialogueEndedArgs args)
        {
            if (!_sceneRunning || args.Dialogue != Dialogue)
            {
                return;
            }

            _sceneRunning = false;
            IntroDone = true;
        }

        private void Flee()
        {
            SeatsHoaMai();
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

        /// <summary>Hoa Mai takes the nearest free seat within <see cref="DefaultSeatRangeX"/> and walks to it. False when there is none.</summary>
        public bool SeatsHoaMai()
        {
            if (HoaMaiSeat.HasValue || _seats == null || !_mover.TryGetPosition(HoaMai, out Vector2 at))
            {
                return false;
            }

            _retrySeatSearch = false;
            _seats.SeatChanged -= OnSeatChanged;
            SeatId? best = null;
            float bestDistance = float.MaxValue;
            foreach (SeatId seat in _seats.Seats)
            {
                if (_seats.GetState(seat) != SeatState.Free || !_seats.TryGetAnchorPosition(seat, out Vector2 anchor))
                {
                    continue;
                }

                float distance = Mathf.Abs(anchor.x - at.x);
                if (distance <= _seatRangeX && distance < bestDistance)
                {
                    best = seat;
                    bestDistance = distance;
                }
            }

            if (!best.HasValue || _seats.TryOccupy(best.Value, SeatOccupant.ForNpc(HoaMai)) != SeatRequestResult.Accepted)
            {
                _seats.SeatChanged += OnSeatChanged;
                return false;
            }

            HoaMaiSeat = best.Value;
            _seats.TryGetAnchorPosition(best.Value, out Vector2 target);
            _mover.MoveTo(HoaMai, target.x);
            Debug.Log($"[KhangScam] Hoa Mai walks to {best.Value}.");
            return true;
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
            Debug.Log("[KhangScam] The argument is over: Khang left the train.");
        }
    }
}
