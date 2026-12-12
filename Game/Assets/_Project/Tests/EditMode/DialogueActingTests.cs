using System.Collections.Generic;
using System.IO;
using System.Linq;
using CongQuaExpress.Core;
using CongQuaExpress.Dialogue;
using CongQuaExpress.Systems;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace CongQuaExpress.Tests.EditMode
{
    /// <summary>DL-596 talk acting: the "expression" field, the speaker / listener rules and the Day 1 data ↔ sprite set.</summary>
    public sealed class DialogueActingTests
    {
        private const string SetPath = "Assets/_Project/Data/TalkExpressions.asset";

        [Test]
        public void Loader_ReadsTheExpression_TrimmedOrNull()
        {
            var loader = new DialogueLoader(StoryFlags.CreatePrototype1Catalog(), new MeritAwardDefinition[0]);
            DialogueLoadResult result = loader.Load(@"{ ""dialogueId"": ""TEST_D"", ""nodes"": [
                { ""id"": ""n1"", ""expression"": "" Smug "", ""speaker"": ""NVC"", ""text"": ""T"", ""next"": ""n2"" },
                { ""id"": ""n2"", ""speaker"": ""NVC"", ""text"": ""T"" } ] }", "test");

            Assert.That(result.Succeeded, Is.True, result.Describe());
            Assert.That(result.Definition.Nodes[0].Expression, Is.EqualTo("Smug"));
            Assert.That(result.Definition.Nodes[1].Expression, Is.Null);
        }

        [Test]
        public void PlayerSpeakers_AreNvcAndNvcThinking()
        {
            Assert.That(DialogueActing.IsPlayerSpeaker("NVC"), Is.True);
            Assert.That(DialogueActing.IsPlayerSpeaker("NVC (nghĩ)"), Is.True);
            Assert.That(DialogueActing.IsPlayerSpeaker("Nhi"), Is.False);
            Assert.That(DialogueActing.IsPlayerSpeaker(null), Is.False);
        }

        [Test]
        public void Listener_IsThePreviousOtherSpeaker_ElseTheNextOne_ElseNone()
        {
            Assert.That(DialogueActing.ListenerOf("Quân", "Nhi", "Nhi"), Is.EqualTo("Nhi"));
            Assert.That(DialogueActing.ListenerOf("Nhi", null, "Quân"), Is.EqualTo("Quân"), "first line: the one who answers");
            Assert.That(DialogueActing.ListenerOf("Nhi", "Nhi", "Quân"), Is.EqualTo("Quân"));
            Assert.That(DialogueActing.ListenerOf("NVC", "NVC (nghĩ)", null), Is.Null, "a thought is the same person");
            Assert.That(DialogueActing.ListenerOf("Báo", null, null), Is.Null, "no one else: the partner");
        }

        [Test]
        public void SpriteName_IsBaseUnderscoreExpression()
        {
            Assert.That(TalkExpressionSet.SpriteName("PLAYER_Stand", "Smug"), Is.EqualTo("PLAYER_Stand_Smug"));
        }

        [Test]
        public void EveryDayOneExpression_HasASpriteForItsSpeaker()
        {
            var set = AssetDatabase.LoadAssetAtPath<TalkExpressionSet>(SetPath);
            Assert.That(set, Is.Not.Null, SetPath);
            Assert.That(set.Sprites, Has.None.Null);
            HashSet<string> names = new HashSet<string>(set.Sprites.Select(s => s.name));

            int checkedNodes = 0;
            foreach (string file in Directory.GetFiles("Assets/_Project/Data/Dialogue", "D1_*.json"))
            {
                var data = JsonUtility.FromJson<DialogueFileData>(File.ReadAllText(file));
                foreach (DialogueNodeData node in data.nodes.Where(n => !string.IsNullOrEmpty(n.expression)))
                {
                    string prefix = DialogueActing.IsPlayerSpeaker(node.speaker) ? "PLAYER" : DialogueActing.SpeakerNpcs.TryGetValue(node.speaker, out string id) ? id : null;
                    Assert.That(prefix, Is.Not.Null, $"{file} {node.id}: speaker '{node.speaker}' is not in DialogueActing.SpeakerNpcs");
                    bool found = names.Any(n => n.StartsWith(prefix + "_") && n.EndsWith("_" + node.expression));
                    Assert.That(found, Is.True, $"{file} {node.id}: no sprite {prefix}_<pose>_{node.expression}");
                    checkedNodes++;
                }
            }

            Assert.That(checkedNodes, Is.EqualTo(64), "Day 1 lines with an expression (DL-596)");
        }

        [Test]
        public void SetFind_PicksTheVariantOfTheCurrentPose()
        {
            var set = AssetDatabase.LoadAssetAtPath<TalkExpressionSet>(SetPath);
            Sprite stand = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/_Project/Frontend/WorldArt/Characters/PLAYER_Stand.png");
            Sprite sit = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/_Project/Frontend/WorldArt/Characters/PLAYER_Sit.png");
            Assert.That(set.Find(stand, "Smug").name, Is.EqualTo("PLAYER_Stand_Smug"));
            Assert.That(set.Find(sit, "Smug").name, Is.EqualTo("PLAYER_Sit_Smug"));
            Assert.That(set.Find(sit, "Concerned"), Is.Null, "no seated variant: the normal sprite stays");
            Assert.That(set.Find(null, "Smug"), Is.Null);
        }
    }
}
