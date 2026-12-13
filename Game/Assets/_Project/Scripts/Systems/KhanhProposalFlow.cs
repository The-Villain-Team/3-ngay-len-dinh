using System;
using CongQuaExpress.Core;
using CongQuaExpress.Dialogue;
using CongQuaExpress.NPC;
using CongQuaExpress.Train;
using UnityEngine;

namespace CongQuaExpress.Systems
{
    /// <summary>
    /// What <see cref="KhanhProposalFlow"/> needs from the scene (the story host implements it; tests use a fake).
    /// </summary>
    public interface IKhanhProposalStage
    {
        /// <summary>Darkens the screen, then calls <paramref name="done"/> (the screen stays black).</summary>
        void FadeToBlack(Action done);

        /// <summary>Fades from black to the game, then calls <paramref name="done"/>.</summary>
        void FadeFromBlack(Action done);

        /// <summary>The player stands at <paramref name="x"/> at once (a held seat is released).</summary>
        void PlacePlayerStanding(float x);

        /// <summary>Scripted walk of the player to <paramref name="x"/> (works during a cutscene or dialogue).</summary>
        void WalkPlayerTo(float x);

        /// <summary>
        /// Khánh's kneeling pose on / off (art <c>NPC_KHANH_Stand_Kneel</c>, team feedback 2026-12-13); while he kneels the girlfriend
        /// shows her moved reaction (<c>NPC_KHANH_GIRLFRIEND_Stand_Moved</c>).
        /// </summary>
        void SetKhanhKneeling(bool kneeling);

        /// <summary>
        /// Both sit side by side after the proposal: from now on, while both are seated, one picture of the two leaning their heads
        /// together (art <c>NPC_KHANH_Sit_Couple</c>, user 2026-12-13) replaces their two seated sprites.
        /// </summary>
        void SeatCouple();
    }

    /// <summary>
    /// Ending 1 of Khánh's story (GDD §9.1; staging by the user, 2026-12-12). The choice "Hãy cầu hôn cô ấy đi" runs the deferred command
    /// <see cref="CommandIds.KhanhPropose"/>, so after Khánh's dialogue has ended:
    /// <list type="number">
    /// <item>The screen fades to black (Cutscene mode). Behind it Khánh leaves his seat and the player stands up; both are placed a few
    /// units to the left of the girlfriend (they walked over together). The camera is fixed on her.</item>
    /// <item>The screen fades in; the player and Khánh walk together to the edge of the view and stop there for a beat
    /// (<see cref="PauseSeconds"/>); then Khánh alone goes on, past her, and stops on her right so he does not cover her neighbour (user, 2026-12-12).</item>
    /// <item>When Khánh reaches her, she stands up (her seat is released, so <see cref="NpcSeatPose"/> shows her standing; user
    /// 2026-12-13) and <see cref="ProposalDialogue"/> plays (GDD §9.1 lines). While a node whose id starts with
    /// <see cref="KneelNodePrefix"/> is on screen, Khánh kneels and she is moved.</item>
    /// <item>Afterwards (user 2026-12-13, PROPOSED staging): the screen fades to black; the background passenger on the seat next to
    /// hers (<see cref="IsBackgroundPassenger"/>, within <see cref="NeighbourSeatMaxDistance"/>) leaves it to Khánh, who sits there,
    /// and she sits on her own seat again, the two leaning their heads together (<see cref="IKhanhProposalStage.SeatCouple"/>); the screen fades in. Without such a neighbour Khánh stays standing beside her. The camera
    /// follows the player again. No station cost (the advice already cost 1).</item>
    /// </list>
    /// Without both NPCs in the scene the dialogue plays at once, without staging. Distances are PROPOSED. The NPC mover has one speed, so
    /// Khánh "runs" at walking speed. Plain C#, built and ticked by <see cref="StorySystemsHost"/>.
    /// </summary>
    public sealed class KhanhProposalFlow : IDisposable
    {
        public static readonly NpcId Khanh = NpcIds.Of(NpcIds.Khanh);
        public static readonly NpcId Girlfriend = NpcIds.Of(NpcIds.KhanhGirlfriend);
        public static readonly DialogueId ProposalDialogue = new DialogueId("D1_KHANH_PROPOSAL");

        /// <summary>Proposal nodes during which Khánh kneels.</summary>
        public const string KneelNodePrefix = "kneel_";

        /// <summary>
        /// Where Khánh stops, from the girlfriend (PROPOSED). 1.7 so his "Không!" stop-hand and the ring box end in front of her, not on
        /// her face (user 2026-12-13; was 0.9, then 1.3).
        /// </summary>
        public const float KneelGapX = 1.7f;

        /// <summary>Where the player stops, from the girlfriend: the edge of the view (PROPOSED).</summary>
        public const float PlayerStopFromGirlX = 6.2f;

        /// <summary>Where Khánh appears after the black screen, from the girlfriend (just outside the view; PROPOSED).</summary>
        public const float KhanhStartFromGirlX = 9f;

        /// <summary>The player appears this far behind Khánh (PROPOSED).</summary>
        public const float PlayerBehindKhanhX = 0.8f;

        /// <summary>The fixed camera centre, from the girlfriend toward the newcomers (PROPOSED).</summary>
        public const float CameraFromGirlX = 2.3f;

        /// <summary>How long Khánh and the player stand still at the edge before Khánh goes on alone (PROPOSED).</summary>
        public const float PauseSeconds = 1.2f;

        /// <summary>Farthest seat anchor (units) from the girlfriend's seat that counts as the seat next to hers (PROPOSED).</summary>
        public const float NeighbourSeatMaxDistance = 1.5f;

        private const float WalkTimeoutSeconds = 12f;

        private readonly IDialogueRunner _runner;
        private readonly INpcMover _mover;
        private readonly SeatRegistry _seats;
        private readonly IGameState _gameState;
        private readonly IKhanhProposalStage _stage;
        private readonly ICameraOverride _camera;
        private readonly Func<string> _currentNodeId;
        private readonly float _floorY;
        private readonly float _viewCenterY;

        private Phase _phase;
        private float _timer;
        private float _khanhStopX;
        private float _khanhPauseX;
        private bool _kneeling;
        private bool _staged;
        private SeatId _girlSeat;
        private bool _hasGirlSeat;
        private GameModeHandle _cutscene;
        private IDisposable _cameraHandle;

        public KhanhProposalFlow(EventDirector director, IDialogueRunner runner, INpcMover mover, SeatRegistry seats, IGameState gameState,
            IKhanhProposalStage stage, ICameraOverride camera, Func<string> currentNodeId, float floorY, float viewCenterY)
        {
            if (director == null)
            {
                throw new ArgumentNullException(nameof(director));
            }

            _runner = runner ?? throw new ArgumentNullException(nameof(runner));
            _mover = mover ?? throw new ArgumentNullException(nameof(mover));
            _gameState = gameState ?? throw new ArgumentNullException(nameof(gameState));
            _stage = stage ?? throw new ArgumentNullException(nameof(stage));
            _seats = seats;
            _camera = camera;
            _currentNodeId = currentNodeId ?? (() => null);
            _floorY = floorY;
            _viewCenterY = viewCenterY;
            director.RegisterDeferredCommand(new CommandId(CommandIds.KhanhPropose), _ => Begin(), true);
            _runner.DialogueEnded += OnDialogueEnded;
            _mover.Arrived += OnArrived;
        }

        private enum Phase
        {
            Idle,
            FadingOut,
            FadingIn,
            WalkingTogether,
            Pausing,
            Walking,
            Dialogue,
            Reseating,
            Done,
        }

        /// <summary>
        /// Tells whether an NPC on a seat is a background passenger who may give the seat next to the girlfriend to Khánh after the
        /// proposal (the host: <c>SeatSystemHost.IsBackgroundPassenger</c>). Null = no one gives a seat; Khánh stays standing.
        /// </summary>
        public Func<NpcId, bool> IsBackgroundPassenger { get; set; }

        /// <summary>True from the black screen until the proposal dialogue has ended.</summary>
        public bool IsRunning => _phase != Phase.Idle && _phase != Phase.Done;

        /// <summary>True once the proposal scene has played.</summary>
        public bool Done => _phase == Phase.Done;

        /// <summary>True while the proposal dialogue itself is on screen (Khánh has reached her).</summary>
        public bool InProposalDialogue => _phase == Phase.Dialogue;

        /// <summary>
        /// Anchor x of the seat the neighbour gave Khánh after the proposal; null while he has none. The passenger drawn on that seat
        /// (<see cref="NPC.ProposalOnlooker"/>, the shy girl) moves off it and stands beside the couple (user 2026-12-13).
        /// </summary>
        public float? KhanhSeatX { get; private set; }

        /// <summary>True while Khánh kneels (tests).</summary>
        public bool IsKneeling => _kneeling;

        /// <summary>Where Khánh stops beside the girlfriend; NaN before the scene.</summary>
        public float KhanhStopX => _phase == Phase.Idle ? float.NaN : _khanhStopX;

        public void Dispose()
        {
            _runner.DialogueEnded -= OnDialogueEnded;
            _mover.Arrived -= OnArrived;
            ReleaseCamera();
            ReleaseCutscene();
        }

        public void Tick(float deltaTime)
        {
            if (_phase == Phase.Dialogue)
            {
                string node = _currentNodeId();
                SetKneeling(node != null && node.StartsWith(KneelNodePrefix, StringComparison.Ordinal));
                return;
            }

            if (_timer <= 0f || !(deltaTime > 0f))
            {
                return;
            }

            if (_phase == Phase.WalkingTogether)
            {
                _timer -= deltaTime;
                if (_timer <= 0f)
                {
                    _mover.Stop(Khanh);
                    _mover.Place(Khanh, new Vector2(_khanhPauseX, _floorY));
                    StartPause();
                }

                return;
            }

            if (_phase == Phase.Pausing)
            {
                _timer -= deltaTime;
                if (_timer <= 0f)
                {
                    WalkOnAlone();
                }

                return;
            }

            if (_phase != Phase.Walking)
            {
                return;
            }

            _timer -= deltaTime;
            if (_timer <= 0f)
            {
                Debug.LogWarning("[KhanhProposal] Khánh's walk timed out; he is placed beside the girlfriend.");
                _mover.Stop(Khanh);
                _mover.Place(Khanh, new Vector2(_khanhStopX, _floorY));
                StartProposal();
            }
        }

        /// <summary>
        /// Dev panel (user 2026-12-13): plays the scene at once, as if the player had just advised the proposal, but without the advice
        /// dialogue, its flags or Merit. Once per scene load (false when it already played or is playing; replay = restart the scene).
        /// </summary>
        public bool StartForDebug()
        {
            if (_phase != Phase.Idle || _runner.IsRunning)
            {
                return false;
            }

            Begin();
            return true;
        }

        private void Begin()
        {
            if (_phase != Phase.Idle)
            {
                return;
            }

            if (!_mover.TryGetPosition(Khanh, out _) || !_mover.TryGetPosition(Girlfriend, out _))
            {
                Debug.LogWarning("[KhanhProposal] Khánh or the girlfriend is not in the scene; the proposal plays without staging.");
                StartProposal();
                return;
            }

            _cutscene = _gameState.EnterMode(GameMode.Cutscene, this);
            _phase = Phase.FadingOut;
            _stage.FadeToBlack(OnBlack);
        }

        private void OnBlack()
        {
            if (_phase != Phase.FadingOut)
            {
                return;
            }

            if (!_mover.TryGetPosition(Khanh, out _) || !_mover.TryGetPosition(Girlfriend, out Vector2 girl))
            {
                _phase = Phase.FadingIn;
                _stage.FadeFromBlack(StartProposal);
                return;
            }

            // They always come from her left (inside the view); Khánh walks past her and stops on her right, so he does not cover the
            // NPC beside her (user, 2026-12-12).
            const float side = -1f;
            _staged = true;
            _khanhStopX = girl.x + KneelGapX;
            _khanhPauseX = girl.x + side * (PlayerStopFromGirlX - PlayerBehindKhanhX);
            float khanhStart = girl.x + side * KhanhStartFromGirlX;
            FreeSeat(Khanh);
            _mover.Stop(Khanh);
            _mover.Place(Khanh, new Vector2(khanhStart, _floorY));
            _stage.PlacePlayerStanding(khanhStart + side * PlayerBehindKhanhX);
            ReleaseCamera();
            _cameraHandle = _camera?.Push(new CameraView(new Vector2(girl.x + side * CameraFromGirlX, _viewCenterY)), this);
            _phase = Phase.FadingIn;
            _stage.FadeFromBlack(() => OnVisible(girl.x + side * PlayerStopFromGirlX));
            Debug.Log($"[KhanhProposal] Staged at the girlfriend (x {girl.x:0.00}): Khánh from x {khanhStart:0.00} to x {_khanhStopX:0.00}.");
        }

        private void OnVisible(float playerStopX)
        {
            if (_phase != Phase.FadingIn)
            {
                return;
            }

            _stage.WalkPlayerTo(playerStopX);
            if (!_mover.MoveTo(Khanh, _khanhPauseX))
            {
                _mover.Place(Khanh, new Vector2(_khanhPauseX, _floorY));
                StartPause();
                return;
            }

            _phase = Phase.WalkingTogether;
            _timer = WalkTimeoutSeconds;
        }

        private void StartPause()
        {
            _phase = Phase.Pausing;
            _timer = PauseSeconds;
        }

        private void WalkOnAlone()
        {
            if (!_mover.MoveTo(Khanh, _khanhStopX))
            {
                _mover.Place(Khanh, new Vector2(_khanhStopX, _floorY));
                StartProposal();
                return;
            }

            _phase = Phase.Walking;
            _timer = WalkTimeoutSeconds;
        }

        private void OnArrived(NpcId npc)
        {
            if (npc != Khanh)
            {
                return;
            }

            if (_phase == Phase.WalkingTogether)
            {
                StartPause();
            }
            else if (_phase == Phase.Walking)
            {
                StartProposal();
            }
        }

        private void StartProposal()
        {
            if (_phase == Phase.Dialogue || _phase == Phase.Done)
            {
                return;
            }

            _timer = 0f;
            ReleaseCutscene(); // the dialogue holds its own mode
            _phase = Phase.Dialogue;
            StandGirlUp();
            DialogueStartResult result = _runner.StartDialogue(ProposalDialogue, new DialogueContext(Khanh, DialogueStartSource.EventDirector));
            if (result != DialogueStartResult.Started)
            {
                Debug.LogWarning($"[KhanhProposal] '{ProposalDialogue}' could not start ({result}).");
                Finish();
            }
        }

        private void OnDialogueEnded(DialogueEndedArgs args)
        {
            if (_phase == Phase.Dialogue && args.Dialogue == ProposalDialogue)
            {
                Finish(); // also when aborted: Khánh stays beside her either way
            }
        }

        private void Finish()
        {
            _timer = 0f;
            if (_staged && _phase == Phase.Dialogue)
            {
                // Behind a black screen: kneel ends, the neighbour gives Khánh the seat, she sits down again (user 2026-12-13).
                _phase = Phase.Reseating;
                _cutscene = _gameState.EnterMode(GameMode.Cutscene, this);
                _stage.FadeToBlack(OnReseatBlack);
                return;
            }

            SetKneeling(false);
            SeatGirlAgain();
            Complete();
        }

        private void OnReseatBlack()
        {
            if (_phase != Phase.Reseating)
            {
                return;
            }

            SetKneeling(false);
            bool khanhSits = GiveKhanhTheNeighbourSeat();
            SeatGirlAgain();
            if (khanhSits)
            {
                _stage.SeatCouple();
            }

            ReleaseCamera();
            _stage.FadeFromBlack(Complete);
        }

        private void Complete()
        {
            ReleaseCamera();
            ReleaseCutscene();
            _phase = Phase.Done;
        }

        /// <summary>She stands up when Khánh reaches her: her seat is released and remembered.</summary>
        private void StandGirlUp()
        {
            SeatOccupant girl = SeatOccupant.ForNpc(Girlfriend);
            if (_seats != null && _seats.TryGetSeatOf(girl, out SeatId seat) && _seats.Release(seat, girl) == SeatRequestResult.Accepted)
            {
                _girlSeat = seat;
                _hasGirlSeat = true;
            }
        }

        private void SeatGirlAgain()
        {
            if (!_hasGirlSeat || _seats == null)
            {
                return;
            }

            _hasGirlSeat = false;
            if (_seats.PlaceInitial(_girlSeat, SeatOccupant.ForNpc(Girlfriend), false) != SeatRequestResult.Accepted)
            {
                Debug.LogWarning($"[KhanhProposal] The girlfriend could not sit on {_girlSeat} again ({_seats.GetState(_girlSeat)}); she stays standing.");
            }
        }

        /// <summary>The background passenger on the seat next to hers leaves it; Khánh sits there. False when there is no such seat.</summary>
        private bool GiveKhanhTheNeighbourSeat()
        {
            if (!_hasGirlSeat || _seats == null || IsBackgroundPassenger == null
                || !TryFindNeighbourSeat(_seats, _girlSeat, IsBackgroundPassenger, out SeatId seat))
            {
                Debug.Log("[KhanhProposal] No background passenger next to the girlfriend: Khánh stays standing beside her.");
                return false;
            }

            SeatOccupant passenger = _seats.GetOccupant(seat);
            SeatOccupant khanh = SeatOccupant.ForNpc(Khanh);
            if (_seats.Release(seat, passenger) != SeatRequestResult.Accepted
                || _seats.PlaceInitial(seat, khanh, false) != SeatRequestResult.Accepted
                || !_seats.TryGetAnchorPosition(seat, out Vector2 anchor))
            {
                Debug.LogWarning($"[KhanhProposal] Khánh could not take seat {seat}; he stays standing.");
                return false;
            }

            _mover.Stop(Khanh);
            _mover.Place(Khanh, new Vector2(anchor.x, _floorY));
            KhanhSeatX = anchor.x;
            Debug.Log($"[KhanhProposal] {passenger} gave seat {seat} to Khánh.");
            return true;
        }

        /// <summary>
        /// Pure rule (tests): the seat nearest to <paramref name="girlSeat"/> (anchor within <see cref="NeighbourSeatMaxDistance"/>, not
        /// hers) occupied by an NPC for which <paramref name="isBackground"/> holds.
        /// </summary>
        public static bool TryFindNeighbourSeat(SeatRegistry seats, SeatId girlSeat, Func<NpcId, bool> isBackground, out SeatId found)
        {
            found = default;
            if (seats == null || isBackground == null || !seats.TryGetAnchorPosition(girlSeat, out Vector2 home))
            {
                return false;
            }

            float best = float.PositiveInfinity;
            foreach (SeatId seat in seats.Seats)
            {
                if (seat == girlSeat || seats.GetState(seat) != SeatState.OccupiedByNpc || !seats.TryGetAnchorPosition(seat, out Vector2 at))
                {
                    continue;
                }

                float distance = Vector2.Distance(at, home);
                SeatOccupant occupant = seats.GetOccupant(seat);
                if (distance <= NeighbourSeatMaxDistance && distance < best && isBackground(occupant.Npc))
                {
                    best = distance;
                    found = seat;
                }
            }

            return !float.IsPositiveInfinity(best);
        }

        private void SetKneeling(bool kneeling)
        {
            if (_kneeling == kneeling)
            {
                return;
            }

            _kneeling = kneeling;
            _stage.SetKhanhKneeling(kneeling);
        }

        private void FreeSeat(NpcId npc)
        {
            SeatOccupant who = SeatOccupant.ForNpc(npc);
            if (_seats != null && _seats.TryGetSeatOf(who, out SeatId seat))
            {
                _seats.Release(seat, who);
            }
        }

        private void ReleaseCamera()
        {
            _cameraHandle?.Dispose();
            _cameraHandle = null;
        }

        private void ReleaseCutscene()
        {
            _cutscene?.Dispose();
            _cutscene = null;
        }
    }
}
