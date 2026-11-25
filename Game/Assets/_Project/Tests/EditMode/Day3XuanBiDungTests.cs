using System;
using System.Collections.Generic;
using System.Linq;
using CongQuaExpress.Core;
using CongQuaExpress.Dialogue;
using CongQuaExpress.Interaction;
using CongQuaExpress.Systems;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace CongQuaExpress.Tests.EditMode
{
    /// <summary>Plan Day 3, Phase C (DL-512): the Xuân – Bi – Dũng story. Flag gating, the derived rule, the Merit award, the spot data.</summary>
    public sealed class Day3XuanBiDungTests
    {
        private static readonly DialogueId Bi = new DialogueId("D3_BE_BI");
        private static readonly DialogueId Xuan = new DialogueId("D3_CHI_XUAN");
        private static readonly DialogueId Dung = new DialogueId("D3_ANH_DUNG");
        private const string SunChoice = "Hình mặt trời này là gì?";
        private const string FamilyChoice = "Vợ con anh cũng đang trên tàu.";

        private TuningConfig _tuning;
        private StoryState _story;
        private MeritLedger _merit;
        private Day3StoryRules _rules;
        private EventDirector _director;
        private DialogueRunner _runner;
        private RecordingView _view;

        [SetUp]
        public void SetUp()
        {
            _tuning = AssetDatabase.LoadAssetAtPath<TuningConfig>("Assets/_Project/Data/TuningConfig.asset");
            _story = new StoryState();
            _rules = new Day3StoryRules(_story);
            _merit = new MeritLedger(_tuning.Merit);
            _director = new EventDirector(new ConditionEvaluator(_story));
            DialogueLibrary library = DialogueLibrary.Build(DialogueLoader.CreateDefault(_tuning.Merit),
                new[] { "D3_BE_BI", "D3_CHI_XUAN", "D3_ANH_DUNG" }.Select(f => AssetDatabase.LoadAssetAtPath<TextAsset>($"Assets/_Project/Data/Dialogue/{f}.json")).ToArray(),
                out IReadOnlyList<DialogueIssue> issues);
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
            _rules.Dispose();
        }

        [Test]
        public void SpotData_LoadsAndSetsTheClueFlags()
        {
            TextAsset[] assets = new[] { "BE_BI", "ANH_DUNG" }.Select(f => AssetDatabase.LoadAssetAtPath<TextAsset>($"Assets/_Project/Data/Investigate/{f}.json")).ToArray();
            Assert.That(assets, Has.None.Null);
            IReadOnlyList<InvestigateSet> sets = SpotSetLoader.CreateDefault().LoadAll(assets, out IReadOnlyList<DialogueIssue> issues);
            Assert.That(issues, Is.Empty, string.Join("\n", issues));
            Assert.That(sets.Count, Is.EqualTo(2));
            Assert.That(assets[0].text, Does.Contain("D3_SUN_ON_DRAWING"));
            Assert.That(assets[1].text, Does.Contain("D3_DUNG_BADGE_SEEN"));
        }

        [Test]
        public void Bi_SunQuestion_IsHiddenUntilTheDrawingWasInvestigated_ThenSetsTheGiftFlag()
        {
            Start(Bi);
            Assert.That(_view.Choices.Last(), Is.EqualTo(new[] { "Tranh của bé đẹp quá!", "Investigate", "Mà thôi." }));
            Choose("Mà thôi.");
            AdvanceToEnd();

            _story.Set(StoryFlags.SunOnDrawing, true);
            Start(Bi);
            Assert.That(_view.Choices.Last().Contains(SunChoice), Is.True);
            Choose(SunChoice);
            Assert.That(_story.Get(StoryFlags.BiBadgeGift), Is.True);
            AdvanceToChoices();
            Assert.That(_view.Choices.Last().Contains("Mà thôi."), Is.True, "back to the menu");
        }

        [Test]
        public void Xuan_MentionsTheFatherAndLeaves()
        {
            Start(Xuan);
            Choose("Chị đưa bé đi chơi ạ?");
            AdvanceToChoices();
            Assert.That(_view.Lines.Any(l => l.Text.Contains("vắng nhà")), Is.True);
            Choose("Mà thôi.");
            AdvanceToEnd();
        }

        [Test]
        public void DerivedFlag_NeedsBothTheGiftAndTheBadge_InAnyOrder()
        {
            _story.Set(StoryFlags.BiBadgeGift, true);
            Assert.That(_story.Get(StoryFlags.DungIsBiFather), Is.False);
            _story.Set(StoryFlags.DungBadgeSeen, true);
            Assert.That(_story.Get(StoryFlags.DungIsBiFather), Is.True);

            var other = new StoryState();
            using (new Day3StoryRules(other))
            {
                other.Set(StoryFlags.DungBadgeSeen, true);
                Assert.That(other.Get(StoryFlags.DungIsBiFather), Is.False, "the badge alone is not enough");
                other.Set(StoryFlags.BiBadgeGift, true);
                Assert.That(other.Get(StoryFlags.DungIsBiFather), Is.True);
            }
        }

        [Test]
        public void Dung_FamilyTopic_IsGatedByTheDerivedFlag_AndConvincingAwardsMeritOnce()
        {
            _story.Set(StoryFlags.DungBadgeSeen, true);
            Start(Dung);
            Assert.That(_view.Lines.First().Speaker, Is.EqualTo("NVC (nghĩ)"), "first impression");
            Assert.That(_view.Choices.Last().Contains(FamilyChoice), Is.False, "the badge alone does not reveal the link");
            Choose("Mà thôi.");
            AdvanceToEnd();

            _story.Set(StoryFlags.BiBadgeGift, true);
            Start(Dung);
            Assert.That(_view.Choices.Last().Contains(FamilyChoice), Is.True);
            Choose(FamilyChoice);
            AdvanceToChoices();
            Assert.That(_story.Get(StoryFlags.DungConvinced), Is.False);
            int before = _merit.DailyMerit;

            Choose("Gia đình quan trọng hơn công việc, anh hãy đi cùng họ.");
            Assert.That(_story.Get(StoryFlags.DungConvinced), Is.True);
            AdvanceToEnd();
            Assert.That(_view.Lines.Last().Text, Does.Contain("Suối Tiên"));
            int expected = _tuning.Merit.Awards.Single(a => a.Award == MeritAwards.DungConvinced).Value;
            Assert.That(_merit.DailyMerit - before, Is.EqualTo(expected));

            Start(Dung);
            Assert.That(_view.Lines.Last().Text, Does.Contain("xin nghỉ"), "after convincing: a closing line, no menu");
            AdvanceToEnd();
            Assert.That(_merit.DailyMerit - before, Is.EqualTo(expected), "no second award");
        }

        [Test]
        public void Dung_DecliningTheAdvice_ReturnsToTheMenuWithoutEffects()
        {
            _story.Set(StoryFlags.BiBadgeGift, true);
            _story.Set(StoryFlags.DungBadgeSeen, true);
            Start(Dung);
            Choose(FamilyChoice);
            AdvanceToChoices();
            Choose("Mà thôi, em xin lỗi.");
            Assert.That(_view.Choices.Last().Contains(FamilyChoice), Is.True);
            Assert.That(_story.Get(StoryFlags.DungConvinced), Is.False);
            Assert.That(_merit.DailyMerit, Is.EqualTo(0));
        }

        private void Start(DialogueId dialogue)
        {
            Assert.That(_runner.StartDialogue(dialogue, new DialogueContext(new NpcId("NPC_TEST"), DialogueStartSource.PlayerInteraction)),
                Is.EqualTo(DialogueStartResult.Started));
            AdvanceToChoices();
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
