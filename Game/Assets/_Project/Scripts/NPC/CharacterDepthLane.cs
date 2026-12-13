using System.Collections.Generic;
using CongQuaExpress.Player;
using UnityEngine;

namespace CongQuaExpress.NPC
{
    /// <summary>
    /// Presentation only (DL-554, changed by DL-578): draw order of characters that pass each other.
    /// <list type="bullet">
    /// <item>Draw order by state: seated &lt; standing &lt; front (the player wins ties), so the order never flickers.</item>
    /// <item>Front: a character that walks into another standing character is drawn over it, at the same height (no side-step),
    /// and stays over it until they no longer overlap.</item>
    /// </list>
    /// Only renderers' sorting orders change: no transform is moved, so positions, x-only interaction ranges (DL-202), seats and
    /// story flows are unchanged.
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

        [Tooltip("Centre distance (units, x) under which two characters count as overlapping. Includes a lead so the swap starts early.")]
        [SerializeField] [Min(0f)] private float _overlapDistance = 1.3f;

        private Renderer[] _renderers = new Renderer[0];
        private int[] _baseOrders = new int[0];
        private int _bodyBase;
        private NpcSeatPose _seatPose;
        private PlayerController _player;
        private float _lastX;
        private int _lapOffset;

        public enum LaneState
        {
            Seated,
            Standing,
            Front,
        }

        public LaneState State { get; private set; } = LaneState.Standing;

        public bool IsWalking { get; private set; }

        /// <summary>Pure rule: the sorting order of a renderer whose original order was <paramref name="baseOrder"/>.</summary>
        public static int OrderFor(LaneState state, bool isPlayer, int baseOrder, int bodyBase)
        {
            int band = state == LaneState.Seated ? SeatedBand : state == LaneState.Front ? FrontBand : StandingBand;
            return band + (isPlayer ? PlayerBonus : 0) + (baseOrder - bodyBase);
        }

        /// <summary>
        /// Pure rule: whether a non-seated character at <paramref name="x"/> takes / keeps the front order. It takes it only while walking,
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
        }

        private void Start()
        {
            ApplyOrders();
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

            // Keep the child's outline and body above the seated parent across sprite changes.
            int lapOffset = seated && _seatPose != null && _seatPose.IsOnLap ? 2 : 0;
            if (next != State || lapOffset != _lapOffset)
            {
                _lapOffset = lapOffset;
                State = next;
                ApplyOrders();
            }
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

        private void ApplyOrders()
        {
            bool isPlayer = _player != null;
            for (int i = 0; i < _renderers.Length; i++)
            {
                if (_renderers[i] != null)
                {
                    _renderers[i].sortingOrder = OrderFor(State, isPlayer, _baseOrders[i], _bodyBase) + _lapOffset;
                }
            }
        }
    }
}
