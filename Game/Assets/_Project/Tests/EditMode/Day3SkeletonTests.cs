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
    /// <summary>Day 3 NPC set-up: the six NPC ids (Phase A), the roster (DL-528 requesters), every Day 3 dialogue file loads cleanly.</summary>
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
        public void Roster_Day3Requesters_AreManaged_ButNotOnTheTrainAtTheStart()
        {
            foreach (string requester in DayRoster.Day3Requesters)
            {
                Assert.That(DayRoster.Managed(requester), Is.True, requester);
                Assert.That(Enumerable.Range(1, 4).Any(day => DayRoster.IsVisibleAtStart(day, requester)), Is.False, requester);
            }

            foreach (string npc in new[] { NpcIds.ThienBao, NpcIds.D3Tan, NpcIds.ThienAn, NpcIds.AnhDung })
            {
                Assert.That(DayRoster.IsVisibleAtStart(3, npc), Is.True, npc);
            }

            // User 2026-12-05: Tân sits beside Thiên Bảo on day 3; Chú Chương comes only for the arrest.
            Assert.That(new[] { 1, 2, 4 }.Any(day => DayRoster.IsVisibleAtStart(day, NpcIds.D3Tan)), Is.False);
            Assert.That(DayRoster.Managed(NpcIds.D3Chuong), Is.True);
            Assert.That(Enumerable.Range(1, 4).Any(day => DayRoster.IsVisibleAtStart(day, NpcIds.D3Chuong)), Is.False);
        }

        [Test]
        public void EveryDay3Dialogue_LoadsWithoutIssues_AndHasNoPlaceholderText()
        {
            string[] files = Day3TestRig.Dialogues;
            TuningConfig tuning = AssetDatabase.LoadAssetAtPath<TuningConfig>("Assets/_Project/Data/TuningConfig.asset");
            TextAsset[] assets = files.Select(f => AssetDatabase.LoadAssetAtPath<TextAsset>($"Assets/_Project/Data/Dialogue/{f}.json")).ToArray();
            Assert.That(assets, Has.None.Null);

            DialogueLibrary library = DialogueLibrary.Build(DialogueLoader.CreateDefault(tuning.Merit), assets,
                out IReadOnlyList<DialogueIssue> issues);

            Assert.That(issues, Is.Empty, string.Join("\n", issues));
            for (int i = 0; i < files.Length; i++)
            {
                Assert.That(library.TryGet(new DialogueId(files[i]), out _), Is.True, files[i]);
                Assert.That(assets[i].text, Does.Not.Contain("[PLACEHOLDER]"), files[i]);
            }
        }
    }
}
