using System.Collections.Generic;
using System.Linq;
using CongQuaExpress.Core;
using CongQuaExpress.Dialogue;
using CongQuaExpress.NPC;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace CongQuaExpress.Tests.EditMode
{
    /// <summary>Plan Day 3, Phase A: the six placeholder Day 3 NPCs (ids and click dialogue).</summary>
    public sealed class Day3SkeletonTests
    {
        [Test]
        public void Day3NpcIds_AreSixDistinctStrings()
        {
            Assert.That(NpcIds.Day3.Length, Is.EqualTo(6));
            Assert.That(NpcIds.Day3.Distinct().Count(), Is.EqualTo(6));
            Assert.That(NpcIds.Day3.Intersect(NpcIds.Day2), Is.Empty);
        }

        [Test]
        public void EveryDay3Npc_HasAPlaceholderDialogueThatLoads()
        {
            string[] files = { "D3_GIA_HUY", "D3_THIEN_BAO", "D3_THIEN_AN", "D3_CHI_XUAN", "D3_BE_BI", "D3_ANH_DUNG" };
            TuningConfig tuning = AssetDatabase.LoadAssetAtPath<TuningConfig>("Assets/_Project/Data/TuningConfig.asset");
            TextAsset[] assets = files.Select(f => AssetDatabase.LoadAssetAtPath<TextAsset>($"Assets/_Project/Data/Dialogue/{f}.json")).ToArray();
            Assert.That(assets, Has.None.Null);

            DialogueLibrary library = DialogueLibrary.Build(DialogueLoader.CreateDefault(tuning.Merit), assets,
                out IReadOnlyList<DialogueIssue> issues);

            Assert.That(issues, Is.Empty, string.Join("\n", issues));
            for (int i = 0; i < files.Length; i++)
            {
                Assert.That(library.TryGet(new DialogueId(files[i]), out _), Is.True, files[i]);
                Assert.That(assets[i].text, Does.Contain("[PLACEHOLDER]"), files[i]);
            }
        }
    }
}
