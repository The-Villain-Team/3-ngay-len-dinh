using System.Collections.Generic;
using CongQuaExpress.Core;
using CongQuaExpress.DevTools;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace CongQuaExpress.Tests.EditMode
{
    /// <summary>
    /// P1-29 / P1-28 configuration (DL-443, DL-484: values in the shared config with status and source) and the temporary
    /// station-arrival stub (DL-474): fires once after the configured delay, at station index 1, through both its hooks.
    /// </summary>
    public sealed class BaoPhase2ConfigTests
    {
        private const string Tuning = "Assets/_Project/Data/TuningConfig.asset";

        private GameObject _stubObject;

        [TearDown]
        public void TearDown()
        {
            if (_stubObject != null)
            {
                Object.DestroyImmediate(_stubObject);
            }
        }

        [Test]
        public void TuningConfig_HasNpcAndEventSections_WithStatusAndSource()
        {
            var tuning = AssetDatabase.LoadAssetAtPath<TuningConfig>(Tuning);
            Assert.That(tuning, Is.Not.Null);
            Assert.That(tuning.Npc, Is.Not.Null, "Npc section (P1-29)");
            Assert.That(tuning.Events, Is.Not.Null, "Events section (P1-28)");

            TunedFloat speed = tuning.Npc.WalkSpeed;
            Assert.That(speed.Value, Is.GreaterThan(0f));
            Assert.That(speed.Status, Is.EqualTo(ConfigValueStatus.Proposed));
            Assert.That(speed.Source, Is.Not.Empty);

            TunedFloat delay = tuning.Events.StationStubDelaySeconds;
            Assert.That(delay.Value, Is.GreaterThanOrEqualTo(0f));
            Assert.That(delay.Status, Is.EqualTo(ConfigValueStatus.Proposed));
            Assert.That(delay.Source, Is.Not.Empty);
        }

        [Test]
        public void StationStub_FiresOnceAfterTheConfiguredDelay_AtStationOne()
        {
            var tuning = AssetDatabase.LoadAssetAtPath<TuningConfig>(Tuning);
            StationArrivalStub stub = CreateStub(tuning);
            var fired = new List<int>();
            var unityFired = new List<int>();
            stub.StationArrived += fired.Add;
            stub.OnStationArrived.AddListener(unityFired.Add);

            float delay = tuning.Events.StationStubDelaySeconds.Value;
            Assert.That(stub.DelaySeconds, Is.EqualTo(delay));
            Assert.That(stub.StationIndex, Is.EqualTo(1));

            if (delay > 0.01f)
            {
                Assert.That(stub.Tick(delay * 0.5f), Is.False);
                Assert.That(fired, Is.Empty);
            }

            Assert.That(stub.Tick(delay + 1f), Is.True);
            Assert.That(stub.Tick(100f), Is.False, "the automatic report is sent once");
            Assert.That(fired, Is.EqualTo(new[] { 1 }));
            Assert.That(unityFired, Is.EqualTo(new[] { 1 }));
            Assert.That(stub.HasFired, Is.True);
        }

        [Test]
        public void StationStub_ManualFire_ReportsAgain()
        {
            StationArrivalStub stub = CreateStub(AssetDatabase.LoadAssetAtPath<TuningConfig>(Tuning));
            var fired = new List<int>();
            stub.StationArrived += fired.Add;
            stub.Fire();
            stub.Fire();
            Assert.That(fired, Is.EqualTo(new[] { 1, 1 }), "repeats are the EventDirector's job to ignore");
        }

        private StationArrivalStub CreateStub(TuningConfig tuning)
        {
            _stubObject = new GameObject("StationArrivalStub (test)");
            var stub = _stubObject.AddComponent<StationArrivalStub>();
            var serialized = new SerializedObject(stub);
            serialized.FindProperty("_tuning").objectReferenceValue = tuning;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            return stub;
        }
    }
}
