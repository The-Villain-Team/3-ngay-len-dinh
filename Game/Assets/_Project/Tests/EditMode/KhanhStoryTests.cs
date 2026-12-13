using System;
using System.Collections.Generic;
using System.Linq;
using CongQuaExpress.Core;
using CongQuaExpress.Dialogue;
using CongQuaExpress.Systems;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace CongQuaExpress.Tests.EditMode
{
    /// <summary>
    /// P1-34 / P1-35 Khánh and his girlfriend through the real loader and the real runner (GDD §8.8, §8.9, text verbatim): information
    /// flags, the confirmation branch, the connection option (four facts; <c>D1_KHANH_CONNECTED</c> set by the girlfriend's confirmation,
    /// PROPOSED reading of ST-01), and the two ending choices with their flags and Merit (DL-214; values from the shared config).
    /// </summary>
    public sealed class KhanhStoryTests
    {
        private static readonly DialogueId Khanh = new DialogueId("D1_KHANH");
        private static readonly DialogueId Girlfriend = new DialogueId("D1_KHANH_GIRLFRIEND");
        private const string Tell = "Tôi nghĩ anh nên biết một chuyện...";

        private TuningConfig _tuning;
        private StoryState _story;
        private MeritLedger _merit;
        private EventDirector _director;
        private DialogueRunner _runner;
        private RecordingView _view;
        private List<string> _thoughts;

        [SetUp]
        public void SetUp()
        {
            _tuning = AssetDatabase.LoadAssetAtPath<TuningConfig>("Assets/_Project/Data/TuningConfig.asset");
            _story = new StoryState();
            _merit = new MeritLedger(_tuning.Merit);
            _director = new EventDirector(new ConditionEvaluator(_story));
            _thoughts = new List<string>();
            _director.RegisterDeferredCommand(new CommandId(CommandIds.ShowThought), _thoughts.Add, false);
            DialogueLibrary library = DialogueLibrary.Build(DialogueLoader.CreateDefault(_tuning.Merit), new[]
            {
                AssetDatabase.LoadAssetAtPath<TextAsset>("Assets/_Project/Data/Dialogue/D1_KHANH.json"),
                AssetDatabase.LoadAssetAtPath<TextAsset>("Assets/_Project/Data/Dialogue/D1_KHANH_GIRLFRIEND.json"),
            }, out IReadOnlyList<DialogueIssue> issues);
            Assert.That(issues, Is.Empty, string.Join("\n", issues));
            _view = new RecordingView();
            _runner = new DialogueRunner(library, new GameState(new InputLock()), _view, _story, new ConditionEvaluator(_story), _merit,
                _director.Commands);
            _director.BindDialogueRunner(_runner);
        }

        [TearDown]
        public void TearDown()
        {
            _runner.Dispose();
            _director.Dispose();
        }

        [Test]
        public void Khanh_FirstChoices_AndTheDismissiveBranch_EndWithoutInformation()
        {
            Start(Khanh);
            Assert.That(_view.Choices.Last(), Is.EqualTo(new[] { "Không được đem hoa lên tàu.", "Sao anh lại đem hoa lên tàu vậy", "Investigate" }));
            Assert.That(_runner.CurrentNode.ClickOutsideToLeave, Is.True, "DL-506: a click outside leaves");

            Choose("Không được đem hoa lên tàu.");
            Assert.That(_view.Lines.Last().Speaker, Is.EqualTo("NVC"));
            AdvanceToChoices();
            Assert.That(_view.Choices.Last(), Is.EqualTo(new[] { "Tôi không quan tâm", "Có dịp gì quan trọng sao?", "Investigate" }), "Investigate in every menu (DL-501)");
            Choose("Tôi không quan tâm");
            AdvanceToEnd();

            Assert.That(StoryFlags.CreatePrototype1Catalog().Where(f => !f.IsComposite).Any(f => _story.Get(f.Id)), Is.False);
        }

        [Test]
        public void Khanh_TimeAndPlace_SetTheirFlags_AndReturnToTheMenu()
        {
            Start(Khanh);
            Choose("Sao anh lại đem hoa lên tàu vậy");
            AdvanceToChoices();
            Choose("Thời gian...");
            Assert.That(_story.Get(StoryFlags.KhanhProposalInfo), Is.True);
            AdvanceToChoices();
            Assert.That(_view.Choices.Last().Contains("Địa điểm..."), Is.True, "back to the menu");

            Choose("Địa điểm...");
            Assert.That(_story.Get(StoryFlags.KhanhMeetingInfo), Is.True);
            Assert.That(_story.Get(StoryFlags.KhanhStoryDiscovered), Is.True, "composite flag (DL-123)");
            AdvanceToChoices();
            Assert.That(_view.Choices.Last().Contains(Tell), Is.False, "the connection needs both sides");
            Choose("Chúc may mắn");
            AdvanceToEnd();
        }

        [Test]
        public void Girlfriend_StudyAbroadBranch_SetsBothFlags_WithFollowUps()
        {
            Start(Girlfriend);
            Assert.That(_view.Choices.Last(), Is.EqualTo(new[] { "Chào bạn...", "Bạn có chuyện gì buồn à?", "Bạn có tin vào tình yêu sét đánh không?", "Investigate" }));
            Choose("Bạn có chuyện gì buồn à?");
            AdvanceToChoices();

            Assert.That(_view.Choices.Last(), Is.EqualTo(new[] { "Bạn đã nói chuyện này với anh ấy chưa?", "Bạn có thật sự muốn chia tay không?", "Cầu vồng", "Vậy thôi..", "Investigate" }));
            Assert.That(_runner.CurrentNode.ClickOutsideToLeave, Is.False, "DL-508: this menu must be answered");
            Assert.That(_runner.RequestLeave(), Is.False);
            Assert.That(_runner.IsRunning, Is.True);
            Assert.That(_story.Get(StoryFlags.GfStudyAbroad), Is.True);
            Assert.That(_story.Get(StoryFlags.GfBreakupIntent), Is.True);
            Assert.That(_story.Get(StoryFlags.GfStoryDiscovered), Is.True);
            Assert.That(_story.Get(StoryFlags.KhanhConnected), Is.False, "not connected without Khánh's appointment");
        }

        [Test]
        public void Girlfriend_Rainbow_ComfortsHer_ThenOffersTheRemainingFollowUps()
        {
            Start(Girlfriend);
            Choose("Bạn có chuyện gì buồn à?");
            AdvanceToChoices();
            int linesBefore = _view.Lines.Count;
            Choose("Cầu vồng");
            AdvanceToChoices();

            var lines = _view.Lines.Skip(linesBefore).Select(l => l.Speaker + ": " + l.Text).ToList();
            Assert.That(lines, Is.EqualTo(new[]
            {
                "NVC: Đừng buồn nhé bởi vì..",
                "NVC: Muốn có những ngày cầu vồng phải có những ngày mưa nặng hạt",
                "Bạn gái: Mình... cảm ơn nhé",
            }));
            Assert.That(_view.Choices.Last(), Is.EqualTo(new[] { "Bạn đã nói chuyện này với anh ấy chưa?", "Bạn có thật sự muốn chia tay không?", "Vậy thôi..", "Investigate" }));
            Leave();
        }

        [Test]
        public void Girlfriend_FollowUps_ReturnToTheSameMenu_WithTheRemainingOnes_UntilVayThoi()
        {
            // DL-514 (user, 2026-11-26): after one of the three follow-ups, back to that menu (not to the start) without the picked
            // ones; "Vậy thôi.." ends the talk.
            Start(Girlfriend);
            Choose("Bạn có chuyện gì buồn à?");
            AdvanceToChoices();

            Choose("Bạn đã nói chuyện này với anh ấy chưa?");
            AdvanceToChoices();
            Assert.That(_view.Choices.Last(), Is.EqualTo(new[] { "Bạn có thật sự muốn chia tay không?", "Cầu vồng", "Vậy thôi..", "Investigate" }));

            Choose("Cầu vồng");
            AdvanceToChoices();
            Assert.That(_view.Choices.Last(), Is.EqualTo(new[] { "Bạn có thật sự muốn chia tay không?", "Vậy thôi..", "Investigate" }));

            Choose("Bạn có thật sự muốn chia tay không?");
            AdvanceToChoices();
            Assert.That(_view.Choices.Last(), Is.EqualTo(new[] { "Vậy thôi..", "Investigate" }));

            int linesBefore = _view.Lines.Count;
            Choose("Vậy thôi..");
            AdvanceToEnd();
            Assert.That(_view.Lines.Count, Is.EqualTo(linesBefore), "\"Vậy thôi..\" ends the talk at once");
            Assert.That(_runner.IsRunning, Is.False);
        }

        [TestCase("Bạn có thật sự muốn chia tay không?", "Mình không biết nữa.")]
        [TestCase("Bạn đã nói chuyện này với anh ấy chưa?", "Chưa.")]
        public void Girlfriend_FollowUp_PlayerSaysTheQuestionFirst(string question, string answerStart)
        {
            Start(Girlfriend);
            Choose("Bạn có chuyện gì buồn à?");
            AdvanceToChoices();
            int linesBefore = _view.Lines.Count;
            Choose(question);
            Advance();

            var lines = _view.Lines.Skip(linesBefore).ToList();
            Assert.That(lines[0].Speaker + ": " + lines[0].Text, Is.EqualTo("NVC: " + question), "the player asks first (user, 2026-11-25)");
            Assert.That(lines[1].Speaker, Is.EqualTo("Minh Anh"));
            Assert.That(lines[1].Text.StartsWith(answerStart), Is.True);
        }

        [Test]
        public void ClickDialogues_NeverOpenWithTheNpcSpeaking()
        {
            // User, 2026-11-25: a click on an NPC opens with the player's own thought; the NPC speaks only after a choice.
            // User, 2026-12-13 (DL-607): Minh Anh's window thought is removed; her click opens with her own short line instead.
            for (int i = 0; i < 3; i++)
            {
                Start(Khanh);
                Assert.That(_view.Lines.Last().Speaker, Is.EqualTo("NVC (nghĩ)"), $"{Khanh} start #{i + 1}");
                Leave();
                Start(Girlfriend);
                Assert.That(_view.Lines.Last(), Is.EqualTo(("Minh Anh", "Hả... bạn gọi mình à?")), $"{Girlfriend} start #{i + 1}");
                Leave();
            }
        }

        [Test]
        public void Girlfriend_FlirtTwice_SecondTimeShowsOnlyAThought()
        {
            const string Flirt = "Bạn có tin vào tình yêu sét đánh không?";
            Start(Girlfriend);
            Choose(Flirt);
            Assert.That(_story.Get(StoryFlags.GfFlirtRejected), Is.True, "DL-504: the first attempt is turned down");
            AdvanceToChoices();
            Assert.That(_view.Lines.Any(l => l.Text == "Xin lỗi nha, mình có bạn trai rồi"), Is.True, "shortened line (user, 2026-11-25)");
            Assert.That(_view.Choices.Last().Count(c => c == Flirt), Is.EqualTo(1), "the line is still offered once");

            int linesBefore = _view.Lines.Count;
            Choose(Flirt);
            AdvanceToChoices();
            var repeat = _view.Lines.Skip(linesBefore).ToList();
            Assert.That(repeat[0].Speaker, Is.EqualTo("NVC (nghĩ)"), "only a thought, no new exchange");
            Assert.That(repeat[0].Text, Is.EqualTo("(Thôi, giữ lại chút liêm sỉ cuối cùng đi)"), "shortened thought (user, 2026-11-25)");
            Assert.That(repeat.Any(l => l.Speaker == "NVC" || l.Text.StartsWith("Xin lỗi nha")), Is.False, "the rejection is not replayed");
        }

        [Test]
        public void Girlfriend_SadTopic_ConnectsTheStory_OnlyAfterKhanhsAppointment()
        {
            Start(Girlfriend);
            Choose("Bạn có chuyện gì buồn à?");
            AdvanceToChoices();
            Assert.That(_story.Get(StoryFlags.GfMeetingInfo), Is.True);
            Assert.That(_story.Get(StoryFlags.KhanhConnected), Is.False, "no connection without Khánh's appointment");
            Choose("Bạn đã nói chuyện này với anh ấy chưa?"); // DL-508: this menu must be answered before leaving
            AdvanceToChoices();
            Leave();
            Assert.That(_runner.IsRunning, Is.False, "a click outside leaves the conversation (DL-506)");

            _story.Set(StoryFlags.KhanhMeetingInfo, true);
            Start(Girlfriend);
            Choose("Bạn có chuyện gì buồn à?");
            AdvanceToChoices();
            Assert.That(_story.Get(StoryFlags.KhanhConnected), Is.True, "PROPOSED (ST-01, DL-506): her story connects both sides once Khánh's appointment is known");
        }

        [TestCase("Hãy cầu hôn cô ấy đi", 3, true, false, "H-hả, gì cơ? Ngay bây giờ ư?")]
        [TestCase("Thôi, đừng buồn", 1, false, true, "Ừm... Cảm ơn cậu, tôi sẽ nói chuyện với cô ấy.")]
        public void FullStory_ConnectionUnlocksTheEndingChoice_WithItsFlagAndMerit(string choice, int merit, bool proposal, bool open, string lastLine)
        {
            // Khánh's side.
            Start(Khanh);
            Choose("Sao anh lại đem hoa lên tàu vậy");
            AdvanceToChoices();
            Choose("Thời gian...");
            AdvanceToChoices();
            Choose("Địa điểm...");
            AdvanceToChoices();
            Leave();
            // The girlfriend's side: her worries.
            Start(Girlfriend);
            Choose("Bạn có chuyện gì buồn à?");
            AdvanceToChoices();
            Choose("Bạn có thật sự muốn chia tay không?");
            AdvanceToChoices();
            Leave();

            // Back to Khánh: the connection option is there.
            Start(Khanh);
            Assert.That(_view.Choices.Last().Contains(Tell), Is.True);
            Choose(Tell);
            AdvanceToChoices();

            Assert.That(_view.Choices.Last(), Is.EqualTo(new[] { "Thôi, đừng buồn", "Hãy cầu hôn cô ấy đi", "Investigate" }));
            Choose(choice);
            AdvanceToEnd();

            Assert.That(_view.Lines.Last().Text, Is.EqualTo(lastLine));
            Assert.That(_merit.DailyMerit, Is.EqualTo(merit));
            Assert.That(_story.Get(StoryFlags.KhanhProposalEnding), Is.EqualTo(proposal));
            Assert.That(_story.Get(StoryFlags.KhanhOpenEnding), Is.EqualTo(open));

            Start(Khanh);
            Assert.That(_view.Choices.Last().Contains(Tell), Is.False, "the ending choice is made once (DL-118)");
        }

        [Test]
        public void TellOption_NeedsAllFourFacts_AndTheBreakupQuestion()
        {
            _story.Set(StoryFlags.KhanhProposalInfo, true);
            _story.Set(StoryFlags.GfStudyAbroad, true);
            _story.Set(StoryFlags.GfBreakupIntent, true);
            Start(Khanh);
            Assert.That(_view.Choices.Last().Contains(Tell), Is.False, "not yet connected");
            _runner.Abort();

            _story.Set(StoryFlags.KhanhConnected, true);
            Start(Khanh);
            Assert.That(_view.Choices.Last().Contains(Tell), Is.False, "the girlfriend was not asked whether she really wants to break up");
            _runner.Abort();

            // User 2026-12-11: only "Bạn có thật sự muốn chia tay không?" lets the player advise Khánh.
            _story.Set(StoryFlags.GfAskedBreakup, true);
            Start(Khanh);
            Assert.That(_view.Choices.Last().Contains(Tell), Is.True);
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

        private void Advance() => _view.RaiseAdvance();

        /// <summary>A click outside the choices (DL-506).</summary>
        private void Leave() => Assert.That(_runner.RequestLeave(), Is.True, "the menu allows leaving by a click outside");

        /// <summary>Advances the lines until a choice menu is shown (or the dialogue ends).</summary>
        private void AdvanceToChoices()
        {
            for (int i = 0; i < 100 && _runner.IsRunning && !_view.AwaitingChoice; i++)
            {
                Advance();
            }
        }

        private void AdvanceToEnd()
        {
            AdvanceToChoices();
            Assert.That(_runner.IsRunning, Is.False, "the dialogue ends without another menu");
        }

        private sealed class RecordingView : IDialogueView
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
