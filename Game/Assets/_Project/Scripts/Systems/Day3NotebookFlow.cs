using System;
using CongQuaExpress.Core;
using CongQuaExpress.NPC;
using UnityEngine;

namespace CongQuaExpress.Systems
{
    /// <summary>Where the day 3 notebook event is.</summary>
    public enum Day3NotebookStep
    {
        /// <summary>Before the second-to-last station: Ánh Dương is on the train.</summary>
        Waiting,

        /// <summary>She walks to the nearest door to get off.</summary>
        Leaving,

        /// <summary>She is gone; her sketchbook lies on the floor where she stood.</summary>
        NotebookDown,

        /// <summary>The player picked it up (<c>D3_ANH_DUONG_NOTEBOOK_PICKED</c>).</summary>
        Picked,

        /// <summary>The train moved on before the player picked it up: someone else took it.</summary>
        Gone,
    }

    /// <summary>Draws the notebook lying on the floor (the host: a greybox prop the player can click).</summary>
    public interface INotebookProp
    {
        void Show(Vector2 position);

        void Hide();
    }

    /// <summary>
    /// Day 3, Ánh Dương's sketchbook (user 2026-12-13, DL-623; greybox, wording PROPOSED). The day 4 condition
    /// <c>D3_ANH_DUONG_NOTEBOOK_PICKED</c> (DL-517) is set here.
    /// <list type="number">
    /// <item>At the second-to-last station of day 3 (Đại học Quốc gia, also with the Tân Cảng start) Ánh Dương walks to the nearest door
    /// and gets off.</item>
    /// <item>Her sketchbook stays on the floor where she stood (<see cref="INotebookProp"/>). Clicking it opens
    /// <see cref="Dialogue"/>: her drawings, the name "Ánh Dương" on the cover, and, after the talk with Chú Trần on day 2, the
    /// protagonist recognises the name. "Nhặt giữ lại" runs <see cref="CommandIds.NotebookPicked"/>.</item>
    /// <item>If the train reaches the next station first, the notebook is gone.</item>
    /// </list>
    /// Plain C#; the story host builds it (day 3 only) and ticks nothing: it reacts to stations, arrivals and the command.
    /// </summary>
    public sealed class Day3NotebookFlow : IDisposable
    {
        public static readonly NpcId AnhDuong = NpcIds.Of(NpcIds.AnhDuong);
        public static readonly DialogueId Dialogue = new DialogueId("D3_ANH_DUONG_NOTEBOOK");

        private readonly TrainJourney _journey;
        private readonly INpcMover _mover;
        private readonly IStoryState _story;
        private readonly Func<bool> _active;
        private readonly Func<float, float?> _doorX;
        private readonly INotebookProp _prop;
        private Vector2 _dropAt;

        /// <param name="active">True on day 3 (and not while the day changes).</param>
        /// <param name="doorXFrom">The nearest door to an x position; null = none (she leaves at once).</param>
        public Day3NotebookFlow(EventDirector director, TrainJourney journey, INpcMover mover, IStoryState story, Func<bool> active,
            Func<float, float?> doorXFrom, INotebookProp prop)
        {
            if (director == null) { throw new ArgumentNullException(nameof(director)); }

            _journey = journey ?? throw new ArgumentNullException(nameof(journey));
            _mover = mover ?? throw new ArgumentNullException(nameof(mover));
            _story = story ?? throw new ArgumentNullException(nameof(story));
            _active = active ?? (() => true);
            _doorX = doorXFrom ?? (_ => null);
            _prop = prop ?? throw new ArgumentNullException(nameof(prop));
            director.RegisterDeferredCommand(new CommandId(CommandIds.NotebookPicked), _ => Pick(), true);
            _journey.StationArrived += OnStationArrived;
            _mover.Arrived += OnArrived;
        }

        public Day3NotebookStep Step { get; private set; } = Day3NotebookStep.Waiting;

        /// <summary>The station where she gets off: the one before the final station.</summary>
        public int DropStation => _journey.FinalStationIndex - 1;

        public void Dispose()
        {
            _journey.StationArrived -= OnStationArrived;
            _mover.Arrived -= OnArrived;
        }

        private void OnStationArrived(int index)
        {
            if (Step == Day3NotebookStep.NotebookDown && index > DropStation)
            {
                _prop.Hide();
                Step = Day3NotebookStep.Gone;
                Debug.Log("[Day3Notebook] The train moved on: the sketchbook is gone.");
                return;
            }

            if (Step != Day3NotebookStep.Waiting || index != DropStation || !_active() || !_mover.TryGetPosition(AnhDuong, out Vector2 at))
            {
                return;
            }

            _dropAt = at;
            float? door = _doorX(at.x);
            if (door.HasValue && Mathf.Abs(door.Value - at.x) > 0.01f && _mover.MoveTo(AnhDuong, door.Value))
            {
                Step = Day3NotebookStep.Leaving;
                Debug.Log($"[Day3Notebook] Ánh Dương gets off: she walks to the door at x {door.Value:0.00}.");
                return;
            }

            GetOff();
        }

        private void OnArrived(NpcId npc)
        {
            if (Step == Day3NotebookStep.Leaving && npc == AnhDuong)
            {
                GetOff();
            }
        }

        private void GetOff()
        {
            _mover.Remove(AnhDuong);
            _prop.Show(_dropAt);
            Step = Day3NotebookStep.NotebookDown;
            Debug.Log("[Day3Notebook] Ánh Dương got off; her sketchbook lies on the floor.");
        }

        private void Pick()
        {
            if (Step != Day3NotebookStep.NotebookDown)
            {
                return;
            }

            _prop.Hide();
            _story.Set(StoryFlags.AnhDuongNotebookPicked, true);
            Step = Day3NotebookStep.Picked;
            Debug.Log("[Day3Notebook] The player picked up Ánh Dương's sketchbook.");
        }
    }
}
