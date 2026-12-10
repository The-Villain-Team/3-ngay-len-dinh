using System.Collections.Generic;
using CongQuaExpress.Player;
using UnityEngine;

namespace CongQuaExpress.NPC
{
    /// <summary>
    /// Presentation only (train_v2, user 2026-12-09: "a + b"): keeps characters from sliding through each other like two flat cut-outs.
    /// <list type="bullet">
    /// <item>(b) Draw order by state: seated &lt; standing &lt; walking (the player wins ties), so the order never flickers.</item>
    /// <item>(a) Front lane: a character that walks into another standing or walking character drops its drawing (all direct
    /// children: body, shadow, outline, head text) a little lower on the floor, as if it stepped round in front, and keeps that lane
    /// until it no longer overlaps anyone.</item>
    /// </list>
    /// The root transform is never touched, so positions, x-only interaction ranges (DL-202), seats and story flows are unchanged.
    /// Other scripts may still set the children's local positions as absolute values; a child changed by someone else since the
    /// last frame keeps that new value and gets the offset on top. Values are PROPOSED (OPEN_QUESTIONS).
    /// </summary>
    [DisallowMultipleComponent]
    [DefaultExecutionOrder(10000)]
    public sealed class CharacterDepthLane : MonoBehaviour
    {
        public const int SeatedBand = 20;
        public const int StandingBand = 40;
        public const int FrontBand = 60;
        public const int PlayerBonus = 5;

        private static readonly List<CharacterDepthLane> Active = new List<CharacterDepthLane>();

        [Tooltip("How far (units) the drawing drops in the front lane.")]
        [SerializeField] [Min(0f)] private float _laneDepth = 0.3f;
        [Tooltip("Centre distance (units, x) under which two characters count as overlapping. Includes a lead so the step starts early.")]
        [SerializeField] [Min(0f)] private float _overlapDistance = 1.3f;
        [Tooltip("Seconds for the step into / out of the front lane.")]
        [SerializeField] [Min(0.01f)] private float _stepSeconds = 0.15f;

        private readonly List<Transform> _children = new List<Transform>();
        private readonly List<Vector3> _leftAt = new List<Vector3>();
        private Renderer[] _renderers = new Renderer[0];
        private int[] _baseOrders = new int[0];
        private int _bodyBase;
        private NpcSeatPose _seatPose;
        private PlayerController _player;
        private float _lastX;
        private float _offset;
        private float _appliedOffset;

        public enum LaneState
        {
            Seated,
            Standing,
            Front,
        }

        public LaneState State { get; private set; } = LaneState.Standing;

        public bool IsWalking { get; private set; }

        public float Offset => _offset;

        /// <summary>Pure rule: the sorting order of a renderer whose original order was <paramref name="baseOrder"/>.</summary>
        public static int OrderFor(LaneState state, bool isPlayer, int baseOrder, int bodyBase)
        {
            int band = state == LaneState.Seated ? SeatedBand : state == LaneState.Front ? FrontBand : StandingBand;
            return band + (isPlayer ? PlayerBonus : 0) + (baseOrder - bodyBase);
        }

        /// <summary>
        /// Pure rule: whether a non-seated character at <paramref name="x"/> takes / keeps the front lane. It takes it only while walking,
        /// keeps it while it was already in front; either way only while some other non-seated character that is not itself in front is
        /// closer than <paramref name="overlapDistance"/>.
        /// </summary>
        public static bool WantsFront(bool walking, bool wasFront, float x, IEnumerable<(float x, LaneState state)> others, float overlapDistance)
        {
            if (!walking && !wasFront)
            {
                return false;
            }

            foreach ((float ox, LaneState state) in others)
            {
                if (state == LaneState.Standing && Mathf.Abs(ox - x) < overlapDistance)
                {
                    return true;
                }
            }

            return false;
        }

        private void Awake()
        {
            _seatPose = GetComponent<NpcSeatPose>();
            _player = GetComponent<PlayerController>();
            foreach (Transform child in transform)
            {
                _children.Add(child);
                _leftAt.Add(child.localPosition);
            }

            _renderers = GetComponentsInChildren<Renderer>(true);
            _baseOrders = new int[_renderers.Length];
            _bodyBase = int.MaxValue;
            for (int i = 0; i < _renderers.Length; i++)
            {
                _baseOrders[i] = _renderers[i].sortingOrder;
                if (_renderers[i].name == "Body")
                {
                    _bodyBase = _baseOrders[i];
                }
            }

            if (_bodyBase == int.MaxValue)
            {
                _bodyBase = _baseOrders.Length > 0 ? _baseOrders[0] : 0;
            }

            _lastX = transform.position.x;
        }

        private void OnEnable()
        {
            Active.Add(this);
            _lastX = transform.position.x;
        }

        private void OnDisable()
        {
            Active.Remove(this);
            _offset = 0f;
            ApplyOffset();
        }

        private void LateUpdate()
        {
            float x = transform.position.x;
            IsWalking = Mathf.Abs(x - _lastX) > 0.0005f;
            _lastX = x;

            bool seated = (_seatPose != null && _seatPose.IsSitting)
                || (_player != null && (_player.Pose == PlayerPose.Sitting || _player.Pose == PlayerPose.StandingUp));
            LaneState next;
            if (seated)
            {
                next = LaneState.Seated;
            }
            else
            {
                next = WantsFront(IsWalking, State == LaneState.Front, x, Others(), _overlapDistance) ? LaneState.Front : LaneState.Standing;
            }

            if (next != State)
            {
                State = next;
                ApplyOrders();
            }

            float target = State == LaneState.Front ? -_laneDepth : 0f;
            _offset = Mathf.MoveTowards(_offset, target, _laneDepth / _stepSeconds * Time.deltaTime);
            ApplyOffset();
        }

        private IEnumerable<(float x, LaneState state)> Others()
        {
            foreach (CharacterDepthLane other in Active)
            {
                if (other != this)
                {
                    yield return (other.transform.position.x, other.State);
                }
            }
        }

        private void Start()
        {
            ApplyOrders();
        }

        private void ApplyOrders()
        {
            bool isPlayer = _player != null;
            for (int i = 0; i < _renderers.Length; i++)
            {
                if (_renderers[i] != null)
                {
                    _renderers[i].sortingOrder = OrderFor(State, isPlayer, _baseOrders[i], _bodyBase);
                }
            }
        }

        private void ApplyOffset()
        {
            for (int i = 0; i < _children.Count; i++)
            {
                Transform child = _children[i];
                if (child == null)
                {
                    continue;
                }

                Vector3 local = child.localPosition;
                // Untouched since our last write: remove our old offset. Changed by someone else: that value is the clean one.
                Vector3 clean = local == _leftAt[i] ? local - new Vector3(0f, _appliedOffset, 0f) : local;
                Vector3 shown = clean + new Vector3(0f, _offset, 0f);
                child.localPosition = shown;
                _leftAt[i] = shown;
            }

            _appliedOffset = _offset;
        }
    }
}
