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
    /// the sprite it replaced comes back, unless another system changed the body sprite meanwhile. In a staged scene
    /// (<see cref="HeldScenes"/>) every listed character keeps its last expression while listening instead (DL-615).</item>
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
        /// <summary>Speaker name in the dialogue data → NPC (Day 1, DL-598; Day 2 added 2026-12-14). An unknown name falls back to the context NPC.</summary>
        public static readonly IReadOnlyDictionary<string, string> SpeakerNpcs = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            { "Báo", NpcIds.Bao },
            { "Chương", NpcIds.Chuong },
            { "Chú Chương", NpcIds.Chuong },
            { "Cậu nhóc", NpcIds.GamerKid },
            { "Bà cụ", NpcIds.CatGranny },
            { "Thư", NpcIds.Thu },
            { "Nhi", NpcIds.PinkHairGirl },
            { "Quân", NpcIds.Quan },
            { "Khánh", NpcIds.Khanh },
            { "Minh Anh", NpcIds.KhanhGirlfriend }, // was "Bạn gái" before main renamed her (merge 2026-12-13)
            { "Quỳnh Anh", NpcIds.PhotoGirl },
            { "Anh công nhân", NpcIds.Worker },
            // Day 2 (user 2026-12-14)
            { "Nguyên", NpcIds.Nguyen },
            { "Khang", NpcIds.Khang },
            { "Hoa Mai", NpcIds.MilkTeaGirl },
            { "Cô Hạnh", NpcIds.CoHanh },
            { "Cô Lan", NpcIds.CoLan },
            { "Chú Trần", NpcIds.ChuTran },
            { "Anh Hưng", NpcIds.AnhHung },
            { "Chị Xuân", NpcIds.ChiXuan },
            { "Bé Bi", NpcIds.BeBi },
            { "Anh Dũng", NpcIds.AnhDung },
            { "Thiên Ân", NpcIds.ThienAn },
            { "Gia Huy", NpcIds.GiaHuy },
            { "Chị khách", NpcIds.D3HuyGuest },
            { "Thiên Bảo", NpcIds.ThienBao },
        };

        /// <summary>
        /// Staged scenes where nobody falls back to the default pose between lines (team feedback 2026-12-13, DL-615): every listed
        /// character keeps its last expression while listening, from a start expression on, with optional switches at given nodes.
        /// </summary>
        public static readonly IReadOnlyDictionary<string, HeldExpressionScene> HeldScenes = new Dictionary<string, HeldExpressionScene>(StringComparer.Ordinal)
        {
            {
                "D1_KHANH_PROPOSAL",
                new HeldExpressionScene(
                    new Dictionary<string, string>(StringComparer.Ordinal) { { "Khánh", "Earnest" }, { "Minh Anh", "Surprised" } },
                    // While she tells him she is leaving he listens, worried; from "Không!" on she listens to him, looking at him (the phone
                    // put away). Without that art each keeps the previous expression.
                    new Dictionary<string, KeyValuePair<string, string>>(StringComparer.Ordinal)
                    {
                        { "p3_gf", new KeyValuePair<string, string>("Khánh", "Listen") },
                        { "p5_khanh", new KeyValuePair<string, string>("Minh Anh", "Listen") },
                    })
            },
            // Quỳnh Anh looks up from her camera at the player for the whole talk (user 2026-12-13): "Talk" from the first line on,
            // her own line expressions (Happy, Excited, ...) stay while she listens. Without the Talk art she keeps her normal sprite.
            { "D1_PHOTO_GIRL", QuynhAnhLooksAtThePlayer() },
            { "D1_PHOTO_GIRL_RESULT", QuynhAnhLooksAtThePlayer() },
        };

        private static HeldExpressionScene QuynhAnhLooksAtThePlayer() => new HeldExpressionScene(
            new Dictionary<string, string>(StringComparer.Ordinal) { { "Quỳnh Anh", "Talk" } },
            new Dictionary<string, KeyValuePair<string, string>>(StringComparer.Ordinal));

        /// <summary>
        /// Reactions (user 2026-12-13, PROPOSED): while the node "<c>&lt;dialogue id&gt;/&lt;node id&gt;</c>" is on screen, a character who is
        /// not speaking already shows an expression (Báo puts his hands on his hips as soon as the player picks "Ngầu...").
        /// </summary>
        public static readonly IReadOnlyDictionary<string, KeyValuePair<string, string>> Reactions = new Dictionary<string, KeyValuePair<string, string>>(StringComparer.Ordinal)
        {
            { "D1_PINK_HAIR_GIRL/warn_1", new KeyValuePair<string, string>("Nhi", "Surprised") },
            { "D1_PINK_HAIR_GIRL/warn_3", new KeyValuePair<string, string>("Nhi", "Surprised") },
            { "D1_PINK_HAIR_GIRL/warn_5", new KeyValuePair<string, string>("Nhi", "Shocked") },
            { "D1_PINK_HAIR_GIRL/warn_7", new KeyValuePair<string, string>("Nhi", "Annoyed") },
            { "D1_GIRL_CALL_QUAN/call", new KeyValuePair<string, string>("Quân", "Panic") },
            { "D1_GIRL_CALL_QUAN/answer", new KeyValuePair<string, string>("Nhi", "Annoyed") },
            { "D1_GIRL_CONFRONT_END/line4_pause", new KeyValuePair<string, string>("Nhi", "Shocked") },
            { "D3_GAMER_KID/sorry_nvc", new KeyValuePair<string, string>("Cậu nhóc", "Angry") },
            { "D3_GAMER_KID/play_nvc", new KeyValuePair<string, string>("Cậu nhóc", "Tease") },
            { "D3_GAMER_KID/retry_nvc", new KeyValuePair<string, string>("Cậu nhóc", "Tease") },
            { "D3_GAMER_KID_WIN/win_thought", new KeyValuePair<string, string>("Cậu nhóc", "Cheer") },
            { "D3_GAMER_KID_LOSE/lose_2", new KeyValuePair<string, string>("Cậu nhóc", "Tease") },
            { "D3_CAT_GRANNY/help_nvc", new KeyValuePair<string, string>("Bà cụ", "Worried") },
            { "D3_THIEN_BAO/confront_tan_1", new KeyValuePair<string, string>("Thiên Bảo", "Startled") },
            { "D3_THIEN_BAO/confront_tan_2", new KeyValuePair<string, string>("Thiên Bảo", "Startled") },
            { "D3_THIEN_AN/when_nvc", new KeyValuePair<string, string>("Thiên Ân", "Worried") },
            { "D3_THIEN_AN/return_nvc_2", new KeyValuePair<string, string>("Thiên Ân", "Relieved") },
            { "D3_CHI_XUAN/request_xuan_1", new KeyValuePair<string, string>("Bé Bi", "Worried") },
            { "D3_BE_BI/dad_xuan_1", new KeyValuePair<string, string>("Bé Bi", "Worried") },
            { "D3_ANH_DUNG/miss_nvc_3", new KeyValuePair<string, string>("Anh Dũng", "Worried") },
            { "D3_ANH_DUNG/after_happy_talk_2", new KeyValuePair<string, string>("Bé Bi", "Happy") },
            { "D3_HUY_WALLET/press", new KeyValuePair<string, string>("Gia Huy", "Annoyed") },
            { "D3_CHUONG_REPORT/report", new KeyValuePair<string, string>("Chú Chương", "Listening") },
            { "D1_BAO_REQUEST/praise_1", new KeyValuePair<string, string>("Báo", "Arrogant") },
            // The player offers to take her photo: shining eyes, camera held at her chest (user 2026-12-13).
            { "D1_PHOTO_GIRL/ready_nvc", new KeyValuePair<string, string>("Quỳnh Anh", "Hopeful") },
        };

        /// <summary>
        /// Next held expressions after <paramref name="node"/> (pure rule, tests): the speaker's own expression, then the node's switches
        /// that <paramref name="hasArt"/> (speaker name, key) can show.
        /// </summary>
        public static void AdvanceHeld(IDictionary<string, string> held, DialogueNode node, HeldExpressionScene scene, Func<string, string, bool> hasArt)
        {
            if (node.Expression != null && node.Speaker != null)
            {
                held[node.Speaker] = node.Expression;
            }

            if (node.Id != null && scene.SwitchAt.TryGetValue(node.Id, out KeyValuePair<string, string> change)
                && (hasArt == null || hasArt(change.Key, change.Value)))
            {
                held[change.Key] = change.Value;
            }
        }

        private const float MinFacingDistance = 0.01f;

        private readonly Dictionary<string, NpcActor> _actors = new Dictionary<string, NpcActor>(StringComparer.Ordinal);
        private DialogueRunner _runner;
        private TalkExpressionSet _set;
        private PlayerController _player;
        private Func<bool> _carryingCat;
        private SpriteRenderer _playerBody;
        private Transform _pointAt;
        private float _beatEnds;
        private string _firstBeat;
        private DialogueDefinition _dialogue;
        private DialogueNode _node;
        private string _previousSpeaker;

        // The expression on screen: renderer, the sprite shown, the sprite it replaced.
        private SpriteRenderer _target;
        private Sprite _applied;
        private Sprite _replaced;
        private SpriteRenderer _tanGesture;
        private bool _tanFlipBeforeGesture;

        // Held scene (HeldScenes): speaker name → expression, and what is on screen per body.
        private HeldExpressionScene _heldScene;
        private readonly Dictionary<string, string> _held = new Dictionary<string, string>(StringComparer.Ordinal);
        private readonly List<HeldShown> _heldShown = new List<HeldShown>();

        private sealed class HeldShown
        {
            public SpriteRenderer Body;
            public string Key;
            public Sprite Applied;
            public Sprite Replaced;
        }

        public static DialogueActing Create(GameObject host, DialogueRunner runner, TalkExpressionSet set, PlayerController player, Func<bool> carryingCat = null)
        {
            DialogueActing acting = host.AddComponent<DialogueActing>();
            acting._runner = runner;
            acting._set = set;
            acting._player = player;
            acting._playerBody = player != null ? BodyOf(player.transform) : null;
            acting._carryingCat = carryingCat;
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
                RestoreHeld();
                RestoreTanGesture();
                if (!ReferenceEquals(dialogue, _dialogue))
                {
                    _held.Clear();
                    _heldScene = null;
                    if (dialogue != null)
                    {
                        _previousSpeaker = null;
                        OnDialogueStarted(dialogue);
                        if (HeldScenes.TryGetValue(dialogue.Id.Value, out _heldScene))
                        {
                            foreach (KeyValuePair<string, string> start in _heldScene.Start)
                            {
                                _held[start.Key] = start.Value;
                            }
                        }
                    }
                }

                _dialogue = dialogue;
                _node = node;
                if (node != null)
                {
                    OnNodeShown(node);
                    ShowReaction(dialogue, node);
                    if (_heldScene != null)
                    {
                        _target = null; // the held path shows the speaker too
                        AdvanceHeld(_held, node, _heldScene, HasArtFor);
                        ShowHeld();
                    }
                }
            }

            // PlayerController and PlayerWalkAnimator have already selected this frame, including
            // root motion, sit/stand and facing. Keep Mướp in both arms even during another conversation.
            if (_playerBody != null && _set != null && _carryingCat?.Invoke() == true)
            {
                Sprite carry = _set.Find(_playerBody.sprite, "Carry");
                if (carry != null) _playerBody.sprite = carry;
            }

            if (_node != null)
            {
                KeepExpression();
                KeepHeld();
            }
        }

        private void OnDisable()
        {
            Restore();
            RestoreHeld();
            RestoreTanGesture();
        }

        private bool HasArtFor(string speaker, string key)
        {
            Transform character = Resolve(speaker);
            SpriteRenderer body = character != null ? BodyOf(character) : null;
            if (body == null || _set == null)
            {
                return false;
            }

            NpcSeatPose seat = character.GetComponent<NpcSeatPose>();
            Sprite stand = seat != null && !seat.IsSitting && seat.StandSprite != null ? seat.StandSprite : body.sprite;
            return _set.Find(stand, key) != null || FindArt(_set, body, body.sprite, key) != null;
        }

        /// <summary>
        /// The expression sprite for <paramref name="current"/>; when the body holds a hand strap (<see cref="NpcStrapPose"/>, Báo / worker)
        /// and that pose has no variant, the Stand pose's variant (he lets go for that line; the strap pose returns after it).
        /// </summary>
        private static Sprite FindArt(TalkExpressionSet set, SpriteRenderer body, Sprite current, string key)
        {
            NpcStrapPose strap = body != null ? body.GetComponentInParent<NpcStrapPose>() : null;
            return FindVariant(set, current, strap != null ? strap.HoldSprite : null, strap != null ? strap.StandSprite : null, key);
        }

        /// <summary>
        /// Pure rule (tests): the variant of <paramref name="current"/>, else, if <paramref name="current"/> is the strap
        /// <paramref name="holdSprite"/>, the variant of <paramref name="standSprite"/>; else null.
        /// </summary>
        public static Sprite FindVariant(TalkExpressionSet set, Sprite current, Sprite holdSprite, Sprite standSprite, string key)
        {
            if (set == null || current == null)
            {
                return null;
            }

            Sprite art = set.Find(current, key);
            if (art == null && holdSprite != null && current == holdSprite && standSprite != null)
            {
                art = set.Find(standSprite, key);
            }

            return art;
        }

        /// <summary>A <see cref="Reactions"/> entry for this node: shown like a held expression, undone when the node changes.</summary>
        private void ShowReaction(DialogueDefinition dialogue, DialogueNode node)
        {
            if (node.Id == null || !Reactions.TryGetValue(dialogue.Id.Value + "/" + node.Id, out KeyValuePair<string, string> reaction))
            {
                return;
            }

            Transform character = Resolve(reaction.Key);
            SpriteRenderer body = character != null ? BodyOf(character) : null;
            if (body != null && body != _target)
            {
                _heldShown.Add(new HeldShown { Body = body, Key = reaction.Value });
            }
        }

        private void ShowHeld()
        {
            foreach (KeyValuePair<string, string> pair in _held)
            {
                Transform character = SpeakerNpcs.ContainsKey(pair.Key) ? Resolve(pair.Key) : null;
                SpriteRenderer body = character != null ? BodyOf(character) : null;
                if (body != null)
                {
                    _heldShown.Add(new HeldShown { Body = body, Key = pair.Value });
                }
            }
        }

        /// <summary>Like <see cref="KeepExpression"/>, per held body; a pose without that variant (Khánh kneeling) is left alone.</summary>
        private void KeepHeld()
        {
            if (_set == null)
            {
                return;
            }

            foreach (HeldShown shown in _heldShown)
            {
                Sprite current = shown.Body.sprite;
                if (current == shown.Applied && current != null)
                {
                    continue;
                }

                Sprite art = FindArt(_set, shown.Body, current, shown.Key);
                if (art == null)
                {
                    shown.Applied = null;
                    continue;
                }

                shown.Replaced = current;
                shown.Applied = art;
                shown.Body.sprite = art;
            }
        }

        private void RestoreHeld()
        {
            foreach (HeldShown shown in _heldShown)
            {
                if (shown.Body != null && shown.Applied != null && shown.Body.sprite == shown.Applied && shown.Replaced != null)
                {
                    shown.Body.sprite = shown.Replaced;
                }
            }

            _heldShown.Clear();
        }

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
            if (_dialogue.Id == Day2SeatRequestFlow.HuyWalkingDialogue && node.Id == "menu")
            {
                listener = _player != null ? _player.transform : null;
            }

            if (_dialogue.Id == Day3ThiefFlow.CatchDialogue && node.Speaker == "Chú Chương" && node.Id != "guard")
            {
                listener = ContextNpc();
            }

            if (_dialogue.Id == Day3ThiefFlow.ConfrontationDialogue && node.Id == "confront_tan_2" && speaker != null)
            {
                NpcActor huy = FindActor(NpcIds.GiaHuy);
                if (huy != null && huy.isActiveAndEnabled)
                {
                    // Tân's seated sprite has one free hand raised. Aim it toward the man he identifies.
                    _tanGesture = BodyOf(speaker);
                    if (_tanGesture != null)
                    {
                        _tanFlipBeforeGesture = _tanGesture.flipX;
                        _tanGesture.flipX = huy.transform.position.x > speaker.position.x;
                    }
                }
            }

            if (speaker != null && listener != null && listener != speaker)
            {
                Face(speaker, listener.position.x);
            }

            if (_dialogue.Id.Value == "D1_PINK_HAIR_GIRL" && node.Id == "warn_5")
            {
                NpcActor quan = FindActor(NpcIds.Quan);
                if (quan != null && quan.isActiveAndEnabled) _pointAt = quan.transform;
            }

            // A brief double take before celebrating, or stunned silence before folding her arms.
            if (_dialogue.Id == GamerKidFlow.WinDialogue && node.Id == "win_1")
            {
                _firstBeat = "Startled";
                _beatEnds = Time.time + 0.35f;
            }
            else if (_dialogue.Id.Value == "D1_PINK_HAIR_GIRL" && node.Id == "warn_6")
            {
                _firstBeat = "Shocked";
                _beatEnds = Time.time + 0.2f;
            }

            _previousSpeaker = node.Speaker;
            _target = node.Expression != null && speaker != null ? BodyOf(speaker) : null;
        }

        private void RestoreTanGesture()
        {
            if (_tanGesture != null)
            {
                _tanGesture.flipX = _tanFlipBeforeGesture;
                _tanGesture = null;
            }
        }

        /// <summary>Shows the expression on the speaker's body; re-applied when a pose system changes the base sprite.</summary>
        private void KeepExpression()
        {
            if (_target == null || _set == null || _node.Expression == null)
            {
                return;
            }

            if (_firstBeat != null && Time.time >= _beatEnds)
            {
                if (_applied != null && _target.sprite == _applied) _target.sprite = _replaced;
                _firstBeat = null;
                _applied = null;
            }

            Sprite current = _target.sprite;
            if (current == _applied && current != null)
            {
                return;
            }

            Sprite art = FindArt(_set, _target, current, _firstBeat ?? _node.Expression);
            if (art == null)
            {
                _applied = null; // a pose without this expression (or a walk frame): keep the normal sprite
                return;
            }

            _replaced = current;
            _applied = art;
            _target.sprite = art;
            if (_pointAt != null)
            {
                // Both Point poses face left. The walk animator may already mirror the standing body.
                bool right = _pointAt.position.x > _player.transform.position.x;
                _target.flipX = right != (_target.transform.lossyScale.x < 0f);
            }
        }

        private void Restore()
        {
            if (_target != null && _applied != null && _target.sprite == _applied && _replaced != null)
            {
                _target.sprite = _replaced;
            }

            if (_pointAt != null && _target != null) _target.flipX = false;
            _pointAt = null;
            _firstBeat = null;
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

            if (_runner?.CurrentDialogueId == Day3ThiefFlow.ConfrontationDialogue && speaker == "Tân")
            {
                return FindActor(NpcIds.D3Tan)?.transform;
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

    /// <summary>One staged scene of <see cref="DialogueActing.HeldScenes"/>: start expressions and node switches, by speaker name.</summary>
    public sealed class HeldExpressionScene
    {
        public HeldExpressionScene(IReadOnlyDictionary<string, string> start, IReadOnlyDictionary<string, KeyValuePair<string, string>> switchAt)
        {
            Start = start;
            SwitchAt = switchAt;
        }

        /// <summary>Speaker name → expression shown from the first line on.</summary>
        public IReadOnlyDictionary<string, string> Start { get; }

        /// <summary>Node id → (speaker name, expression) that character takes from that node on.</summary>
        public IReadOnlyDictionary<string, KeyValuePair<string, string>> SwitchAt { get; }
    }
}
