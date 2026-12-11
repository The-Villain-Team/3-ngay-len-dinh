using System;
using System.Collections.Generic;
using CongQuaExpress.Core;
using UnityEngine;
using UnityEngine.Video;

namespace CongQuaExpress.UI
{
    /// <summary>
    /// Investigate screen art of one NPC in graphic B, shown as looping videos (user 2026-12-09, PROPOSED): a full-screen overview video
    /// generated with a locked camera and windows keyed in flat green, the outside view scrolled behind the windows by the game, and one
    /// detail video per spot. Frontend data only: spot rectangles here are in the overview video's own picture (0..1, origin bottom-left)
    /// and never replace the gameplay data (<see cref="SpotDefinition.Region"/> in the Investigate JSON is untouched).
    /// NPCs without an asset keep the greybox Focus View.
    /// </summary>
    [CreateAssetMenu(menuName = "CongQuaExpress/Investigate Visual", fileName = "UI_FocusView_NPC_")]
    public sealed class InvestigateVisual : ScriptableObject
    {
        [Tooltip("NPC ID as in NpcIds.cs, e.g. NPC_BAO.")]
        [SerializeField] private string _npcId;
        [Tooltip("Overview loop: 16:9, locked camera, window glass in flat green #00FF00.")]
        [SerializeField] private VideoClip _overview;
        [Tooltip("Picture aspect (width / height) of the overview video.")]
        [SerializeField] private float _aspect = 16f / 9f;
        [Tooltip("Outside view shown through the green windows (tiled and scrolled to the left).")]
        [SerializeField] private Texture _outside;
        [Tooltip("Band of the overview picture covered by the outside view (0..1, origin bottom-left); only the green parts show it.")]
        [SerializeField] private Rect _outsideRect = new Rect(0f, 0.5f, 1f, 0.42f);
        [Tooltip("Outside scroll speed in outside-picture heights per second, multiplied by the train's speed factor.")]
        [SerializeField] private float _outsideSpeed = 0.35f;
        [Tooltip("Part of the overview video texture that is the picture (UV, origin bottom-left). When the video also carries a spot " +
                 "glow atlas below the picture (user 2026-12-11), this is the upper part; otherwise the whole frame.")]
        [SerializeField] private Rect _overviewUv = new Rect(0f, 0f, 1f, 1f);
        [Tooltip("Texels each glow cell extends beyond its item on the left and right (the hold fill sweeps between these edges).")]
        [SerializeField] private float _glowCellMargin = 16f;
        [SerializeField] private SpotVisual[] _spots = Array.Empty<SpotVisual>();

        [Header("Portrait panel (user 2026-12-11, PROPOSED): used when a background is set")]
        [Tooltip("Carriage wall seen in the panel plus a margin for the sway; window glass transparent. Its aspect is the picture aspect; " +
                 "every rect below is normalised in this picture (0..1, origin bottom-left).")]
        [SerializeField] private Texture _background;
        [Tooltip("Visible part of the picture inside the panel (the rest is the margin for sway and parallax).")]
        [SerializeField] private Rect _viewRect = new Rect(0.06f, 0.06f, 0.88f, 0.88f);
        [Tooltip("Where the overview video (character on flat green) sits in the picture.")]
        [SerializeField] private Rect _characterRect = new Rect(0f, 0f, 1f, 1f);
        [Tooltip("Hand rail layer drawn in front of the wall (picture-sized, transparent elsewhere). Optional.")]
        [SerializeField] private Texture _rail;
        [Tooltip("One hanging strap handle, drawn hanging straight down; it swings around its top centre.")]
        [SerializeField] private Texture _handle;
        [SerializeField] private HandleVisual[] _handles = Array.Empty<HandleVisual>();

        public NpcId Npc => new NpcId(_npcId);

        /// <summary>True when the NPC is shown in the centre portrait panel (layers) instead of the full-screen 16:9 video.</summary>
        public bool IsPanel => _background != null;

        public Texture Background => _background;

        public Rect ViewRect => _viewRect.width > 0f && _viewRect.height > 0f ? _viewRect : new Rect(0f, 0f, 1f, 1f);

        public Rect CharacterRect => _characterRect;

        public Texture Rail => _rail;

        public Texture Handle => _handle;

        public HandleVisual[] Handles => _handles ?? Array.Empty<HandleVisual>();

        /// <summary>Width / height of the picture: the background's aspect in panel mode, else the overview video's.</summary>
        public float PictureAspect => _background != null && _background.height > 0 ? (float)_background.width / _background.height : Aspect;

        public VideoClip Overview => _overview;

        public float Aspect => _aspect > 0.01f ? _aspect : 16f / 9f;

        public Texture Outside => _outside;

        public Rect OutsideRect => _outsideRect;

        public float OutsideSpeed => _outsideSpeed;

        /// <summary>IDs of the spots that have a visual entry.</summary>
        public IEnumerable<string> SpotIds
        {
            get
            {
                foreach (SpotVisual spot in _spots ?? Array.Empty<SpotVisual>())
                {
                    if (spot != null && !string.IsNullOrEmpty(spot.SpotId))
                    {
                        yield return spot.SpotId;
                    }
                }
            }
        }

        /// <summary>UV rectangle of the picture inside the overview video texture (whole frame unless a glow atlas is packed below).</summary>
        public Rect OverviewUv => _overviewUv.width > 0f && _overviewUv.height > 0f ? _overviewUv : new Rect(0f, 0f, 1f, 1f);

        /// <summary>Texels each glow cell extends beyond its item on the left and right.</summary>
        public float GlowCellMargin => Mathf.Max(0f, _glowCellMargin);

        /// <summary>
        /// The spot's hover glow, when the overview video carries one: <paramref name="rect"/> = where the glow cell sits in the picture
        /// (0..1, origin bottom-left, like <see cref="TryGetSpotRect"/>), <paramref name="uv"/> = the cell in the video texture.
        /// </summary>
        public bool TryGetSpotGlow(string spotId, out Rect rect, out Rect uv)
        {
            foreach (SpotVisual spot in _spots)
            {
                if (spot != null && spot.SpotId == spotId && spot.HasGlow)
                {
                    rect = spot.GlowRect;
                    uv = spot.GlowUv;
                    return true;
                }
            }

            rect = uv = default;
            return false;
        }

        /// <summary>The spot's rectangle in the overview picture (0..1, origin bottom-left).</summary>
        public bool TryGetSpotRect(string spotId, out Rect rect)
        {
            foreach (SpotVisual spot in _spots)
            {
                if (spot != null && spot.SpotId == spotId)
                {
                    rect = spot.Rect;
                    return true;
                }
            }

            rect = default;
            return false;
        }

        /// <summary>The spot's detail video, or null when it has none.</summary>
        public VideoClip GetDetail(string spotId)
        {
            foreach (SpotVisual spot in _spots)
            {
                if (spot != null && spot.SpotId == spotId)
                {
                    return spot.Detail;
                }
            }

            return null;
        }

        /// <summary>Test/tool set-up.</summary>
        public void Configure(string npcId, float aspect, Rect outsideRect, params SpotVisual[] spots)
        {
            _npcId = npcId;
            _aspect = aspect;
            _outsideRect = outsideRect;
            _spots = spots ?? Array.Empty<SpotVisual>();
        }

        /// <summary>Test/tool set-up of the glow atlas: the picture's part of the overview video texture.</summary>
        public void ConfigureOverviewUv(Rect overviewUv) => _overviewUv = overviewUv;

        /// <summary>Maps a rectangle of the picture (0..1, origin bottom-left) onto the picture's rectangle on the screen.</summary>
        public static Rect MapToScreen(Rect normalized, Rect picture) =>
            Rect.MinMaxRect(
                picture.xMin + normalized.xMin * picture.width,
                picture.yMin + normalized.yMin * picture.height,
                picture.xMin + normalized.xMax * picture.width,
                picture.yMin + normalized.yMax * picture.height);

        /// <summary>Test/tool set-up of the portrait panel.</summary>
        public void ConfigurePanel(Texture background, Rect viewRect, Rect characterRect, Texture rail = null, Texture handle = null,
            params HandleVisual[] handles)
        {
            _background = background;
            _viewRect = viewRect;
            _characterRect = characterRect;
            _rail = rail;
            _handle = handle;
            _handles = handles ?? Array.Empty<HandleVisual>();
        }

        /// <summary>One hanging handle of the rail layer. The handle the character holds does not swing.</summary>
        [Serializable]
        public sealed class HandleVisual
        {
            [Tooltip("Handle rectangle in the picture (0..1, origin bottom-left); it swings around its top centre.")]
            [SerializeField] private Rect _rect;
            [Tooltip("Held by the character: stays still and moves with the character layer.")]
            [SerializeField] private bool _held;

            public HandleVisual(Rect rect, bool held = false)
            {
                _rect = rect;
                _held = held;
            }

            public Rect Rect => _rect;

            public bool Held => _held;
        }

        [Serializable]
        public sealed class SpotVisual
        {
            [Tooltip("Spot ID as in Data/Investigate/<NPC>.json.")]
            [SerializeField] private string _spotId;
            [Tooltip("Hover/hold area in the overview video picture (0..1, origin bottom-left); in panel mode the video is the character layer.")]
            [SerializeField] private Rect _rect;
            [Tooltip("Detail loop shown full screen after the spot is investigated (optional).")]
            [SerializeField] private VideoClip _detail;
            [Tooltip("Hover glow (optional): where the glow cell sits in the overview video picture (0..1, origin bottom-left).")]
            [SerializeField] private Rect _glowRect;
            [Tooltip("Hover glow (optional): the same cell in the glow atlas of the overview video texture (UV, origin bottom-left).")]
            [SerializeField] private Rect _glowUv;

            public SpotVisual(string spotId, Rect rect, VideoClip detail = null, Rect glowRect = default, Rect glowUv = default)
            {
                _spotId = spotId;
                _rect = rect;
                _detail = detail;
                _glowRect = glowRect;
                _glowUv = glowUv;
            }

            public string SpotId => _spotId;

            public Rect Rect => _rect;

            public VideoClip Detail => _detail;

            public Rect GlowRect => _glowRect;

            public Rect GlowUv => _glowUv;

            public bool HasGlow => _glowRect.width > 0f && _glowRect.height > 0f && _glowUv.width > 0f && _glowUv.height > 0f;
        }
    }
}
