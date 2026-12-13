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
    /// DL-505 talk time rule: a clicked NPC conversation with at least two topics moves the train on one station. Placeholder text only,
    /// plus one check against the real Chương file.
    /// </summary>
    public sealed class TalkTimeRuleTests
    {
        private static readonly DialogueId Talk = new DialogueId("TEST_TALK");
        private static readonly DialogueId Excluded = new DialogueId("TEST_EXCLUDED");
        private static readonly DialogueContext Click = new DialogueContext(new NpcId("TEST_NPC"), DialogueStartSource.PlayerInteraction);
        private static readonly DialogueContext ByEvent = new DialogueContext(new NpcId("TEST_NPC"), DialogueStartSource.EventDirector);

        private const string TalkJson = @"{ 'dialogueId': 'TEST_TALK', 'nodes': [
            { 'id': 'menu', 'speaker': 'A', 'text': 'Menu', 'choices': [
              { 'text': 'Topic 1', 'next': 't1' },
              { 'text': 'Topic 2', 'next': 't2a' },
              { 'text': 'Paid', 'next': 't1', 'effects': [ { 'type': 'Command', 'command': 'SPEND_STATIONS', 'args': '1' } ] },
              { 'text': 'Investigate', 'effects': [ { 'type': 'Command', 'command': 'OPEN_INVESTIGATE', 'args': 'TEST_NPC' } ] },
              { 'text': 'Bye', 'next': 'bye' } ] },
            { 'id': 't1', 'speaker': 'A', 'text': 'One', 'next': 'menu' },
            { 'id': 't2a', 'speaker': 'A', 'text': 'Two', 'next': 't2b' },
            { 'id': 't2b', 'speaker': 'B', 'text': 'Two more', 'next': 'menu' },
            { 'id': 'bye', 'speaker': 'A', 'text': 'Bye line' } ] }";

        private const string ExcludedJson = @"{ 'dialogueId': 'TEST_EXCLUDED', 'nodes': [
            { 'id': 'menu', 'speaker': 'A', 'text': 'Menu', 'choices': [
              { 'text': 'Topic', 'next': 'back' }, { 'text': 'Bye' } ] },
            { 'id': 'back', 'speaker': 'A', 'text': 'Back', 'next': 'menu' } ] }";

        private StubView _view;
        private DialogueRunner _runner;
        private TrainJourney _journey;
        private TalkTimeRule _rule;
        private DialogueLibrary _library;
        private readonly List<TextAsset> _assets = new List<TextAsset>();

        [SetUp]
        public void SetUp()
        {
            var story = new StoryState();
            var loader = new DialogueLoader(StoryFlags.CreatePrototype1Catalog(), Array.Empty<MeritAwardDefinition>());
            _library = DialogueLibrary.Build(loader, new[] { Asset("Talk", TalkJson), Asset("Excluded", ExcludedJson) },
                out IReadOnlyList<DialogueIssue> issues);
            Assert.That(issues.Where(i => i.IsError), Is.Empty, string.Join("\n", issues));
            _view = new StubView();
            _runner = new DialogueRunner(_library, new GameState(new InputLock()), _view, story, new ConditionEvaluator(story),
                new MeritLedger(Array.Empty<MeritAwardDefinition>()), new NullCommands());
            _journey = new TrainJourney();
            _rule = new TalkTimeRule(_runner, _library, _journey, new[] { Excluded });
        }

        [TearDown]
        public void TearDown()
        {
            _rule.Dispose();
            _runner.Dispose();
            foreach (TextAsset asset in _assets)
            {
                UnityEngine.Object.DestroyImmediate(asset);
            }

            _assets.Clear();
        }

        [Test]
        public void TwoTopicsThenBye_CostsOneStation()
        {
            _runner.StartDialogue(Talk, Click);
            Pick("Topic 1");
            Advance();
            Pick("Topic 2");
            Assert.That(_journey.StationsSpent, Is.EqualTo(1), "DL-580: the station passes at the second topic, during the talk");
            Advance(2);
            Assert.That(_rule.TopicCount, Is.EqualTo(2));
            Pick("Bye");
            Advance();

            Assert.That(_runner.IsRunning, Is.False);
            Assert.That(_journey.StationsSpent, Is.EqualTo(1));
            Assert.That(_rule.TopicCount, Is.Zero, "the count restarts after the conversation");
        }

        [Test]
        public void OneTopicThenBye_IsFree()
        {
            _runner.StartDialogue(Talk, Click);
            Pick("Topic 1");
            Advance();
            Pick("Bye");
            Advance();

            Assert.That(_journey.StationsSpent, Is.Zero, "a farewell is not a topic");
        }

        [Test]
        public void TheSameTopicTwice_Counts()
        {
            _runner.StartDialogue(Talk, Click);
            Pick("Topic 1");
            Advance();
            Pick("Topic 1");
            Advance();
            Pick("Bye");
            Advance();

            Assert.That(_journey.StationsSpent, Is.EqualTo(1));
        }

        [Test]
        public void InvestigateIsNotATopic_AndTheCountRestartsWithTheNextConversation()
        {
            _runner.StartDialogue(Talk, Click);
            Pick("Topic 1");
            Advance();
            Pick("Investigate");
            Assert.That(_runner.IsRunning, Is.False);
            Assert.That(_journey.StationsSpent, Is.Zero);

            _runner.StartDialogue(Talk, Click);
            Pick("Topic 2");
            Advance(2);
            Pick("Bye");
            Advance();
            Assert.That(_journey.StationsSpent, Is.Zero, "one topic per conversation");
        }

        [Test]
        public void AConversationThatAlreadyChargedTime_IsNotChargedAgain()
        {
            _runner.StartDialogue(Talk, Click);
            Pick("Paid");
            Advance();
            Pick("Topic 2");
            Advance(2);
            Pick("Bye");
            Advance();

            Assert.That(_journey.StationsSpent, Is.Zero, "the SPEND_STATIONS choice is the conversation's cost (the stub registry runs nothing)");
        }

        [Test]
        public void EventDialogues_AndExcludedDialogues_AreFree()
        {
            _runner.StartDialogue(Talk, ByEvent);
            Pick("Topic 1");
            Advance();
            Pick("Topic 2");
            Advance(2);
            Pick("Bye");
            Advance();

            _runner.StartDialogue(Excluded, Click);
            Pick("Topic");
            Advance();
            Pick("Topic");
            Advance();
            Pick("Bye");

            Assert.That(_journey.StationsSpent, Is.Zero);
        }

        [Test]
        public void AbortedConversation_KeepsTheChargeMadeDuringTheTalk()
        {
            _runner.StartDialogue(Talk, Click);
            Pick("Topic 1");
            Advance();
            _runner.Abort();
            Assert.That(_journey.StationsSpent, Is.Zero, "one topic costs nothing");

            _runner.StartDialogue(Talk, Click);
            Pick("Topic 1");
            Advance();
            Pick("Topic 2");
            Advance(2);
            _runner.Abort();

            Assert.That(_journey.StationsSpent, Is.EqualTo(1), "DL-580: the station already passed at the second topic");
        }

        [Test]
        public void Chuong_TopicsReturnToTheMenu_FarewellsAndInvestigateAreNot()
        {
            var asset = AssetDatabase.LoadAssetAtPath<TextAsset>("Assets/_Project/Data/Dialogue/D1_CHUONG.json");
            DialogueLibrary library = DialogueLibrary.Build(new DialogueLoader(StoryFlags.CreatePrototype1Catalog(), Array.Empty<MeritAwardDefinition>()), new[] { asset },
                out IReadOnlyList<DialogueIssue> issues);
            Assert.That(issues.Where(i => i.IsError), Is.Empty, string.Join("\n", issues));
            Assert.That(library.TryGet(new DialogueId("D1_CHUONG"), out DialogueDefinition chuong), Is.True);
            Assert.That(chuong.TryGetNode("greet", out DialogueNode menu), Is.True);
            Assert.That(chuong.TryGetNode("menu_after", out DialogueNode after), Is.True);

            Assert.That(menu.Choices.Select(c => (c.Text, TalkTimeRule.IsTopic(chuong, c))), Is.EqualTo(new[]
            {
                ("Công việc?", true), ("Mã nhân viên?", true), ("Investigate", false), ("Không có gì đâu, cảm ơn chú.", false),
            }));
            Assert.That(after.Choices.Select(c => (c.Text, TalkTimeRule.IsTopic(chuong, c))), Is.EqualTo(new[]
            {
                ("Công việc?", true), ("Mã nhân viên?", true), ("Investigate", false), ("Không có gì đâu, cảm ơn chú", false),
            }));
        }

        [Test]
        public void ChoiceTimeCost_MarksTheChoicesThatCostAStation()
        {
            // User 2026-12-11: "-1 ga" beside Chương's badge question; a once-key cost disappears once charged; exposing Quân via Nhi.
            string[] files = { "D1_CHUONG", "D1_KHANH", "D1_PINK_HAIR_GIRL" };
            TextAsset[] assets = files.Select(f => AssetDatabase.LoadAssetAtPath<TextAsset>($"Assets/_Project/Data/Dialogue/{f}.json")).ToArray();
            var tuning = AssetDatabase.LoadAssetAtPath<TuningConfig>("Assets/_Project/Data/TuningConfig.asset");
            DialogueLibrary library = DialogueLibrary.Build(DialogueLoader.CreateDefault(tuning.Merit), assets, out IReadOnlyList<DialogueIssue> issues);
            Assert.That(issues.Where(i => i.IsError), Is.Empty, string.Join("\n", issues));
            var journey = new TrainJourney();

            library.TryGet(new DialogueId("D1_CHUONG"), out DialogueDefinition chuong);
            chuong.TryGetNode("greet", out DialogueNode menu);
            Assert.That(menu.Choices.Select(c => ChoiceTimeCost.Of(c, journey, null)), Is.EqualTo(new[] { 0, 1, 0, 0 }));

            library.TryGet(new DialogueId("D1_KHANH"), out DialogueDefinition khanh);
            khanh.TryGetNode("a_khanh", out DialogueNode occasion);
            DialogueChoice ask = occasion.Choices.First(c => c.Text == "Có dịp gì quan trọng sao?");
            Assert.That(ChoiceTimeCost.Of(ask, journey, null), Is.EqualTo(1));
            journey.SpendCommand("1:D1_KHANH_ASK_OCCASION");
            Assert.That(ChoiceTimeCost.Of(ask, journey, null), Is.EqualTo(0), "already charged: no mark");

            library.TryGet(new DialogueId("D1_PINK_HAIR_GIRL"), out DialogueDefinition nhi);
            nhi.TryGetNode("open_first", out DialogueNode open);
            DialogueChoice warn = open.Choices.First(c => c.Text == "Bạn có bạn trai chưa?");
            Assert.That(ChoiceTimeCost.Of(warn, journey, null), Is.EqualTo(1));
            Assert.That(ChoiceTimeCost.IsTimeCommand(CommandIds.GirlConfrontQuan), Is.True, "the talk rule does not charge on top");
        }

        [Test]
        public void CostOf_MarksTheTopicThatWouldCharge_BeforeItIsPicked()
        {
            // User 2026-12-13: Khánh's second topic cost a station without the "-1 ga" mark.
            _runner.StartDialogue(Talk, Click);
            Assert.That(Cost("Topic 1"), Is.Zero, "the first topic is free");
            Pick("Topic 1");
            Advance();

            Assert.That(Cost("Topic 1"), Is.EqualTo(1));
            Assert.That(Cost("Topic 2"), Is.EqualTo(1));
            Assert.That(Cost("Bye"), Is.Zero, "a farewell is not a topic");
            Assert.That(Cost("Investigate"), Is.Zero);
            Assert.That(Cost("Paid"), Is.Zero, "a SPEND_STATIONS choice has its own mark");

            Pick("Topic 2");
            Assert.That(_journey.StationsSpent, Is.EqualTo(1));
            Advance(2);
            Assert.That(Cost("Topic 1"), Is.Zero, "charged once per conversation");
        }

        [Test]
        public void CostOf_IsZero_ForEventAndExcludedDialogues()
        {
            _runner.StartDialogue(Talk, ByEvent);
            Pick("Topic 1");
            Advance();
            Assert.That(Cost("Topic 2"), Is.Zero);
            _runner.Abort();

            _runner.StartDialogue(Excluded, Click);
            Pick("Topic");
            Advance();
            Assert.That(Cost("Topic"), Is.Zero);
        }

        private int Cost(string text) => _rule.CostOf(_runner.CurrentNode.Choices.First(c => c.Text == text));

        private void Pick(string text)
        {
            int index = Array.IndexOf(_view.LastChoices, text);
            Assert.That(index, Is.GreaterThanOrEqualTo(0), $"'{text}' in [{string.Join(" | ", _view.LastChoices)}]");
            _view.RaiseChoice(index);
        }

        private void Advance(int times = 1)
        {
            for (int i = 0; i < times; i++)
            {
                _view.RaiseAdvance();
            }
        }

        private TextAsset Asset(string name, string singleQuotedJson)
        {
            var asset = new TextAsset(singleQuotedJson.Replace('\'', '"')) { name = name };
            _assets.Add(asset);
            return asset;
        }

        private sealed class StubView : IDialogueView
        {
            public event Action AdvanceRequested;

            public event Action<int> ChoiceSelected;

            public string[] LastChoices { get; private set; } = Array.Empty<string>();

            public void ShowLine(string speaker, string text) => LastChoices = Array.Empty<string>();

            public void ShowChoices(IReadOnlyList<string> choiceTexts) => LastChoices = choiceTexts.ToArray();

            public void Hide() => LastChoices = Array.Empty<string>();

            public void RaiseAdvance() => AdvanceRequested?.Invoke();

            public void RaiseChoice(int index) => ChoiceSelected?.Invoke(index);
        }

        private sealed class NullCommands : ICommandRegistry
        {
            public bool Register(CommandId command, Action<string> handler) => true;

            public bool Unregister(CommandId command, Action<string> handler) => true;

            public CommandResult Execute(CommandId command, string argument) => CommandResult.Executed;
        }
    }
}
