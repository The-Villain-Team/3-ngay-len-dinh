using System.Collections.Generic;
using System.Linq;
using CongQuaExpress.Core;
using CongQuaExpress.Dialogue;
using CongQuaExpress.Interaction;
using CongQuaExpress.NPC;
using CongQuaExpress.Systems;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace CongQuaExpress.Tests.EditMode
{
    /// <summary>
    /// P1-32 Báo data through the real loaders: the two dialogue files (DL-475, GDD §8.1 text verbatim, speaker <c>NVC</c>), the command
    /// IDs (DL-481), option A without SetFlag / AwardMerit (DL-483), and the spot file (DL-477) with the classification of DL-478. Then
    /// the real spot data in the Investigate session (budget baseline from the shared config), and the Expose choice after the watch.
    /// </summary>
    public sealed class BaoDataTests
    {
        private const string IntroPath = "Assets/_Project/Data/Dialogue/D1_BAO_INTRO.json";
        private const string RequestPath = "Assets/_Project/Data/Dialogue/D1_BAO_REQUEST.json";
        private const string SpotsPath = "Assets/_Project/Data/Investigate/BAO.json";
        private const string TuningPath = "Assets/_Project/Data/TuningConfig.asset";

        private TuningConfig _tuning;

        [SetUp]
        public void SetUp()
        {
            _tuning = AssetDatabase.LoadAssetAtPath<TuningConfig>(TuningPath);
        }

        // ---------- Dialogue ----------

        [Test]
        public void IntroDialogue_IsTheUsersLine()
        {
            DialogueDefinition intro = LoadDialogue(IntroPath);

            Assert.That(intro.Id, Is.EqualTo(new DialogueId("D1_BAO_INTRO")));
            Assert.That(intro.Nodes.Select(n => (n.Speaker, n.Text)), Is.EqualTo(new[]
            {
                ("Báo", "Ê nhóc, cho anh ngồi ghế này được không?"),
            }));
            Assert.That(intro.Nodes.All(n => n.Choices.Count == 0), Is.True);
        }

        [Test]
        public void RequestDialogue_HasTheUsersLine_AndTheFiveChoices()
        {
            DialogueDefinition request = LoadDialogue(RequestPath);
            DialogueNode start = request.Nodes[0];

            Assert.That(request.Id, Is.EqualTo(new DialogueId("D1_BAO_REQUEST")));
            Assert.That((start.Speaker, start.Text), Is.EqualTo(("Báo", "Anh mới thi chạy Marathon nên giờ mệt vãi!")));
            Assert.That(start.Choices.Select(c => c.Text), Is.EqualTo(new[]
            {
                "Được thôi...", "Không, tôi cũng mệt mà.", "Khoảng cách chạy?", "Investigate", "Anh chỉ mới chạy 300m thôi mà...",
            }));
            Assert.That(start.Choices.Take(4).All(c => string.IsNullOrEmpty(c.Condition)), Is.True);
            Assert.That(start.Choices[4].Condition, Is.EqualTo("D1_BAO_WATCH_FOUND"), "Expose only after the watch spot");
        }

        [Test]
        public void OptionA_OnlyRecordsTheTransferAndItsThought_NoFlagOrMerit()
        {
            DialogueChoice a = LoadDialogue(RequestPath).Nodes[0].Choices[0];

            Assert.That(a.Effects.All(e => e.Kind == DialogueEffectKind.Command), Is.True, "DL-483: no SetFlag / AwardMerit on option A");
            Assert.That(a.Effects.Select(e => (e.Command.Value, e.CommandArgument)), Is.EqualTo(new[]
            {
                (CommandIds.BaoGiveSeat, ""),
                (CommandIds.ShowThought, "Chắc mình nên đi coi mấy toa khác còn ghế không."),
            }));
            Assert.That(Follow(RequestPath, a.Next), Is.EqualTo(new[] { ("NVC", "Được thôi, anh cứ ngồi đi ạ.") }));
        }

        [Test]
        public void OptionB_RefusesAndBaoLeaves()
        {
            DialogueChoice b = LoadDialogue(RequestPath).Nodes[0].Choices[1];

            Assert.That(b.Effects.Select(Describe), Is.EqualTo(new[] { "SetFlag D1_BAO_SEAT_REFUSED=True", "Command BAO_LEAVE()" }));
            Assert.That(Follow(RequestPath, b.Next), Is.EqualTo(new[] { ("Báo", "À, không sao đâu. Anh hỏi thử thôi.") }));
        }

        [Test]
        public void OptionC_OpensInvestigateOnBao_AndEndsTheDialogue()
        {
            DialogueChoice c = LoadDialogue(RequestPath).Nodes[0].Choices[3];

            Assert.That(c.Effects.Select(Describe), Is.EqualTo(new[] { "Command OPEN_INVESTIGATE(NPC_BAO)" }));
            Assert.That(c.Next, Is.Null);
        }

        [Test]
        public void DistanceTopic_ShowsTheUsersLines_ThenTheOtherChoicesAgain()
        {
            DialogueDefinition request = LoadDialogue(RequestPath);
            DialogueChoice distance = request.Nodes[0].Choices[2];

            Assert.That(distance.Effects, Is.Empty);
            Assert.That(Follow(RequestPath, distance.Next), Is.EqualTo(new[]
            {
                ("NVC", "Trời! Sao ngầu vậy anh. Anh chạy bao nhiêu km đấy?"),
                ("Báo", "Haha, cũng ít thôi em. Hôm nay anh chỉ chạy có 30 km thôi."),
                ("NVC", "What! Tận 30 km á?"),
            }));
            Assert.That(request.TryGetNode("distance_3", out DialogueNode back), Is.True);
            Assert.That(back.Choices.Select(c => c.Text), Is.EqualTo(new[]
            {
                "Được thôi...", "Không, tôi cũng mệt mà.", "Investigate", "Anh chỉ mới chạy 300m thôi mà...",
            }));
        }

        [Test]
        public void Expose_SetsExposed_BaoLeaves_WithTheGddLines()
        {
            DialogueChoice expose = LoadDialogue(RequestPath).Nodes[0].Choices[4];

            Assert.That(expose.Effects.Select(Describe), Is.EqualTo(new[] { "SetFlag D1_BAO_EXPOSED=True", "Command BAO_LEAVE()" }));
            Assert.That(Follow(RequestPath, expose.Next), Is.EqualTo(new[]
            {
                ("NVC", "Này, cái đồng hồ của anh bảo anh mới chạy có 300m thôi mà."),
                ("Báo", "Ơ... ơ... chắc là nó bị hỏng ở đâu đó rồi."),
                ("Báo", "À mà thôi, anh cũng hồi phục rồi, chắc không cần ngồi ghế nữa. Cảm ơn em nhiều nhé."),
            }));
        }

        [Test]
        public void NoBaoDialogueAwardsMerit()
        {
            IEnumerable<DialogueEffect> effects = new[] { IntroPath, RequestPath }.Select(LoadDialogue)
                .SelectMany(d => d.Nodes).SelectMany(n => n.Choices).SelectMany(c => c.Effects);
            Assert.That(effects.Any(e => e.Kind == DialogueEffectKind.AwardMerit), Is.False);
        }

        // ---------- Spots ----------

        [Test]
        public void SpotFile_LoadsCleanly_WithTheGddSpotsAndClassification()
        {
            InvestigateSet set = LoadSpots(out IReadOnlyList<DialogueIssue> issues);

            Assert.That(issues, Is.Empty, string.Join("\n", issues));
            Assert.That(set.Npc, Is.EqualTo(new NpcId(NpcIds.Bao)));
            Assert.That(set.Spots.Select(s => (s.Id, s.IsClue, s.InfoText, s.ThoughtText)), Is.EqualTo(new[]
            {
                ("BAO_OUTFIT", false, "", "Quần áo của anh ta khá đẹp đấy chứ."),
                ("BAO_FACE_TAPE", false, "", "Có vẻ anh ta vừa bị thương."),
                ("BAO_WATCH", true, "300m trong ngày hôm nay.", "Oh sh... Chưa được 1/10 những gì anh ta kể."),
            }));
            Assert.That(set.Spots.Single(s => s.IsClue).Effects.Select(Describe), Is.EqualTo(new[] { "SetFlag D1_BAO_WATCH_FOUND=True" }));
            Assert.That(set.Spots.Where(s => !s.IsClue).All(s => s.Effects.Count == 0), Is.True);
        }

        [Test]
        public void SpotRegions_DoNotOverlap()
        {
            IReadOnlyList<SpotDefinition> spots = LoadSpots(out _).Spots;
            for (int i = 0; i < spots.Count; i++)
            {
                for (int k = i + 1; k < spots.Count; k++)
                {
                    Assert.That(spots[i].Region.Overlaps(spots[k].Region), Is.False, $"{spots[i].Id} / {spots[k].Id}");
                }
            }
        }

        [Test]
        public void RealSpotData_InTheSession_UsesTheDailyBudget_OnePerCompletedSpot()
        {
            InvestigateSet set = LoadSpots(out _);
            var storyState = new StoryState();
            var gameState = new GameState(new InputLock());
            var mover = new NpcMover(() => 2f);
            mover.Register(new NpcId(NpcIds.Bao), new Vector2(13.6f, 0f), true);
            var results = new List<SpotResult>();
            var session = new InvestigateSession(new[] { set }, gameState, storyState, new CameraOverrideStack(), mover, _tuning.Investigate);
            session.SpotCompleted += results.Add;
            float hold = _tuning.Investigate.SpotHoldSeconds.Value;
            try
            {
                Assert.That(session.Start(new NpcId(NpcIds.Bao)), Is.True);
                Assert.That(session.RemainingAttempts, Is.EqualTo(5), "DL-503: 5 per day");
                foreach (string spot in new[] { "BAO_OUTFIT", "BAO_FACE_TAPE", "BAO_WATCH" })
                {
                    Assert.That(session.BeginHold(spot), Is.True, spot + ": the daily budget of 5 covers Báo's three spots (DL-503)");
                    session.Tick(hold);
                }

                Assert.That(results.Select(r => (r.SpotId, r.IsClue, r.ConsumedAttempt)), Is.EqualTo(new[]
                {
                    ("BAO_OUTFIT", false, true), ("BAO_FACE_TAPE", false, true), ("BAO_WATCH", true, true),
                }));
                Assert.That(session.RemainingAttempts, Is.EqualTo(2), "3 of the day's 5 used (DL-503)");
                Assert.That(storyState.Get(StoryFlags.BaoWatchFound), Is.True);
                Assert.That(storyState.Get(StoryFlags.BaoExposed), Is.False, "Investigate never exposes Báo by itself");
                Assert.That(session.BeginHold("BAO_WATCH"), Is.False, "no re-investigation");
            }
            finally
            {
                session.Dispose();
            }
        }

        [Test]
        public void ExposeChoice_AppearsInTheRealRunner_OnlyAfterTheWatch()
        {
            var storyState = new StoryState();
            var view = new RecordingView();
            var asset = AssetDatabase.LoadAssetAtPath<TextAsset>(RequestPath);
            DialogueLibrary library = DialogueLibrary.Build(DialogueLoader.CreateDefault(_tuning.Merit), new[] { asset },
                out IReadOnlyList<DialogueIssue> issues);
            Assert.That(issues.Where(i => i.IsError), Is.Empty);
            var runner = new DialogueRunner(library, new GameState(new InputLock()), view, storyState, new ConditionEvaluator(storyState),
                new MeritLedger(_tuning.Merit), new EventDirector().Commands);
            var context = new DialogueContext(new NpcId(NpcIds.Bao), DialogueStartSource.EventDirector);
            try
            {
                runner.StartDialogue(new DialogueId("D1_BAO_REQUEST"), context);
                Assert.That(view.Choices.Last(), Is.EqualTo(new[] { "Được thôi...", "Không, tôi cũng mệt mà.", "Khoảng cách chạy?", "Investigate" }));
                runner.Abort();

                storyState.Set(StoryFlags.BaoWatchFound, true);
                runner.StartDialogue(new DialogueId("D1_BAO_REQUEST"), context);
                Assert.That(view.Choices.Last().Last(), Is.EqualTo("Anh chỉ mới chạy 300m thôi mà..."));
            }
            finally
            {
                runner.Dispose();
            }
        }

        // ---------- Helpers ----------

        private DialogueDefinition LoadDialogue(string path)
        {
            var asset = AssetDatabase.LoadAssetAtPath<TextAsset>(path);
            Assert.That(asset, Is.Not.Null, path);
            DialogueLoadResult result = DialogueLoader.CreateDefault(_tuning.Merit).Load(asset.text, asset.name);
            Assert.That(result.Issues, Is.Empty, string.Join("\n", result.Issues));
            return result.Definition;
        }

        private IEnumerable<(string, string)> Follow(string path, string nodeId)
        {
            DialogueDefinition dialogue = LoadDialogue(path);
            var lines = new List<(string, string)>();
            while (nodeId != null && dialogue.TryGetNode(nodeId, out DialogueNode node))
            {
                lines.Add((node.Speaker, node.Text));
                nodeId = node.Next;
            }

            return lines;
        }

        private static InvestigateSet LoadSpots(out IReadOnlyList<DialogueIssue> issues)
        {
            var asset = AssetDatabase.LoadAssetAtPath<TextAsset>(SpotsPath);
            Assert.That(asset, Is.Not.Null, SpotsPath);
            InvestigateSet set = SpotSetLoader.CreateDefault().Load(asset.text, asset.name, out issues);
            Assert.That(set, Is.Not.Null, string.Join("\n", issues));
            return set;
        }

        private static string Describe(DialogueEffect effect) => effect.Kind == DialogueEffectKind.SetFlag
            ? $"SetFlag {effect.Flag}={effect.FlagValue}"
            : $"{effect.Kind} {effect.Command}({effect.CommandArgument})";

        private sealed class RecordingView : IDialogueView
        {
            public event System.Action AdvanceRequested;

            public event System.Action<int> ChoiceSelected;

            public List<string[]> Choices { get; } = new List<string[]>();

            public void ShowLine(string speaker, string text)
            {
            }

            public void ShowChoices(IReadOnlyList<string> choiceTexts) => Choices.Add(choiceTexts.ToArray());

            public void Hide()
            {
            }

            public void Unused()
            {
                AdvanceRequested?.Invoke();
                ChoiceSelected?.Invoke(0);
            }
        }
    }
}
