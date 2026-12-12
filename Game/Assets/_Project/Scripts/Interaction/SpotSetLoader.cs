using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using CongQuaExpress.Core;
using CongQuaExpress.Dialogue;
using CongQuaExpress.Systems;
using UnityEngine;

namespace CongQuaExpress.Interaction
{
    /// <summary>
    /// Reads and validates investigate set files (P1-30; one JSON TextAsset per set, DL-477; format <see cref="SpotSetFileData"/>).
    /// Plain C# with <c>JsonUtility</c>, following the dialogue loader's conventions (DL-447): findings are <see cref="DialogueIssue"/>s,
    /// errors reject the file, text is never trimmed or normalized.
    /// <para>Errors: empty file; malformed JSON; an object or array where text is expected; missing <c>npcId</c>; no spots; a spot without
    /// <c>id</c>; duplicate spot IDs; a region missing or without a positive width and height; <c>clue</c> missing or not exactly "true"
    /// or "false"; an effect that is not SetFlag (AwardMerit: Investigate never changes Merit, DL-115 / DL-478; Command: SetFlag effects
    /// only, DL-477); SetFlag with a missing, unknown or composite flag or a value other than "true" / "false"; <b>effects on a non-clue
    /// spot</b> (an incorrect investigation gives no clue, DL-471). Warnings: a spot with neither info nor thought text; effect fields the
    /// SetFlag type ignores.</para>
    /// </summary>
    public sealed class SpotSetLoader
    {
        private const string SetFlagType = "SetFlag";

        // JsonUtility silently turns an object or array into "" when the field is a string, so check the raw text first.
        private static readonly Regex NonTextValue = new Regex(
            "(?<!\\\\)\"(npcId|id|clue|info|thought|condition|type|flag|value|awardId|command|args)\"\\s*:\\s*[\\{\\[]",
            RegexOptions.Compiled);

        private readonly HashSet<StoryFlagId> _storedFlags = new HashSet<StoryFlagId>();
        private readonly HashSet<StoryFlagId> _compositeFlags = new HashSet<StoryFlagId>();
        private readonly ConditionEvaluator _conditions;

        /// <param name="flagCatalog">The approved Story Flags (normally <see cref="StoryFlags.CreatePrototype1Catalog"/>).</param>
        public SpotSetLoader(IEnumerable<StoryFlagDefinition> flagCatalog)
        {
            if (flagCatalog == null)
            {
                throw new ArgumentNullException(nameof(flagCatalog));
            }

            var catalog = new List<StoryFlagDefinition>(flagCatalog);
            foreach (StoryFlagDefinition definition in catalog)
            {
                (definition.IsComposite ? _compositeFlags : _storedFlags).Add(definition.Id);
            }

            _conditions = new ConditionEvaluator(new StoryState(catalog));
        }

        /// <summary>Loader for Prototype 1 (the approved flag catalogue).</summary>
        public static SpotSetLoader CreateDefault() => new SpotSetLoader(StoryFlags.CreatePrototype1Catalog());

        /// <param name="json">File content.</param>
        /// <param name="source">File or asset name, used in issue messages.</param>
        /// <returns>The set, or null when the file has errors.</returns>
        public InvestigateSet Load(string json, string source, out IReadOnlyList<DialogueIssue> issues)
        {
            var found = new List<DialogueIssue>();
            InvestigateSet set = Build(json, source ?? "<unnamed>", found);
            issues = found;
            return found.Any(issue => issue.IsError) ? null : set;
        }

        /// <summary>Loads several set files; a second file for the same NPC is rejected. Missing TextAssets are reported.</summary>
        public IReadOnlyList<InvestigateSet> LoadAll(IEnumerable<TextAsset> files, out IReadOnlyList<DialogueIssue> issues)
        {
            if (files == null)
            {
                throw new ArgumentNullException(nameof(files));
            }

            var sets = new List<InvestigateSet>();
            var allIssues = new List<DialogueIssue>();
            var sources = new Dictionary<NpcId, string>();
            int index = 0;
            foreach (TextAsset file in files)
            {
                if (file == null)
                {
                    allIssues.Add(new DialogueIssue(true, $"files[{index}]", null, "Missing TextAsset reference."));
                    index++;
                    continue;
                }

                InvestigateSet set = Load(file.text, file.name, out IReadOnlyList<DialogueIssue> fileIssues);
                allIssues.AddRange(fileIssues);
                if (set != null)
                {
                    if (sources.TryGetValue(set.Npc, out string firstSource))
                    {
                        allIssues.Add(new DialogueIssue(true, file.name, "npcId",
                            $"Duplicate investigate set for '{set.Npc}' (already defined by '{firstSource}'). This file was not loaded."));
                    }
                    else
                    {
                        sources.Add(set.Npc, file.name);
                        sets.Add(set);
                    }
                }

                index++;
            }

            issues = allIssues;
            return sets;
        }

        private InvestigateSet Build(string json, string source, List<DialogueIssue> issues)
        {
            void Error(string path, string message) => issues.Add(new DialogueIssue(true, source, path, message));
            void Warning(string path, string message) => issues.Add(new DialogueIssue(false, source, path, message));

            if (string.IsNullOrWhiteSpace(json))
            {
                Error(null, "The file is empty.");
                return null;
            }

            foreach (Match match in NonTextValue.Matches(json))
            {
                Error(match.Groups[1].Value, "Must be a text value (in quotes), not an object or array.");
            }

            SpotSetFileData data;
            try
            {
                data = JsonUtility.FromJson<SpotSetFileData>(json);
            }
            catch (ArgumentException exception)
            {
                Error(null, "Malformed JSON: " + exception.Message);
                return null;
            }

            if (data == null)
            {
                Error(null, "The file does not contain an investigate set object.");
                return null;
            }

            if (string.IsNullOrWhiteSpace(data.npcId))
            {
                Error("npcId", "Required.");
            }

            if (data.spots == null || data.spots.Length == 0)
            {
                Error("spots", "At least one spot is required.");
                return null;
            }

            var spots = new List<SpotDefinition>(data.spots.Length);
            var ids = new HashSet<string>(StringComparer.Ordinal);
            for (int i = 0; i < data.spots.Length; i++)
            {
                SpotDefinition spot = BuildSpot(data.spots[i], $"spots[{i}]", Error, Warning);
                if (spot == null)
                {
                    continue;
                }

                if (!ids.Add(spot.Id))
                {
                    Error($"spots[{i}].id", $"Duplicate spot ID '{spot.Id}'.");
                    continue;
                }

                spots.Add(spot);
            }

            if (issues.Any(issue => issue.IsError))
            {
                return null;
            }

            return new InvestigateSet(new NpcId(data.npcId), spots);
        }

        private SpotDefinition BuildSpot(SpotData data, string path, Action<string, string> error, Action<string, string> warning)
        {
            if (data == null)
            {
                error(path, "Spot is missing.");
                return null;
            }

            bool valid = true;
            if (string.IsNullOrWhiteSpace(data.id))
            {
                error(path + ".id", "Required.");
                valid = false;
            }

            Rect region = default;
            SpotRegionData r = data.region;
            if (r == null || !IsFinite(r.x) || !IsFinite(r.y) || !IsFinite(r.width) || !IsFinite(r.height) || r.width <= 0f || r.height <= 0f)
            {
                error(path + ".region", "Required, with a positive width and height (NPC-local units).");
                valid = false;
            }
            else
            {
                region = new Rect(r.x, r.y, r.width, r.height);
            }

            bool isClue = false;
            if (string.IsNullOrEmpty(data.clue))
            {
                error(path + ".clue", "Required: \"true\" or \"false\".");
                valid = false;
            }
            else if (data.clue == "true")
            {
                isClue = true;
            }
            else if (data.clue != "false")
            {
                error(path + ".clue", $"Invalid value '{data.clue}': use \"true\" or \"false\".");
                valid = false;
            }

            if (string.IsNullOrEmpty(data.info) && string.IsNullOrEmpty(data.thought))
            {
                warning(path, "The spot has neither info nor thought text; completing it shows nothing.");
            }

            DialogueEffectData[] effectData = data.effects ?? new DialogueEffectData[0];
            if (data.clue == "false" && effectData.Length > 0)
            {
                error(path + ".effects", "A non-clue spot must not have effects: an incorrect investigation gives no clue (DL-471).");
                valid = false;
            }

            var effects = new List<DialogueEffect>(effectData.Length);
            for (int k = 0; k < effectData.Length; k++)
            {
                if (TryBuildEffect(effectData[k], $"{path}.effects[{k}]", error, warning, out DialogueEffect effect))
                {
                    effects.Add(effect);
                }
                else
                {
                    valid = false;
                }
            }

            SpotVariantData[] variantData = data.variants ?? new SpotVariantData[0];
            var variants = new List<SpotVariant>(variantData.Length);
            for (int k = 0; k < variantData.Length; k++)
            {
                SpotVariantData v = variantData[k];
                string variantPath = $"{path}.variants[{k}]";
                if (v == null || string.IsNullOrWhiteSpace(v.condition))
                {
                    error(variantPath + ".condition", "Required: a Story Flag condition.");
                    valid = false;
                    continue;
                }

                if (!_conditions.TryValidate(v.condition, out string conditionError))
                {
                    error(variantPath + ".condition", conditionError);
                    valid = false;
                    continue;
                }

                if (string.IsNullOrEmpty(v.info) && string.IsNullOrEmpty(v.thought))
                {
                    warning(variantPath, "The variant has neither info nor thought text; completing the spot shows nothing.");
                }

                variants.Add(new SpotVariant(v.condition, v.info, v.thought));
            }

            return valid ? new SpotDefinition(data.id, region, isClue, data.info, data.thought, effects, data.image, variants) : null;
        }

        private bool TryBuildEffect(DialogueEffectData data, string path, Action<string, string> error, Action<string, string> warning,
            out DialogueEffect effect)
        {
            effect = default;
            if (data == null || string.IsNullOrWhiteSpace(data.type))
            {
                error(path + ".type", $"Required: '{SetFlagType}'.");
                return false;
            }

            if (data.type == "AwardMerit")
            {
                error(path + ".type", "AwardMerit is not allowed: Investigate never changes Merit (DL-115, DL-478).");
                return false;
            }

            if (data.type != SetFlagType)
            {
                error(path + ".type", $"Effect type '{data.type}' is not allowed: spot effects are '{SetFlagType}' only (DL-477).");
                return false;
            }

            WarnIfSet(data.awardId, path + ".awardId", warning);
            WarnIfSet(data.command, path + ".command", warning);
            WarnIfSet(data.args, path + ".args", warning);

            bool valid = true;
            StoryFlagId flag = default;
            if (string.IsNullOrWhiteSpace(data.flag))
            {
                error(path + ".flag", "Required.");
                valid = false;
            }
            else
            {
                flag = new StoryFlagId(data.flag);
                if (_compositeFlags.Contains(flag))
                {
                    error(path + ".flag", $"'{data.flag}' is a composite flag and cannot be set (set one of its sources).");
                    valid = false;
                }
                else if (!_storedFlags.Contains(flag))
                {
                    error(path + ".flag", $"Unknown Story Flag '{data.flag}'. Only approved flags can be used.");
                    valid = false;
                }
            }

            bool value = false;
            if (string.IsNullOrEmpty(data.value))
            {
                error(path + ".value", "Required: \"true\" or \"false\".");
                valid = false;
            }
            else if (data.value == "true")
            {
                value = true;
            }
            else if (data.value != "false")
            {
                error(path + ".value", $"Invalid value '{data.value}': use \"true\" or \"false\".");
                valid = false;
            }

            if (valid)
            {
                effect = DialogueEffect.SetFlag(flag, value);
            }

            return valid;
        }

        private static bool IsFinite(float value) => !float.IsNaN(value) && !float.IsInfinity(value);

        private static void WarnIfSet(string value, string path, Action<string, string> warning)
        {
            if (!string.IsNullOrEmpty(value))
            {
                warning(path, "Ignored for effect type 'SetFlag'.");
            }
        }
    }
}
