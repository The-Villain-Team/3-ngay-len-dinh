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
    /// <summary>DL-598 talk acting: the "expression" field, the speaker / listener rules and the Day 1 data ↔ sprite set.</summary>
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
        public void ProposalScene_NobodyFallsBackToTheDefaultPose_AndSheListensFromNoOn()
        {
            // DL-615 (user 2026-12-13): the listener keeps its last expression; Khánh listens while she says she is leaving, and from
            // "Không!" on Minh Anh listens (if that art exists).
            var loader = DialogueLoader.CreateDefault(AssetDatabase.LoadAssetAtPath<TuningConfig>("Assets/_Project/Data/TuningConfig.asset").Merit);
            DialogueLoadResult result = loader.Load(File.ReadAllText("Assets/_Project/Data/Dialogue/D1_KHANH_PROPOSAL.json"), "proposal");
            Assert.That(result.Succeeded, Is.True, result.Describe());
            HeldExpressionScene scene = DialogueActing.HeldScenes["D1_KHANH_PROPOSAL"];

            foreach (bool listenArt in new[] { true, false })
            {
                var held = new Dictionary<string, string>(scene.Start);
                var shown = new List<string>();
                foreach (DialogueNode node in result.Definition.Nodes.Where(n => n.Id.StartsWith("p")))
                {
                    DialogueActing.AdvanceHeld(held, node, scene, (speaker, key) => listenArt);
                    shown.Add($"{node.Id}: {held["Khánh"]}/{held["Minh Anh"]}");
                }

                string listening = listenArt ? "Listen" : "Sad";
                string heListens = listenArt ? "Listen" : "Earnest";
                Assert.That(shown, Is.EqualTo(new[]
                {
                    "p1_gf: Earnest/Surprised", "p2_khanh: Earnest/Surprised", $"p3_gf: {heListens}/Sad", $"p4_gf: {heListens}/Sad",
                    $"p5_khanh: Firm/{listening}", $"p6_khanh: Earnest/{listening}", $"p7_khanh: Earnest/{listening}", $"p8_khanh: Earnest/{listening}",
                }));
            }
        }

        [Test]
        public void SpriteName_IsBaseUnderscoreExpression()
        {
            Assert.That(TalkExpressionSet.SpriteName("PLAYER_Stand", "Smug"), Is.EqualTo("PLAYER_Stand_Smug"));
        }

        [Test]
        public void EveryDayOneExpression_HasASpriteForItsSpeaker()
        {
            Assert.That(CheckDayExpressions("D1_*.json"), Is.EqualTo(88), "Day 1 lines with an expression");
        }

        [Test]
        public void EveryDayTwoExpression_HasASpriteForItsSpeaker()
        {
            Assert.That(CheckDayExpressions("D2_*.json"), Is.EqualTo(78), "Day 2 lines with an expression");
        }

        [Test]
        public void EveryDayThreeExpression_HasASpriteForItsSpeaker()
        {
            Assert.That(CheckDayExpressions("D3_*.json"), Is.GreaterThanOrEqualTo(126));
        }

        /// <summary>Asserts every tagged line of the matching files has a sprite for its speaker; returns how many lines were checked.</summary>
        private static int CheckDayExpressions(string pattern)
        {
            var set = AssetDatabase.LoadAssetAtPath<TalkExpressionSet>(SetPath);
            Assert.That(set, Is.Not.Null, SetPath);
            Assert.That(set.Sprites, Has.None.Null);
            HashSet<string> names = new HashSet<string>(set.Sprites.Select(s => s.name));

            int checkedNodes = 0;
            foreach (string file in Directory.GetFiles("Assets/_Project/Data/Dialogue", pattern))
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

            return checkedNodes;
        }

        [Test]
        public void EveryReactionAndHeldExpression_HasASpriteForItsCharacter()
        {
            var set = AssetDatabase.LoadAssetAtPath<TalkExpressionSet>(SetPath);
            HashSet<string> names = new HashSet<string>(set.Sprites.Select(s => s.name));
            foreach (KeyValuePair<string, KeyValuePair<string, string>> reaction in DialogueActing.Reactions)
            {
                string id = DialogueActing.SpeakerNpcs[reaction.Value.Key];
                Assert.That(names.Any(n => n.StartsWith(id + "_") && n.EndsWith("_" + reaction.Value.Value)), Is.True,
                    $"{reaction.Key}: no sprite {id}_<pose>_{reaction.Value.Value}");
            }

            Assert.That(DialogueActing.Reactions["D1_PHOTO_GIRL/ready_nvc"],
                Is.EqualTo(new KeyValuePair<string, string>("Quỳnh Anh", "Hopeful")), "shining eyes when the player offers help (user 2026-12-13)");
            Assert.That(DialogueActing.HeldScenes["D1_PHOTO_GIRL"].Start["Quỳnh Anh"], Is.EqualTo("Talk"), "she looks up at the player (user 2026-12-13)");
            Assert.That(names, Does.Contain("NPC_PHOTO_GIRL_Stand_Talk"));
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

        [Test]
        public void Player_CarriesMuopThroughEveryStep_AndCanPointFromEitherPose()
        {
            const string dir = "Assets/_Project/Frontend/WorldArt/Characters/";
            var set = AssetDatabase.LoadAssetAtPath<TalkExpressionSet>(SetPath);
            foreach (string pose in new[] { "Stand", "Sit", "Walk_01", "Walk_02", "Walk_03", "Walk_04" })
            {
                Sprite original = AssetDatabase.LoadAssetAtPath<Sprite>(dir + "PLAYER_" + pose + ".png");
                Sprite carry = set.Find(original, "Carry");
                Assert.That(carry, Is.Not.Null, pose);
                if (pose.StartsWith("Walk"))
                {
                    Assert.That(carry.pivot, Is.EqualTo(original.pivot), pose);
                    Assert.That(carry.pixelsPerUnit, Is.EqualTo(original.pixelsPerUnit), pose);
                    Assert.That(carry.rect, Is.EqualTo(original.rect), pose);
                }
                else
                {
                    Assert.That(set.Find(original, "Point"), Is.Not.Null, pose);
                }
            }
        }

        [TestCase("NPC_CHU_TRAN", "Warm", "Sad")]
        [TestCase("NPC_ANH_HUNG", "Teach", "Praise")]
        public void SeatedLoops_CanShowExpressionsFromEveryFrame(string actor, string first, string second)
        {
            var set = AssetDatabase.LoadAssetAtPath<TalkExpressionSet>(SetPath);
            for (int frame = 1; frame <= 3; frame++)
            {
                string path = $"Assets/_Project/Frontend/WorldArt/Characters/{actor}_Sit_0{frame}.png";
                Sprite sit = AssetDatabase.LoadAssetAtPath<Sprite>(path);
                Assert.That(set.Find(sit, first), Is.Not.Null, path);
                Assert.That(set.Find(sit, second), Is.Not.Null, path);
            }
        }

        [Test]
        public void Nhi_RespondsBeforeSpeaking_AndQuanCanReactWhileSeated()
        {
            var set = AssetDatabase.LoadAssetAtPath<TalkExpressionSet>(SetPath);
            const string dir = "Assets/_Project/Frontend/WorldArt/Characters/";
            Sprite nhi = AssetDatabase.LoadAssetAtPath<Sprite>(dir + "NPC_PINK_HAIR_GIRL_Sit.png");
            Sprite phone1 = AssetDatabase.LoadAssetAtPath<Sprite>(dir + "NPC_PINK_HAIR_GIRL_Sit_Phone1.png");
            Sprite phone2 = AssetDatabase.LoadAssetAtPath<Sprite>(dir + "NPC_PINK_HAIR_GIRL_Sit_Phone2.png");
            Sprite quan = AssetDatabase.LoadAssetAtPath<Sprite>(dir + "NPC_QUAN_Sit.png");
            foreach (string node in new[] { "warn_1", "warn_3", "warn_5", "warn_7" })
            {
                var reaction = DialogueActing.Reactions["D1_PINK_HAIR_GIRL/" + node];
                Assert.That(reaction.Key, Is.EqualTo("Nhi"));
                Sprite expected = set.Find(nhi, reaction.Value);
                Assert.That(expected, Is.Not.Null, node);
                Assert.That(set.Find(phone1, reaction.Value), Is.EqualTo(expected), node);
                Assert.That(set.Find(phone2, reaction.Value), Is.EqualTo(expected), node);
            }
            Assert.That(set.Find(quan, "Panic"), Is.Not.Null);
        }

        [Test]
        public void StrapPose_WithoutAVariant_UsesTheStandVariant()
        {
            const string dir = "Assets/_Project/Frontend/WorldArt/Characters/";
            var set = AssetDatabase.LoadAssetAtPath<TalkExpressionSet>(SetPath);
            Sprite baoStand = AssetDatabase.LoadAssetAtPath<Sprite>(dir + "NPC_BAO_Stand.png");
            Sprite baoHold = AssetDatabase.LoadAssetAtPath<Sprite>(dir + "NPC_BAO_StandStrap.png");
            Sprite workerStand = AssetDatabase.LoadAssetAtPath<Sprite>(dir + "NPC_WORKER_Stand.png");
            Sprite workerHold = AssetDatabase.LoadAssetAtPath<Sprite>(dir + "NPC_WORKER_StandStrap.png");

            // "Ngầu..." → praise_2: Báo holds the strap but has only a Stand "Arrogant" picture.
            Assert.That(DialogueActing.FindVariant(set, baoHold, baoHold, baoStand, "Arrogant").name, Is.EqualTo("NPC_BAO_Stand_Arrogant"));
            Assert.That(DialogueActing.FindVariant(set, baoHold, null, null, "Arrogant"), Is.Null, "no strap pose: no fallback");
            // The strap pose's own variant wins when it exists.
            Assert.That(DialogueActing.FindVariant(set, workerHold, workerHold, workerStand, "Pain").name, Is.EqualTo("NPC_WORKER_StandStrap_Pain"));
            Assert.That(DialogueActing.FindVariant(set, workerHold, workerHold, workerStand, "Smile").name, Is.EqualTo("NPC_WORKER_Stand_Smile"));
        }
    }
}
