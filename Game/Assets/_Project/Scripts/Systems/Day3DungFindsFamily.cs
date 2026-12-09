using System;
using CongQuaExpress.Core;
using CongQuaExpress.Dialogue;
using CongQuaExpress.NPC;
using UnityEngine;

namespace CongQuaExpress.Systems
{
    /// <summary>
    /// Day 3 (user 2026-12-07, DL-533): when Anh Dũng's talk ends in "END hòa giải" (<see cref="StoryFlags.DungConvinced"/>) or in the
    /// "BAD END" ("Anh đi đi...", <see cref="StoryFlags.DungGoesUnadvised"/>), he goes to find Chị Xuân and Bé Bi once that talk ends:
    /// he walks to stand beside Chị Xuân (and sets <see cref="StoryFlags.DungWithFamily"/>, which picks the mood lines). If she is not on
    /// the train he walks off through the nearest car connector (to look in another car) and leaves. Once per run. Plain C#; the story
    /// host owns it.
    /// </summary>
    public sealed class Day3DungFindsFamily : IDisposable
    {
        public static readonly NpcId Dung = new NpcId(NpcIds.AnhDung);
        public static readonly NpcId Xuan = new NpcId(NpcIds.ChiXuan);
        public static readonly DialogueId Dialogue = new DialogueId("D3_ANH_DUNG");

        /// <summary>Where he stops, from Chị Xuân's x: on the side away from the player who stepped aside (PROPOSED).</summary>
        public const float StandBesideOffsetX = -1.1f;

        private readonly IDialogueRunner _runner;
        private readonly IStoryState _story;
        private readonly INpcMover _mover;
        private readonly Func<float, float?> _nearestConnectorX;
        private bool _leaving;

        public Day3DungFindsFamily(IDialogueRunner runner, IStoryState story, INpcMover mover, Func<float, float?> nearestConnectorX)
        {
            _runner = runner ?? throw new ArgumentNullException(nameof(runner));
            _story = story ?? throw new ArgumentNullException(nameof(story));
            _mover = mover ?? throw new ArgumentNullException(nameof(mover));
            _nearestConnectorX = nearestConnectorX ?? (_ => null);
            _runner.DialogueEnded += OnDialogueEnded;
            _mover.Arrived += OnArrived;
        }

        /// <summary>True once he has set off.</summary>
        public bool Started { get; private set; }

        /// <summary>"family" (walks to Chị Xuân), "left" (she is not here: he goes to another car); empty before.</summary>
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
            if (_mover.TryGetPosition(Xuan, out Vector2 xuan))
            {
                Outcome = "family";
                _story.Set(StoryFlags.DungWithFamily, true);
                _mover.MoveTo(Dung, xuan.x + StandBesideOffsetX);
                Debug.Log("[Day3Dung] Anh Dũng goes to Chị Xuân and Bé Bi.");
                return;
            }

            Outcome = "left";
            float? connector = _nearestConnectorX(dung.x);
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
            if (_leaving && npc == Dung)
            {
                _leaving = false;
                _mover.Remove(Dung);
            }
        }
    }
}
