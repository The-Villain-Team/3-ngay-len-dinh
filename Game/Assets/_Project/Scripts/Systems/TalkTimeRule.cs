using System;
using System.Collections.Generic;
using CongQuaExpress.Core;
using CongQuaExpress.Dialogue;

namespace CongQuaExpress.Systems
{
    /// <summary>
    /// Talking costs time (user rule, DL-505): when the player picks the <see cref="TopicThreshold"/>-th topic in one NPC conversation they
    /// opened (click), the train moves on <see cref="StationCost"/> station(s) at once, while the talk goes on (DL-580, user 2026-12-12;
    /// before: when the conversation ended). Plain C#.
    /// <list type="bullet">
    /// <item>A <b>topic</b> is a picked choice whose path reaches another choice list (it returns to a menu). Choices that end the talk
    /// (a farewell line; leaving by a click outside, DL-506, picks no choice) and the Investigate choice are not topics (PROPOSED).</item>
    /// <item>Counted per conversation: the count restarts with every dialogue (also after Investigate reopens it).</item>
    /// <item>Not counted: dialogues started by an event, the excluded seat-request dialogues (their outcomes have their own costs), and a
    /// conversation in which a choice already charged time (<see cref="ChoiceTimeCost.IsTimeCommand"/>), so nothing is charged twice (PROPOSED).
    /// At most one charge per conversation. A conversation aborted after the charge keeps it (the station has already passed).</item>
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
        private bool _chargedByRule;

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

            DialogueId id = _runner.CurrentDialogueId;
            if (_library.TryGet(id, out DialogueDefinition dialogue) && IsTopic(dialogue, choice))
            {
                _topics++;
            }

            if (_alreadyCharged || _chargedByRule || _topics < TopicThreshold || StationCost < 1
                || _runner.CurrentContext.Source != DialogueStartSource.PlayerInteraction || _excluded.Contains(id))
            {
                return;
            }

            _chargedByRule = true;
            _journey.Spend(StationCost, $"nói chuyện ({_topics} chủ đề, {id})");
        }

        /// <summary>
        /// Stations this rule would charge if <paramref name="choice"/> were picked now in the running conversation (0 otherwise), so the
        /// dialogue box can show the "-1 ga" mark before the pick (user 2026-12-13: Khánh's topics cost a station without warning).
        /// </summary>
        public int CostOf(DialogueChoice choice)
        {
            if (choice == null || _alreadyCharged || _chargedByRule || StationCost < 1 || !_runner.IsRunning
                || _runner.CurrentContext.Source != DialogueStartSource.PlayerInteraction)
            {
                return 0;
            }

            DialogueId id = _runner.CurrentDialogueId;
            if (_excluded.Contains(id) || !_library.TryGet(id, out DialogueDefinition dialogue) || !IsTopic(dialogue, choice))
            {
                return 0;
            }

            foreach (DialogueEffect effect in choice.Effects)
            {
                if (effect.Kind == DialogueEffectKind.Command && ChoiceTimeCost.IsTimeCommand(effect.Command.Value))
                {
                    return 0; // the choice charges its own time (and its own mark)
                }
            }

            return _topics + 1 >= TopicThreshold ? StationCost : 0;
        }

        private void OnDialogueEnded(DialogueEndedArgs args)
        {
            _topics = 0;
            _alreadyCharged = false;
            _chargedByRule = false;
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
