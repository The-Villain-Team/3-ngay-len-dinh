using CongQuaExpress.Train;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace CongQuaExpress.Tests.EditMode
{
    /// <summary>Carriage doors (user 2026-12-12): open only once the train has stopped, shut before it leaves; prefab wiring.</summary>
    public sealed class CarriageDoorsTests
    {
        private const float Delay = 0.6f;
        private const float Close = 1.1f;
        private const float Lead = 0.8f;

        [Test]
        public void Doors_StayShut_WhileTheTrainMoves()
        {
            foreach (var phase in new[] { OutsideViewScroller.Phase.Cruising, OutsideViewScroller.Phase.Braking, OutsideViewScroller.Phase.Accelerating })
            {
                Assert.That(CarriageDoors.WantsOpen(phase, 5f, 10f, Delay, Close, Lead), Is.False, phase.ToString());
            }
        }

        [Test]
        public void Doors_OpenOnlyAfterTheTrainHasStoodForTheDelay()
        {
            Assert.That(CarriageDoors.WantsOpen(OutsideViewScroller.Phase.Stopped, 0.1f, 11f, Delay, Close, Lead), Is.False);
            Assert.That(CarriageDoors.WantsOpen(OutsideViewScroller.Phase.Stopped, 0.7f, 11f, Delay, Close, Lead), Is.True);
        }

        [Test]
        public void Doors_StartClosingInTimeToBeShutBeforeDeparture()
        {
            Assert.That(CarriageDoors.WantsOpen(OutsideViewScroller.Phase.Stopped, 9f, Close + Lead + 0.01f, Delay, Close, Lead), Is.True);
            Assert.That(CarriageDoors.WantsOpen(OutsideViewScroller.Phase.Stopped, 9f, Close + Lead - 0.01f, Delay, Close, Lead), Is.False);
        }

        [Test]
        public void CarriagePrefab_HasThreeDoors_WithMaskedLeaves()
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_Project/Prefabs/Train/Carriage.prefab");
            Assert.That(prefab, Is.Not.Null);
            var doors = prefab.GetComponentInChildren<CarriageDoors>(true);
            Assert.That(doors, Is.Not.Null, "CarriageDoors on TrainArt/Doors");
            var so = new SerializedObject(doors);
            Assert.That(so.FindProperty("_leftLeaves").arraySize, Is.EqualTo(3));
            Assert.That(so.FindProperty("_rightLeaves").arraySize, Is.EqualTo(3));
            Assert.That(doors.GetComponentsInChildren<SpriteMask>(true).Length, Is.EqualTo(3));
            for (int i = 0; i < 3; i++)
            {
                var leaf = (Transform)so.FindProperty("_leftLeaves").GetArrayElementAtIndex(i).objectReferenceValue;
                Assert.That(leaf, Is.Not.Null);
                foreach (var sr in leaf.GetComponentsInChildren<SpriteRenderer>(true))
                {
                    Assert.That(sr.maskInteraction, Is.EqualTo(SpriteMaskInteraction.VisibleInsideMask), sr.name);
                }
            }
        }
    }
}
