using System;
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
        [SerializeField] private SpotVisual[] _spots = Array.Empty<SpotVisual>();

        public NpcId Npc => new NpcId(_npcId);

        public VideoClip Overview => _overview;

        public float Aspect => _aspect > 0.01f ? _aspect : 16f / 9f;

        public Texture Outside => _outside;

        public Rect OutsideRect => _outsideRect;

        public float OutsideSpeed => _outsideSpeed;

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

        /// <summary>Maps a rectangle of the picture (0..1, origin bottom-left) onto the picture's rectangle on the screen.</summary>
        public static Rect MapToScreen(Rect normalized, Rect picture) =>
            Rect.MinMaxRect(
                picture.xMin + normalized.xMin * picture.width,
                picture.yMin + normalized.yMin * picture.height,
                picture.xMin + normalized.xMax * picture.width,
                picture.yMin + normalized.yMax * picture.height);

        [Serializable]
        public sealed class SpotVisual
        {
            [Tooltip("Spot ID as in Data/Investigate/<NPC>.json.")]
            [SerializeField] private string _spotId;
            [Tooltip("Hover/hold area in the overview picture (0..1, origin bottom-left).")]
            [SerializeField] private Rect _rect;
            [Tooltip("Detail loop shown full screen after the spot is investigated (optional).")]
            [SerializeField] private VideoClip _detail;

            public SpotVisual(string spotId, Rect rect, VideoClip detail = null)
            {
                _spotId = spotId;
                _rect = rect;
                _detail = detail;
            }

            public string SpotId => _spotId;

            public Rect Rect => _rect;

            public VideoClip Detail => _detail;
        }
    }
}
