using System.Collections.Generic;
using System.Linq;
using CongQuaExpress.Core;
using CongQuaExpress.Dialogue;
using CongQuaExpress.Interaction;
using CongQuaExpress.Systems;
using NUnit.Framework;
using UnityEngine;

namespace CongQuaExpress.Tests.EditMode
{
    /// <summary>
    /// P1-30 spot data loader (DL-477: one JSON file per investigate set, SetFlag effects only, AwardMerit rejected). The Báo-like set is
    /// a test fixture only (spot classification DL-478); the real Báo data belongs to P1-32.
    /// </summary>
    public sealed class SpotSetLoaderTests
    {
        internal const string BaoFixtureJson = @"{ 'npcId': 'NPC_BAO', 'spots': [
            { 'id': 'TEST_OUTFIT', 'region': { 'x': -0.3, 'y': 0.6, 'width': 0.6, 'height': 0.7 }, 'clue': 'false',
              'thought': 'Thought one…' },
            { 'id': 'TEST_TAPE', 'region': { 'x': -0.1, 'y': 1.5, 'width': 0.2, 'height': 0.15 }, 'clue': 'false',
              'thought': 'Thought two...' },
            { 'id': 'TEST_WATCH', 'region': { 'x': 0.2, 'y': 0.9, 'width': 0.15, 'height': 0.1 }, 'clue': 'true',
              'info': 'Info line.', 'thought': 'Thought three',
              'effects': [ { 'type': 'SetFlag', 'flag': 'D1_BAO_WATCH_FOUND', 'value': 'true' } ] } ] }";

        private SpotSetLoader _loader;

        [SetUp]
        public void SetUp()
        {
            _loader = SpotSetLoader.CreateDefault();
        }

        [Test]
        public void ValidSet_IsLoadedInDataOrder_WithAllFields()
        {
            InvestigateSet set = Load(BaoFixtureJson, out IReadOnlyList<DialogueIssue> issues);

            Assert.That(issues, Is.Empty, string.Join("\n", issues));
            Assert.That(set.Npc, Is.EqualTo(new NpcId("NPC_BAO")));
            Assert.That(set.SpotIds, Is.EqualTo(new[] { "TEST_OUTFIT", "TEST_TAPE", "TEST_WATCH" }));
            Assert.That(set.TryGetSpot("TEST_WATCH", out SpotDefinition watch), Is.True);
            Assert.That(watch.IsClue, Is.True);
            Assert.That(watch.InfoText, Is.EqualTo("Info line."));
            Assert.That(watch.ThoughtText, Is.EqualTo("Thought three"));
            Assert.That(watch.Region, Is.EqualTo(new Rect(0.2f, 0.9f, 0.15f, 0.1f)));
            Assert.That(watch.Effects.Single().Kind, Is.EqualTo(DialogueEffectKind.SetFlag));
            Assert.That(watch.Effects.Single().Flag, Is.EqualTo(StoryFlags.BaoWatchFound));
            Assert.That(watch.Effects.Single().FlagValue, Is.True);
            set.TryGetSpot("TEST_OUTFIT", out SpotDefinition outfit);
            Assert.That(outfit.IsClue, Is.False);
            Assert.That(outfit.InfoText, Is.Empty);
            Assert.That(outfit.Effects, Is.Empty);
            Assert.That(outfit.ThoughtText, Is.EqualTo("Thought one…"), "text is kept exactly (… stays one character)");
        }

        [TestCase("", "empty")]
        [TestCase("{ 'npcId': 'NPC_X', 'spots': [ ", "Malformed JSON")]
        [TestCase("{ 'spots': [ { 'id': 'A', 'region': { 'width': 1, 'height': 1 }, 'clue': 'true', 'thought': 't' } ] }", "npcId")]
        [TestCase("{ 'npcId': 'NPC_X', 'spots': [] }", "At least one spot")]
        [TestCase("{ 'npcId': 'NPC_X', 'spots': [ { 'region': { 'width': 1, 'height': 1 }, 'clue': 'true', 'thought': 't' } ] }", "id")]
        [TestCase("{ 'npcId': 'NPC_X', 'spots': [ { 'id': 'A', 'clue': 'true', 'thought': 't' } ] }", "region")]
        [TestCase("{ 'npcId': 'NPC_X', 'spots': [ { 'id': 'A', 'region': { 'width': 0, 'height': 1 }, 'clue': 'true', 'thought': 't' } ] }", "region")]
        [TestCase("{ 'npcId': 'NPC_X', 'spots': [ { 'id': 'A', 'region': { 'width': 1, 'height': 1 }, 'thought': 't' } ] }", "clue")]
        [TestCase("{ 'npcId': 'NPC_X', 'spots': [ { 'id': 'A', 'region': { 'width': 1, 'height': 1 }, 'clue': 'yes', 'thought': 't' } ] }", "Invalid value 'yes'")]
        [TestCase("{ 'npcId': { 'a': 1 }, 'spots': [ { 'id': 'A', 'region': { 'width': 1, 'height': 1 }, 'clue': 'true', 'thought': 't' } ] }", "not an object or array")]
        public void InvalidFile_IsRejected_WithAnError(string singleQuotedJson, string expectedMessagePart)
        {
            InvestigateSet set = Load(singleQuotedJson, out IReadOnlyList<DialogueIssue> issues);

            Assert.That(set, Is.Null);
            Assert.That(issues.Where(i => i.IsError).Select(i => i.ToString()), Has.Some.Contains(expectedMessagePart));
        }

        [Test]
        public void Variants_AreLoadedInDataOrder()
        {
            InvestigateSet set = Load(@"{ 'npcId': 'NPC_X', 'spots': [
                { 'id': 'A', 'region': { 'width': 1, 'height': 1 }, 'clue': 'false', 'thought': 'plain',
                  'variants': [ { 'condition': 'D1_BAO_WATCH_FOUND', 'info': 'i1', 'thought': 't1' },
                                { 'condition': '!D1_BAO_EXPOSED', 'thought': 't2' } ] } ] }", out IReadOnlyList<DialogueIssue> issues);

            Assert.That(issues, Is.Empty, string.Join("\n", issues));
            set.TryGetSpot("A", out SpotDefinition spot);
            Assert.That(spot.ThoughtText, Is.EqualTo("plain"));
            Assert.That(spot.Variants.Select(v => (v.Condition, v.InfoText, v.ThoughtText)), Is.EqualTo(new[]
            {
                ("D1_BAO_WATCH_FOUND", "i1", "t1"), ("!D1_BAO_EXPOSED", "", "t2"),
            }));
        }

        [TestCase("'condition': 'D1_NOT_A_FLAG'", "Unknown Story Flag")]
        [TestCase("'condition': ''", "condition")]
        [TestCase("'condition': 'D1_BAO_WATCH_FOUND &&'", "condition")]
        public void InvalidVariant_IsRejected(string conditionField, string expectedMessagePart)
        {
            InvestigateSet set = Load(@"{ 'npcId': 'NPC_X', 'spots': [
                { 'id': 'A', 'region': { 'width': 1, 'height': 1 }, 'clue': 'false', 'thought': 't',
                  'variants': [ { " + conditionField + @", 'thought': 'v' } ] } ] }", out IReadOnlyList<DialogueIssue> issues);

            Assert.That(set, Is.Null);
            Assert.That(issues.Where(i => i.IsError).Select(i => i.ToString()), Has.Some.Contains(expectedMessagePart));
        }

        [Test]
        public void DuplicateSpotIds_AreRejected()
        {
            InvestigateSet set = Load(@"{ 'npcId': 'NPC_X', 'spots': [
                { 'id': 'A', 'region': { 'width': 1, 'height': 1 }, 'clue': 'false', 'thought': 't' },
                { 'id': 'A', 'region': { 'width': 1, 'height': 1 }, 'clue': 'true', 'thought': 't' } ] }", out IReadOnlyList<DialogueIssue> issues);

            Assert.That(set, Is.Null);
            Assert.That(issues.Select(i => i.ToString()), Has.Some.Contains("Duplicate spot ID 'A'"));
        }

        [TestCase("{ 'type': 'AwardMerit', 'awardId': 'D1_MERIT_BAO_SEAT_GIVEN' }", "never changes Merit")]
        [TestCase("{ 'type': 'Command', 'command': 'OPEN_INVESTIGATE' }", "SetFlag' only")]
        [TestCase("{ 'type': 'Teleport' }", "not allowed")]
        [TestCase("{ 'type': 'SetFlag', 'flag': 'D1_UNKNOWN', 'value': 'true' }", "Unknown Story Flag")]
        [TestCase("{ 'type': 'SetFlag', 'flag': 'D1_KHANH_STORY_DISCOVERED', 'value': 'true' }", "composite")]
        [TestCase("{ 'type': 'SetFlag', 'flag': 'D1_BAO_WATCH_FOUND' }", "value")]
        [TestCase("{ 'type': 'SetFlag', 'flag': 'D1_BAO_WATCH_FOUND', 'value': 'TRUE' }", "Invalid value 'TRUE'")]
        public void ClueSpotEffects_OnlyValidSetFlagIsAccepted(string effectJson, string expectedMessagePart)
        {
            InvestigateSet set = Load(@"{ 'npcId': 'NPC_X', 'spots': [
                { 'id': 'A', 'region': { 'width': 1, 'height': 1 }, 'clue': 'true', 'thought': 't', 'effects': [ " + effectJson + " ] } ] }",
                out IReadOnlyList<DialogueIssue> issues);

            Assert.That(set, Is.Null);
            Assert.That(issues.Where(i => i.IsError).Select(i => i.ToString()), Has.Some.Contains(expectedMessagePart));
        }

        [Test]
        public void NonClueSpot_WithEffects_IsRejected_BecauseAnIncorrectInvestigationGivesNoClue()
        {
            InvestigateSet set = Load(@"{ 'npcId': 'NPC_X', 'spots': [
                { 'id': 'A', 'region': { 'width': 1, 'height': 1 }, 'clue': 'false', 'thought': 't',
                  'effects': [ { 'type': 'SetFlag', 'flag': 'D1_BAO_WATCH_FOUND', 'value': 'true' } ] } ] }", out IReadOnlyList<DialogueIssue> issues);

            Assert.That(set, Is.Null);
            Assert.That(issues.Select(i => i.ToString()), Has.Some.Contains("non-clue spot must not have effects"));
        }

        [Test]
        public void SpotWithoutAnyText_IsAWarningOnly()
        {
            InvestigateSet set = Load("{ 'npcId': 'NPC_X', 'spots': [ { 'id': 'A', 'region': { 'width': 1, 'height': 1 }, 'clue': 'false' } ] }",
                out IReadOnlyList<DialogueIssue> issues);

            Assert.That(set, Is.Not.Null);
            Assert.That(issues.Single().IsError, Is.False);
            Assert.That(issues.Single().Message, Does.Contain("neither info nor thought"));
        }

        [Test]
        public void LoadAll_RejectsASecondSetForTheSameNpc_AndReportsMissingAssets()
        {
            var first = new TextAsset(BaoFixtureJson.Replace('\'', '"')) { name = "First" };
            var second = new TextAsset(BaoFixtureJson.Replace('\'', '"')) { name = "Second" };
            try
            {
                IReadOnlyList<InvestigateSet> sets = _loader.LoadAll(new[] { first, null, second }, out IReadOnlyList<DialogueIssue> issues);

                Assert.That(sets.Count, Is.EqualTo(1));
                Assert.That(issues.Count(i => i.IsError), Is.EqualTo(2));
                Assert.That(issues.Select(i => i.ToString()), Has.Some.Contains("Missing TextAsset"));
                Assert.That(issues.Select(i => i.ToString()), Has.Some.Contains("Duplicate investigate set for 'NPC_BAO'"));
            }
            finally
            {
                Object.DestroyImmediate(first);
                Object.DestroyImmediate(second);
            }
        }

        private InvestigateSet Load(string singleQuotedJson, out IReadOnlyList<DialogueIssue> issues) =>
            _loader.Load(singleQuotedJson.Replace('\'', '"'), "TestSet", out issues);
    }
}
