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
    /// <summary>Plan Day 3, Phase D (DL-509): the "Móc túi" story. Clue flags, the derived rules, the accusation, Thiên Ân referral.</summary>
    public sealed class Day3MocTuiTests
    {
        private static readonly DialogueId Huy = new DialogueId("D3_GIA_HUY");
        private static readonly DialogueId Bao = new DialogueId("D3_THIEN_BAO");
        private static readonly DialogueId An = new DialogueId("D3_THIEN_AN");
        private const string WrongChoice = "Tôi nghĩ anh là kẻ móc túi.";
        private const string BaoAccuse = "Hình xăm giống nhau, ví của Thiên Ân nằm trong túi anh. Tôi tố cáo hai người.";
        private const string HuyAccuse = "Hình xăm giống nhau, ví của Thiên Ân nằm trong túi đồng bọn anh. Tôi tố cáo hai người.";
        private const string ReferralChoice = "Anh có chuyện gì muốn nói với em không?";

        private TuningConfig _tuning;
        private StoryState _story;
        private MeritLedger _merit;
        private int _meritAtDayStart;
        private Day3StoryRules _rules;
        private EventDirector _director;
        private DialogueRunner _runner;
        private RecordingView _view;

        [SetUp]
        public void SetUp()
        {
            _tuning = AssetDatabase.LoadAssetAtPath<TuningConfig>("Assets/_Project/Data/TuningConfig.asset");
            _story = new StoryState();
            _merit = new MeritLedger(_tuning.Merit);
            _meritAtDayStart = 0;
            _merit.DailyMeritChanged += _ => _rules.Evaluate();
            _rules = new Day3StoryRules(_story, () => _merit.DailyMerit - _meritAtDayStart, _tuning.Merit.ThienAnReferralThreshold);
            _director = new EventDirector(new ConditionEvaluator(_story));
            DialogueLibrary library = DialogueLibrary.Build(DialogueLoader.CreateDefault(_tuning.Merit),
                new[] { "D3_GIA_HUY", "D3_THIEN_BAO", "D3_THIEN_AN" }.Select(f => AssetDatabase.LoadAssetAtPath<TextAsset>($"Assets/_Project/Data/Dialogue/{f}.json")).ToArray(),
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
            TextAsset[] assets = new[] { "GIA_HUY", "THIEN_BAO" }.Select(f => AssetDatabase.LoadAssetAtPath<TextAsset>($"Assets/_Project/Data/Investigate/{f}.json")).ToArray();
            Assert.That(assets, Has.None.Null);
            IReadOnlyList<InvestigateSet> sets = SpotSetLoader.CreateDefault().LoadAll(assets, out IReadOnlyList<DialogueIssue> issues);
            Assert.That(issues, Is.Empty, string.Join("\n", issues));
            Assert.That(sets.Count, Is.EqualTo(2));
            string all = string.Concat(assets.Select(a => a.text));
            foreach (string flag in new[] { "D3_HUY_BANDAGE_MISMATCH", "D3_HUY_TATTOO", "D3_BAO_TATTOO", "D3_BAO_WALLET" })
            {
                Assert.That(all, Does.Contain(flag));
            }
        }

        [Test]
        public void LinkedFlag_NeedsBothTattoosAndTheWalletAndItsOwner()
        {
            foreach (StoryFlagId flag in new[] { StoryFlags.HuyTattoo, StoryFlags.BaoTattoo, StoryFlags.BaoWallet })
            {
                _story.Set(flag, true);
                Assert.That(_story.Get(StoryFlags.ThievesLinked), Is.False, "the owner of the wallet is still unknown");
            }

            _story.Set(StoryFlags.WalletIsAn, true);
            Assert.That(_story.Get(StoryFlags.ThievesLinked), Is.True);

            var other = new StoryState();
            using (new Day3StoryRules(other))
            {
                other.Set(StoryFlags.HuyBandageMismatch, true);
                other.Set(StoryFlags.BaoTattoo, true);
                other.Set(StoryFlags.BaoWallet, true);
                other.Set(StoryFlags.WalletIsAn, true);
                Assert.That(other.Get(StoryFlags.ThievesLinked), Is.False, "the bandage clue does not replace the tattoo on Huy");
            }
        }

        [Test]
        public void Bao_EarlyAccusation_IsDeniedWithoutEffects_AndTheProofChoiceIsHidden()
        {
            Start(Bao);
            string[] choices = _view.Choices.Last();
            Assert.That(choices.Contains(WrongChoice), Is.True);
            Assert.That(choices.Contains(BaoAccuse), Is.False);
            Choose(WrongChoice);
            AdvanceToChoices();
            Assert.That(_story.Get(StoryFlags.ThievesAccused), Is.False);
            Assert.That(_merit.DailyMerit, Is.EqualTo(0));
        }

        [Test]
        public void Accusing_WithProof_AwardsMeritOnce_SetsFlags_AndTanTestifies()
        {
            SetAllClues();
            Start(Bao);
            string[] choices = _view.Choices.Last();
            Assert.That(choices.Contains(BaoAccuse), Is.True);
            Assert.That(choices.Contains(WrongChoice), Is.False, "the unproven version disappears once the proof exists");
            Choose(BaoAccuse);
            AdvanceToEnd();
            Assert.That(_view.Lines.Any(l => l.Speaker == "Tân"), Is.True);
            Assert.That(_story.Get(StoryFlags.ThievesAccused), Is.True);
            Assert.That(_story.Get(StoryFlags.AnHelped), Is.True);
            int expected = Value(MeritAwards.ThievesAccused) + Value(MeritAwards.AnHelped);
            Assert.That(_merit.DailyMerit, Is.EqualTo(expected));

            Start(Bao);
            AdvanceToEnd();
            Start(Huy); // first click on Huy: a menu, but no second accusation
            Assert.That(_view.Choices.Last().Contains(HuyAccuse), Is.False);
            Choose("Mà thôi.");
            AdvanceToEnd();
            Assert.That(_merit.DailyMerit, Is.EqualTo(expected), "both thieves are done; no second award");
        }

        [Test]
        public void Accusing_ThroughGiaHuy_WorksTheSame()
        {
            SetAllClues();
            Start(Huy);
            Choose(HuyAccuse);
            AdvanceToEnd();
            Assert.That(_story.Get(StoryFlags.ThievesAccused), Is.True);
            Assert.That(_merit.DailyMerit, Is.EqualTo(Value(MeritAwards.ThievesAccused) + Value(MeritAwards.AnHelped)));
        }

        [Test]
        public void Huy_BandageTalk_Works()
        {
            Start(Huy);
            Choose("Anh bị sao vậy?");
            AdvanceToChoices();
            Assert.That(_view.Lines.Any(l => l.Text.Contains("tay phải")), Is.True);
        }

        [Test]
        public void An_StartsSad_AskingSetsTheWalletFlag_AndAfterHelpIsHappier()
        {
            Start(An);
            Assert.That(_view.Lines.First().Speaker, Is.EqualTo("NVC (nghĩ)"));
            Assert.That(_view.Choices.Last().Contains(ReferralChoice), Is.False);
            Choose("Anh sao vậy? Trông anh buồn quá.");
            Assert.That(_story.Get(StoryFlags.WalletIsAn), Is.True);
            AdvanceToChoices();
            Choose("Mà thôi.");
            AdvanceToEnd();

            _story.Set(StoryFlags.AnHelped, true);
            Start(An);
            Assert.That(_view.Choices.Last().Contains("Anh làm nghề gì vậy?"), Is.True, "the happy menu");
            Assert.That(_view.Choices.Last().Contains(ReferralChoice), Is.False, "helped but not enough Merit");
        }

        [Test]
        public void Referral_NeedsHelpingAndEnoughMeritOfTheDay()
        {
            Assert.That(_tuning.Merit.ThienAnReferralThreshold, Is.EqualTo(3));
            Start(An); // the first click shows the first impression and the sad menu
            Choose("Mà thôi.");
            AdvanceToEnd();
            _merit.Award(MeritAwards.DungConvinced);
            Assert.That(Value(MeritAwards.DungConvinced), Is.EqualTo(2));
            Assert.That(_story.Get(StoryFlags.ThienAnReferralOk), Is.False, "merit alone, without helping An");

            _story.Set(StoryFlags.AnHelped, true);
            Assert.That(_story.Get(StoryFlags.ThienAnReferralOk), Is.False, "2 < 3");
            _merit.Award(MeritAwards.AnHelped);
            Assert.That(_story.Get(StoryFlags.ThienAnReferralOk), Is.True, "2 + 1 = 3");

            Start(An);
            Assert.That(_view.Choices.Last().Contains(ReferralChoice), Is.True);
            Choose(ReferralChoice);
            AdvanceToEnd();
            Assert.That(_view.Lines.Last().Text, Does.Contain("ứng tuyển"));
        }

        [Test]
        public void Referral_UsesTheMeritOfTheDayOnly()
        {
            _merit.Award(MeritAwards.DungConvinced);
            _merit.Award(MeritAwards.DungConvinced);
            _meritAtDayStart = _merit.DailyMerit; // a new day starts: earlier Merit no longer counts
            _story.Set(StoryFlags.AnHelped, true);
            _rules.Evaluate();
            Assert.That(_story.Get(StoryFlags.ThienAnReferralOk), Is.False);
            _merit.Award(MeritAwards.ThievesAccused);
            _merit.Award(MeritAwards.AnHelped);
            Assert.That(_story.Get(StoryFlags.ThienAnReferralOk), Is.True, "2 + 1 earned today");
        }

        private int Value(MeritAwardId id) => _tuning.Merit.Awards.Single(a => a.Award == id).Value;

        private void SetAllClues()
        {
            foreach (StoryFlagId flag in new[] { StoryFlags.HuyTattoo, StoryFlags.BaoTattoo, StoryFlags.BaoWallet, StoryFlags.WalletIsAn })
            {
                _story.Set(flag, true);
            }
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
