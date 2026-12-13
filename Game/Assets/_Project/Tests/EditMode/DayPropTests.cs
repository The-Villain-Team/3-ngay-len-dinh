using CongQuaExpress.NPC;
using NUnit.Framework;
using UnityEngine;

namespace CongQuaExpress.Tests.EditMode
{
    /// <summary>Day-only scene passengers (user 2026-12-11: the new car-1 passengers are day 1 only).</summary>
    public sealed class DayPropTests
    {
        [Test]
        public void ShownOn_OnlyListedDays()
        {
            int[] dayOne = { 1 };
            Assert.That(DayProp.ShownOn(1, dayOne), Is.True);
            Assert.That(DayProp.ShownOn(2, dayOne), Is.False);
            Assert.That(DayProp.ShownOn(3, dayOne), Is.False);
            Assert.That(DayProp.ShownOn(4, dayOne), Is.False);
            Assert.That(DayProp.ShownOn(2, new[] { 1, 2 }), Is.True);
            Assert.That(DayProp.ShownOn(1, null), Is.False);
        }

        [Test]
        public void Apply_HidesThePassengerItCoversOnItsDay_ShowsItAgainOnOtherDays()
        {
            var prop = new GameObject("Prop").AddComponent<DayProp>();
            var passenger = new GameObject("Passenger").AddComponent<SpriteRenderer>();
            try
            {
                var so = new UnityEditor.SerializedObject(prop);
                SerializedPassengers(so).arraySize = 1;
                SerializedPassengers(so).GetArrayElementAtIndex(0).objectReferenceValue = passenger;
                so.ApplyModifiedPropertiesWithoutUndo();

                prop.Apply(1);
                Assert.That(prop.gameObject.activeSelf, Is.True);
                Assert.That(passenger.enabled, Is.False, "day 1: the character covers the seat");

                prop.Apply(2);
                Assert.That(prop.gameObject.activeSelf, Is.False);
                Assert.That(passenger.enabled, Is.True, "day 2: the background passenger is back, the seat is not empty");

                prop.Apply(1);
                Assert.That(prop.gameObject.activeSelf, Is.True, "back on day 1 (Dev Panel day switch)");
                Assert.That(passenger.enabled, Is.False);
            }
            finally
            {
                Object.DestroyImmediate(prop.gameObject);
                Object.DestroyImmediate(passenger.gameObject);
            }
        }

        [Test]
        public void IsShownOn_FollowsTheListedDays()
        {
            var prop = new GameObject("Prop").AddComponent<DayProp>();
            try
            {
                var so = new UnityEditor.SerializedObject(prop);
                so.FindProperty("_days").arraySize = 1;
                so.FindProperty("_days").GetArrayElementAtIndex(0).intValue = 3;
                so.ApplyModifiedPropertiesWithoutUndo();
                Assert.That(prop.IsShownOn(3), Is.True);
                Assert.That(prop.IsShownOn(1), Is.False);
            }
            finally
            {
                Object.DestroyImmediate(prop.gameObject);
            }
        }

        private static UnityEditor.SerializedProperty SerializedPassengers(UnityEditor.SerializedObject so) =>
            so.FindProperty("_seatPassengers");
    }
}
