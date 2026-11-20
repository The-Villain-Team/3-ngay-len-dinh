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
    /// P1-24 dialogue library: JSON TextAssets imported by Unity, the default loader (approved flags + shared Merit configuration),
    /// duplicate dialogue IDs and files with errors. The sample file contains placeholder text only.
    /// </summary>
    public sealed class DialogueLibraryTests
    {
        private const string SamplePath = "Assets/_Project/Tests/EditMode/TestData/SampleDialogue.json";
        private const string TuningConfigPath = "Assets/_Project/Data/TuningConfig.asset";

        private readonly List<TextAsset> _created = new List<TextAsset>();
        private DialogueLoader _loader;
        private TextAsset _sample;

        [SetUp]
        public void SetUp()
        {
            var tuning = AssetDatabase.LoadAssetAtPath<TuningConfig>(TuningConfigPath);
            Assert.That(tuning, Is.Not.Null, $"Missing shared configuration at {TuningConfigPath}.");
            _loader = DialogueLoader.CreateDefault(tuning.Merit);

            _sample = AssetDatabase.LoadAssetAtPath<TextAsset>(SamplePath);
            Assert.That(_sample, Is.Not.Null, $"Missing sample at {SamplePath}.");
        }

        [TearDown]
        public void TearDown()
        {
            foreach (TextAsset asset in _created)
            {
                Object.DestroyImmediate(asset);
            }

            _created.Clear();
        }

        [Test]
        public void SampleFile_LoadsWithTheDefaultLoader()
        {
            DialogueLibrary library = DialogueLibrary.Build(_loader, new[] { _sample }, out IReadOnlyList<DialogueIssue> issues);

            Assert.That(issues, Is.Empty, string.Join("\n", issues));
            Assert.That(library.Count, Is.EqualTo(1));
            Assert.That(library.TryGet(new DialogueId("TEST_SAMPLE_DIALOGUE"), out DialogueDefinition dialogue), Is.True);

            Assert.That(dialogue.Nodes.Select(n => n.Id), Is.EqualTo(new[] { "start", "ask", "end" }));
            DialogueNode ask = dialogue.Nodes[1];
            Assert.That(ask.Choices.Count, Is.EqualTo(2));
            Assert.That(ask.Choices[0].Effects.Select(e => e.Kind),
                Is.EqualTo(new[] { DialogueEffectKind.SetFlag, DialogueEffectKind.AwardMerit, DialogueEffectKind.Command }));
            Assert.That(ask.Choices[0].Effects[1].Award, Is.EqualTo(MeritAwards.BaoSeatGiven));
            Assert.That(ask.Choices[1].Condition, Is.EqualTo("D1_BAO_WATCH_FOUND && !D1_BAO_EXPOSED"));
            Assert.That(ask.Choices[1].Effects[0].FlagValue, Is.False);
        }

        [Test]
        public void SampleFile_VietnameseText_SurvivesTheUnityImportExactly()
        {
            DialogueLibrary library = DialogueLibrary.Build(_loader, new[] { _sample }, out _);
            library.TryGet(new DialogueId("TEST_SAMPLE_DIALOGUE"), out DialogueDefinition dialogue);

            Assert.That(dialogue.Nodes[0].Speaker, Is.EqualTo("Người mẫu A"));
            Assert.That(dialogue.Nodes[0].Text, Is.EqualTo("Đây là câu thoại mẫu để kiểm thử... Không phải nội dung cốt truyện."));
            Assert.That(dialogue.Nodes[1].Text,
                Is.EqualTo("Dấu tiếng Việt: ă â đ ê ô ơ ư — ả ấ ầ ẩ ẫ ậ; dấu ba chấm một ký tự… và \"ngoặc kép\"."));
            Assert.That(dialogue.Nodes[1].Choices[0].Text, Is.EqualTo("Lựa chọn mẫu 1..."));
            Assert.That(dialogue.Nodes[1].Choices[0].Effects[2].CommandArgument, Is.EqualTo("tham số mẫu"));
        }

        [Test]
        public void DuplicateDialogueId_KeepsTheFirst_AndReportsTheSecond()
        {
            TextAsset copy = CreateTextAsset("SampleCopy", _sample.text);

            DialogueLibrary library = DialogueLibrary.Build(_loader, new[] { _sample, copy }, out IReadOnlyList<DialogueIssue> issues);

            Assert.That(library.Count, Is.EqualTo(1));
            DialogueIssue issue = issues.Single();
            Assert.That(issue.IsError, Is.True);
            Assert.That(issue.Source, Is.EqualTo("SampleCopy"));
            Assert.That(issue.Message, Does.Contain("Duplicate dialogue ID 'TEST_SAMPLE_DIALOGUE'"));
        }

        [Test]
        public void FileWithErrors_IsLeftOut_OthersStillLoad()
        {
            TextAsset broken = CreateTextAsset("Broken",
                "{ \"dialogueId\": \"TEST_BROKEN\", \"nodes\": [ { \"id\": \"n1\", \"speaker\": \"A\", \"text\": \"T\", \"next\": \"n9\" } ] }");

            DialogueLibrary library = DialogueLibrary.Build(_loader, new[] { broken, _sample, null }, out IReadOnlyList<DialogueIssue> issues);

            Assert.That(library.Count, Is.EqualTo(1));
            Assert.That(library.Contains(new DialogueId("TEST_SAMPLE_DIALOGUE")), Is.True);
            Assert.That(library.Contains(new DialogueId("TEST_BROKEN")), Is.False);
            Assert.That(issues.Count(i => i.IsError), Is.EqualTo(2), string.Join("\n", issues));
            Assert.That(issues.Any(i => i.Source == "files[2]" && i.Message.Contains("Missing TextAsset")), Is.True);
        }

        [Test]
        public void DefaultLoader_RejectsAnAwardMissingFromTheSharedConfig()
        {
            string json = _sample.text.Replace("D1_MERIT_BAO_SEAT_GIVEN", "D1_MERIT_NOT_CONFIGURED");

            DialogueLoadResult result = _loader.Load(json, "Edited");

            Assert.That(result.Succeeded, Is.False);
            Assert.That(result.Errors.Single().Message, Does.Contain("Unknown Merit award ID 'D1_MERIT_NOT_CONFIGURED'"));
        }

        private TextAsset CreateTextAsset(string name, string text)
        {
            var asset = new TextAsset(text) { name = name };
            _created.Add(asset);
            return asset;
        }
    }
}
