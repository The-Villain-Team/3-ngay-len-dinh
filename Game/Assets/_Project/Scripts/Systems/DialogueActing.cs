using System;
using System.Collections.Generic;
using CongQuaExpress.Core;
using CongQuaExpress.Dialogue;
using CongQuaExpress.NPC;
using CongQuaExpress.Player;
using UnityEngine;

namespace CongQuaExpress.Systems
{
    /// <summary>
    /// Talk acting in the carriage (user 2026-12-13, DL-598; PROPOSED). Visual only, changes no state.
    /// <list type="bullet">
    /// <item><b>Expressions:</b> while a node with <c>"expression"</c> is on screen, the speaker's <c>Body</c> shows the sprite
    /// <c>&lt;current body sprite&gt;_&lt;expression&gt;</c> from <see cref="TalkExpressionSet"/> (standing / seated / strap pose picks its
    /// own variant; a walk frame or a pose without that variant keeps the normal sprite). When the node changes or the dialogue ends,
    /// the sprite it replaced comes back, unless another system changed the body sprite meanwhile.</item>
    /// <item><b>Facing:</b> when a dialogue that has protagonist lines starts, the protagonist and the NPC of the dialogue context turn
    /// to face each other; on every line the speaker turns to its listener (the previous other speaker, else the next one, else the
    /// partner). Only standing, not walking characters turn (seated art is front view). The facing stays after the talk.</item>
    /// </list>
    /// Speakers are matched by the name in the data (<see cref="SpeakerNpcs"/>); "NVC" / "NVC (nghĩ)" is the protagonist.
    /// Runs after the pose systems (<see cref="NpcSeatPose"/>, walk animators, <see cref="PlayerOpeningActing"/>) so its sprite wins.
    /// </summary>
    [DefaultExecutionOrder(200)]
    public sealed class DialogueActing : MonoBehaviour
    {
        /// <summary>Speaker name in the dialogue data → NPC (Day 1, DL-598). An unknown name falls back to the context NPC.</summary>
        public static readonly IReadOnlyDictionary<string, string> SpeakerNpcs = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            { "Báo", NpcIds.Bao },
            { "Chương", NpcIds.Chuong },
            { "Nhi", NpcIds.PinkHairGirl },
            { "Quân", NpcIds.Quan },
            { "Khánh", NpcIds.Khanh },
            { "Minh Anh", NpcIds.KhanhGirlfriend }, // was "Bạn gái" before main renamed her (merge 2026-12-13)
            { "Quỳnh Anh", NpcIds.PhotoGirl },
            { "Anh công nhân", NpcIds.Worker },
        };

        private const float MinFacingDistance = 0.01f;

        private readonly Dictionary<string, NpcActor> _actors = new Dictionary<string, NpcActor>(StringComparer.Ordinal);
        private DialogueRunner _runner;
        private TalkExpressionSet _set;
        private PlayerController _player;
        private DialogueDefinition _dialogue;
        private DialogueNode _node;
        private string _previousSpeaker;

        // The expression on screen: renderer, the sprite shown, the sprite it replaced.
        private SpriteRenderer _target;
        private Sprite _applied;
        private Sprite _replaced;

        public static DialogueActing Create(GameObject host, DialogueRunner runner, TalkExpressionSet set, PlayerController player)
        {
            DialogueActing acting = host.AddComponent<DialogueActing>();
            acting._runner = runner;
            acting._set = set;
            acting._player = player;
            if (set == null)
            {
                Debug.LogWarning("[DialogueActing] No TalkExpressionSet assigned: talk expressions are off (facing still works).", host);
            }

            return acting;
        }

        /// <summary>The expression sprite on screen, or null (tests / debug).</summary>
        public Sprite Applied => _applied;

        /// <summary>True for the protagonist's speaker names: "NVC" and "NVC (nghĩ)".</summary>
        public static bool IsPlayerSpeaker(string speaker) =>
            speaker != null && (speaker == "NVC" || speaker.StartsWith("NVC ", StringComparison.Ordinal));

        /// <summary>
        /// Whom <paramref name="speaker"/> talks to on this line (pure rule, tests): the previous speaker if it is someone else, else the
        /// next node's speaker if someone else, else null (= the partner: protagonist ↔ context NPC).
        /// </summary>
        public static string ListenerOf(string speaker, string previousSpeaker, string nextSpeaker)
        {
            if (!string.IsNullOrEmpty(previousSpeaker) && !SameCharacter(previousSpeaker, speaker))
            {
                return previousSpeaker;
            }

            if (!string.IsNullOrEmpty(nextSpeaker) && !SameCharacter(nextSpeaker, speaker))
            {
                return nextSpeaker;
            }

            return null;
        }

        private static bool SameCharacter(string a, string b) => a == b || (IsPlayerSpeaker(a) && IsPlayerSpeaker(b));

        private void LateUpdate()
        {
            DialogueNode node = _runner != null && _runner.IsRunning ? _runner.CurrentNode : null;
            DialogueDefinition dialogue = node != null ? _runner.CurrentDialogue : null;
            if (!ReferenceEquals(node, _node) || !ReferenceEquals(dialogue, _dialogue))
            {
                Restore();
                if (dialogue != null && !ReferenceEquals(dialogue, _dialogue))
                {
                    _previousSpeaker = null;
                    OnDialogueStarted(dialogue);
                }

                _dialogue = dialogue;
                _node = node;
                if (node != null)
                {
                    OnNodeShown(node);
                }
            }

            if (_node != null)
            {
                KeepExpression();
            }
        }

        private void OnDisable() => Restore();

        private void OnDialogueStarted(DialogueDefinition dialogue)
        {
            bool hasPlayerLines = false;
            foreach (DialogueNode n in dialogue.Nodes)
            {
                hasPlayerLines |= IsPlayerSpeaker(n.Speaker);
            }

            Transform npc = ContextNpc();
            if (!hasPlayerLines || npc == null || _player == null)
            {
                return;
            }

            Face(_player.transform, npc.position.x);
            Face(npc, _player.transform.position.x);
        }

        private void OnNodeShown(DialogueNode node)
        {
            Transform speaker = Resolve(node.Speaker);
            string next = null;
            if (node.Next != null && _dialogue != null && _dialogue.TryGetNode(node.Next, out DialogueNode nextNode))
            {
                next = nextNode.Speaker;
            }

            string listenerName = ListenerOf(node.Speaker, _previousSpeaker, next);
            Transform listener = listenerName != null ? Resolve(listenerName)
                : IsPlayerSpeaker(node.Speaker) ? ContextNpc() : (_player != null ? _player.transform : null);
            if (speaker != null && listener != null && listener != speaker)
            {
                Face(speaker, listener.position.x);
            }

            _previousSpeaker = node.Speaker;
            _target = node.Expression != null && speaker != null ? BodyOf(speaker) : null;
        }

        /// <summary>Shows the expression on the speaker's body; re-applied when a pose system changes the base sprite.</summary>
        private void KeepExpression()
        {
            if (_target == null || _set == null || _node.Expression == null)
            {
                return;
            }

            Sprite current = _target.sprite;
            if (current == _applied && current != null)
            {
                return;
            }

            Sprite art = _set.Find(current, _node.Expression);
            if (art == null)
            {
                _applied = null; // a pose without this expression (or a walk frame): keep the normal sprite
                return;
            }

            _replaced = current;
            _applied = art;
            _target.sprite = art;
        }

        private void Restore()
        {
            if (_target != null && _applied != null && _target.sprite == _applied && _replaced != null)
            {
                _target.sprite = _replaced;
            }

            _target = null;
            _applied = null;
            _replaced = null;
        }

        // ---------- Characters ----------

        private Transform Resolve(string speaker)
        {
            if (IsPlayerSpeaker(speaker))
            {
                return _player != null ? _player.transform : null;
            }

            if (speaker != null && SpeakerNpcs.TryGetValue(speaker, out string id))
            {
                NpcActor actor = FindActor(id);
                if (actor != null)
                {
                    return actor.transform;
                }
            }

            return ContextNpc();
        }

        private Transform ContextNpc()
        {
            NpcId npc = _runner != null ? _runner.CurrentContext.Npc : default;
            NpcActor actor = npc.IsValid ? FindActor(npc.Value) : null;
            return actor != null ? actor.transform : null;
        }

        private NpcActor FindActor(string id)
        {
            if (_actors.TryGetValue(id, out NpcActor cached) && cached != null)
            {
                return cached;
            }

            foreach (NpcActor actor in FindObjectsByType<NpcActor>(FindObjectsInactive.Include))
            {
                if (actor.Npc.IsValid && actor.Npc.Value == id)
                {
                    _actors[id] = actor;
                    return actor;
                }
            }

            return null;
        }

        private static SpriteRenderer BodyOf(Transform character)
        {
            Transform body = character.Find("Body");
            return body != null ? body.GetComponent<SpriteRenderer>() : null;
        }

        /// <summary>Turns a standing, not walking character towards <paramref name="x"/> (art is drawn facing left; right = mirrored).</summary>
        private void Face(Transform character, float x)
        {
            float dx = x - character.position.x;
            if (Mathf.Abs(dx) <= MinFacingDistance)
            {
                return;
            }

            bool right = dx > 0f;
            if (_player != null && character == _player.transform)
            {
                PlayerWalkAnimator walk = character.GetComponent<PlayerWalkAnimator>();
                if (_player.Pose == PlayerPose.Standing && walk != null)
                {
                    walk.Face(right);
                }

                return;
            }

            NpcSeatPose seat = character.GetComponent<NpcSeatPose>();
            if (seat != null && seat.IsSitting)
            {
                return;
            }

            NpcWalkAnimator npcWalk = character.GetComponent<NpcWalkAnimator>();
            if (npcWalk != null)
            {
                if (!npcWalk.IsWalking)
                {
                    npcWalk.Face(right);
                }

                return;
            }

            SpriteRenderer body = BodyOf(character);
            if (body != null)
            {
                Vector3 scale = body.transform.localScale;
                scale.x = Mathf.Abs(scale.x) * (right ? -1f : 1f);
                body.transform.localScale = scale;
            }
        }
    }
}
