using System;
using System.Collections.Generic;
using CongQuaExpress.Core;
using CongQuaExpress.Dialogue;

namespace CongQuaExpress.Systems
{
    /// <summary>
    /// Talking costs time (user rule, DL-505): when one NPC conversation the player opened (click) ends after the player picked at least
    /// <see cref="TopicThreshold"/> topics, the train moves on <see cref="StationCost"/> station(s). Plain C#.
    /// <list type="bullet">
    /// <item>A <b>topic</b> is a picked choice whose path reaches another choice list (it returns to a menu). Choices that end the talk
    /// (a farewell line; leaving by a click outside, DL-506, picks no choice) and the Investigate choice are not topics (PROPOSED).</item>
    /// <item>Counted per conversation: the count restarts with every dialogue (also after Investigate reopens it).</item>
    /// <item>Not counted: an aborted dialogue, dialogues started by an event, the excluded seat-request dialogues (their outcomes have their own costs), and a
    /// conversation in which a choice already charged time (<see cref="ChoiceTimeCost.IsTimeCommand"/>), so nothing is charged twice (PROPOSED).</item>
    /// </list>
    /// </summary>
    public sealed class TalkTimeRule : IDisposable
    {
        public const int DefaultTopicThreshold = 2;
        public const int DefaultStationCost = 1;

        private readonly DialogueRunner _runner;
        private readonly DialogueLibrary _library;
        private readonly TrainJourney _journey;
        private readonly HashSet<DialogueId> _excluded;
        private int _topics;
        private bool _alreadyCharged;

        public TalkTimeRule(DialogueRunner runner, DialogueLibrary library, TrainJourney journey, IEnumerable<DialogueId> excluded,
            int topicThreshold = DefaultTopicThreshold, int stationCost = DefaultStationCost)
        {
            _runner = runner ?? throw new ArgumentNullException(nameof(runner));
            _library = library ?? throw new ArgumentNullException(nameof(library));
            _journey = journey ?? throw new ArgumentNullException(nameof(journey));
            _excluded = new HashSet<DialogueId>(excluded ?? Array.Empty<DialogueId>());
            TopicThreshold = Math.Max(1, topicThreshold);
            StationCost = Math.Max(0, stationCost);
            _runner.ChoicePicked += OnChoicePicked;
            _runner.DialogueEnded += OnDialogueEnded;
        }

        public int TopicThreshold { get; }

        public int StationCost { get; }

        /// <summary>Topics picked so far in the running conversation (debug / tests).</summary>
        public int TopicCount => _topics;

        public void Dispose()
        {
            _runner.ChoicePicked -= OnChoicePicked;
            _runner.DialogueEnded -= OnDialogueEnded;
        }

        private void OnChoicePicked(DialogueChoice choice)
        {
            foreach (DialogueEffect effect in choice.Effects)
            {
                if (effect.Kind == DialogueEffectKind.Command && ChoiceTimeCost.IsTimeCommand(effect.Command.Value))
                {
                    _alreadyCharged = true;
                }
            }

            if (_library.TryGet(_runner.CurrentDialogueId, out DialogueDefinition dialogue) && IsTopic(dialogue, choice))
            {
                _topics++;
            }
        }

        private void OnDialogueEnded(DialogueEndedArgs args)
        {
            int topics = _topics;
            bool charged = _alreadyCharged;
            _topics = 0;
            _alreadyCharged = false;

            if (args.Reason != DialogueEndReason.Completed || args.Context.Source != DialogueStartSource.PlayerInteraction
                || _excluded.Contains(args.Dialogue) || charged
                || topics < TopicThreshold || StationCost < 1)
            {
                return;
            }

            _journey.Spend(StationCost, $"nói chuyện ({topics} chủ đề, {args.Dialogue})");
        }

        /// <summary>True when the choice leads, through plain lines, to another node with choices.</summary>
        public static bool IsTopic(DialogueDefinition dialogue, DialogueChoice choice)
        {
            string next = choice.Next;
            var seen = new HashSet<string>();
            while (next != null && seen.Add(next) && dialogue.TryGetNode(next, out DialogueNode node))
            {
                if (node.HasChoices)
                {
                    return true;
                }

                next = node.Next;
            }

            return false;
        }
    }
}
