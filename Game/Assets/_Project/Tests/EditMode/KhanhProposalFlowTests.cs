using System;
using System.Collections.Generic;
using System.Linq;
using CongQuaExpress.Core;
using CongQuaExpress.Dialogue;
using CongQuaExpress.NPC;
using CongQuaExpress.Systems;
using CongQuaExpress.Train;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace CongQuaExpress.Tests.EditMode
{
    /// <summary>
    /// Khánh's Ending 1 scene (GDD §9.1, staging by the user 2026-12-12): "Hãy cầu hôn cô ấy đi" → black screen → the player and Khánh
    /// placed near the girlfriend → the player stops at the edge, Khánh walks to her → the proposal dialogue (Khánh kneels on the
    /// "kneel_" nodes) → afterwards he stays beside her and both show a happy thought on a click. Real data, runner, seats and mover.
    /// </summary>
    public sealed class KhanhProposalFlowTests
    {
        private static readonly DialogueId Khanh = new DialogueId("D1_KHANH");
        private static readonly DialogueId Girlfriend = new DialogueId("D1_KHANH_GIRLFRIEND");
        private static readonly SeatId KhanhSeat = new SeatId("T3-05");
        private static readonly SeatId GirlSeat = new SeatId("T4-12");
        private static readonly SeatId NeighbourSeat = new SeatId("T4-11");
        private static readonly SeatOccupant Neighbour = SeatOccupant.ForNpc(new NpcId("BG_T4_11"));
        private const float KhanhX = 94f;
        private const float GirlX = 155.9f;
        private const float ViewY = 1.2f;

        private StoryState _story;
        private GameState _gameState;
        private MeritLedger _merit;
        private EventDirector _director;
        private DialogueRunner _runner;
        private View _view;
        private SeatRegistry _seats;
        private NpcMover _mover;
        private CameraOverrideStack _camera;
        private FakeStage _stage;
        private KhanhProposalFlow _flow;

        [SetUp]
        public void SetUp()
        {
            var tuning = AssetDatabase.LoadAssetAtPath<TuningConfig>("Assets/_Project/Data/TuningConfig.asset");
            _story = new StoryState();
            _gameState = new GameState(new InputLock());
            _merit = new MeritLedger(tuning.Merit);
            _director = new EventDirector(new ConditionEvaluator(_story));
            TextAsset[] assets = new[] { "D1_KHANH", "D1_KHANH_GIRLFRIEND", "D1_KHANH_PROPOSAL" }
                .Select(f => AssetDatabase.LoadAssetAtPath<TextAsset>($"Assets/_Project/Data/Dialogue/{f}.json")).ToArray();
            Assert.That(assets, Has.None.Null);
            DialogueLibrary library = DialogueLibrary.Build(DialogueLoader.CreateDefault(tuning.Merit), assets, out IReadOnlyList<DialogueIssue> issues);
            Assert.That(issues, Is.Empty, string.Join("\n", issues));
            _view = new View();
            _runner = new DialogueRunner(library, _gameState, _view, _story, new ConditionEvaluator(_story), _merit, _director.Commands);
            _director.BindDialogueRunner(_runner);

            _seats = new SeatRegistry(new[]
            {
                new KeyValuePair<SeatId, Vector2>(KhanhSeat, new Vector2(KhanhX, 0f)),
                new KeyValuePair<SeatId, Vector2>(GirlSeat, new Vector2(GirlX, 0f)),
                new KeyValuePair<SeatId, Vector2>(NeighbourSeat, new Vector2(GirlX - 1f, 0f)),
            });
            _seats.PlaceInitial(KhanhSeat, SeatOccupant.ForNpc(KhanhProposalFlow.Khanh), false);
            _seats.PlaceInitial(GirlSeat, SeatOccupant.ForNpc(KhanhProposalFlow.Girlfriend), false);
            _seats.PlaceInitial(NeighbourSeat, Neighbour, false);
            _mover = new NpcMover(() => 2f);
            _mover.Register(KhanhProposalFlow.Khanh, new Vector2(KhanhX, 0f), true);
            _mover.Register(KhanhProposalFlow.Girlfriend, new Vector2(GirlX, 0f), true);
            _camera = new CameraOverrideStack();
            _stage = new FakeStage();
            _flow = new KhanhProposalFlow(_director, _runner, _mover, _seats, _gameState, _stage, _camera,
                () => _runner.CurrentDialogueId == KhanhProposalFlow.ProposalDialogue ? _runner.CurrentNode?.Id : null, 0f, ViewY);
            _flow.IsBackgroundPassenger = npc => npc.Value.StartsWith("BG_", StringComparison.Ordinal);
        }

        [TearDown]
        public void TearDown()
        {
            _flow.Dispose();
            _runner.Dispose();
            _director.Dispose();
        }

        [Test]
        public void Proposal_FadesToTheGirlfriend_KhanhWalksOnAlone_KneelsAndStaysBesideHer()
        {
            AdviseKhanhToPropose();
            Assert.That(_story.Get(StoryFlags.KhanhProposalEnding), Is.True);
            Assert.That(_stage.PendingBlack, Is.Null, "the scene waits for the end of Khánh's dialogue");

            _director.Tick();
            Assert.That(_gameState.CurrentMode, Is.EqualTo(GameMode.Cutscene), "input is locked from the black screen on");
            Assert.That(_stage.PendingBlack, Is.Not.Null, "the screen fades to black first");
            Assert.That(_flow.IsRunning, Is.True);
            Assert.That(_flow.InProposalDialogue, Is.False, "Khánh is not with her yet");

            Run(ref _stage.PendingBlack);
            float khanhStart = GirlX - KhanhProposalFlow.KhanhStartFromGirlX;
            Assert.That(_seats.GetState(KhanhSeat), Is.EqualTo(SeatState.Free), "Khánh left his seat");
            Assert.That(_mover.TryGetPosition(KhanhProposalFlow.Khanh, out Vector2 khanh) ? khanh.x : float.NaN, Is.EqualTo(khanhStart).Within(0.001f),
                "Khánh comes from her left");
            Assert.That(_stage.PlayerPlacedAt, Is.EqualTo(khanhStart - KhanhProposalFlow.PlayerBehindKhanhX).Within(0.001f), "the player came with him");
            Assert.That(_camera.HasOverride, Is.True);
            Assert.That(_camera.Current.Center.x, Is.EqualTo(GirlX - KhanhProposalFlow.CameraFromGirlX).Within(0.001f));
            Assert.That(_camera.Current.Center.y, Is.EqualTo(ViewY));
            Assert.That(_stage.PlayerWalkTo, Is.Null, "nobody walks while the screen is black");

            Run(ref _stage.PendingFadeIn);
            Assert.That(_stage.PlayerWalkTo, Is.EqualTo(GirlX - KhanhProposalFlow.PlayerStopFromGirlX).Within(0.001f), "the player stops at the edge");
            Assert.That(_mover.IsMoving(KhanhProposalFlow.Khanh), Is.True, "Khánh walks with the player, pauses at the edge, then goes on alone");
            Assert.That(_runner.IsRunning, Is.False);

            for (int i = 0; i < 200 && !_runner.IsRunning; i++)
            {
                _mover.Tick(0.1f);
                _flow.Tick(0.1f);
            }

            Assert.That(_runner.CurrentDialogueId, Is.EqualTo(KhanhProposalFlow.ProposalDialogue), "the proposal starts when he reaches her");
            Assert.That(_flow.InProposalDialogue, Is.True);
            Assert.That(_mover.TryGetPosition(KhanhProposalFlow.Khanh, out khanh) ? khanh.x : float.NaN,
                Is.EqualTo(GirlX + KhanhProposalFlow.KneelGapX).Within(0.001f));
            Assert.That(_seats.GetState(GirlSeat), Is.EqualTo(SeatState.Free), "she stands up when he reaches her (user 2026-12-13)");

            int first = _view.Lines.Count - 1;
            var kneelingLines = new List<string>();
            while (_runner.IsRunning)
            {
                _flow.Tick(0.016f);
                if (_flow.IsKneeling)
                {
                    kneelingLines.Add(_view.Lines.Last().Text);
                }

                _view.RaiseAdvance();
            }

            Assert.That(_view.Lines.Skip(first).Select(l => l.Speaker + ": " + l.Text), Is.EqualTo(new[]
            {
                "Minh Anh: Khánh? Sao anh lại ở đây...",
                "Khánh: Em ơi, hãy nghe anh nói trước một điều đã.",
                "Minh Anh: Khánh à, thật ra... thật ra em sắp phải đi du học.",
                "Minh Anh: Em nghĩ chúng ta...",
                "Khánh: Không!",
                "Khánh: Anh không muốn ngăn em đi hay bắt em phải từ bỏ điều em muốn.",
                "Khánh: Nhưng anh càng không muốn để mất em.",
                "Khánh: Chúng ta hãy cùng thử cùng nhau tìm cách được không em?",
                "Khánh: Hãy lấy anh nhé, Minh Anh.",
                "NVC (nghĩ): (Chuyến tàu hôm nay đúng là không bình thường chút nào...)",
            }), "proposal lines per the user, 2026-12-12 + the closing thought");
            Assert.That(kneelingLines, Is.EqualTo(new[]
            {
                "Hãy lấy anh nhé, Minh Anh.",
                "(Chuyến tàu hôm nay đúng là không bình thường chút nào...)",
            }), "he kneels after offering his future, through her answer");

            // Afterwards, behind a black screen: the neighbour gives Khánh the seat, she sits down again (user 2026-12-13).
            Assert.That(_flow.Done, Is.False);
            Assert.That(_flow.InProposalDialogue, Is.False);
            Assert.That(_gameState.CurrentMode, Is.EqualTo(GameMode.Cutscene));
            Run(ref _stage.PendingBlack);
            Assert.That(_flow.IsKneeling, Is.False, "he stands up again");
            Assert.That(_stage.Kneeling, Is.False);
            Assert.That(_seats.GetOccupant(NeighbourSeat), Is.EqualTo(SeatOccupant.ForNpc(KhanhProposalFlow.Khanh)), "the neighbour gave him the seat");
            Assert.That(_seats.TryGetSeatOf(Neighbour, out _), Is.False);
            Assert.That(_mover.TryGetPosition(KhanhProposalFlow.Khanh, out khanh) ? khanh.x : float.NaN, Is.EqualTo(GirlX - 1f).Within(0.001f),
                "Khánh stands on the seat anchor, so he is drawn seated");
            Assert.That(_seats.GetOccupant(GirlSeat), Is.EqualTo(SeatOccupant.ForNpc(KhanhProposalFlow.Girlfriend)), "she sits on her own seat again");
            Assert.That(_stage.CoupleSeated, Is.True, "the two lean their heads together (user 2026-12-13)");
            Assert.That(_flow.KhanhSeatX, Is.EqualTo(GirlX - 1f).Within(0.001f), "the passenger drawn there moves off (user 2026-12-13)");
            Run(ref _stage.PendingFadeIn);

            Assert.That(_flow.Done, Is.True);
            Assert.That(_camera.HasOverride, Is.False, "the camera follows the player again");
            Assert.That(_gameState.CurrentMode, Is.EqualTo(GameMode.Gameplay));
            Assert.That(_merit.Breakdown.Select(e => e.Award), Is.EqualTo(new[] { MeritAwards.KhanhEnding1 }), "the scene adds no Merit of its own");

            Start(Khanh);
            Assert.That(_view.Lines.Last().Text, Is.EqualTo("(Hai người họ trông hạnh phúc ghê.)"));
            _view.RaiseAdvance();
            Assert.That(_runner.IsRunning, Is.False);
            Start(Girlfriend); // in a real run she was talked to before (her story is needed); the first start shows her first thought
            _runner.Abort();
            Start(Girlfriend);
            Assert.That(_view.Lines.Last().Text, Is.EqualTo("(Hai người họ trông hạnh phúc ghê.)"));
            _view.RaiseAdvance();
            Assert.That(_runner.IsRunning, Is.False);
        }

        [Test]
        public void Onlooker_IdleBeforeTheScene_StillWhileKhanhWalksOver_CheersFromTheProposalOn()
        {
            Assert.That(ProposalOnlooker.ModeFor(false, false, false), Is.EqualTo(ProposalOnlookerMode.Idle));
            Assert.That(ProposalOnlooker.ModeFor(true, false, false), Is.EqualTo(ProposalOnlookerMode.Still), "user: Base while Khánh comes over");
            Assert.That(ProposalOnlooker.ModeFor(true, true, false), Is.EqualTo(ProposalOnlookerMode.Cheer), "user: surprised / clapping on the proposal");
            Assert.That(ProposalOnlooker.ModeFor(false, false, true), Is.EqualTo(ProposalOnlookerMode.Cheer), "and it keeps repeating afterwards");
            Assert.That(ProposalOnlooker.ModeFor(true, false, false, true), Is.EqualTo(ProposalOnlookerMode.Admire),
                "Khánh took her seat behind the black screen: she stands and admires the couple (user 2026-12-13)");
            Assert.That(ProposalOnlooker.ModeFor(false, false, true, true), Is.EqualTo(ProposalOnlookerMode.Admire));
            Assert.That(ProposalOnlooker.StandXFor(154.9f, -1.7f), Is.EqualTo(153.2f).Within(0.001f), "left of the couple, between door and seat");
        }

        [Test]
        public void KhanhsPlace_IsTheStationNearTheEnd()
        {
            Start(Khanh);
            Choose("Sao anh lại đem hoa lên tàu vậy");
            AdvanceToChoices();
            Choose("Địa điểm...");
            AdvanceToChoices();
            Assert.That(_view.Lines.Any(l => l.Text == "Ở ga Đại học Quốc gia. Bọn tôi hẹn nhau lúc 3 giờ."), Is.True, "user 2026-12-12");
            Assert.That(_view.Lines.Any(l => l.Text.Contains("An Phú")), Is.False);
        }

        [Test]
        public void WithoutTheGirlfriendInTheScene_TheProposalPlaysAtOnce()
        {
            _mover.Remove(KhanhProposalFlow.Girlfriend);
            AdviseKhanhToPropose();
            _director.Tick();
            Assert.That(_stage.PendingBlack, Is.Null, "no staging");
            Assert.That(_runner.CurrentDialogueId, Is.EqualTo(KhanhProposalFlow.ProposalDialogue));
            while (_runner.IsRunning)
            {
                _view.RaiseAdvance();
            }

            Assert.That(_flow.Done, Is.True);
            Assert.That(_gameState.CurrentMode, Is.EqualTo(GameMode.Gameplay));
        }

        [Test]
        public void NeighbourSeat_IsTheNearestBackgroundPassengerSeat_WithinReach()
        {
            Func<NpcId, bool> background = npc => npc.Value.StartsWith("BG_", StringComparison.Ordinal);
            Assert.That(KhanhProposalFlow.TryFindNeighbourSeat(_seats, GirlSeat, background, out SeatId seat), Is.True);
            Assert.That(seat, Is.EqualTo(NeighbourSeat));
            Assert.That(KhanhProposalFlow.TryFindNeighbourSeat(_seats, GirlSeat, npc => false, out _), Is.False, "story NPCs never give the seat");
            _seats.Release(NeighbourSeat, Neighbour);
            Assert.That(KhanhProposalFlow.TryFindNeighbourSeat(_seats, GirlSeat, background, out _), Is.False, "a free seat is not a neighbour");
        }

        [Test]
        public void WithoutANeighbour_KhanhStaysStanding_AndSheSitsAgain()
        {
            _flow.IsBackgroundPassenger = null;
            AdviseKhanhToPropose();
            _director.Tick();
            Run(ref _stage.PendingBlack);
            Run(ref _stage.PendingFadeIn);
            for (int i = 0; i < 200 && !_runner.IsRunning; i++)
            {
                _mover.Tick(0.1f);
                _flow.Tick(0.1f);
            }

            while (_runner.IsRunning)
            {
                _view.RaiseAdvance();
            }

            Run(ref _stage.PendingBlack);
            Run(ref _stage.PendingFadeIn);
            Assert.That(_flow.Done, Is.True);
            Assert.That(_seats.GetOccupant(NeighbourSeat), Is.EqualTo(Neighbour));
            Assert.That(_seats.TryGetSeatOf(SeatOccupant.ForNpc(KhanhProposalFlow.Khanh), out _), Is.False, "Khánh stays standing beside her");
            Assert.That(_stage.CoupleSeated, Is.False, "no seated couple picture while he stands");
            Assert.That(_flow.KhanhSeatX, Is.Null, "no passenger has to move");
            Assert.That(_seats.GetOccupant(GirlSeat), Is.EqualTo(SeatOccupant.ForNpc(KhanhProposalFlow.Girlfriend)));
        }

        [Test]
        public void TheOpenEndingChoice_DoesNotStartTheScene()
        {
            AdviseKhanh("Thôi, đừng buồn");
            _director.Tick();
            Assert.That(_stage.PendingBlack, Is.Null);
            Assert.That(_flow.IsRunning, Is.False);
            Assert.That(_runner.IsRunning, Is.False);
        }

        private void AdviseKhanhToPropose() => AdviseKhanh("Hãy cầu hôn cô ấy đi");

        private void AdviseKhanh(string choice)
        {
            foreach (StoryFlagId flag in new[]
            {
                StoryFlags.KhanhProposalInfo, StoryFlags.KhanhConnected, StoryFlags.GfStudyAbroad, StoryFlags.GfBreakupIntent, StoryFlags.GfAskedBreakup,
            })
            {
                _story.Set(flag, true);
            }

            Start(Khanh);
            Choose("Tôi nghĩ anh nên biết một chuyện...");
            AdvanceToChoices();
            Choose(choice);
            AdvanceToChoices();
            Assert.That(_runner.IsRunning, Is.False);
        }

        private static void Run(ref Action pending)
        {
            Assert.That(pending, Is.Not.Null);
            Action action = pending;
            pending = null;
            action();
        }

        private void Start(DialogueId dialogue)
        {
            Assert.That(_runner.StartDialogue(dialogue, new DialogueContext(new NpcId("NPC_TEST"), DialogueStartSource.PlayerInteraction)),
                Is.EqualTo(DialogueStartResult.Started));
        }

        private void Choose(string text)
        {
            string[] choices = _view.Choices.Last();
            int index = Array.IndexOf(choices, text);
            Assert.That(index, Is.GreaterThanOrEqualTo(0), $"'{text}' in [{string.Join(" | ", choices)}]");
            _view.RaiseChoice(index);
        }

        private void AdvanceToChoices()
        {
            for (int i = 0; i < 100 && _runner.IsRunning && !_view.AwaitingChoice; i++)
            {
                _view.RaiseAdvance();
            }
        }

        private sealed class FakeStage : IKhanhProposalStage
        {
            public Action PendingBlack;
            public Action PendingFadeIn;

            public float? PlayerPlacedAt { get; private set; }

            public float? PlayerWalkTo { get; private set; }

            public bool Kneeling { get; private set; }

            public void FadeToBlack(Action done) => PendingBlack = done;

            public void FadeFromBlack(Action done) => PendingFadeIn = done;

            public void PlacePlayerStanding(float x) => PlayerPlacedAt = x;

            public void WalkPlayerTo(float x) => PlayerWalkTo = x;

            public void SetKhanhKneeling(bool kneeling) => Kneeling = kneeling;

            public bool CoupleSeated { get; private set; }

            public void SeatCouple() => CoupleSeated = true;
        }

        private sealed class View : IDialogueView
        {
            public event Action AdvanceRequested;

            public event Action<int> ChoiceSelected;

            public List<(string Speaker, string Text)> Lines { get; } = new List<(string, string)>();

            public List<string[]> Choices { get; } = new List<string[]>();

            public bool AwaitingChoice { get; private set; }

            public void ShowLine(string speaker, string text)
            {
                Lines.Add((speaker, text));
                AwaitingChoice = false;
            }

            public void ShowChoices(IReadOnlyList<string> choiceTexts)
            {
                Choices.Add(choiceTexts.ToArray());
                AwaitingChoice = true;
            }

            public void Hide()
            {
            }

            public void RaiseAdvance() => AdvanceRequested?.Invoke();

            public void RaiseChoice(int index) => ChoiceSelected?.Invoke(index);
        }
    }
}
