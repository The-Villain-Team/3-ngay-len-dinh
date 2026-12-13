using System;
using CongQuaExpress.Core;
using CongQuaExpress.Dialogue;
using CongQuaExpress.NPC;
using CongQuaExpress.Train;
using UnityEngine;

namespace CongQuaExpress.Systems
{
    public sealed class Day3ThiefFlow : IDisposable
    {
        public static readonly NpcId Bao = new NpcId(NpcIds.ThienBao);
        public static readonly NpcId Huy = new NpcId(NpcIds.GiaHuy);
        public static readonly NpcId Chuong = new NpcId(NpcIds.Chuong);
        public static readonly DialogueId ConfrontationDialogue = new DialogueId("D3_THIEN_BAO");
        public static readonly DialogueId CatchDialogue = new DialogueId("D3_CHUONG_CATCH");
        public static readonly DialogueId HuyWalletDialogue = new DialogueId("D3_HUY_WALLET");
        public static readonly DialogueId ReportDialogue = new DialogueId("D3_CHUONG_REPORT");

        private const float Spacing = 1.4f;
        private const float WalkTimeoutSeconds = 30f;

        private readonly IDialogueRunner _runner;
        private readonly IStoryState _story;
        private readonly NpcMover _mover;
        private readonly SeatRegistry _seats;
        private readonly IGameState _gameState;
        private readonly Func<float, float?> _nearestConnectorX;
        private readonly IMeritLedger _merit;
        private readonly Action _endHuyRequest;
        private readonly Func<float?> _departureSpot;
        private readonly Func<float, IDisposable> _focus;
        private GameModeHandle _cutscene;
        private IDisposable _camera;
        private float _timeout;
        private float _baoX;
        private float _side;
        private bool _reported;
        private bool _hasHuy;
        private Phase _phase;

        private enum Phase { Idle, Approaching, ResolveDialogue, Rendezvous, Departing, Done }

        public Day3ThiefFlow(EventDirector director, IDialogueRunner runner, IStoryState story, NpcMover mover, SeatRegistry seats,
            IGameState gameState, Func<float, float?> nearestConnectorX, IMeritLedger merit, Action endHuyRequest,
            Func<float?> departureSpot = null, Func<float, IDisposable> focus = null)
        {
            _runner = runner;
            _story = story;
            _mover = mover;
            _seats = seats;
            _gameState = gameState;
            _nearestConnectorX = nearestConnectorX;
            _merit = merit;
            _endHuyRequest = endHuyRequest;
            _departureSpot = departureSpot;
            _focus = focus;
            director.RegisterDeferredCommand(new CommandId(CommandIds.ThiefCaught), _ => Begin(), true);
            director.RegisterDeferredCommand(new CommandId(CommandIds.ReportWalletTheft), _ => Report(), true);
            _runner.DialogueEnded += OnDialogueEnded;
        }

        public Func<bool> CanQuestionHuy { get; set; }
        public Func<float, float> StageStruggle { get; set; }
        public event Action CustodyStaged;

        public bool Done => _phase == Phase.Rendezvous || _phase == Phase.Departing || _phase == Phase.Done;
        public bool IsRunning => _phase != Phase.Idle && _phase != Phase.Done;
        private bool HuyInCustody => _story.Get(StoryFlags.WalletTheftReported);

        public bool TryHandleClick(NpcId npc)
        {
            if (npc == Chuong)
            {
                if (!_reported || _phase != Phase.Departing)
                {
                    _runner.StartDialogue(ReportDialogue, new DialogueContext(Chuong, DialogueStartSource.PlayerInteraction));
                }
                return true;
            }

            if (npc == Huy)
            {
                if (HuyInCustody || IsRunning || Done)
                {
                    return true;
                }

                if (CanQuestionHuy?.Invoke() != false && _story.Get(StoryFlags.WalletIsAn)
                    && !_story.Get(StoryFlags.AnLuckWished))
                {
                    _runner.StartDialogue(HuyWalletDialogue, new DialogueContext(Huy, DialogueStartSource.PlayerInteraction));
                    return true;
                }
            }

            return npc == Bao && (IsRunning || Done);
        }

        public void Dispose()
        {
            _runner.DialogueEnded -= OnDialogueEnded;
            ReleaseScene();
        }

        private void Report()
        {
            if (_phase != Phase.Idle || !_mover.TryGetPosition(Chuong, out Vector2 chuong)
                || !_mover.TryGetPosition(Huy, out Vector2 huy))
            {
                return;
            }

            _story.Set(StoryFlags.WalletTheftReported, true);
            _story.Set(StoryFlags.AnLuckWished, false);
            _endHuyRequest?.Invoke();
            FreeSeat(Huy);
            float meet = Mathf.Lerp(huy.x, chuong.x, 0.6f);
            float side = chuong.x >= huy.x ? 1f : -1f;
            _mover.MoveTo(Huy, meet);
            _mover.MoveTo(Chuong, meet + side * Spacing);
        }

        private void Begin()
        {
            if (_phase != Phase.Idle)
            {
                return;
            }

            _story.Set(StoryFlags.ThievesAccused, true);
            _hasHuy = _mover.TryGetPosition(Huy, out _);
            _reported = _story.Get(StoryFlags.WalletTheftReported) && _mover.TryGetPosition(Chuong, out _);
            _story.Set(StoryFlags.HuyAtCatch, _reported && _hasHuy);
            _mover.TryGetPosition(Bao, out Vector2 bao);
            _baoX = bao.x;
            float connector = _nearestConnectorX?.Invoke(_baoX) ?? _baoX + 3f;
            _side = connector >= _baoX ? 1f : -1f;

            _cutscene = _gameState?.EnterMode(GameMode.Cutscene, this);
            _camera = _focus?.Invoke(_baoX);
            Approach();
        }

        private void Approach()
        {
            _phase = Phase.Approaching;
            _timeout = WalkTimeoutSeconds;
            if (_reported && _mover.TryGetPosition(Chuong, out Vector2 chuong))
            {
                float side = chuong.x >= _baoX ? 1f : -1f;
                _mover.MoveTo(Chuong, _baoX + side * Spacing);
                if (_hasHuy)
                {
                    _mover.MoveTo(Huy, _baoX + side * Spacing * 2f);
                }
            }
            else
            {
                _mover.MoveTo(Bao, StageStruggle?.Invoke(_baoX) ?? _baoX - _side * 0.65f);
            }
        }

        public void Tick(float deltaTime)
        {
            _timeout -= deltaTime;
            bool expired = _timeout <= 0f;
            switch (_phase)
            {
                case Phase.Rendezvous when expired || !ActorsMoving():
                    WalkOut();
                    break;
                case Phase.Approaching when expired || !ActorsMoving():
                    StartResolution();
                    break;
                case Phase.Departing when expired || !ActorsMoving():
                    _phase = Phase.Done;
                    if (_reported) CustodyStaged?.Invoke();
                    break;
            }
        }

        private bool ActorsMoving() => _mover.IsMoving(Bao) || (_reported && _mover.IsMoving(Chuong))
            || (WalksHuy && _mover.IsMoving(Huy));

        private bool WalksHuy => _hasHuy && (_reported || _phase == Phase.Rendezvous || _phase == Phase.Departing);

        private void StartResolution()
        {
            // Dialogue takes over input while the camera stays on the confrontation.
            _cutscene?.Dispose();
            _cutscene = null;
            _phase = Phase.ResolveDialogue;
            if (_runner.StartDialogue(CatchDialogue, new DialogueContext(Bao, DialogueStartSource.EventDirector))
                != DialogueStartResult.Started)
            {
                Depart();
            }
        }

        private void OnDialogueEnded(DialogueEndedArgs args)
        {
            if (_phase == Phase.ResolveDialogue && args.Dialogue == CatchDialogue)
            {
                Depart();
            }
        }

        private void Depart()
        {
            _story.Set(StoryFlags.WalletRecovered, true);
            _merit?.Award(MeritAwards.ThievesAccused);
            if (_reported)
            {
                _merit?.Award(MeritAwards.WalletTheftReported);
            }

            FreeSeat(Bao);
            if (_hasHuy)
            {
                _endHuyRequest?.Invoke();
                FreeSeat(Huy);
            }

            ReleaseScene();
            if (!_reported && _mover.TryGetPosition(Bao, out Vector2 bao) && _mover.TryGetPosition(Huy, out Vector2 huy))
            {
                // Bảo runs toward Huy. They turn toward the next car once they're together.
                float meet = Mathf.Lerp(bao.x, huy.x, 0.45f);
                _phase = Phase.Rendezvous;
                _timeout = WalkTimeoutSeconds;
                _mover.MoveTo(Bao, meet);
                _mover.MoveTo(Huy, meet + Spacing * 2f);
                return;
            }

            WalkOut();
        }

        private void WalkOut()
        {
            // Car 1 is to the left. Keep the order established at the confrontation.
            float destination = _departureSpot?.Invoke() ?? _baoX - 10f;
            _phase = Phase.Departing;
            _timeout = WalkTimeoutSeconds;
            _mover.MoveTo(Bao, destination);
            if (_hasHuy)
            {
                _mover.MoveAlongside(Huy, destination + Spacing * 2f, Bao);
            }

            if (_reported)
            {
                _mover.MoveAlongside(Chuong, destination + Spacing, Bao);
            }
        }

        private void FreeSeat(NpcId npc)
        {
            SeatOccupant who = SeatOccupant.ForNpc(npc);
            if (_seats.TryGetSeatOf(who, out SeatId seat))
            {
                _seats.Release(seat, who);
            }
        }

        private void ReleaseScene()
        {
            _camera?.Dispose();
            _camera = null;
            _cutscene?.Dispose();
            _cutscene = null;
        }
    }
}
