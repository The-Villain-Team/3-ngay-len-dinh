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

        private StorySystemsHost _host;
        private ProposalOnlookerMode _mode;
        private int _frame;
        private float _left;

        public ProposalOnlookerMode Mode => _mode;

        /// <summary>Pure rule (tests): the mode for the proposal flow's state.</summary>
        public static ProposalOnlookerMode ModeFor(bool flowRunning, bool inProposalDialogue, bool flowDone)
        {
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
        }

        private void OnDisable()
        {
            SetMode(ProposalOnlookerMode.Idle);
        }

        private void LateUpdate()
        {
            if (_host == null)
            {
                _host = FindAnyObjectByType<StorySystemsHost>();
            }

            KhanhProposalFlow flow = _host != null ? _host.KhanhProposal : null;
            SetMode(flow == null ? ProposalOnlookerMode.Idle : ModeFor(flow.IsRunning, flow.InProposalDialogue, flow.Done));

            if (_target == null)
            {
                return;
            }

            if (_mode == ProposalOnlookerMode.Still && _still != null)
            {
                _target.sprite = _still;
            }
            else if (_mode == ProposalOnlookerMode.Cheer && _cheer != null && _cheer.Length > 0)
            {
                _left -= Time.deltaTime;
                if (_left <= 0f)
                {
                    _frame = SpriteFrameLoop.NextFrame(_frame, _cheer.Length);
                    _left = SpriteFrameLoop.HoldFor(Random.value, _cheerMinHold, _cheerMaxHold);
                }

                if (_cheer[_frame] != null)
                {
                    _target.sprite = _cheer[_frame];
                }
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
