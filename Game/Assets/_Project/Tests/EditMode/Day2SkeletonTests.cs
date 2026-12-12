using System.Collections.Generic;
using System.Linq;
using CongQuaExpress.Core;
using CongQuaExpress.Dialogue;
using CongQuaExpress.NPC;
using CongQuaExpress.Systems;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace CongQuaExpress.Tests.EditMode
{
    /// <summary>Phase B (Day 2 skeleton): the day counter on the host and the seven placeholder Day 2 NPCs.</summary>
    public sealed class Day2SkeletonTests
    {
        private GameObject _host;
        private StorySystemsHost _story;

        [SetUp]
        public void SetUp()
        {
            _host = new GameObject("host");
            _story = _host.AddComponent<StorySystemsHost>();
        }

        [TearDown]
        public void TearDown() => Object.DestroyImmediate(_host);

        [Test]
        public void TheDayStartsAtOne_AndNewDayCountsUp_StoppingAtThree_WhileDayFourIsLocked()
        {
            // DL-517: day 4 is secret (Chú Trần + Ánh Dương's notebook); without them day 3 is the last day.
            Assert.That(_story.CurrentDay, Is.EqualTo(1));
            _story.BeginNewDay();
            Assert.That(_story.CurrentDay, Is.EqualTo(2));
            _story.BeginNewDay();
            _story.BeginNewDay();
            Assert.That(_story.CurrentDay, Is.EqualTo(DayRules.LastRegularDay));
        }

        [Test]
        public void SetDay_ClampsAndRaisesDayChangedOnlyOnAChange()
        {
            var seen = new List<int>();
            _story.DayChanged += seen.Add;

            _story.SetDay(2);
            _story.SetDay(2);
            _story.SetDay(99);
            _story.SetDay(-4);

            Assert.That(seen, Is.EqualTo(new[] { 2, StorySystemsHost.LastDay, 1 }), "the direct setter may reach day 4 (dev tools)");
        }

        [Test]
        public void Day2NpcIds_AreSevenDistinctStrings()
        {
            Assert.That(NpcIds.Day2.Length, Is.EqualTo(6)); // Chú Bảy removed (DL-600)
            Assert.That(NpcIds.Day2.Distinct().Count(), Is.EqualTo(6));
        }

        [Test]
        public void EveryDay2Npc_HasAClickDialogueThatLoads()
        {
            string[] files = { "D2_NGUYEN", "D2_KHANG", "D2_CO_HANH", "D2_CO_LAN", "D2_CHU_TRAN", "D2_ANH_HUNG" };
            TuningConfig tuning = AssetDatabase.LoadAssetAtPath<TuningConfig>("Assets/_Project/Data/TuningConfig.asset");
            TextAsset[] assets = files.Select(f => AssetDatabase.LoadAssetAtPath<TextAsset>($"Assets/_Project/Data/Dialogue/{f}.json")).ToArray();
            Assert.That(assets, Has.None.Null);

            DialogueLibrary library = DialogueLibrary.Build(DialogueLoader.CreateDefault(tuning.Merit), assets,
                out IReadOnlyList<DialogueIssue> issues);

            Assert.That(issues, Is.Empty, string.Join("\n", issues));
            foreach (string file in files)
            {
                Assert.That(library.TryGet(new DialogueId(file), out _), Is.True, file); // DL-517: real text replaces the placeholders
            }
        }
    }
}
