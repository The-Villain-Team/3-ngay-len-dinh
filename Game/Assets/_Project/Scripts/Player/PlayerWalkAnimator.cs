using UnityEngine;

namespace CongQuaExpress.Player
{
    /// <summary>
    /// Plays the frame-by-frame walk cycle on the Player's <c>Body</c> sprite while the pose is <see cref="PlayerPose.Moving"/> or a
    /// scripted walk (<see cref="PlayerController.WalkToX"/>) is moving the Player,
    /// mirrors the Body (negative X scale) to face the way the Player last moved, and (when <c>_frameAdvance</c> is filled)
    /// supplies ROOT MOTION: how far the body moves as the cycle goes from one frame to the next, measured from the planted
    /// foot in the art, so the foot on the floor stays put instead of gliding (user, 2026-12-08).
    /// <para><see cref="PlayerController"/> calls <see cref="Advance"/> each Update while walking; without root-motion data it
    /// keeps its own constant speed and this component only changes the picture. The art is drawn facing the viewer's LEFT.</para>
    /// </summary>
    public sealed class PlayerWalkAnimator : MonoBehaviour
    {
        [SerializeField] private PlayerController _player;
        [SerializeField] private SpriteRenderer _bodySprite;
        [Tooltip("Walk cycle frames in order (pivot at the soles, same PPU as the Stand sprite). Drawn facing the viewer's left.")]
        [SerializeField] private Sprite[] _walkFrames = new Sprite[0];
        [Tooltip("Walk cycle speed in frames per second.")]
        [Range(4f, 30f)] [SerializeField] private float _framesPerSecond = 10f;
        [Tooltip("Root motion: world units the body moves from frame i to frame i+1 (last entry: back to frame 0), measured "
                 + "from the planted foot. Same length as the frames, or empty = constant speed from PlayerConfig.")]
        [SerializeField] private float[] _frameAdvance = new float[0];
        [Tooltip("On: the body moves only when the frame changes (planted foot locked exactly). Off: it glides evenly "
                 + "through each frame.")]
        [SerializeField] private bool _moveOnFrameChange = true;
        [Tooltip("Smallest sideways move per frame (world units) that turns the character around.")]
        [SerializeField] private float _turnThreshold = 0.0005f;

        private int _frame;
        private float _frameTime;
        private bool _drivenThisFrame;
        private float _lastX;
        private bool _facingRight;

        /// <summary>True when the character currently faces the viewer's right (Body mirrored).</summary>
        public bool FacingRight => _facingRight;

        /// <summary>Turns the character (talk facing, DL-598); kept until it moves again. Applied in LateUpdate.</summary>
        public void Face(bool right) => _facingRight = right;

        /// <summary>True when the walk has frames and one root-motion distance per frame.</summary>
        public bool HasRootMotion => _walkFrames != null && _walkFrames.Length > 0 && _frameAdvance != null
                                     && _frameAdvance.Length == _walkFrames.Length && _framesPerSecond > 0f;

        /// <summary>Average walking speed (units per second) the root-motion data gives at the current frame rate.</summary>
        public float AverageSpeed => HasRootMotion ? Sum(_frameAdvance) / _frameAdvance.Length * _framesPerSecond : 0f;

        /// <summary>Frame shown after <paramref name="seconds"/> of walking (the cycle loops; starts on frame 0).</summary>
        public static int FrameAt(float seconds, float framesPerSecond, int frameCount)
        {
            if (frameCount <= 0) return -1;
            int index = Mathf.FloorToInt(Mathf.Max(0f, seconds) * Mathf.Max(0.01f, framesPerSecond));
            return index % frameCount;
        }

        /// <summary>
        /// Moves the cycle on by <paramref name="deltaTime"/> and returns how far the body travels meanwhile (always
        /// &gt;= 0; the caller applies the direction). <paramref name="frame"/> / <paramref name="frameTime"/> carry the cycle
        /// position between calls. Step mode: a frame's distance is paid when the next frame is entered; glide mode: spread
        /// evenly over the frame's duration.
        /// </summary>
        public static float Step(float[] advance, float framesPerSecond, bool onFrameChange, float deltaTime,
            ref int frame, ref float frameTime)
        {
            if (advance == null || advance.Length == 0 || framesPerSecond <= 0f) return 0f;
            float frameDuration = 1f / framesPerSecond;
            float distance = 0f;
            float left = Mathf.Max(0f, deltaTime);
            while (left > 0f)
            {
                float take = Mathf.Min(left, frameDuration - frameTime);
                if (!onFrameChange) distance += Mathf.Max(0f, advance[frame]) * take / frameDuration;
                frameTime += take;
                left -= take;
                if (frameTime >= frameDuration - 1e-6f)
                {
                    if (onFrameChange) distance += Mathf.Max(0f, advance[frame]);
                    frameTime = 0f;
                    frame = (frame + 1) % advance.Length;
                }
            }

            return distance;
        }

        /// <summary>Called by <see cref="PlayerController"/> each Update while walking with root motion: advances the cycle
        /// and returns the distance to move this tick.</summary>
        public float Advance(float deltaTime)
        {
            if (!HasRootMotion) return 0f;
            _drivenThisFrame = true;
            return Step(_frameAdvance, _framesPerSecond, _moveOnFrameChange, deltaTime, ref _frame, ref _frameTime);
        }

        private void Awake()
        {
            if (_player == null) _player = GetComponent<PlayerController>();
            _lastX = transform.position.x;
        }

        private void LateUpdate()
        {
            if (_player == null || _bodySprite == null) return;

            float x = transform.position.x;
            float dx = x - _lastX;
            _lastX = x;
            if (dx > _turnThreshold) _facingRight = true;
            else if (dx < -_turnThreshold) _facingRight = false;

            // A scripted walk (WalkToX: cutscenes such as Khánh's proposal) keeps the pose Standing, so it counts too (user 2026-12-13).
            bool scripted = _player.IsScriptedWalking && _player.Pose == PlayerPose.Standing && Mathf.Abs(dx) > _turnThreshold;
            bool walking = (_player.Pose == PlayerPose.Moving || scripted) && _walkFrames != null && _walkFrames.Length > 0;
            if (walking)
            {
                if (!_drivenThisFrame)
                {
                    // no root motion this tick: just run the clock
                    _frameTime += Time.deltaTime;
                    float frameDuration = 1f / Mathf.Max(0.01f, _framesPerSecond);
                    while (_frameTime >= frameDuration)
                    {
                        _frameTime -= frameDuration;
                        _frame = (_frame + 1) % _walkFrames.Length;
                    }
                }

                _frame = Mathf.Clamp(_frame, 0, _walkFrames.Length - 1);
                if (_walkFrames[_frame] != null) _bodySprite.sprite = _walkFrames[_frame];
            }
            else
            {
                _frame = 0; // the next walk starts on the first frame
                _frameTime = 0f;
            }

            _drivenThisFrame = false;

            // Mirror with a negative X scale, not SpriteRenderer.flipX: ShadowCaster2D follows the transform but ignores flipX,
            // so a flipX sprite would cast the unmirrored silhouette. PlayerController rewrites the scale every Update,
            // and this LateUpdate runs after it. Seated art (or greybox) is not mirrored.
            _bodySprite.flipX = false;
            Transform body = _bodySprite.transform;
            Vector3 scale = body.localScale;
            bool mirror = _facingRight && _player.Pose != PlayerPose.Sitting;
            scale.x = Mathf.Abs(scale.x) * (mirror ? -1f : 1f);
            body.localScale = scale;
        }

        private static float Sum(float[] values)
        {
            float sum = 0f;
            foreach (float v in values) sum += v;
            return sum;
        }
    }
}
