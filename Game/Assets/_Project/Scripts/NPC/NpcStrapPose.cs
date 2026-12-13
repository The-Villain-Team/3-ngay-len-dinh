using System.Collections.Generic;
using UnityEngine;

namespace CongQuaExpress.NPC
{
    /// <summary>
    /// "Holding the hand strap" pose for a standing story NPC (first user: Báo, user 2026-12-11). While the NPC stands still (not
    /// walking, not seated) with its raised fist under a hand strap (within <c>_reach</c>), the Body shows <c>_holdSprite</c> (one arm
    /// raised, empty fist, drawn over the strap); otherwise the Stand sprite comes back. The straps never move or change length
    /// (user 2026-12-11): the fist is drawn at the height of the grab-rail straps' handle, and the flow stops the NPC so the fist is under
    /// a strap (Báo: <c>StorySystemsHost</c> snaps his stop x with <see cref="GripOffsetX"/>). Visual only.
    /// <para>Runs after <see cref="NpcWalkAnimator"/> and <see cref="NpcSeatPose"/>, which set the walk / stand / sit sprite first.</para>
    /// </summary>
    [DisallowMultipleComponent]
    [DefaultExecutionOrder(10)]
    [RequireComponent(typeof(NpcActor))]
    public sealed class NpcStrapPose : MonoBehaviour
    {
        [SerializeField] private SpriteRenderer _body;
        [Tooltip("Body sprite with the arm raised and the fist closed around nothing (pivot at the soles, same scale as the Stand sprite).")]
        [SerializeField] private Sprite _holdSprite;
        [Tooltip("Sprite of the hand straps that can be held (TRN_HandStrap_Short on the grab rails). Only active straps at world scale 1 are used.")]
        [SerializeField] private Sprite _strapSprite;
        [Tooltip("Centre of the closed fist in Body local units, for the art facing the viewer's left (x mirrors with the Body).")]
        [SerializeField] private Vector2 _gripPoint = new Vector2(-0.441f, 2.932f);
        [Tooltip("Largest sideways distance (units) between the fist and a strap that still counts as holding it.")]
        [SerializeField] private float _reach = 0.08f;

        private readonly List<SpriteRenderer> _straps = new List<SpriteRenderer>();
        private NpcWalkAnimator _walk;
        private NpcSeatPose _seatPose;
        private Sprite _standSprite;
        private bool _holding;

        public bool IsHolding => _holding;

        /// <summary>The raised-arm sprite shown while holding a strap.</summary>
        public Sprite HoldSprite => _holdSprite;

        /// <summary>The normal Stand sprite (the Body's sprite at Awake), shown when not holding.</summary>
        public Sprite StandSprite => _standSprite;

        /// <summary>Fist x relative to the NPC's x while it faces the viewer's left (the art's own direction).</summary>
        public float GripOffsetX => _gripPoint.x;

        /// <summary>Pure rule (tests): true when a strap x lies within <paramref name="reach"/> of <paramref name="fistX"/>.</summary>
        public static bool AnyWithin(IReadOnlyList<float> strapXs, float fistX, float reach)
        {
            for (int i = 0; i < strapXs.Count; i++)
            {
                if (Mathf.Abs(strapXs[i] - fistX) <= reach)
                {
                    return true;
                }
            }

            return false;
        }

        private void Awake()
        {
            if (_body == null)
            {
                Transform body = transform.Find("Body");
                _body = body != null ? body.GetComponent<SpriteRenderer>() : null;
            }

            _walk = GetComponent<NpcWalkAnimator>();
            _seatPose = GetComponent<NpcSeatPose>();
            _standSprite = _body != null ? _body.sprite : null;
        }

        private void Start()
        {
            if (_strapSprite != null)
            {
                foreach (SpriteRenderer strap in FindObjectsByType<SpriteRenderer>(FindObjectsInactive.Exclude))
                {
                    if (strap.sprite == _strapSprite && Mathf.Abs(strap.transform.lossyScale.y - 1f) < 0.01f)
                    {
                        _straps.Add(strap);
                    }
                }
            }

            if (_body == null || _holdSprite == null || _straps.Count == 0)
            {
                Debug.LogWarning($"[NpcStrapPose] {name}: Body, hold sprite or straps missing; the NPC never holds a strap.", this);
            }
        }

        private void OnDisable()
        {
            SetHolding(false);
        }

        private void LateUpdate()
        {
            if (_body == null || _holdSprite == null)
            {
                return;
            }

            bool still = (_walk == null || !_walk.IsWalking) && (_seatPose == null || !_seatPose.IsSitting);
            bool standing = _body.sprite == _standSprite || _body.sprite == _holdSprite;
            bool under = false;
            if (still && standing)
            {
                float fistX = _body.transform.TransformPoint(_gripPoint).x;
                var xs = new List<float>(_straps.Count);
                foreach (SpriteRenderer strap in _straps)
                {
                    if (strap != null)
                    {
                        xs.Add(strap.transform.position.x);
                    }
                }

                under = AnyWithin(xs, fistX, _reach);
            }

            SetHolding(still && standing && under);
        }

        private void SetHolding(bool holding)
        {
            if (holding == _holding || _body == null)
            {
                return;
            }

            _holding = holding;
            if (holding)
            {
                _body.sprite = _holdSprite;
            }
            else if (_body.sprite == _holdSprite)
            {
                _body.sprite = _standSprite;
            }
        }
    }
}
