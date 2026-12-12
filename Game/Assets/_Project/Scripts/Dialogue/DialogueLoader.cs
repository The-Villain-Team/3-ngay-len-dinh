using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using CongQuaExpress.Core;
using CongQuaExpress.Systems;
using UnityEngine;

namespace CongQuaExpress.Dialogue
{
    /// <summary>
    /// Reads one dialogue JSON file (TA-05 → JSON) and validates it into a <see cref="DialogueDefinition"/> (P1-24).
    /// Plain C# with Unity's built-in <c>JsonUtility</c>; schema and rules in SHARED_INTERFACES §5.
    /// <para>Validation (errors reject the dialogue): malformed JSON; an object or array where text is expected; missing
    /// <c>dialogueId</c>, nodes, node <c>id</c>, <c>speaker</c>, <c>text</c> or choice <c>text</c>; duplicate node IDs; <c>next</c>
    /// together with <c>choices</c>; references to missing nodes; invalid conditions (syntax or unknown flag); unknown effect types;
    /// SetFlag with a missing, unknown or composite flag, or a <c>value</c> that is not exactly "true" or "false"; AwardMerit with an
    /// award ID that is not in the Merit configuration; Command without a command ID.
    /// Warnings: nodes that cannot be reached from the start node; effect fields that the effect type ignores.</para>
    /// Text is never trimmed, re-encoded or normalized.
    /// </summary>
    public sealed class DialogueLoader
    {
        private const string SetFlagType = "SetFlag";
        private const string AwardMeritType = "AwardMerit";
        private const string CommandType = "Command";

        // JsonUtility silently turns an object or array into "" when the field is a string, so check the raw text first.
        // The look-behind skips escaped quotes inside string values.
        private static readonly Regex NonTextValue = new Regex(
            "(?<!\\\\)\"(dialogueId|id|speaker|text|next|condition|type|flag|value|awardId|command|args)\"\\s*:\\s*[\\{\\[]",
            RegexOptions.Compiled);

        private readonly HashSet<StoryFlagId> _storedFlags = new HashSet<StoryFlagId>();
        private readonly HashSet<StoryFlagId> _compositeFlags = new HashSet<StoryFlagId>();
        private readonly HashSet<MeritAwardId> _awards = new HashSet<MeritAwardId>();
        private readonly ConditionEvaluator _conditions;

        /// <param name="flagCatalog">The approved Story Flags (normally <see cref="StoryFlags.CreatePrototype1Catalog"/>).</param>
        /// <param name="meritAwards">The configured Merit awards (normally <c>TuningConfig.Merit.Awards</c>).</param>
        public DialogueLoader(IEnumerable<StoryFlagDefinition> flagCatalog, IEnumerable<MeritAwardDefinition> meritAwards)
        {
            if (flagCatalog == null)
            {
                throw new ArgumentNullException(nameof(flagCatalog));
            }

            if (meritAwards == null)
            {
                throw new ArgumentNullException(nameof(meritAwards));
            }

            List<StoryFlagDefinition> catalog = flagCatalog.ToList();
            foreach (StoryFlagDefinition definition in catalog)
            {
                (definition.IsComposite ? _compositeFlags : _storedFlags).Add(definition.Id);
            }

            foreach (MeritAwardDefinition award in meritAwards)
            {
                _awards.Add(award.Award);
            }

            // Conditions are only validated (syntax + known flags), never evaluated, so a private StoryState is enough.
            _conditions = new ConditionEvaluator(new StoryState(catalog));
        }

        /// <summary>Loader for Prototype 1: the approved flag catalogue and the awards of the shared Merit configuration.</summary>
        public static DialogueLoader CreateDefault(MeritConfig meritConfig)
        {
            if (meritConfig == null)
            {
                throw new ArgumentNullException(nameof(meritConfig));
            }

            return new DialogueLoader(StoryFlags.CreatePrototype1Catalog(), meritConfig.Awards);
        }

        /// <param name="json">File content (UTF-8 text of the TextAsset).</param>
        /// <param name="source">File or asset name, used in issue messages.</param>
        public DialogueLoadResult Load(string json, string source)
        {
            var context = new Context(source ?? "<unnamed>");
            DialogueDefinition definition = Build(json, context);
            return new DialogueLoadResult(context.HasErrors ? null : definition, context.Issues);
        }

        private DialogueDefinition Build(string json, Context context)
        {
            if (string.IsNullOrWhiteSpace(json))
            {
                context.Error(null, "The file is empty.");
                return null;
            }

            foreach (Match match in NonTextValue.Matches(json))
            {
                context.Error(match.Groups[1].Value, "Must be a text value (in quotes), not an object or array.");
            }

            DialogueFileData data;
            try
            {
                data = JsonUtility.FromJson<DialogueFileData>(json);
            }
            catch (ArgumentException exception)
            {
                context.Error(null, "Malformed JSON: " + exception.Message);
                return null;
            }

            if (data == null)
            {
                context.Error(null, "The file does not contain a dialogue object.");
                return null;
            }

            DialogueId dialogueId = default;
            if (IsMissing(data.dialogueId))
            {
                context.Error("dialogueId", "Required.");
            }
            else
            {
                dialogueId = new DialogueId(data.dialogueId);
                context.DialogueId = data.dialogueId;
            }

            if (data.nodes == null || data.nodes.Length == 0)
            {
                context.Error("nodes", "At least one node is required (the first node is the start node).");
                return null;
            }

            // First pass: node IDs, so that references can be checked in any order.
            var nodeIds = new HashSet<string>(StringComparer.Ordinal);
            for (int i = 0; i < data.nodes.Length; i++)
            {
                DialogueNodeData node = data.nodes[i];
                string path = $"nodes[{i}]";
                if (node == null || IsMissing(node.id))
                {
                    context.Error(path + ".id", "Required.");
                }
                else if (!nodeIds.Add(node.id))
                {
                    context.Error(path + ".id", $"Duplicate node ID '{node.id}'.");
                }
            }

            var nodes = new List<DialogueNode>(data.nodes.Length);
            var byId = new Dictionary<string, DialogueNode>(StringComparer.Ordinal);
            for (int i = 0; i < data.nodes.Length; i++)
            {
                DialogueNode node = BuildNode(data.nodes[i], $"nodes[{i}]", nodeIds, context);
                if (node != null)
                {
                    nodes.Add(node);
                    if (!byId.ContainsKey(node.Id))
                    {
                        byId.Add(node.Id, node);
                    }
                }
            }

            if (context.HasErrors)
            {
                return null;
            }

            DialogueNode firstNode = null;
            var extraStarts = new List<DialogueNode>();
            string firstId = OptionalReference(data.firstNode, "firstNode", nodeIds, context);
            if (firstId != null)
            {
                firstNode = byId[firstId];
                extraStarts.Add(firstNode);
            }

            var openings = new List<KeyValuePair<string, DialogueNode>>();
            DialogueOpeningData[] openingData = data.openings ?? new DialogueOpeningData[0];
            for (int i = 0; i < openingData.Length; i++)
            {
                string path = $"openings[{i}]";
                DialogueOpeningData opening = openingData[i];
                if (opening == null || IsMissing(opening.node))
                {
                    context.Error(path + ".node", "Required.");
                    continue;
                }

                string condition = opening.condition ?? string.Empty;
                if (!_conditions.TryValidate(condition, out string conditionError))
                {
                    context.Error(path + ".condition", conditionError);
                }

                string target = OptionalReference(opening.node, path + ".node", nodeIds, context);
                if (target != null)
                {
                    openings.Add(new KeyValuePair<string, DialogueNode>(condition, byId[target]));
                    extraStarts.Add(byId[target]);
                }
            }

            if (context.HasErrors)
            {
                return null;
            }

            WarnAboutUnreachableNodes(nodes, byId, extraStarts, context);
            return new DialogueDefinition(dialogueId, nodes, byId, firstNode, openings);
        }

        private DialogueNode BuildNode(DialogueNodeData data, string path, HashSet<string> nodeIds, Context context)
        {
            if (data == null)
            {
                return null;
            }

            RequireText(data.speaker, path + ".speaker", context);
            RequireText(data.text, path + ".text", context);

            string next = OptionalReference(data.next, path + ".next", nodeIds, context);
            DialogueChoiceData[] choiceData = data.choices ?? new DialogueChoiceData[0];
            if (next != null && choiceData.Length > 0)
            {
                context.Error(path, "A node has either 'next' or 'choices', not both.");
            }

            var choices = new List<DialogueChoice>(choiceData.Length);
            for (int j = 0; j < choiceData.Length; j++)
            {
                DialogueChoice choice = BuildChoice(choiceData[j], $"{path}.choices[{j}]", nodeIds, context);
                if (choice != null)
                {
                    choices.Add(choice);
                }
            }

            return IsMissing(data.id) ? null : new DialogueNode(data.id, data.speaker, data.text, next, choices,
                data.clickOutsideToLeave, data.image, data.expression);
        }

        private DialogueChoice BuildChoice(DialogueChoiceData data, string path, HashSet<string> nodeIds, Context context)
        {
            if (data == null)
            {
                context.Error(path, "Empty choice.");
                return null;
            }

            RequireText(data.text, path + ".text", context);

            string condition = data.condition ?? string.Empty;
            if (!_conditions.TryValidate(condition, out string conditionError))
            {
                context.Error(path + ".condition", conditionError);
            }

            string next = OptionalReference(data.next, path + ".next", nodeIds, context);

            DialogueEffectData[] effectData = data.effects ?? new DialogueEffectData[0];
            var effects = new List<DialogueEffect>(effectData.Length);
            for (int k = 0; k < effectData.Length; k++)
            {
                if (TryBuildEffect(effectData[k], $"{path}.effects[{k}]", context, out DialogueEffect effect))
                {
                    effects.Add(effect);
                }
            }

            return new DialogueChoice(data.text, condition, effects, next);
        }

        private bool TryBuildEffect(DialogueEffectData data, string path, Context context, out DialogueEffect effect)
        {
            effect = default;
            if (data == null || IsMissing(data.type))
            {
                context.Error(path + ".type", $"Required: '{SetFlagType}', '{AwardMeritType}' or '{CommandType}'.");
                return false;
            }

            switch (data.type)
            {
                case SetFlagType:
                    WarnIfSet(data.awardId, path + ".awardId", data.type, context);
                    WarnIfSet(data.command, path + ".command", data.type, context);
                    WarnIfSet(data.args, path + ".args", data.type, context);
                    return TryBuildSetFlag(data, path, context, out effect);

                case AwardMeritType:
                    WarnIfSet(data.flag, path + ".flag", data.type, context);
                    WarnIfSet(data.value, path + ".value", data.type, context);
                    WarnIfSet(data.command, path + ".command", data.type, context);
                    WarnIfSet(data.args, path + ".args", data.type, context);
                    if (IsMissing(data.awardId))
                    {
                        context.Error(path + ".awardId", "Required.");
                        return false;
                    }

                    var award = new MeritAwardId(data.awardId);
                    if (!_awards.Contains(award))
                    {
                        context.Error(path + ".awardId", $"Unknown Merit award ID '{data.awardId}' (not in the Merit configuration).");
                        return false;
                    }

                    effect = DialogueEffect.AwardMerit(award);
                    return true;

                case CommandType:
                    WarnIfSet(data.flag, path + ".flag", data.type, context);
                    WarnIfSet(data.value, path + ".value", data.type, context);
                    WarnIfSet(data.awardId, path + ".awardId", data.type, context);
                    if (IsMissing(data.command))
                    {
                        context.Error(path + ".command", "Required.");
                        return false;
                    }

                    // The list of command IDs is TBD (P1-28); they are checked when commands are registered.
                    effect = DialogueEffect.RunCommand(new CommandId(data.command), data.args);
                    return true;

                default:
                    context.Error(path + ".type", $"Unknown effect type '{data.type}'. Use '{SetFlagType}', '{AwardMeritType}' or '{CommandType}'.");
                    return false;
            }
        }

        private bool TryBuildSetFlag(DialogueEffectData data, string path, Context context, out DialogueEffect effect)
        {
            effect = default;
            bool valid = true;
            StoryFlagId flag = default;

            if (IsMissing(data.flag))
            {
                context.Error(path + ".flag", "Required.");
                valid = false;
            }
            else
            {
                flag = new StoryFlagId(data.flag);
                if (_compositeFlags.Contains(flag))
                {
                    context.Error(path + ".flag", $"'{data.flag}' is a composite flag and cannot be set (set one of its sources).");
                    valid = false;
                }
                else if (!_storedFlags.Contains(flag))
                {
                    context.Error(path + ".flag", $"Unknown Story Flag '{data.flag}'. Only approved flags can be used.");
                    valid = false;
                }
            }

            bool value = false;
            if (data.value == null || data.value.Length == 0)
            {
                context.Error(path + ".value", "Required: \"true\" or \"false\".");
                valid = false;
            }
            else if (data.value == "true")
            {
                value = true;
            }
            else if (data.value != "false")
            {
                context.Error(path + ".value", $"Invalid value '{data.value}': use \"true\" or \"false\".");
                valid = false;
            }

            if (valid)
            {
                effect = DialogueEffect.SetFlag(flag, value);
            }

            return valid;
        }

        private static string OptionalReference(string target, string path, HashSet<string> nodeIds, Context context)
        {
            if (string.IsNullOrEmpty(target))
            {
                return null;
            }

            if (!nodeIds.Contains(target))
            {
                context.Error(path, $"Unknown node '{target}'.");
            }

            return target;
        }

        private static void RequireText(string value, string path, Context context)
        {
            if (IsMissing(value))
            {
                context.Error(path, "Required.");
            }
        }

        private static void WarnIfSet(string value, string path, string type, Context context)
        {
            if (!string.IsNullOrEmpty(value))
            {
                context.Warning(path, $"Ignored for effect type '{type}'.");
            }
        }

        private static void WarnAboutUnreachableNodes(List<DialogueNode> nodes, Dictionary<string, DialogueNode> byId,
            List<DialogueNode> extraStarts, Context context)
        {
            var reached = new HashSet<string>(StringComparer.Ordinal);
            var pending = new Stack<DialogueNode>();
            pending.Push(nodes[0]);
            foreach (DialogueNode start in extraStarts)
            {
                pending.Push(start);
            }

            while (pending.Count > 0)
            {
                DialogueNode node = pending.Pop();
                if (!reached.Add(node.Id))
                {
                    continue;
                }

                if (node.Next != null)
                {
                    pending.Push(byId[node.Next]);
                }

                foreach (DialogueChoice choice in node.Choices)
                {
                    if (choice.Next != null)
                    {
                        pending.Push(byId[choice.Next]);
                    }
                }
            }

            for (int i = 0; i < nodes.Count; i++)
            {
                if (!reached.Contains(nodes[i].Id))
                {
                    context.Warning($"nodes[{i}]", $"Node '{nodes[i].Id}' cannot be reached from the start node.");
                }
            }
        }

        private static bool IsMissing(string value) => string.IsNullOrWhiteSpace(value);

        private sealed class Context
        {
            private readonly string _source;
            private readonly List<DialogueIssue> _issues = new List<DialogueIssue>();

            public Context(string source) => _source = source;

            public string DialogueId { get; set; }

            public IReadOnlyList<DialogueIssue> Issues => _issues;

            public bool HasErrors { get; private set; }

            public void Error(string path, string message)
            {
                HasErrors = true;
                _issues.Add(new DialogueIssue(true, Label, path, message));
            }

            public void Warning(string path, string message) => _issues.Add(new DialogueIssue(false, Label, path, message));

            private string Label => DialogueId == null ? _source : $"{_source} ({DialogueId})";
        }
    }
}
