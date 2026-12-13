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

        /// <summary>Khánh's kneeling pose on / off (greybox until kneel art exists).</summary>
        void SetKhanhKneeling(bool kneeling);
    }

    /// <summary>
    /// Ending 1 of Khánh's story (GDD §9.1; staging by the user, 2026-12-12). The choice "Hãy cầu hôn cô ấy đi" runs the deferred command
    /// <see cref="CommandIds.KhanhPropose"/>, so after Khánh's dialogue has ended:
    /// <list type="number">
    /// <item>The screen fades to black (Cutscene mode). Behind it Khánh leaves his seat and the player stands up; both are placed a few
    /// units to the left of the girlfriend (they walked over together). The camera is fixed on her.</item>
    /// <item>The screen fades in; the player and Khánh walk together to the edge of the view and stop there for a beat
    /// (<see cref="PauseSeconds"/>); then Khánh alone goes on, past her, and stops on her right so he does not cover her neighbour (user, 2026-12-12).</item>
    /// <item>When Khánh reaches her, <see cref="ProposalDialogue"/> plays (GDD §9.1 lines). While a node whose id starts with
    /// <see cref="KneelNodePrefix"/> is on screen, Khánh kneels.</item>
    /// <item>Afterwards Khánh stays standing beside her; the camera follows the player again. No station cost (the advice already cost 1).</item>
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

        /// <summary>Where Khánh stops, from the girlfriend (PROPOSED).</summary>
        public const float KneelGapX = 0.9f;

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
            Done,
        }

        /// <summary>True from the black screen until the proposal dialogue has ended.</summary>
        public bool IsRunning => _phase != Phase.Idle && _phase != Phase.Done;

        /// <summary>True once the proposal scene has played.</summary>
        public bool Done => _phase == Phase.Done;

        /// <summary>True while the proposal dialogue itself is on screen (Khánh has reached her).</summary>
        public bool InProposalDialogue => _phase == Phase.Dialogue;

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
            SetKneeling(false);
            ReleaseCamera();
            ReleaseCutscene();
            _timer = 0f;
            _phase = Phase.Done;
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
