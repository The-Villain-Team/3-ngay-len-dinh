using System.Linq;
using System.Text;
using CongQuaExpress.Core;
using CongQuaExpress.Dialogue;
using CongQuaExpress.Systems;
using NUnit.Framework;

namespace CongQuaExpress.Tests.EditMode
{
    /// <summary>
    /// P1-24 dialogue loader: valid data, every validation rule, and exact preservation of Vietnamese text.
    /// All dialogue text here is placeholder test data, not story content. Merit awards are test-only IDs.
    /// </summary>
    public sealed class DialogueLoaderTests
    {
        private static readonly MeritAwardId TestAward = new MeritAwardId("TEST_AWARD");

        private DialogueLoader _loader;

        [SetUp]
        public void SetUp()
        {
            _loader = new DialogueLoader(StoryFlags.CreatePrototype1Catalog(), new[] { new MeritAwardDefinition(TestAward, 1) });
        }

        // ---------- Valid data ----------

        [Test]
        public void ValidDialogue_LoadsNodesChoicesAndEffects()
        {
            DialogueLoadResult result = Load(@"{
              'dialogueId': 'TEST_D',
              'nodes': [
                { 'id': 'n1', 'speaker': 'A', 'text': 'Line 1', 'next': 'n2' },
                { 'id': 'n2', 'speaker': 'B', 'text': 'Line 2', 'choices': [
                  { 'text': 'Choice 1', 'condition': 'D1_BAO_WATCH_FOUND', 'next': 'n3', 'effects': [
                    { 'type': 'SetFlag', 'flag': 'D1_BAO_EXPOSED', 'value': 'true' },
                    { 'type': 'AwardMerit', 'awardId': 'TEST_AWARD' },
                    { 'type': 'Command', 'command': 'TEST_CMD', 'args': 'arg 1' } ] },
                  { 'text': 'Choice 2' } ] },
                { 'id': 'n3', 'speaker': 'A', 'text': 'Line 3' } ] }");

            Assert.That(result.Succeeded, Is.True, result.Describe());
            Assert.That(result.Issues, Is.Empty);

            DialogueDefinition dialogue = result.Definition;
            Assert.That(dialogue.Id, Is.EqualTo(new DialogueId("TEST_D")));
            Assert.That(dialogue.Nodes.Count, Is.EqualTo(3));
            Assert.That(dialogue.StartNode.Id, Is.EqualTo("n1"));
            Assert.That(dialogue.StartNode.Next, Is.EqualTo("n2"));

            Assert.That(dialogue.TryGetNode("n2", out DialogueNode n2), Is.True);
            Assert.That(n2.Speaker, Is.EqualTo("B"));
            Assert.That(n2.Next, Is.Null);
            Assert.That(n2.Choices.Count, Is.EqualTo(2));

            DialogueChoice first = n2.Choices[0];
            Assert.That(first.Condition, Is.EqualTo("D1_BAO_WATCH_FOUND"));
            Assert.That(first.Next, Is.EqualTo("n3"));
            Assert.That(first.Effects.Count, Is.EqualTo(3));
            Assert.That(first.Effects[0].Kind, Is.EqualTo(DialogueEffectKind.SetFlag));
            Assert.That(first.Effects[0].Flag, Is.EqualTo(StoryFlags.BaoExposed));
            Assert.That(first.Effects[0].FlagValue, Is.True);
            Assert.That(first.Effects[1].Kind, Is.EqualTo(DialogueEffectKind.AwardMerit));
            Assert.That(first.Effects[1].Award, Is.EqualTo(TestAward));
            Assert.That(first.Effects[2].Kind, Is.EqualTo(DialogueEffectKind.Command));
            Assert.That(first.Effects[2].Command, Is.EqualTo(new CommandId("TEST_CMD")));
            Assert.That(first.Effects[2].CommandArgument, Is.EqualTo("arg 1"));

            DialogueChoice second = n2.Choices[1];
            Assert.That(second.Condition, Is.Empty);
            Assert.That(second.Effects, Is.Empty);
            Assert.That(second.Next, Is.Null);

            Assert.That(dialogue.TryGetNode("n3", out DialogueNode n3), Is.True);
            Assert.That(n3.IsEnd, Is.True);
            Assert.That(dialogue.TryGetNode("missing", out _), Is.False);
        }

        [TestCase("\"true\"", true)]
        [TestCase("\"false\"", false)]
        [TestCase("true", true)]
        [TestCase("false", false)]
        public void SetFlag_ExplicitValue_IsKept(string jsonValue, bool expected)
        {
            DialogueLoadResult result = LoadEffect("{ 'type': 'SetFlag', 'flag': 'D1_BAO_EXPOSED', 'value': " + jsonValue.Replace('"', '\'') + " }");

            Assert.That(result.Succeeded, Is.True, result.Describe());
            Assert.That(FirstEffect(result).FlagValue, Is.EqualTo(expected));
        }

        [Test]
        public void Command_WithoutArgs_HasEmptyArgument()
        {
            DialogueLoadResult result = LoadEffect("{ 'type': 'Command', 'command': 'TEST_CMD' }");

            Assert.That(result.Succeeded, Is.True, result.Describe());
            Assert.That(FirstEffect(result).CommandArgument, Is.Empty);
        }

        [Test]
        public void Loops_AreAllowed()
        {
            DialogueLoadResult result = Load(@"{ 'dialogueId': 'TEST_D', 'nodes': [
                { 'id': 'menu', 'speaker': 'A', 'text': 'Menu', 'choices': [
                  { 'text': 'Ask again', 'next': 'answer' }, { 'text': 'Leave' } ] },
                { 'id': 'answer', 'speaker': 'B', 'text': 'Answer', 'next': 'menu' } ] }");

            Assert.That(result.Succeeded, Is.True, result.Describe());
            Assert.That(result.Issues, Is.Empty);
        }

        // ---------- Text preservation ----------

        [Test]
        public void VietnameseText_IsPreservedExactly()
        {
            const string text = "Dấu: ă â đ ê ô ơ ư ả ấ ầ ẩ ẫ ậ ỹ Ỷ — ba chấm \"...\" và \"…\"; khoảng trắng  đôi ở cuối  ";
            string json = "{ \"dialogueId\": \"TEST_D\", \"nodes\": [ { \"id\": \"n1\", \"speaker\": \"Người A\", \"text\": "
                + "\"" + text.Replace("\"", "\\\"") + "\" } ] }";

            DialogueLoadResult result = _loader.Load(json, "test");

            Assert.That(result.Succeeded, Is.True, result.Describe());
            Assert.That(result.Definition.StartNode.Text, Is.EqualTo(text));
            Assert.That(result.Definition.StartNode.Speaker, Is.EqualTo("Người A"));
            Assert.That(result.Definition.StartNode.Text.Contains("…"), Is.True, "Single-character ellipsis kept.");
            Assert.That(result.Definition.StartNode.Text.Contains("..."), Is.True, "Three-dot ellipsis kept.");
        }

        [Test]
        public void DecomposedUnicode_IsNotNormalized()
        {
            // "ế" written as e + combining circumflex + combining acute (NFD). The loader must not change the form.
            string decomposed = "Thế nhà";
            Assert.That(decomposed.IsNormalized(NormalizationForm.FormC), Is.False);

            string json = "{ \"dialogueId\": \"TEST_D\", \"nodes\": [ { \"id\": \"n1\", \"speaker\": \"A\", \"text\": \"" + decomposed + "\" } ] }";
            DialogueLoadResult result = _loader.Load(json, "test");

            Assert.That(result.Succeeded, Is.True, result.Describe());
            Assert.That(result.Definition.StartNode.Text, Is.EqualTo(decomposed));
        }

        // ---------- Structural errors ----------

        [TestCase("", TestName = "Error_EmptyFile")]
        [TestCase("   ", TestName = "Error_WhitespaceFile")]
        [TestCase("{ 'dialogueId': 'TEST_D', 'nodes': [", TestName = "Error_MalformedJson")]
        [TestCase("[1, 2]", TestName = "Error_RootIsNotAnObject")]
        public void InvalidFile_IsRejected(string json)
        {
            DialogueLoadResult result = Load(json);

            Assert.That(result.Succeeded, Is.False);
            Assert.That(result.Errors.Count(), Is.EqualTo(1), result.Describe());
        }

        [Test]
        public void MissingDialogueId_IsReported()
        {
            AssertSingleError(Load("{ 'nodes': [ { 'id': 'n1', 'speaker': 'A', 'text': 'T' } ] }"), "dialogueId", "Required");
        }

        [Test]
        public void MissingNodes_IsReported()
        {
            AssertSingleError(Load("{ 'dialogueId': 'TEST_D' }"), "nodes", "At least one node");
            AssertSingleError(Load("{ 'dialogueId': 'TEST_D', 'nodes': [] }"), "nodes", "At least one node");
        }

        [TestCase("{ 'speaker': 'A', 'text': 'T' }", "nodes[0].id", TestName = "Error_NodeWithoutId")]
        [TestCase("{ 'id': 'n1', 'text': 'T' }", "nodes[0].speaker", TestName = "Error_NodeWithoutSpeaker")]
        [TestCase("{ 'id': 'n1', 'speaker': 'A' }", "nodes[0].text", TestName = "Error_NodeWithoutText")]
        [TestCase("{ 'id': 'n1', 'speaker': 'A', 'text': '   ' }", "nodes[0].text", TestName = "Error_NodeWithBlankText")]
        public void MissingRequiredNodeField_IsReported(string node, string expectedPath)
        {
            AssertSingleError(Load("{ 'dialogueId': 'TEST_D', 'nodes': [ " + node + " ] }"), expectedPath, "Required");
        }

        [Test]
        public void DuplicateNodeId_IsReported()
        {
            DialogueLoadResult result = Load(@"{ 'dialogueId': 'TEST_D', 'nodes': [
                { 'id': 'n1', 'speaker': 'A', 'text': 'T', 'next': 'n1' },
                { 'id': 'n1', 'speaker': 'A', 'text': 'T' } ] }");

            AssertSingleError(result, "nodes[1].id", "Duplicate node ID 'n1'");
        }

        [Test]
        public void MissingNextTarget_IsReported()
        {
            AssertSingleError(Load("{ 'dialogueId': 'TEST_D', 'nodes': [ { 'id': 'n1', 'speaker': 'A', 'text': 'T', 'next': 'n9' } ] }"),
                "nodes[0].next", "Unknown node 'n9'");
        }

        [Test]
        public void MissingChoiceTarget_IsReported()
        {
            AssertSingleError(LoadChoice("{ 'text': 'C', 'next': 'nowhere' }"), "nodes[0].choices[0].next", "Unknown node 'nowhere'");
        }

        [Test]
        public void NextTogetherWithChoices_IsReported()
        {
            DialogueLoadResult result = Load(@"{ 'dialogueId': 'TEST_D', 'nodes': [
                { 'id': 'n1', 'speaker': 'A', 'text': 'T', 'next': 'n2', 'choices': [ { 'text': 'C' } ] },
                { 'id': 'n2', 'speaker': 'A', 'text': 'T' } ] }");

            AssertSingleError(result, "nodes[0]", "either 'next' or 'choices'");
        }

        [Test]
        public void ChoiceWithoutText_IsReported()
        {
            AssertSingleError(LoadChoice("{ 'condition': '' }"), "nodes[0].choices[0].text", "Required");
        }

        [TestCase("next", "{ 'id': 'n1', 'speaker': 'A', 'text': 'T', 'next': { 'id': 'n2' } }", TestName = "Error_NextIsObject")]
        [TestCase("text", "{ 'id': 'n1', 'speaker': 'A', 'text': [ 'T' ] }", TestName = "Error_TextIsArray")]
        public void ObjectOrArrayWhereTextIsExpected_IsReported(string field, string node)
        {
            DialogueLoadResult result = Load("{ 'dialogueId': 'TEST_D', 'nodes': [ " + node + " ] }");

            Assert.That(result.Succeeded, Is.False);
            Assert.That(result.Errors.Any(e => e.Path == field && e.Message.Contains("not an object or array")), Is.True, result.Describe());
        }

        // ---------- Conditions ----------

        [TestCase("D1_BAO_WATCH_FOUND &&", "Invalid condition", TestName = "Error_ConditionSyntax")]
        [TestCase("D1_GF_IN_OTHER_CAR", "Unknown Story Flag 'D1_GF_IN_OTHER_CAR'", TestName = "Error_ConditionUnknownFlag")]
        public void InvalidCondition_IsReported(string condition, string message)
        {
            AssertSingleError(LoadChoice("{ 'text': 'C', 'condition': '" + condition + "' }"), "nodes[0].choices[0].condition", message);
        }

        // ---------- Effects ----------

        [TestCase("{ 'flag': 'D1_BAO_EXPOSED', 'value': 'true' }", "type", "Required", TestName = "Error_EffectWithoutType")]
        [TestCase("{ 'type': 'GiveItem' }", "type", "Unknown effect type 'GiveItem'", TestName = "Error_UnknownEffectType")]
        [TestCase("{ 'type': 'setflag', 'flag': 'D1_BAO_EXPOSED', 'value': 'true' }", "type", "Unknown effect type 'setflag'", TestName = "Error_EffectTypeIsCaseSensitive")]
        [TestCase("{ 'type': 'SetFlag', 'value': 'true' }", "flag", "Required", TestName = "Error_SetFlagWithoutFlag")]
        [TestCase("{ 'type': 'SetFlag', 'flag': 'D1_GF_IN_OTHER_CAR', 'value': 'true' }", "flag", "Unknown Story Flag", TestName = "Error_SetFlagUnknownFlag")]
        [TestCase("{ 'type': 'SetFlag', 'flag': 'D1_GF_STORY_DISCOVERED', 'value': 'true' }", "flag", "composite flag", TestName = "Error_SetFlagCompositeFlag")]
        [TestCase("{ 'type': 'SetFlag', 'flag': 'D1_BAO_EXPOSED' }", "value", "Required", TestName = "Error_SetFlagMissingValue")]
        [TestCase("{ 'type': 'SetFlag', 'flag': 'D1_BAO_EXPOSED', 'value': null }", "value", "Required", TestName = "Error_SetFlagNullValue")]
        [TestCase("{ 'type': 'SetFlag', 'flag': 'D1_BAO_EXPOSED', 'value': 'True' }", "value", "Invalid value 'True'", TestName = "Error_SetFlagWrongCase")]
        [TestCase("{ 'type': 'SetFlag', 'flag': 'D1_BAO_EXPOSED', 'value': 'yes' }", "value", "Invalid value 'yes'", TestName = "Error_SetFlagInvalidValue")]
        [TestCase("{ 'type': 'SetFlag', 'flag': 'D1_BAO_EXPOSED', 'value': 1 }", "value", "Invalid value '1'", TestName = "Error_SetFlagNumberValue")]
        [TestCase("{ 'type': 'AwardMerit' }", "awardId", "Required", TestName = "Error_AwardWithoutId")]
        [TestCase("{ 'type': 'AwardMerit', 'awardId': 'D1_SPOT_BAO_WATCH' }", "awardId", "Unknown Merit award ID", TestName = "Error_AwardNotConfigured")]
        [TestCase("{ 'type': 'Command' }", "command", "Required", TestName = "Error_CommandWithoutId")]
        public void InvalidEffect_IsReported(string effect, string field, string message)
        {
            AssertSingleError(LoadEffect(effect), "nodes[0].choices[0].effects[0]." + field, message);
        }

        [Test]
        public void CommandArgsAsObject_IsReported()
        {
            // JsonUtility would silently turn the object into "", so the loader checks the raw text.
            DialogueLoadResult result = LoadEffect("{ 'type': 'Command', 'command': 'TEST_CMD', 'args': { 'seat': 'T1-04' } }");

            Assert.That(result.Succeeded, Is.False);
            Assert.That(result.Errors.Any(e => e.Path == "args" && e.Message.Contains("not an object or array")), Is.True, result.Describe());
        }

        [Test]
        public void EscapedQuotesInText_DoNotTriggerTheObjectCheck()
        {
            DialogueLoadResult result = Load("{ 'dialogueId': 'TEST_D', 'nodes': [ { 'id': 'n1', 'speaker': 'A', 'text': 'He said \\\"next\\\": [ok]' } ] }");

            Assert.That(result.Succeeded, Is.True, result.Describe());
        }

        [Test]
        public void MultipleErrors_AreAllReported_WithSourceAndPath()
        {
            DialogueLoadResult result = _loader.Load(J(@"{ 'dialogueId': 'TEST_D', 'nodes': [
                { 'id': 'n1', 'speaker': 'A', 'text': 'T', 'next': 'n9', 'choices': [ { 'text': 'C', 'next': 'n8' } ] } ] }"), "MyFile");

            Assert.That(result.Succeeded, Is.False);
            Assert.That(result.Errors.Count(), Is.EqualTo(3), result.Describe());
            Assert.That(result.Describe(), Does.Contain("[Error] MyFile (TEST_D): nodes[0].next: Unknown node 'n9'."));
        }

        // ---------- Warnings ----------

        [Test]
        public void UnreachableNode_IsAWarning_NotAnError()
        {
            DialogueLoadResult result = Load(@"{ 'dialogueId': 'TEST_D', 'nodes': [
                { 'id': 'n1', 'speaker': 'A', 'text': 'T' },
                { 'id': 'orphan', 'speaker': 'A', 'text': 'T' } ] }");

            Assert.That(result.Succeeded, Is.True);
            Assert.That(result.Warnings.Single().Message, Does.Contain("'orphan' cannot be reached"));
        }

        [Test]
        public void FieldIgnoredByEffectType_IsAWarning()
        {
            DialogueLoadResult result = LoadEffect("{ 'type': 'AwardMerit', 'awardId': 'TEST_AWARD', 'flag': 'D1_BAO_EXPOSED' }");

            Assert.That(result.Succeeded, Is.True);
            Assert.That(result.Warnings.Single().Path, Is.EqualTo("nodes[0].choices[0].effects[0].flag"));
        }

        // ---------- Helpers ----------

        private static string J(string singleQuoted) => singleQuoted.Replace('\'', '"');

        private DialogueLoadResult Load(string singleQuotedJson) => _loader.Load(J(singleQuotedJson), "test");

        private DialogueLoadResult LoadChoice(string choice) =>
            Load("{ 'dialogueId': 'TEST_D', 'nodes': [ { 'id': 'n1', 'speaker': 'A', 'text': 'T', 'choices': [ " + choice + " ] } ] }");

        private DialogueLoadResult LoadEffect(string effect) => LoadChoice("{ 'text': 'C', 'effects': [ " + effect + " ] }");

        private static DialogueEffect FirstEffect(DialogueLoadResult result) => result.Definition.StartNode.Choices[0].Effects[0];

        private static void AssertSingleError(DialogueLoadResult result, string path, string messagePart)
        {
            Assert.That(result.Succeeded, Is.False, "Expected an error.");
            DialogueIssue[] errors = result.Errors.ToArray();
            Assert.That(errors.Length, Is.EqualTo(1), result.Describe());
            Assert.That(errors[0].Path, Is.EqualTo(path), result.Describe());
            Assert.That(errors[0].Message, Does.Contain(messagePart), result.Describe());
        }
    }
}
