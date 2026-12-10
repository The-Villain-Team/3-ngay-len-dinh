using System;
using CongQuaExpress.Core;
using CongQuaExpress.Dialogue;
using CongQuaExpress.NPC;
using CongQuaExpress.Train;
using UnityEngine;

namespace CongQuaExpress.Systems
{
    /// <summary>
    /// Day 3 (DL-528, draw.io "Móc túi"): the end of the wallet confrontation. Thiên Bảo's dialogue ends with his "..." and the
    /// <see cref="CommandIds.ThiefCaught"/> command. Then (user 2026-12-05):
    /// <list type="number">
    /// <item><b>Escape:</b> Thiên Bảo runs toward the car connector nearest to him; Chú Chương's greybox comes from the far side of that
    /// connector and blocks his way. Both walk to a meeting point (same speed, so they arrive together).</item>
    /// <item><b>Catch:</b> when Chú Chương arrives, Bảo stops and <c>D3_CHUONG_CATCH</c> runs ("Đứng yên…", "Trả lại đồ…", then the
    /// protagonist: "Chú LC-07!!" when they met on day 1, else "Cảm ơn chú").</item>
    /// <item><b>Led away:</b> Chú Chương takes Thiên Bảo out through that connector. Tân stays where he sits.</item>
    /// </list>
    /// Without a Chú Chương NPC (<c>chuongWalks</c> false) the dialogue starts at once and Bảo is removed (old behaviour).
    /// <list type="bullet">
    /// <item>The wallet is recovered (<c>D3_WALLET_RECOVERED</c>) when Bảo is led away, so "Trả ví" opens at Thiên Ân.</item>
    /// <item>Gia Huy is removed too only when the bandage question exposed him (<c>D3_HUY_EXPOSED</c>; user 2026-12-05); a seat he holds
    /// is freed. Not exposed: he stays.</item>
    /// <item>The chase and the walk-out run in Cutscene mode (no player input); each has a timeout (placed / removed).</item>
    /// </list>
    /// The NPC mover has one speed for everyone, so Bảo "runs" at walking speed. Plain C#, built and ticked by <see cref="StorySystemsHost"/>.
    /// </summary>
    public sealed class Day3ThiefFlow : IDisposable
    {
        public static readonly NpcId Bao = new NpcId(NpcIds.ThienBao);
        public static readonly NpcId Huy = new NpcId(NpcIds.GiaHuy);
        public static readonly NpcId Chuong = new NpcId(NpcIds.D3Chuong);
        public static readonly DialogueId CatchDialogue = new DialogueId("D3_CHUONG_CATCH");

        /// <summary>Chú Chương appears this far beyond the connector Bảo runs to (in the next car; PROPOSED).</summary>
        public const float ChuongStartBeyondConnector = 2f;

        /// <summary>Gap between Bảo and Chú Chương when he is stopped (PROPOSED).</summary>
        public const float BlockGapX = 0.9f;

        /// <summary>When led away, they walk this far past the connector before they disappear (PROPOSED).</summary>
        public const float LeaveBeyondConnector = 3f;

        private const float WalkTimeoutSeconds = 10f;

        private readonly IDialogueRunner _runner;
        private readonly IStoryState _story;
        private readonly INpcMover _mover;
        private readonly SeatRegistry _seats;
        private readonly IGameState _gameState;
        private readonly Func<float, float?> _nearestConnectorX;
        private readonly float _floorY;
        private readonly bool _chuongWalks;

        private Phase _phase;
        private float _timer;
        private float _exitX;
        private float _baoStopX;
        private float _chuongStopX;
        private GameModeHandle _cutscene;

        public Day3ThiefFlow(EventDirector director, IDialogueRunner runner, IStoryState story, INpcMover mover, SeatRegistry seats,
            IGameState gameState = null, bool chuongWalks = false, Func<float, float?> nearestConnectorX = null, float floorY = 0f)
        {
            if (director == null)
            {
                throw new ArgumentNullException(nameof(director));
            }

            _runner = runner ?? throw new ArgumentNullException(nameof(runner));
            _story = story ?? throw new ArgumentNullException(nameof(story));
            _mover = mover ?? throw new ArgumentNullException(nameof(mover));
            _seats = seats;
            _gameState = gameState;
            _chuongWalks = chuongWalks;
            _nearestConnectorX = nearestConnectorX ?? (_ => null);
            _floorY = floorY;
            director.RegisterDeferredCommand(new CommandId(CommandIds.ThiefCaught), _ => Begin(), true);
            _runner.DialogueEnded += OnDialogueEnded;
            _mover.Arrived += OnArrived;
        }

        private enum Phase
        {
            Idle,
            Chase,
            CatchDialogue,
            LeadingAway,
            Done,
        }

        /// <summary>True once Bảo was taken away (the wallet is recovered).</summary>
        public bool Done => _phase == Phase.LeadingAway || _phase == Phase.Done;

        /// <summary>True while Bảo runs, Chú Chương talks or leads him out.</summary>
        public bool IsRunning => _phase != Phase.Idle && _phase != Phase.Done;

        public void Dispose()
        {
            _runner.DialogueEnded -= OnDialogueEnded;
            _mover.Arrived -= OnArrived;
            ReleaseCutscene();
        }

        public void Tick(float deltaTime)
        {
            if (_timer <= 0f || !(deltaTime > 0f))
            {
                return;
            }

            _timer -= deltaTime;
            if (_timer > 0f)
            {
                return;
            }

            _timer = 0f;
            if (_phase == Phase.Chase)
            {
                Debug.LogWarning("[Day3ThiefFlow] The chase timed out; both are placed at the meeting point.");
                _mover.Place(Bao, new Vector2(_baoStopX, _floorY));
                _mover.Place(Chuong, new Vector2(_chuongStopX, _floorY));
                StartCatchDialogue();
            }
            else if (_phase == Phase.LeadingAway)
            {
                Debug.LogWarning("[Day3ThiefFlow] The walk-out timed out; Chú Chương and Bảo are removed.");
                RemoveIfPresent(Chuong);
                RemoveIfPresent(Bao);
                FinishLeading();
            }
        }

        // ---------- Bảo runs, Chú Chương blocks him ----------

        private void Begin()
        {
            if (_phase != Phase.Idle)
            {
                return;
            }

            float? connector = _mover.TryGetPosition(Bao, out Vector2 bao) ? _nearestConnectorX(bao.x) : null;
            if (!_chuongWalks || !connector.HasValue)
            {
                StartCatchDialogue(); // no Chú Chương NPC (tests, other scenes): he only speaks
                return;
            }

            float side = connector.Value >= bao.x ? 1f : -1f;
            _exitX = connector.Value + side * LeaveBeyondConnector;
            float chuongStart = connector.Value + side * ChuongStartBeyondConnector;
            // Same speed: the meeting point halves the distance, so both arrive together.
            _baoStopX = (bao.x + chuongStart - side * BlockGapX) / 2f;
            _chuongStopX = _baoStopX + side * BlockGapX;
            FreeSeat(Bao);
            if (!_mover.Place(Chuong, new Vector2(chuongStart, _floorY)) || !_mover.MoveTo(Chuong, _chuongStopX)
                || !_mover.MoveTo(Bao, _baoStopX))
            {
                Debug.LogWarning("[Day3ThiefFlow] The chase could not start; Chú Chương only speaks.");
                _mover.Stop(Bao);
                StartCatchDialogue();
                return;
            }

            _cutscene = _gameState?.EnterMode(GameMode.Cutscene, this);
            _phase = Phase.Chase;
            _timer = WalkTimeoutSeconds;
            Debug.Log($"[Day3ThiefFlow] Bảo runs from x {bao.x:0.00} to x {_baoStopX:0.00}; Chú Chương blocks him from x {chuongStart:0.00}.");
        }

        private void StartCatchDialogue()
        {
            ReleaseCutscene();
            _timer = 0f;
            _mover.Stop(Bao);
            _phase = Phase.CatchDialogue;
            DialogueStartResult result = _runner.StartDialogue(CatchDialogue, new DialogueContext(Bao, DialogueStartSource.EventDirector));
            if (result != DialogueStartResult.Started)
            {
                Debug.LogWarning($"[Day3ThiefFlow] '{CatchDialogue}' could not start ({result}); Bảo is taken away without it.");
                TakeAway();
            }
        }

        private void OnDialogueEnded(DialogueEndedArgs args)
        {
            if (_phase != Phase.CatchDialogue || args.Dialogue != CatchDialogue)
            {
                return;
            }

            TakeAway(); // also when aborted: the arrest already happened
        }

        // ---------- Chú Chương leads Bảo away ----------

        private void TakeAway()
        {
            _story.Set(StoryFlags.WalletRecovered, true);
            if (_story.Get(StoryFlags.HuyExposed))
            {
                FreeSeat(Huy);
                _mover.Stop(Huy);
                _mover.Remove(Huy);
            }

            FreeSeat(Bao);
            _phase = Phase.LeadingAway;
            bool chuongThere = _mover.TryGetPosition(Chuong, out _);
            if (!chuongThere || !_mover.MoveTo(Chuong, _exitX) || !_mover.MoveTo(Bao, _exitX))
            {
                RemoveIfPresent(Chuong);
                RemoveIfPresent(Bao);
                FinishLeading();
                return;
            }

            _cutscene = _gameState?.EnterMode(GameMode.Cutscene, this);
            _timer = WalkTimeoutSeconds;
        }

        private void OnArrived(NpcId npc)
        {
            if (_phase == Phase.Chase && npc == Chuong)
            {
                StartCatchDialogue(); // he blocked the way; Bảo stops where he is
                return;
            }

            if (_phase != Phase.LeadingAway || (npc != Chuong && npc != Bao))
            {
                return;
            }

            _mover.Remove(npc);
            if (!_mover.TryGetPosition(Chuong, out _) && !_mover.TryGetPosition(Bao, out _))
            {
                FinishLeading();
            }
        }

        private void FinishLeading()
        {
            _timer = 0f;
            _phase = Phase.Done;
            ReleaseCutscene();
        }

        private void RemoveIfPresent(NpcId npc)
        {
            if (_mover.TryGetPosition(npc, out _))
            {
                _mover.Stop(npc);
                _mover.Remove(npc);
            }
        }

        private void FreeSeat(NpcId npc)
        {
            SeatOccupant who = SeatOccupant.ForNpc(npc);
            if (_seats != null && _seats.TryGetSeatOf(who, out SeatId seat))
            {
                _seats.Release(seat, who);
            }
        }

        private void ReleaseCutscene()
        {
            _cutscene?.Dispose();
            _cutscene = null;
        }
    }
}
