using CongQuaExpress.Systems;
using UnityEngine;

namespace CongQuaExpress.NPC
{
    /// <summary>What a passenger beside Khánh's girlfriend shows during the proposal scene (DL-606).</summary>
    public enum ProposalOnlookerMode
    {
        /// <summary>No proposal yet: the passenger's own idle loop runs.</summary>
        Idle,

        /// <summary>Khánh is on his way to her: the passenger holds one still frame.</summary>
        Still,

        /// <summary>During and after the proposal: surprised / clapping frames repeat.</summary>
        Cheer,

        /// <summary>
        /// Khánh got her seat (behind the black screen after the proposal): she stands beside the couple and repeats the admiring
        /// frames (user 2026-12-13).
        /// </summary>
        Admire,
    }

    /// <summary>
    /// Visual only: reacts to <see cref="KhanhProposalFlow"/> (DL-606, the shy girl on T4-11). While Khánh walks over it pauses
    /// the <see cref="SpriteFrameLoop"/> on the same object and shows <c>_still</c>; once the proposal dialogue starts (and for
    /// the rest of the run) it cycles <c>_cheer</c> instead. Changes no state.
    /// </summary>
    [DefaultExecutionOrder(110)] // after SpriteFrameLoop (100)
    public sealed class ProposalOnlooker : MonoBehaviour
    {
        [SerializeField] private SpriteRenderer _target;
        [Tooltip("Idle loop paused while this component shows its own frames.")]
        [SerializeField] private SpriteFrameLoop _idleLoop;
        [Tooltip("Frame held while Khánh walks over to his girlfriend.")]
        [SerializeField] private Sprite _still;
        [Tooltip("Frames repeated from the proposal on (e.g. Surprised, Happy).")]
        [SerializeField] private Sprite[] _cheer = new Sprite[0];
        [SerializeField] private float _cheerMinHold = 0.6f;
        [SerializeField] private float _cheerMaxHold = 1.0f;

        [Header("Standing beside the couple (user 2026-12-13)")]
        [Tooltip("Moved off the seat Khánh takes: the clickable passenger root (collider, dialogue).")]
        [SerializeField] private Transform _moveRoot;
        [Tooltip("Where she stands, relative to the seat Khánh takes (negative = to the left).")]
        [SerializeField] private float _standOffsetX = -1.7f;
        [Tooltip("Click box while standing (root collider); zero = keep the seated box.")]
        [SerializeField] private BoxCollider2D _rootCollider;
        [SerializeField] private Vector2 _standColliderSize = new Vector2(0.8f, 2.4f);
        [Tooltip("Standing frames repeated while she watches the couple (e.g. Base, Admire, Admire, Dreamy, Admire).")]
        [SerializeField] private Sprite[] _admire = new Sprite[0];
        [SerializeField] private float _admireMinHold = 0.6f;
        [SerializeField] private float _admireMaxHold = 1.2f;

        private StorySystemsHost _host;
        private ProposalOnlookerMode _mode;
        private int _frame;
        private float _left;
        private bool _standing;
        private Vector3 _seatedPosition;
        private Vector2 _seatedColliderSize;
        private Vector2 _seatedColliderOffset;

        public ProposalOnlookerMode Mode => _mode;

        /// <summary>Pure rule (tests): where she stands, given the anchor x of the seat Khánh took.</summary>
        public static float StandXFor(float khanhSeatX, float offsetX) => khanhSeatX + offsetX;

        /// <summary>Pure rule (tests): the mode for the proposal flow's state.</summary>
        public static ProposalOnlookerMode ModeFor(bool flowRunning, bool inProposalDialogue, bool flowDone, bool khanhHasHerSeat = false)
        {
            if (khanhHasHerSeat)
            {
                return ProposalOnlookerMode.Admire;
            }
            if (inProposalDialogue || flowDone)
            {
                return ProposalOnlookerMode.Cheer;
            }

            return flowRunning ? ProposalOnlookerMode.Still : ProposalOnlookerMode.Idle;
        }

        private void Awake()
        {
            if (_target == null)
            {
                _target = GetComponent<SpriteRenderer>();
            }

            if (_idleLoop == null)
            {
                _idleLoop = GetComponent<SpriteFrameLoop>();
            }
            if (_moveRoot != null)
            {
                _seatedPosition = _moveRoot.position;
            }
            if (_rootCollider != null)
            {
                _seatedColliderSize = _rootCollider.size;
                _seatedColliderOffset = _rootCollider.offset;
            }
        }

        private void OnDisable()
        {
            SetMode(ProposalOnlookerMode.Idle);
            SetStanding(null);
        }

        private void LateUpdate()
        {
            if (_host == null)
            {
                _host = FindAnyObjectByType<StorySystemsHost>();
            }

            KhanhProposalFlow flow = _host != null ? _host.KhanhProposal : null;
            float? khanhSeatX = flow != null ? flow.KhanhSeatX : null;
            SetStanding(khanhSeatX);
            SetMode(flow == null ? ProposalOnlookerMode.Idle
                : ModeFor(flow.IsRunning, flow.InProposalDialogue, flow.Done, khanhSeatX.HasValue));

            if (_target == null)
            {
                return;
            }

            if (_mode == ProposalOnlookerMode.Still && _still != null)
            {
                _target.sprite = _still;
            }
            else if (_mode == ProposalOnlookerMode.Cheer)
            {
                Cycle(_cheer, _cheerMinHold, _cheerMaxHold);
            }
            else if (_mode == ProposalOnlookerMode.Admire)
            {
                Cycle(_admire, _admireMinHold, _admireMaxHold);
            }
        }

        private void Cycle(Sprite[] frames, float minHold, float maxHold)
        {
            if (frames == null || frames.Length == 0)
            {
                return;
            }
            _left -= Time.deltaTime;
            if (_left <= 0f)
            {
                _frame = SpriteFrameLoop.NextFrame(_frame, frames.Length);
                _left = SpriteFrameLoop.HoldFor(Random.value, minHold, maxHold);
            }
            if (_frame < frames.Length && frames[_frame] != null)
            {
                _target.sprite = frames[_frame];
            }
        }

        /// <summary>Moves her off the seat Khánh took (null = back on her own seat).</summary>
        private void SetStanding(float? khanhSeatX)
        {
            bool standing = khanhSeatX.HasValue && _moveRoot != null;
            if (standing == _standing)
            {
                return;
            }
            _standing = standing;
            _moveRoot.position = standing
                ? new Vector3(StandXFor(khanhSeatX.Value, _standOffsetX), _seatedPosition.y, _seatedPosition.z)
                : _seatedPosition;
            if (_rootCollider != null && _standColliderSize != Vector2.zero)
            {
                _rootCollider.size = standing ? _standColliderSize : _seatedColliderSize;
                _rootCollider.offset = standing ? new Vector2(0f, _standColliderSize.y * 0.5f) : _seatedColliderOffset;
            }
        }

        private void SetMode(ProposalOnlookerMode mode)
        {
            if (mode == _mode)
            {
                return;
            }

            _mode = mode;
            if (_idleLoop != null)
            {
                _idleLoop.enabled = mode == ProposalOnlookerMode.Idle; // the loop restarts from frame 0 when re-enabled
            }

            _frame = 0;
            _left = SpriteFrameLoop.HoldFor(Random.value, _cheerMinHold, _cheerMaxHold);
        }
    }
}
