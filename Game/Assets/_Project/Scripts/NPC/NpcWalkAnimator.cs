using UnityEngine;

namespace CongQuaExpress.NPC
{
    /// <summary>
    /// Frame-by-frame walk for a story NPC (first user: Báo, 2026-12-10; based on <c>Player/PlayerWalkAnimator</c>). While the NPC's
    /// transform moves sideways it cycles <c>_walkFrames</c> on the <c>Body</c> sprite and mirrors <c>Body</c> (negative X scale, not
    /// <c>flipX</c>: ShadowCaster2D ignores flipX) to face the way it walks; the art is drawn facing the viewer's LEFT. When it stops,
    /// the Stand sprite (the Body sprite at Awake) comes back and the NPC keeps facing its last direction (unmirrored while seated;
    /// no walk while <see cref="NpcSeatPose"/> says seated).
    /// <para>Optional right-facing art (Gia Huy's bandage, user 2026-12-13): when <c>_walkFramesRight</c> / <c>_restSpriteRight</c>
    /// are set, facing right shows them unmirrored instead of mirroring the left art, so a one-sided detail stays on the same arm.</para>
    /// <para>Movement is read from the transform, so it works with <see cref="NpcMoverHost"/> and with flows that move the NPC
    /// themselves; a jump larger than <c>_teleportDistance</c> in one frame (a <c>Place</c>) is not a step. Runs before
    /// <see cref="NpcSeatPose"/>, so a sit swap on the arrival frame wins over the last walk frame. Visual only.</para>
    /// </summary>
    [DisallowMultipleComponent]
    [DefaultExecutionOrder(-10)]
    public sealed class NpcWalkAnimator : MonoBehaviour
    {
        [SerializeField] private SpriteRenderer _body;
        [Tooltip("Walk cycle frames in order (pivot at the soles, same drawn height as the Stand sprite). Drawn facing the viewer's left.")]
        [SerializeField] private Sprite[] _walkFrames = new Sprite[0];
        [Tooltip("Walk cycle speed in frames per second.")]
        [Range(1f, 30f)] [SerializeField] private float _framesPerSecond = 5f;
        [Tooltip("Seconds the walk keeps playing after the last movement (covers frames where the mover did not tick).")]
        [SerializeField] private float _stopDelay = 0.08f;
        [Tooltip("A sideways jump larger than this (units) in one frame is a teleport (Place), not walking.")]
        [SerializeField] private float _teleportDistance = 0.5f;
        [Tooltip("Smallest sideways move per frame (units) that counts as walking and turns the NPC around.")]
        [SerializeField] private float _moveThreshold = 0.0005f;
        [Tooltip("On: when the NPC stops walking it turns to face the protagonist (Báo, user 2026-12-10).")]
        [SerializeField] private bool _facePlayerWhenStopped = true;
        [Tooltip("Optional: walk frames drawn facing the viewer's RIGHT (same count and order as Walk Frames). Set only for NPCs " +
                 "with a one-sided detail; empty = mirror the left frames.")]
        [SerializeField] private Sprite[] _walkFramesRight = new Sprite[0];
        [Tooltip("Optional: the Stand sprite drawn facing the viewer's RIGHT. Empty = mirror the Stand sprite.")]
        [SerializeField] private Sprite _restSpriteRight;

        private NpcSeatPose _seatPose;
        private Transform _player;
        private Sprite _restSprite;
        private float _lastX;
        private float _sinceMove = float.PositiveInfinity;
        private float _clock;
        private bool _walking;
        private bool _facingRight;

        public bool IsWalking => _walking;

        public bool FacingRight => _facingRight;

        /// <summary>Turns the NPC (talk facing, DL-598); kept until it walks again. Not mirrored while seated.</summary>
        public void Face(bool right)
        {
            _facingRight = right;
            if (_body != null)
            {
                ApplyFacing(_seatPose != null && _seatPose.IsSitting);
            }
        }

        /// <summary>
        /// True when Body must be mirrored: facing right, not seated, and the shown sprite is drawn facing left (right-facing art is
        /// shown as drawn).
        /// </summary>
        public static bool MirrorFor(bool facingRight, bool sitting, bool spriteDrawnFacingRight) =>
            facingRight && !sitting && !spriteDrawnFacingRight;

        /// <summary>The walk frame to show: the right-facing frame when facing right and one exists at that index, else the left one.</summary>
        public static Sprite PickFrame(Sprite[] left, Sprite[] right, int index, bool facingRight)
        {
            if (facingRight && right != null && index >= 0 && index < right.Length && right[index] != null)
            {
                return right[index];
            }

            return left != null && index >= 0 && index < left.Length ? left[index] : null;
        }

        /// <summary>
        /// While set and the NPC is not walking, it faces this x (a talk partner, e.g. Nhi faces Quân during their talk, user
        /// 2026-12-13). Null = the usual rule (last walk direction, the protagonist when it stops).
        /// </summary>
        public float? FaceTowardX { get; set; }

        /// <summary>Frame shown after <paramref name="seconds"/> of walking (the cycle loops; starts on frame 0; -1 without frames).</summary>
        public static int FrameAt(float seconds, float framesPerSecond, int frameCount)
        {
            if (frameCount <= 0)
            {
                return -1;
            }

            int index = Mathf.FloorToInt(Mathf.Max(0f, seconds) * Mathf.Max(0.01f, framesPerSecond));
            return index % frameCount;
        }

        /// <summary>True when a sideways move of <paramref name="dx"/> in one frame is a walking step (not still, not a teleport).</summary>
        public static bool IsStep(float dx, float moveThreshold, float teleportDistance)
        {
            float d = Mathf.Abs(dx);
            return d > moveThreshold && d <= teleportDistance;
        }

        private void Awake()
        {
            if (_body == null)
            {
                Transform body = transform.Find("Body");
                _body = body != null ? body.GetComponent<SpriteRenderer>() : null;
            }

            _seatPose = GetComponent<NpcSeatPose>();
            _restSprite = _body != null ? _body.sprite : null; // the Stand sprite set in the scene
            _lastX = transform.position.x;
            if (_body == null || _walkFrames == null || _walkFrames.Length == 0)
            {
                Debug.LogWarning($"[NpcWalkAnimator] {name}: Body sprite or walk frames missing; the NPC glides without walking.", this);
            }
        }

        private void OnEnable()
        {
            // Hidden NPCs reappear at a new place (Place + SetActive): that jump is not a step.
            _lastX = transform.position.x;
            _sinceMove = float.PositiveInfinity;
        }

        private void OnDisable()
        {
            StopWalking();
        }

        private void LateUpdate()
        {
            if (_body == null || _walkFrames == null || _walkFrames.Length == 0)
            {
                return;
            }

            float x = transform.position.x;
            float dx = x - _lastX;
            _lastX = x;
            if (IsStep(dx, _moveThreshold, _teleportDistance))
            {
                _sinceMove = 0f;
                _facingRight = dx > 0f;
            }
            else
            {
                _sinceMove += Time.deltaTime;
            }

            bool sitting = _seatPose != null && _seatPose.IsSitting;
            bool walk = _sinceMove <= _stopDelay && !sitting;
            if (!walk && FaceTowardX.HasValue && Mathf.Abs(FaceTowardX.Value - x) > 0.01f)
            {
                _facingRight = FaceTowardX.Value > x;
            }

            if (walk && !_walking)
            {
                _walking = true;
                _clock = 0f;
            }
            else if (!walk && _walking)
            {
                StopWalking();
            }

            if (_walking)
            {
                _clock += Time.deltaTime;
                Sprite frame = PickFrame(_walkFrames, _walkFramesRight, FrameAt(_clock, _framesPerSecond, _walkFrames.Length), _facingRight);
                if (frame != null)
                {
                    _body.sprite = frame;
                }
            }

            ApplyFacing(sitting);
        }

        /// <summary>Swaps the Stand sprite for its right-facing version (and back) when it is showing, then sets the mirror.</summary>
        private void ApplyFacing(bool sitting)
        {
            if (_restSpriteRight != null && !_walking && !sitting)
            {
                if (_facingRight && _body.sprite == _restSprite)
                {
                    _body.sprite = _restSpriteRight;
                }
                else if (!_facingRight && _body.sprite == _restSpriteRight)
                {
                    _body.sprite = _restSprite;
                }
            }

            Transform bodyTransform = _body.transform;
            Vector3 scale = bodyTransform.localScale;
            scale.x = Mathf.Abs(scale.x) * (MirrorFor(_facingRight, sitting, IsDrawnFacingRight(_body.sprite)) ? -1f : 1f);
            bodyTransform.localScale = scale;
        }

        private bool IsDrawnFacingRight(Sprite sprite)
        {
            if (sprite == null || sprite == _restSprite) return false;
            if (_walkFramesRight != null && System.Array.IndexOf(_walkFramesRight, sprite) >= 0) return true;

            // DialogueActing uses <base sprite>_<expression>. Keep the bandage on the same arm during a line.
            return _restSpriteRight != null && (sprite == _restSpriteRight ||
                sprite.name.StartsWith(_restSpriteRight.name + "_", System.StringComparison.Ordinal));
        }

        private bool IsWalkFrame(Sprite sprite) =>
            sprite != null && ((_walkFrames != null && System.Array.IndexOf(_walkFrames, sprite) >= 0)
                               || (_walkFramesRight != null && System.Array.IndexOf(_walkFramesRight, sprite) >= 0));

        private void StopWalking()
        {
            if (!_walking)
            {
                return;
            }

            _walking = false;
            if (_facePlayerWhenStopped && !FaceTowardX.HasValue)
            {
                if (_player == null)
                {
                    var player = FindAnyObjectByType<CongQuaExpress.Player.PlayerController>();
                    _player = player != null ? player.transform : null;
                }

                if (_player != null && Mathf.Abs(_player.position.x - transform.position.x) > 0.01f)
                {
                    _facingRight = _player.position.x > transform.position.x;
                }
            }

            // Put the resting sprite back only if a walk frame is still showing: NpcSeatPose may already have swapped in the sit sprite.
            if (_body != null && _restSprite != null && IsWalkFrame(_body.sprite))
            {
                _body.sprite = _facingRight && _restSpriteRight != null ? _restSpriteRight : _restSprite;
            }
        }
    }
}
