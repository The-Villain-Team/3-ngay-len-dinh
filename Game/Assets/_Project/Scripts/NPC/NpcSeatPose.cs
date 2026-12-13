using CongQuaExpress.Core;
using CongQuaExpress.Train;
using UnityEngine;

namespace CongQuaExpress.NPC
{
    /// <summary>
    /// Standing ↔ seated sprite swap for a story NPC (DL-551: a straight swap, no transition frames). The NPC counts as seated while
    /// the seat registry has it in <see cref="SeatState.OccupiedByNpc"/> and it stands on that seat's anchor x (flows place seated
    /// NPCs there); otherwise it stands. The seated sprite's pivot is the sole on the floor, so the NPC keeps its floor position
    /// and lands on the cushion. The click box, the greybox hover outline and the head texts (<c>Label</c>, <c>AmbientLine</c>)
    /// follow the drawn height. Visual only: it changes no seat or story state.
    /// </summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(NpcActor))]
    public sealed class NpcSeatPose : MonoBehaviour
    {
        /// <summary>How close (units, x only) the NPC must be to its seat anchor to sit.</summary>
        public const float AnchorTolerance = 0.1f;

        [SerializeField] private SpriteRenderer _body;
        [SerializeField] private Sprite _sitSprite;

        private NpcActor _actor;
        private SeatSystemHost _seats;
        private Sprite _standSprite;
        private BoxCollider2D _box;
        private Vector2 _boxSize;
        private Vector2 _boxOffset;
        private Transform _outline;
        private Vector3 _outlinePosition;
        private Vector3 _outlineScale;
        private Transform[] _headTexts = new Transform[0];
        private Vector3[] _headTextPositions = new Vector3[0];
        private bool _applied;
        public bool IsOnLap { get; private set; }

        // Lap companions have a seated pose without occupying a second seat.
        public void SitOnLap() => IsOnLap = true;

        private void OnDisable() => IsOnLap = false;

        public bool IsSitting { get; private set; }

        public Sprite SitSprite => _sitSprite;

        /// <summary>The standing sprite (the Body sprite at Awake).</summary>
        public Sprite StandSprite => _standSprite;

        /// <summary>Pure rule (tests): seated when <paramref name="npc"/> occupies a seat whose anchor x is within the tolerance.</summary>
        public static bool ShouldSit(SeatRegistry registry, NpcId npc, float x)
        {
            if (registry == null || !npc.IsValid)
            {
                return false;
            }

            SeatOccupant who = SeatOccupant.ForNpc(npc);
            return registry.TryGetSeatOf(who, out SeatId seat) && registry.GetState(seat) == SeatState.OccupiedByNpc
                && registry.GetOccupant(seat) == who && registry.TryGetAnchorPosition(seat, out Vector2 anchor)
                && Mathf.Abs(anchor.x - x) <= AnchorTolerance;
        }

        private void Awake()
        {
            _actor = GetComponent<NpcActor>();
            if (_body == null)
            {
                Transform body = transform.Find("Body");
                _body = body != null ? body.GetComponent<SpriteRenderer>() : null;
            }

            _standSprite = _body != null ? _body.sprite : null;
            _box = GetComponent<BoxCollider2D>();
            if (_box != null)
            {
                _boxSize = _box.size;
                _boxOffset = _box.offset;
            }

            _outline = transform.Find("HoverOutline");
            if (_outline != null)
            {
                _outlinePosition = _outline.localPosition;
                _outlineScale = _outline.localScale;
            }

            var texts = new System.Collections.Generic.List<Transform>();
            foreach (string name in new[] { "Label", "AmbientLine" })
            {
                Transform text = transform.Find(name);
                if (text != null)
                {
                    texts.Add(text);
                }
            }

            _headTexts = texts.ToArray();
            _headTextPositions = new Vector3[_headTexts.Length];
            for (int i = 0; i < _headTexts.Length; i++)
            {
                _headTextPositions[i] = _headTexts[i].localPosition;
            }

            if (_body == null || _sitSprite == null)
            {
                Debug.LogWarning($"[NpcSeatPose] {name}: Body sprite or sit sprite missing; the NPC always stands.", this);
            }
        }

        private void Start()
        {
            _seats = FindAnyObjectByType<SeatSystemHost>();
        }

        private void LateUpdate()
        {
            bool sit = _body != null && _sitSprite != null
                && (IsOnLap || (_seats != null && ShouldSit(_seats.Registry, _actor.Npc, transform.position.x)));
            if (sit && _body.transform.localScale.x < 0f)
            {
                // Seated art is a front view: never mirrored (a talk may have turned the NPC while it stood, user 2026-12-13).
                Vector3 scale = _body.transform.localScale;
                scale.x = -scale.x;
                _body.transform.localScale = scale;
            }

            if (_applied && sit == IsSitting)
            {
                return;
            }

            _applied = true;
            IsSitting = sit;
            if (_body == null)
            {
                return;
            }

            _body.sprite = sit ? _sitSprite : _standSprite;
            FitToBody();
        }

        /// <summary>Scales the click box, the outline and the head texts to the drawn height (standing values kept from Awake).</summary>
        private void FitToBody()
        {
            float standHeight = _standSprite != null ? _standSprite.bounds.max.y : 0f;
            float height = _body.sprite != null ? _body.sprite.bounds.max.y : 0f;
            if (!(standHeight > 0f) || !(height > 0f))
            {
                return;
            }

            float ratio = IsSitting ? height / standHeight : 1f;
            float drop = IsSitting ? (height - standHeight) * _body.transform.localScale.y : 0f;
            if (_box != null)
            {
                _box.size = new Vector2(_boxSize.x, _boxSize.y * ratio);
                _box.offset = new Vector2(_boxOffset.x, _boxOffset.y * ratio);
            }

            if (_outline != null)
            {
                _outline.localScale = new Vector3(_outlineScale.x, _outlineScale.y * ratio, _outlineScale.z);
                _outline.localPosition = new Vector3(_outlinePosition.x, _outlinePosition.y * ratio, _outlinePosition.z);
            }

            for (int i = 0; i < _headTexts.Length; i++)
            {
                _headTexts[i].localPosition = _headTextPositions[i] + new Vector3(0f, drop, 0f);
            }
        }
    }
}
