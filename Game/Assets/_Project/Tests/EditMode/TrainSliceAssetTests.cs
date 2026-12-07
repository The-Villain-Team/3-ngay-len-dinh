using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using CongQuaExpress.Core;
using CongQuaExpress.Train;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace CongQuaExpress.Tests.EditMode
{
    /// <summary>
    /// Checks of the real assets of the train-slice work package: P1-04 configuration (every section assigned, every value with a
    /// status and a source), the Day 1 seat setup (P1-18, DL-206, DL-207) and the standard carriage prefab (P1-08, DL-201).
    /// </summary>
    public sealed class TrainSliceAssetTests
    {
        private const string Tuning = "Assets/_Project/Data/TuningConfig.asset";
        private const string Setup = "Assets/_Project/Data/SeatSetup_Day1.asset";
        private const string CarriagePrefab = "Assets/_Project/Prefabs/Train/Carriage.prefab";

        [Test]
        public void TuningConfig_HasEverySection()
        {
            var tuning = AssetDatabase.LoadAssetAtPath<TuningConfig>(Tuning);
            Assert.That(tuning, Is.Not.Null);
            Assert.That(tuning.Merit, Is.Not.Null);
            Assert.That(tuning.Ui, Is.Not.Null);
            Assert.That(tuning.Player, Is.Not.Null);
            Assert.That(tuning.Interaction, Is.Not.Null);
            Assert.That(tuning.Camera, Is.Not.Null);
            Assert.That(tuning.Investigate, Is.Not.Null);
            Assert.That(tuning.Timer, Is.Not.Null);
        }

        [Test]
        public void EveryTunedValue_HasASource_AndPositiveTimesAndRates()
        {
            var tuning = AssetDatabase.LoadAssetAtPath<TuningConfig>(Tuning);
            var sections = new ScriptableObject[] { tuning.Player, tuning.Interaction, tuning.Camera, tuning.Investigate, tuning.Timer };
            int count = 0;
            foreach (ScriptableObject section in sections)
            {
                foreach (PropertyInfo property in section.GetType().GetProperties())
                {
                    object value = property.GetValue(section);
                    if (value is TunedFloat f)
                    {
                        count++;
                        Assert.That(f.Source, Is.Not.Empty, $"{section.name}.{property.Name} has no source");
                        Assert.That(f.Value, Is.GreaterThanOrEqualTo(0f), $"{section.name}.{property.Name}");
                    }
                    else if (value is TunedBool b)
                    {
                        count++;
                        Assert.That(b.Source, Is.Not.Empty, $"{section.name}.{property.Name} has no source");
                    }
                }
            }

            // 23 train-slice values + 3 Investigate values added by P1-30 (attempt budget, Focus View size and offset)
            // + 2 Investigate screen values added by P1-31 (NPC height share, NPC screen position)
            // − 11 Stamina values (stamina removed, DL-505)
            // + 1 Camera EndMargin (end-wall art visible at the train ends, DL-539, 2026-12-07).
            Assert.That(count, Is.EqualTo(18));
        }

        [Test]
        public void ValuesMatchTheirSources()
        {
            var tuning = AssetDatabase.LoadAssetAtPath<TuningConfig>(Tuning);
            Assert.That(tuning.Player.HoldToStandSeconds.Value, Is.EqualTo(0.45f));
            Assert.That(tuning.Player.HoldToStandSeconds.Status, Is.EqualTo(ConfigValueStatus.BaselineForTesting));
            Assert.That(tuning.Player.StandUpSeconds.Value, Is.EqualTo(0.5f));
            Assert.That(tuning.Interaction.GetRange(false), Is.EqualTo(1.5f).Within(1e-5f));
            Assert.That(tuning.Interaction.GetRange(true), Is.EqualTo(3.4f).Within(1e-5f));
            Assert.That(tuning.Camera.OrthographicSize.Value, Is.EqualTo(3.45f)); // DL-541 (was 2.925, DL-412)
            Assert.That(tuning.Investigate.SpotHoldSeconds.Value, Is.EqualTo(0.4f));
            Assert.That(tuning.Timer.DurationSeconds.Value, Is.EqualTo(180f));
            Assert.That(tuning.Ui.ToastDurationSeconds, Is.EqualTo(1.2f));
        }

        [Test]
        public void SeatSetup_StartsThePlayerOnT1_04_Car1IsFull_OtherCarsKeepOneFreeSeat()
        {
            var setup = AssetDatabase.LoadAssetAtPath<SeatSetupConfig>(Setup);
            Assert.That(setup.PlayerStartSeat, Is.EqualTo(new SeatId("T1-04")));
            Assert.That(setup.PlayerStartStatus, Is.EqualTo(ConfigValueStatus.Confirmed));
            Assert.That(setup.InitialSeatCountsAsPlayerFirstSit.Status, Is.EqualTo(ConfigValueStatus.Tbd));

            var used = new HashSet<SeatId> { setup.PlayerStartSeat };
            var npcs = new HashSet<NpcId>();
            foreach (SeatSetupEntry entry in setup.Entries)
            {
                Assert.That(used.Add(entry.Seat), Is.True, $"seat {entry.Seat} listed twice");
                Assert.That(npcs.Add(entry.Npc), Is.True, $"NPC {entry.Npc} placed twice");
                Assert.That(entry.Source, Is.Not.Empty);
            }

            for (int car = 1; car <= 4; car++)
            {
                int free = 0;
                for (int seat = 1; seat <= 12; seat++)
                {
                    if (!used.Contains(new SeatId($"T{car}-{seat:00}")))
                    {
                        free++;
                    }
                }

                // DL-505: seat requests only make sense in a full car. Car 1 (start, Báo, Quân) is full apart from the player's seat;
                // each other car keeps exactly one free seat for the player, which makes that car full once the player sits there.
                Assert.That(free, Is.EqualTo(car == 1 ? 0 : 1), $"car {car} free seats (DL-505)");
            }
        }

        [Test]
        public void CarriagePrefab_Has12SeatsIn1Row_3Doors_AndANonInteractiveDecorativeRow()
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(CarriagePrefab);
            var carriage = prefab.GetComponent<Carriage>();
            Assert.That(carriage.Validate(), Is.Empty);

            Seat[] seats = carriage.GetSeats();
            Assert.That(seats.Select(s => s.Number), Is.EquivalentTo(Enumerable.Range(1, 12)));
            int interactable = LayerMask.NameToLayer("Interactable");
            foreach (Seat seat in seats)
            {
                Assert.That(seat.gameObject.layer, Is.EqualTo(interactable));
                Assert.That(seat.GetComponent<Collider2D>(), Is.Not.Null);
            }

            float[] xs = seats.OrderBy(s => s.Number).Select(s => s.transform.localPosition.x).ToArray();
            for (int i = 1; i < xs.Length; i++)
            {
                Assert.That(xs[i], Is.GreaterThan(xs[i - 1]), "numbered 01–12 left to right (DL-205)");
            }

            Transform deco = prefab.transform.Find("DecorativeRow");
            Assert.That(deco, Is.Not.Null);
            Assert.That(deco.GetComponentsInChildren<Collider2D>(true), Is.Empty, "decorative seats are not pickable (DL-201)");
            Assert.That(deco.GetComponentsInChildren<Seat>(true), Is.Empty, "decorative seats are not in the registry (DL-201)");
            foreach (Transform child in deco)
            {
                Assert.That(LayerMask.LayerToName(child.gameObject.layer), Is.EqualTo("Decorative"));
            }
        }
    }
}
