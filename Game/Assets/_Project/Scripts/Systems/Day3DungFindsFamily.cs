using System;
using CongQuaExpress.Core;
using CongQuaExpress.Dialogue;
using CongQuaExpress.NPC;
using CongQuaExpress.Train;
using UnityEngine;

namespace CongQuaExpress.Systems
{
    /// <summary>
    /// Day 3 (user 2026-12-07, DL-533): when Anh Dũng's talk ends in "END hòa giải" (<see cref="StoryFlags.DungConvinced"/>) or in the
    /// "BAD END" ("Anh đi đi...", <see cref="StoryFlags.DungGoesUnadvised"/>), he goes to find Chị Xuân and Bé Bi once that talk ends:
    /// he walks alone and sets <see cref="StoryFlags.DungWithFamily"/> once he reaches Chị Xuân. If she is not on
    /// the train he walks off through the nearest car connector (to look in another car) and leaves. Once per run. Plain C#; the story
    /// host owns it.
    /// </summary>
    public sealed class Day3DungFindsFamily : IDisposable
    {
        public static readonly NpcId Dung = new NpcId(NpcIds.AnhDung);
        public static readonly NpcId Xuan = new NpcId(NpcIds.ChiXuan);
        public static readonly DialogueId Dialogue = new DialogueId("D3_ANH_DUNG");

        public const float StandBesideOffsetX = 1.25f;
        public const float StandApartOffsetX = 2.85f;

        private readonly IDialogueRunner _runner;
        private readonly IStoryState _story;
        private readonly INpcMover _mover;
        private readonly SeatRegistry _seats;
        private readonly Func<float, float?> _nearestConnectorX;
        private bool _leaving;
        private bool _approachingFamily;

        public Day3DungFindsFamily(IDialogueRunner runner, IStoryState story, INpcMover mover, Func<float, float?> nearestConnectorX,
            SeatRegistry seats = null)
        {
            _runner = runner ?? throw new ArgumentNullException(nameof(runner));
            _story = story ?? throw new ArgumentNullException(nameof(story));
            _mover = mover ?? throw new ArgumentNullException(nameof(mover));
            _seats = seats;
            _nearestConnectorX = nearestConnectorX ?? (_ => null);
            _runner.DialogueEnded += OnDialogueEnded;
            _mover.Arrived += OnArrived;
        }

        /// <summary>True once he has set off.</summary>
        public bool Started { get; private set; }

        public bool IsTravelling => _approachingFamily || _leaving;

        public event Action BadEndingReached;

        /// <summary>"family" once he reaches Chị Xuân, or "left" when he goes to look in another car.</summary>
        public string Outcome { get; private set; } = string.Empty;

        public void Dispose()
        {
            _runner.DialogueEnded -= OnDialogueEnded;
            _mover.Arrived -= OnArrived;
        }

        private void OnDialogueEnded(DialogueEndedArgs args)
        {
            bool goes = _story.Get(StoryFlags.DungConvinced) || _story.Get(StoryFlags.DungGoesUnadvised);
            if (Started || args.Dialogue != Dialogue || !goes || !_mover.TryGetPosition(Dung, out Vector2 dung))
            {
                return;
            }

            Started = true;
            SeatOccupant occupant = SeatOccupant.ForNpc(Dung);
            if (_seats != null && _seats.TryGetSeatOf(occupant, out SeatId seat))
            {
                _seats.Release(seat, occupant);
            }

            if (_mover.TryGetPosition(Xuan, out Vector2 xuan))
            {
                float offset = _story.Get(StoryFlags.DungConvinced) ? StandBesideOffsetX : StandApartOffsetX;
                _approachingFamily = _mover.MoveTo(Dung, xuan.x + offset);
                if (_approachingFamily)
                {
                    return;
                }
            }

            GoLookInAnotherCar(dung.x);
        }

        private void GoLookInAnotherCar(float fromX)
        {
            Outcome = "left";
            float? connector = _nearestConnectorX(fromX);
            _leaving = true;
            if (!connector.HasValue || !_mover.MoveTo(Dung, connector.Value))
            {
                _mover.Remove(Dung);
                _leaving = false;
            }

            Debug.Log("[Day3Dung] Chị Xuân is not here; Anh Dũng goes to look for them in another car.");
        }

        private void OnArrived(NpcId npc)
        {
            if (npc != Dung)
            {
                return;
            }

            if (_leaving)
            {
                _leaving = false;
                _mover.Remove(Dung);
            }
            else if (_approachingFamily)
            {
                _approachingFamily = false;
                if (_mover.TryGetPosition(Xuan, out _))
                {
                    Outcome = "family";
                    _story.Set(StoryFlags.DungWithFamily, true);
                    if (_story.Get(StoryFlags.DungGoesUnadvised))
                    {
                        BadEndingReached?.Invoke();
                    }
                }
                else if (_mover.TryGetPosition(Dung, out Vector2 dung))
                {
                    GoLookInAnotherCar(dung.x);
                }
            }
        }
    }
}
