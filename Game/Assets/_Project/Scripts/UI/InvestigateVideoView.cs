using System.Collections.Generic;
using CongQuaExpress.Train;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;

namespace CongQuaExpress.UI
{
    /// <summary>
    /// Full-screen video presentation of the Investigate screen for NPCs that have an <see cref="InvestigateVisual"/> (user 2026-12-09,
    /// PROPOSED; work notes fe-experiment/work/investigate_video). Layers, back to front: the outside view (tiled, scrolled to the left at
    /// the train's speed) → the overview loop, whose flat-green window glass is keyed out by <c>SH_ChromaKeyUI</c> → (Focus View's spots
    /// and texts) → the detail loop of the investigated spot, faded in full screen while its thought is open.
    /// The videos are used exactly as generated (locked camera); the game only adds a gentle train sway and a small mouse parallax to the
    /// whole picture, and a short fade in/out.
    /// <para>Portrait panel (user 2026-12-11, PROPOSED; used when <see cref="InvestigateVisual.IsPanel"/>): only a centre panel with a
    /// comic frame shows the art; Focus View's blurred snapshot of the game stays visible at the sides. Inside the panel, back to front:
    /// outside view → carriage wall (<see cref="InvestigateVisual.Background"/>) → front layer (rail, hanging handles, character video) →
    /// window light patches → passing pole shadows. Each layer follows the sway and the mouse by its own depth factor; free handles swing.
    /// Built in code under this object the first time a panel is shown.</para>
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class InvestigateVideoView : MonoBehaviour
    {
        [SerializeField] private CanvasGroup _group;
        [SerializeField] private RectTransform _content;
        [SerializeField] private RawImage _video;
        [SerializeField] private RectTransform _outside;
        [SerializeField] private VideoPlayer _overviewPlayer;
        [SerializeField] private CanvasGroup _detailGroup;
        [SerializeField] private RawImage _detail;
        [SerializeField] private VideoPlayer _detailPlayer;

        [Header("Motion (canvas units at 1920 x 1080)")]
        [Tooltip("Extra size of the picture so the sway never shows its edges (1.02 = 2%).")]
        [SerializeField] private float _overscan = 1.02f;
        [Tooltip("Horizontal train sway amplitude.")]
        [SerializeField] private float _swayX = 4f;
        [Tooltip("Vertical train sway amplitude.")]
        [SerializeField] private float _swayY = 1.5f;
        [Tooltip("Seconds per slow sway (about the rhythm of the character's own sway in the video).")]
        [SerializeField] private float _swayPeriod = 4f;
        [Tooltip("Fine rail vibration amplitude.")]
        [SerializeField] private float _rumble = 0.6f;
        [Tooltip("Mouse parallax: offset at the screen edge.")]
        [SerializeField] private float _parallax = 8f;
        [Tooltip("Mouse parallax of the outside view, relative to the picture (far away → moves less).")]
        [SerializeField] private float _outsideParallax = 0.4f;
        [SerializeField] private float _fadeSeconds = 0.3f;

        [Header("Open / close transition (user 2026-12-12, PROPOSED)")]
        [Tooltip("Seconds the panel takes to come in, counted from its first decoded video frame (never over an empty picture).")]
        [SerializeField] private float _openSeconds = 0.42f;
        [Tooltip("Minimum seconds after Show before the panel comes in: the game blurs away first.")]
        [SerializeField] private float _openDelay = 0.08f;
        [Tooltip("Panel scale when it starts to come in; it grows to 1 with a small overshoot.")]
        [SerializeField] private float _openScale = 0.9f;
        [Tooltip("The panel rises this far while it comes in, canvas units.")]
        [SerializeField] private float _openRise = 26f;
        [Tooltip("Zoom of the blurred backdrop when the panel starts to come in; it settles to 1 (depth).")]
        [SerializeField] private float _openBackdropZoom = 1.07f;
        [Tooltip("Panel scale at the end of the closing (Focus View fades the whole screen out meanwhile).")]
        [SerializeField] private float _closeScale = 0.95f;

        [Header("Portrait panel (canvas units at 1920 x 1080)")]
        [Tooltip("Comic frame drawn around the panel: transparent inside, border + soft shadow outside.")]
        [SerializeField] private Texture _frame;
        [Tooltip("Height of the panel opening in the frame texture, in its pixels.")]
        [SerializeField] private float _framePanelHeight = 972f;
        [Tooltip("Panel opening height as a fraction of the screen height.")]
        [SerializeField] private float _panelHeight = 0.9f;
        [Tooltip("Depth factor of the front layer (rail, handles, character): it moves this much more than the wall with sway and mouse.")]
        [SerializeField] private float _frontDepth = 1.12f;
        [Tooltip("Idle swing of the free handles, in degrees.")]
        [SerializeField] private float _handleSwing = 1.6f;
        [Tooltip("Extra handle swing per canvas unit of sideways sway (they lag behind the train), in degrees.")]
        [SerializeField] private float _handleSwayCoupling = 0.35f;
        [Tooltip("Warm light patches from the windows sliding over the scene (alpha = strength; 0 = off, the user's choice 2026-12-11).")]
        [SerializeField] private Color _lightColor = new Color(1f, 0.92f, 0.72f, 0.1f);
        [Tooltip("Light patch drift in picture widths per second at full train speed.")]
        [SerializeField] private float _lightSpeed = 0.05f;
        [Tooltip("Shadow of a pole or pylon passing the window (alpha = strength).")]
        [SerializeField] private Color _poleShadowColor = new Color(0.07f, 0.05f, 0.2f, 0.22f);
        [Tooltip("Seconds between passing poles (random in this range) while the train moves.")]
        [SerializeField] private Vector2 _poleInterval = new Vector2(4f, 9f);
        [Tooltip("Seconds a pole shadow takes to cross the panel.")]
        [SerializeField] private float _poleSweepSeconds = 0.45f;
        [Header("Blurred backdrop (user 2026-12-11, like an Instagram story)")]
        [Tooltip("UI blur material (SH_BlurUI). The panel's layers are drawn again behind it, showing the whole picture full screen, " +
                 "blurred and animated in sync. Without it, Focus View's blurred snapshot of the game shows at the sides.")]
        [SerializeField] private Material _blurMaterial;
        [Tooltip("Blur radius of the backdrop, in screen pixels.")]
        [SerializeField] private float _backdropBlur = 8f;
        [Tooltip("Tint of the blurred backdrop (darker = the panel stands out more).")]
        [SerializeField] private Color _blurBackdropTint = new Color(0.62f, 0.62f, 0.62f, 1f);
        [Header("Spot glow (user 2026-12-11: style A1, only while the pointer is on the spot)")]
        [Tooltip("UI material with SH_SpotGlowUI (MAT_SpotGlowUI). The glow cells come from the atlas packed in the overview video; " +
                 "without the material or the atlas no glow is drawn.")]
        [SerializeField] private Material _spotGlowMaterial;
        [Tooltip("Seconds for a glow to appear or disappear.")]
        [SerializeField] private float _glowFadeSeconds = 0.15f;
        [Tooltip("Gentle breathing of a shown glow, as a fraction of its strength (0 = steady).")]
        [SerializeField] private float _glowBreath = 0.12f;
        [Tooltip("Seconds per breath of a shown glow.")]
        [SerializeField] private float _glowBreathPeriod = 2.4f;

        [Header("Detail card (panel mode; user 2026-12-11, mock fe-experiment/work/investigate_video/ui_layout/MOCK_DETAIL_SINGLE_*)")]
        [Tooltip("Outer size of the close-up card (its visible frame edge), canvas units at 1080 p. Shrinks if the right column is narrower.")]
        [SerializeField] private float _detailCardSize = 396f;
        [Tooltip("Space kept free at the top of the screen (the result line sits there), canvas units.")]
        [SerializeField] private float _detailTopMargin = 132f;
        [Tooltip("Space kept free from the other screen edges, canvas units.")]
        [SerializeField] private float _detailEdgeMargin = 24f;
        [Tooltip("Width of each cone line (a strip of the comic frame's own border), canvas units at 1080 p.")]
        [SerializeField] private float _coneLineWidth = 13f;
        [Tooltip("Radius of the cream dot on the spot where the cone starts (a navy ink ring of 3 units goes around it).")]
        [SerializeField] private float _coneDotRadius = 10f;
        [Tooltip("Faint fill between the two cone lines.")]
        [SerializeField] private Color _coneFillColor = new Color(1f, 0.945f, 0.902f, 0.133f);

        // The comic frame texture (UI_FocusView_ComicFrame, 992 x 1088): soft shadow 0..40 px, visible border 40..58 px, opening from 58 px.
        private const float FrameInset = 58f;
        private const float FrameBorderOut = 40f;
        private const float FrameCorner = 120f;
        private const float FrameBandTop = 38f;    // the top border band, ink edges included (cut for the cone lines)
        private const float FrameBandBottom = 61f;
        private const float DotInk = 3f;
        private static readonly Color FrameNavy = new Color32(0x1E, 0x22, 0x50, 0xFF);

        /// <summary>Longest time step of the open / close motion (1/40 s); Focus View uses the same cap.</summary>
        public const float MaxTransitionStep = 0.025f;

        private const int LightPatchCount = 2;
        private const string GlowPrefix = "SpotGlow ";
        private static readonly int FillId = Shader.PropertyToID("_Fill");
        private static readonly int FillColorId = Shader.PropertyToID("_FillColor");
        private static readonly int FillRangeId = Shader.PropertyToID("_FillRange");
        private static readonly int ModeId = Shader.PropertyToID("_Mode");
        private static readonly int SrcBlendId = Shader.PropertyToID("_SrcBlend");
        private static readonly int DstBlendId = Shader.PropertyToID("_DstBlend");

        private readonly Dictionary<string, SpotGlow> _glows = new Dictionary<string, SpotGlow>();

        private readonly List<RectTransform> _tiles = new List<RectTransform>();
        private Material _tileWeather;
        private readonly List<RectTransform> _handleRects = new List<RectTransform>();
        private readonly List<float> _handlePhases = new List<float>();
        private readonly RectTransform[] _lights = new RectTransform[LightPatchCount];
        private readonly float[] _lightX = new float[LightPatchCount];
        private RectTransform _panelMask;
        private RectTransform _front;
        private RectTransform _handlesRoot;
        private RectTransform _poleShadow;
        private RawImage _backgroundImage;
        private RawImage _railImage;
        private RawImage _frameImage;
        private RectTransform _storyRoot;
        private RectTransform _storyCopy;
        private Material _blurPlain;
        private Material _blurKeyed;
        private Texture2D _softRect;
        private Texture2D _softBand;
        private Vector2 _motion;
        private Vector2 _swayNow;
        private float _nextPole;
        private float _poleTime = -1f;
        private bool _panelMode;
        private InvestigateVisual _visual;
        private RenderTexture _overviewTexture;
        private RenderTexture _detailTexture;
        private OutsideViewScroller _scroller;
        private Vector2 _pointer = new Vector2(0.5f, 0.5f);
        private Vector2 _parallaxNow;
        private Vector2 _canvasOffset;
        private bool _detailWanted;
        private float _scroll;
        private float _time;
        private float _targetAlpha;
        private float _detailTarget;
        private float _detailAspect = 1f;
        private float _frameScale = 1f;
        private string _detailSpot;

        // Opening / closing (Play Mode). In Play Mode the overview clip plays on a runtime player that stays active while the screen
        // is hidden, so it can be prepared before the click (Prewarm) and kept, paused, after a close (re-opening is instant).
        private float _reveal;
        private bool _closing;
        private float _closeTime;
        private float _closeSeconds = 0.22f;
        private VideoPlayer _runtimeOverview;
        private VideoClip _loadedClip;
        private bool _overviewFrameReady;

        // Detail card (panel mode): built once under the detail group.
        private RectTransform _card;
        private ConeFill _coneFill;
        private readonly RawImage[] _coneLines = new RawImage[2];
        private RawImage _cardPicture;
        private readonly RawImage[] _cardFrame = new RawImage[8];
        private RawImage _cardCornerFix;
        private RawImage _coneDot;
        private Texture2D _dotTexture;
        private bool _cardPlaced;
        private Vector2 _cardCenter;
        private float _cardSize;

        public bool IsShowing => _visual != null;

        public InvestigateVisual Visual => _visual;

        /// <summary>Opening progress 0..1 (linear; 1 = fully in). Focus View fades its side cards with it.</summary>
        public float Reveal => _reveal;

        /// <summary>True once the overview clip has a decoded frame in its texture (Play Mode).</summary>
        public bool IsOverviewReady => _overviewFrameReady;

        /// <summary>
        /// Play Mode: prepares the NPC's overview clip ahead of <see cref="Show"/> (decoder start-up and first frame), then waits paused,
        /// so the panel can come in at once on the click. Ignored while a visual is shown; a different clip replaces the warmed one.
        /// </summary>
        public void Prewarm(InvestigateVisual visual)
        {
            if (!Application.isPlaying || _visual != null || visual == null || visual.Overview == null)
            {
                return;
            }

            LoadOverview(visual.Overview);
        }

        /// <summary>Starts the closing motion (the panel shrinks a little); the owner fades the screen and calls <see cref="Hide"/> after.</summary>
        public void BeginClose(float seconds)
        {
            _closing = true;
            _closeTime = 0f;
            _closeSeconds = Mathf.Max(0.01f, seconds);
        }

        /// <summary>True from ShowDetail until HideDetail, including while the detail clip is still preparing.</summary>
        public bool IsDetailShowing => _detailWanted;

        /// <summary>Current opacity of the detail (0 while the clip is still preparing or once it has faded out); the thought follows it.</summary>
        public float DetailAlpha => _detailGroup != null && _detailGroup.gameObject.activeSelf ? _detailGroup.alpha : 0f;

        /// <summary>Screen rectangle of the overview picture (moves with the sway), for spot placement.</summary>
        public Rect PictureScreenRect
        {
            get
            {
                if (_video == null)
                {
                    return new Rect(0f, 0f, Screen.width, Screen.height);
                }

                var corners = new Vector3[4];
                _video.rectTransform.GetWorldCorners(corners);
                Canvas canvas = _video.canvas;
                Camera uiCamera = canvas != null && canvas.renderMode != RenderMode.ScreenSpaceOverlay ? canvas.worldCamera : null;
                Vector2 min = RectTransformUtility.WorldToScreenPoint(uiCamera, corners[0]);
                Vector2 max = RectTransformUtility.WorldToScreenPoint(uiCamera, corners[2]);
                return Rect.MinMaxRect(min.x, min.y, max.x, max.y);
            }
        }

        public void Show(InvestigateVisual visual)
        {
            Hide();
            if (visual == null)
            {
                return;
            }

            _visual = visual;
            gameObject.SetActive(true);
            _scroller = FindAnyObjectByType<OutsideViewScroller>();
            _time = 0f;
            _reveal = 0f;
            _closing = false;
            _scroll = 0f;
            _parallaxNow = Vector2.zero;
            SetAlpha(_group, 0f);
            _targetAlpha = 0f;
            SetAlpha(_detailGroup, 0f);
            _detailTarget = 0f;
            _detailWanted = false;
            if (_detailGroup != null)
            {
                _detailGroup.gameObject.SetActive(false);
            }

            SetPanelMode(visual.IsPanel);
            if (_panelMode)
            {
                BuildPanelArt(visual);
            }

            Layout();
            BuildOutside();
            if (_panelMode)
            {
                BuildStoryCopy();
            }
            if (_video != null)
            {
                _video.uvRect = visual.OverviewUv; // the glow atlas below the picture stays hidden
            }

            if (Application.isPlaying)
            {
                // Same clip as the warmed one: its first frame is already there and the panel comes in at once.
                LoadOverview(visual.Overview);
                if (_video != null)
                {
                    _video.texture = _overviewTexture;
                }

                if (_overviewFrameReady)
                {
                    _runtimeOverview.Play();
                    _targetAlpha = 1f;
                }
            }
            else
            {
                _overviewTexture = Play(_overviewPlayer, visual.Overview, _video, () => _targetAlpha = 1f);
            }

            if (_overviewTexture == null)
            {
                _targetAlpha = 1f; // no clip: show the (empty) layers anyway rather than stay invisible
            }

            BuildGlows(visual);
        }

        /// <summary>True when the spot has a hover glow in the shown overview video.</summary>
        public bool HasSpotGlow(string spotId) => spotId != null && _glows.ContainsKey(spotId);

        /// <summary>
        /// Glow strength the spot fades to: 0 = hidden, 0.75 = pointer on the spot, 1 = held (the material's gain makes 0.75 the normal look).
        /// </summary>
        public void SetSpotGlow(string spotId, float strength)
        {
            if (spotId != null && _glows.TryGetValue(spotId, out SpotGlow glow))
            {
                glow.Target = Mathf.Clamp01(strength);
            }
        }

        /// <summary>
        /// Hold progress shown inside the item (DL-576): the item fills with <paramref name="color"/> from its left edge to
        /// <paramref name="progress"/> (0..1) of its width; 0 = no fill.
        /// </summary>
        public void SetSpotFill(string spotId, float progress, Color color)
        {
            if (spotId != null && _glows.TryGetValue(spotId, out SpotGlow glow) && glow.Material != null)
            {
                glow.Fill = Mathf.Clamp01(progress);
                glow.Material.SetFloat(FillId, glow.Fill);
                glow.Material.SetColor(FillColorId, color);
            }
        }

        /// <summary>The hold progress shown inside the item (0 when none), for tests.</summary>
        public float GetSpotFill(string spotId) => spotId != null && _glows.TryGetValue(spotId, out SpotGlow glow) ? glow.Fill : 0f;

        /// <summary>The strength the spot's glow is fading to (0 when it has none), for tests.</summary>
        public float GetSpotGlowTarget(string spotId) => spotId != null && _glows.TryGetValue(spotId, out SpotGlow glow) ? glow.Target : 0f;

        /// <summary>
        /// Fades in the spot's detail loop; false when the spot has no detail video. Full screen, or in the portrait panel mode (user
        /// 2026-12-11) as one comic-framed card in the free space right of the panel, level with the spot, tied to it by a cone.
        /// </summary>
        public bool ShowDetail(string spotId)
        {
            VideoClip clip = _visual != null ? _visual.GetDetail(spotId) : null;
            if (clip == null || _detailPlayer == null || _detail == null)
            {
                return false;
            }

            StopDetail();
            _detailAspect = clip.height > 0 ? (float)clip.width / clip.height : 1f;
            _detailSpot = spotId;
            _detailGroup.gameObject.SetActive(true);
            SetAlpha(_detailGroup, 0f);
            _detailWanted = true;
            RawImage target = _detail;
            bool card = _panelMode && EnsureDetailCard();
            _detail.enabled = !card;
            Transform dim = _detailGroup.transform.Find("Dim"); // the full-screen darkening belongs to the old full-screen detail only
            if (dim != null)
            {
                dim.gameObject.SetActive(!card);
            }

            if (_card != null)
            {
                _card.gameObject.SetActive(card);
            }

            if (card)
            {
                target = _cardPicture;
                _cardPlaced = false;
                // Square card: show the middle square of the clip.
                _cardPicture.uvRect = _detailAspect >= 1f
                    ? new Rect((1f - 1f / _detailAspect) * 0.5f, 0f, 1f / _detailAspect, 1f)
                    : new Rect(0f, (1f - _detailAspect) * 0.5f, 1f, _detailAspect);
            }

            _detailTexture = Play(_detailPlayer, clip, target, () => _detailTarget = _detailWanted ? 1f : 0f);
            Layout();
            if (card)
            {
                UpdateDetailCard();
            }

            return true;
        }

        public void HideDetail()
        {
            _detailWanted = false;
            _detailTarget = 0f;
        }

        /// <summary>Pointer position in screen pixels (from Focus View's Point action), for the parallax.</summary>
        public void SetPointer(Vector2 screenPosition)
        {
            if (Screen.width > 0 && Screen.height > 0)
            {
                _pointer = new Vector2(Mathf.Clamp01(screenPosition.x / Screen.width), Mathf.Clamp01(screenPosition.y / Screen.height));
            }
        }

        public void Hide()
        {
            _visual = null;
            _reveal = 0f;
            _closing = false;
            if (Application.isPlaying)
            {
                // Keep the clip loaded, paused: re-opening the same NPC needs no new decoder start-up.
                if (_runtimeOverview != null && _runtimeOverview.isPlaying)
                {
                    _runtimeOverview.Pause();
                }
            }
            else
            {
                if (_overviewPlayer != null)
                {
                    _overviewPlayer.Stop();
                    _overviewPlayer.targetTexture = null;
                }

                Release(ref _overviewTexture);
            }

            StopDetail();
            ClearGlows();
            if (_video != null)
            {
                _video.texture = null;
            }

            DestroyAll(_tiles);
            DestroyAll(_handleRects);
            _handlePhases.Clear();
            if (_storyCopy != null)
            {
                DestroyObject(_storyCopy.gameObject);
                _storyCopy = null;
            }

            gameObject.SetActive(false);
        }

        private void OnDisable()
        {
            if (_visual != null)
            {
                Hide();
            }
        }

        private void OnDestroy()
        {
            DestroyObject(_softRect);
            DestroyObject(_softBand);
            DestroyObject(_blurPlain);
            DestroyObject(_blurKeyed);
            DestroyObject(_dotTexture);
            UnloadOverview();
            if (_runtimeOverview != null)
            {
                DestroyObject(_runtimeOverview.gameObject);
                _runtimeOverview = null;
            }
        }

        private void Update()
        {
            if (_visual == null)
            {
                return;
            }

            float dt = Time.unscaledDeltaTime;
            _time += dt;
            // Opening: only once the first video frame is decoded (_targetAlpha) and the game had a moment to blur away. The step is
            // capped, so a slow frame (first use of a shader, the snapshot) slows the motion for a moment instead of making it jump.
            float step = Mathf.Min(dt, MaxTransitionStep);
            if (_closing)
            {
                _closeTime += step;
            }
            else if (_targetAlpha > 0f && _time >= _openDelay)
            {
                _reveal = Mathf.MoveTowards(_reveal, 1f, step / Mathf.Max(0.01f, _openSeconds));
            }

            SetAlpha(_group, EaseOutCubic(_reveal));
            if (_detailGroup != null && _detailGroup.gameObject.activeSelf)
            {
                Fade(_detailGroup, _detailTarget, dt);
                if (!_detailWanted && _detailGroup.alpha <= 0f) // not while the clip is still preparing
                {
                    StopDetail();
                }
            }

            Layout();

            // Train sway: a slow, slightly irregular side-to-side drift plus a fine rail rumble (Perlin noise, so it never repeats exactly).
            float slow = _time / Mathf.Max(0.5f, _swayPeriod);
            var sway = new Vector2(
                (Mathf.PerlinNoise(slow, 0.31f) - 0.5f) * 2f * _swayX + (Mathf.PerlinNoise(_time * 7f, 3.7f) - 0.5f) * 2f * _rumble,
                (Mathf.PerlinNoise(0.73f, slow * 1.3f) - 0.5f) * 2f * _swayY + (Mathf.PerlinNoise(5.1f, _time * 9f) - 0.5f) * 2f * _rumble);
            Vector2 target = (_pointer - new Vector2(0.5f, 0.5f)) * 2f * -_parallax;
            _parallaxNow = Vector2.Lerp(_parallaxNow, target, 1f - Mathf.Exp(-dt * 4f));
            _swayNow = sway;
            _motion = sway + _parallaxNow;
            if (_content != null)
            {
                _content.anchoredPosition = (_panelMode ? PictureOffset() : _canvasOffset) + _motion;
            }

            if (_detail != null)
            {
                _detail.rectTransform.anchoredPosition = sway * 0.5f;
            }

            if (_panelMode && _card != null && _card.gameObject.activeInHierarchy)
            {
                UpdateDetailCard();
            }

            ScrollOutside(dt);
            AnimateGlows(dt);
            if (_panelMode)
            {
                AnimatePanel(dt);
                SyncStoryCopy();
            }
        }

        /// <summary>Sizes the overview picture to cover the screen (plus overscan) and the detail picture to fit its height.</summary>
        private void Layout()
        {
            var parent = transform as RectTransform;
            if (parent == null || _content == null || _visual == null)
            {
                return;
            }

            // Cover the whole canvas (the screen), even if this layer's parents are offset or inset.
            Vector2 size = parent.rect.size;
            _canvasOffset = Vector2.zero;
            Canvas canvas = GetComponentInParent<Canvas>();
            if (canvas != null && canvas.rootCanvas.transform is RectTransform screen)
            {
                Vector3 center = screen.TransformPoint(screen.rect.center);
                _canvasOffset = (Vector2)parent.InverseTransformPoint(center) - parent.rect.center;
                Vector3 a = parent.InverseTransformVector(screen.TransformVector(new Vector3(screen.rect.width, screen.rect.height, 0f)));
                size = new Vector2(Mathf.Abs(a.x), Mathf.Abs(a.y));
            }

            _content.anchorMin = _content.anchorMax = new Vector2(0.5f, 0.5f);
            _content.pivot = new Vector2(0.5f, 0.5f);
            if (_panelMode)
            {
                LayoutPanel(size);
            }
            else
            {
                float aspect = _visual.Aspect;
                float width = Mathf.Max(size.x, size.y * aspect);
                _content.sizeDelta = new Vector2(width, width / aspect) * _overscan;
            }
            if (_detailGroup != null && _detailGroup.transform is RectTransform detailRoot)
            {
                detailRoot.anchorMin = detailRoot.anchorMax = detailRoot.pivot = new Vector2(0.5f, 0.5f);
                detailRoot.sizeDelta = size;
                detailRoot.anchoredPosition = _canvasOffset;
            }

            if (_detail != null)
            {
                float h = size.y * _overscan;
                float w = h * _detailAspect;
                if (w > size.x * _overscan)
                {
                    w = size.x * _overscan;
                    h = w / _detailAspect;
                }

                _detail.rectTransform.sizeDelta = new Vector2(w, h);
            }

            if (_outside != null)
            {
                Rect r = _visual.OutsideRect;
                _outside.anchorMin = r.min;
                _outside.anchorMax = r.max;
                _outside.offsetMin = _outside.offsetMax = Vector2.zero;
            }
        }

        private void BuildOutside()
        {
            if (_outside == null || _visual.Outside == null)
            {
                return;
            }

            // Enough tiles to cover the band twice over while it scrolls.
            Texture texture = _visual.Outside;
            float tileAspect = (float)texture.width / Mathf.Max(1, texture.height);
            float bandAspect = _visual.OutsideRect.height > 0f ? _visual.PictureAspect * _visual.OutsideRect.width / _visual.OutsideRect.height : 4f;
            int count = Mathf.CeilToInt(bandAspect / Mathf.Max(0.1f, tileAspect)) + 2;
            for (int i = 0; i < count; i++)
            {
                var go = new GameObject("OutsideTile " + i, typeof(RectTransform), typeof(RawImage));
                var tile = (RectTransform)go.transform;
                tile.SetParent(_outside, false);
                tile.anchorMin = new Vector2(0f, 0f);
                tile.anchorMax = new Vector2(0f, 1f);
                tile.pivot = new Vector2(0f, 0.5f);
                var image = go.GetComponent<RawImage>();
                image.texture = texture;
                _tileWeather = _scroller != null ? _scroller.WeatherMaterial : null;
                image.material = _tileWeather;
                image.raycastTarget = false;
                _tiles.Add(tile);
            }
        }

        private void ScrollOutside(float dt)
        {
            if (_tiles.Count == 0 || _outside == null)
            {
                return;
            }

            Material weather = _scroller != null ? _scroller.WeatherMaterial : null;
            if (!ReferenceEquals(weather, _tileWeather))
            {
                _tileWeather = weather;
                foreach (RectTransform tile in _tiles) tile.GetComponent<RawImage>().material = weather;
            }

            float height = _outside.rect.height;
            Texture texture = _visual.Outside;
            float tileWidth = height * texture.width / Mathf.Max(1, texture.height);
            if (tileWidth <= 1f)
            {
                return;
            }

            float speedFactor = _scroller != null ? _scroller.SpeedFactor : 1f;
            _scroll = Mathf.Repeat(_scroll + _visual.OutsideSpeed * height * speedFactor * dt, tileWidth);
            // The outside is far away: it follows the mouse (and, in the panel, the sway) less than the wall.
            Vector2 lag = (_panelMode ? _motion : _parallaxNow) * (_outsideParallax - 1f);
            float shift = -_scroll + lag.x;
            for (int i = 0; i < _tiles.Count; i++)
            {
                _tiles[i].sizeDelta = new Vector2(tileWidth, 0f);
                _tiles[i].anchoredPosition = new Vector2(shift + (i - 1) * tileWidth, lag.y);
            }
        }

        // ---------------------------------------------------------------- portrait panel

        /// <summary>Moves the picture (content) and the video between the full-screen and the panel hierarchy.</summary>
        private void SetPanelMode(bool panel)
        {
            _panelMode = panel;
            if (_content == null)
            {
                return;
            }

            if (panel)
            {
                EnsurePanel();
                _content.SetParent(_panelMask, false);
                if (_video != null)
                {
                    _video.rectTransform.SetParent(_front, false);
                    _video.rectTransform.SetAsLastSibling();
                }
            }
            else
            {
                _content.SetParent(transform, false);
                _content.SetAsFirstSibling();
                if (_video != null)
                {
                    _video.rectTransform.SetParent(_content, false);
                    _video.rectTransform.anchorMin = Vector2.zero;
                    _video.rectTransform.anchorMax = Vector2.one;
                    _video.rectTransform.offsetMin = _video.rectTransform.offsetMax = Vector2.zero;
                    _video.rectTransform.anchoredPosition = Vector2.zero;
                }

                if (_outside != null)
                {
                    _outside.SetAsFirstSibling();
                }
            }

            if (_panelMask != null)
            {
                _panelMask.gameObject.SetActive(panel);
            }

            if (_frameImage != null)
            {
                _frameImage.gameObject.SetActive(panel && _frame != null);
            }

            if (_storyRoot != null)
            {
                _storyRoot.gameObject.SetActive(false); // BuildStoryCopy turns it on
            }
        }

        /// <summary>Builds the panel objects once: mask → picture (content: outside, wall, front, light) + pole shadow, then the frame.</summary>
        private void EnsurePanel()
        {
            if (_panelMask != null)
            {
                return;
            }

            _softRect = MakeSoftTexture(64, 64, true);
            _softBand = MakeSoftTexture(64, 4, false);

            _panelMask = NewRect("Panel", transform);
            _panelMask.gameObject.AddComponent<RectMask2D>();
            _panelMask.SetAsFirstSibling();
            // Instagram-story backdrop: the panel's own picture, blurred, full screen behind it (covers Focus View's blurred game).
            _storyRoot = NewRect("StoryBackdrop", transform);
            _storyRoot.SetAsFirstSibling();

            // Picture children (the content is reparented under the mask by SetPanelMode).
            _backgroundImage = NewImage("Background", _content, null);
            Stretch(_backgroundImage.rectTransform);
            _front = NewRect("Front", _content);
            Stretch(_front);
            _railImage = NewImage("Rail", _front, null);
            Stretch(_railImage.rectTransform);
            _handlesRoot = NewRect("Handles", _front);
            Stretch(_handlesRoot);
            for (int i = 0; i < LightPatchCount; i++)
            {
                RawImage light = NewImage("LightPatch " + i, _content, _softRect);
                light.color = _lightColor;
                _lights[i] = light.rectTransform;
                _lights[i].anchorMin = _lights[i].anchorMax = new Vector2(0f, 0.5f);
                _lightX[i] = 0.25f + i * 0.6f;
            }

            if (_outside != null)
            {
                _outside.SetAsFirstSibling();
            }

            _backgroundImage.rectTransform.SetSiblingIndex(_outside != null ? 1 : 0);
            _front.SetSiblingIndex(_backgroundImage.rectTransform.GetSiblingIndex() + 1);

            RawImage pole = NewImage("PoleShadow", _panelMask, _softBand);
            pole.color = _poleShadowColor;
            _poleShadow = pole.rectTransform;
            _poleShadow.anchorMin = new Vector2(0f, 0f);
            _poleShadow.anchorMax = new Vector2(0f, 1f);
            _poleShadow.pivot = new Vector2(0.5f, 0.5f);
            _poleShadow.gameObject.SetActive(false);

            _frameImage = NewImage("ComicFrame", transform, _frame);
            _frameImage.rectTransform.SetSiblingIndex(_panelMask.GetSiblingIndex() + 1);
        }

        private void BuildPanelArt(InvestigateVisual visual)
        {
            _backgroundImage.texture = visual.Background;
            _railImage.texture = visual.Rail;
            _railImage.enabled = visual.Rail != null;
            if (_frameImage != null)
            {
                _frameImage.texture = _frame;
                _frameImage.gameObject.SetActive(_frame != null);
            }

            if (_video != null)
            {
                SetAnchors(_video.rectTransform, visual.CharacterRect);
            }

            DestroyAll(_handleRects);
            _handlePhases.Clear();
            if (visual.Handle != null)
            {
                foreach (InvestigateVisual.HandleVisual handle in visual.Handles)
                {
                    if (handle == null)
                    {
                        continue;
                    }

                    RawImage image = NewImage(handle.Held ? "Handle (held)" : "Handle", _handlesRoot, visual.Handle);
                    SetAnchors(image.rectTransform, handle.Rect);
                    image.rectTransform.pivot = new Vector2(0.5f, 1f);
                    _handleRects.Add(image.rectTransform);
                    // The held handle never swings (NaN marks it); the others each get their own rhythm.
                    _handlePhases.Add(handle.Held ? float.NaN : Random.Range(0f, 100f));
                }
            }

            _nextPole = Random.Range(_poleInterval.x, _poleInterval.y) * 0.5f;
            _poleTime = -1f;
            if (_poleShadow != null)
            {
                _poleShadow.gameObject.SetActive(false);
            }
        }

        /// <summary>Panel opening = <see cref="_panelHeight"/> of the screen high, aspect of the visible part of the picture; frame around it.</summary>
        private void LayoutPanel(Vector2 screen)
        {
            if (_panelMask == null)
            {
                return;
            }

            Rect view = _visual.ViewRect;
            float panelHeight = screen.y * Mathf.Clamp01(_panelHeight);
            float pictureHeight = panelHeight / view.height;
            float pictureWidth = pictureHeight * _visual.PictureAspect;
            float panelWidth = pictureWidth * view.width;

            // Opening / closing motion: the panel and its frame grow in (small overshoot) and rise; the blurred backdrop settles.
            float panelScale = PanelScale();
            var lift = new Vector2(0f, PanelLift());
            _panelMask.anchorMin = _panelMask.anchorMax = _panelMask.pivot = new Vector2(0.5f, 0.5f);
            _panelMask.sizeDelta = new Vector2(panelWidth, panelHeight);
            _panelMask.anchoredPosition = _canvasOffset + lift;
            _panelMask.localScale = new Vector3(panelScale, panelScale, 1f);
            _content.sizeDelta = new Vector2(pictureWidth, pictureHeight);
            _content.anchoredPosition = PictureOffset() + _motion;

            if (_storyRoot != null && _storyCopy != null)
            {
                // The whole picture, covering the screen (a little extra so the sway never shows an edge): farther away than the panel.
                Vector2 picture = _content.sizeDelta;
                float scale = Mathf.Max(screen.x / Mathf.Max(1f, picture.x), screen.y / Mathf.Max(1f, picture.y)) * 1.03f * BackdropZoom();
                _storyRoot.anchorMin = _storyRoot.anchorMax = _storyRoot.pivot = new Vector2(0.5f, 0.5f);
                _storyRoot.sizeDelta = Vector2.zero;
                _storyRoot.anchoredPosition = _canvasOffset;
                _storyRoot.localScale = new Vector3(scale, scale, 1f);
            }

            _frameScale = _framePanelHeight > 0f ? panelHeight / _framePanelHeight : 1f;
            if (_frameImage != null && _frame != null && _framePanelHeight > 0f)
            {
                float scale = panelHeight / _framePanelHeight;
                RectTransform frame = _frameImage.rectTransform;
                frame.anchorMin = frame.anchorMax = frame.pivot = new Vector2(0.5f, 0.5f);
                frame.sizeDelta = new Vector2(_frame.width, _frame.height) * scale;
                frame.anchoredPosition = _canvasOffset + lift;
                frame.localScale = new Vector3(panelScale, panelScale, 1f);
            }
        }

        // ---------------------------------------------------------------- opening / closing (Play Mode only; EditMode = fully in)

        private float CloseAmount => _closing ? Mathf.Clamp01(_closeTime / _closeSeconds) : 0f;

        private float PanelScale()
        {
            if (!Application.isPlaying)
            {
                return 1f;
            }

            float scale = Mathf.LerpUnclamped(_openScale, 1f, EaseOutBack(_reveal));
            return scale * Mathf.Lerp(1f, _closeScale, EaseInCubic(CloseAmount));
        }

        private float PanelLift() => Application.isPlaying ? -(1f - EaseOutCubic(_reveal)) * _openRise - EaseInCubic(CloseAmount) * _openRise * 0.5f : 0f;

        private float BackdropZoom() => Application.isPlaying ? Mathf.Lerp(_openBackdropZoom, 1f, EaseOutCubic(_reveal)) : 1f;

        private static float EaseOutCubic(float t)
        {
            t = 1f - Mathf.Clamp01(t);
            return 1f - t * t * t;
        }

        private static float EaseInCubic(float t)
        {
            t = Mathf.Clamp01(t);
            return t * t * t;
        }

        /// <summary>Ease out with a small overshoot (about 4% past the end), so the panel "lands".</summary>
        private static float EaseOutBack(float t)
        {
            const float c1 = 1.2f;
            const float c3 = c1 + 1f;
            t = Mathf.Clamp01(t) - 1f;
            return 1f + c3 * t * t * t + c1 * t * t;
        }

        /// <summary>The overview player in Play Mode: a runtime player on an always-active object beside the canvas (see Prewarm).</summary>
        private VideoPlayer RuntimeOverviewPlayer()
        {
            if (_runtimeOverview != null)
            {
                return _runtimeOverview;
            }

            Canvas canvas = GetComponentInParent<Canvas>(true);
            var go = new GameObject("InvestigateOverviewPlayer");
            if (canvas != null)
            {
                go.transform.SetParent(canvas.rootCanvas.transform, false);
            }

            _runtimeOverview = go.AddComponent<VideoPlayer>();
            _runtimeOverview.playOnAwake = false;
            _runtimeOverview.waitForFirstFrame = true;
            _runtimeOverview.skipOnDrop = _overviewPlayer == null || _overviewPlayer.skipOnDrop;
            return _runtimeOverview;
        }

        private void LoadOverview(VideoClip clip)
        {
            if (clip == null)
            {
                return;
            }

            VideoPlayer player = RuntimeOverviewPlayer();
            if (_loadedClip == clip && _overviewTexture != null)
            {
                return;
            }

            UnloadOverview();
            _overviewTexture = new RenderTexture((int)clip.width, (int)clip.height, 0) { name = "Investigate " + clip.name };
            player.isLooping = true;
            player.audioOutputMode = VideoAudioOutputMode.None;
            player.renderMode = VideoRenderMode.RenderTexture;
            player.targetTexture = _overviewTexture;
            player.clip = clip;
            _loadedClip = clip;
            _overviewFrameReady = false;
            player.prepareCompleted -= OnOverviewPrepared;
            player.prepareCompleted += OnOverviewPrepared;
            player.frameReady -= OnOverviewFrame;
            player.frameReady += OnOverviewFrame;
            player.sendFrameReadyEvents = true;
            player.Prepare();
        }

        private void UnloadOverview()
        {
            if (_runtimeOverview != null)
            {
                _runtimeOverview.prepareCompleted -= OnOverviewPrepared;
                _runtimeOverview.frameReady -= OnOverviewFrame;
                _runtimeOverview.sendFrameReadyEvents = false;
                _runtimeOverview.Stop();
                _runtimeOverview.targetTexture = null;
                _runtimeOverview.clip = null;
            }

            if (_video != null && _video.texture == _overviewTexture)
            {
                _video.texture = null;
            }

            Release(ref _overviewTexture);
            _loadedClip = null;
            _overviewFrameReady = false;
        }

        // Prepared: play so the decoder produces the first frame (also while only warming).
        private void OnOverviewPrepared(VideoPlayer source)
        {
            source.prepareCompleted -= OnOverviewPrepared;
            source.Play();
        }

        private void OnOverviewFrame(VideoPlayer source, long frame)
        {
            if (_overviewFrameReady)
            {
                return;
            }

            _overviewFrameReady = true;
            source.frameReady -= OnOverviewFrame;
            source.sendFrameReadyEvents = false;
            if (_visual == null)
            {
                source.Pause(); // warming: keep the first frame and wait for Show
            }
            else
            {
                _targetAlpha = 1f;
            }
        }

        /// <summary>Position of the picture in the panel that centres its visible part (before sway and parallax).</summary>
        /// <summary>
        /// Instagram-story backdrop: a copy of the whole picture (every layer, including the tiles, handles and the video) drawn behind the
        /// panel with the blur material, scaled to cover the screen. <see cref="SyncStoryCopy"/> mirrors every motion each frame.
        /// </summary>
        private void BuildStoryCopy()
        {
            if (_storyCopy != null)
            {
                DestroyObject(_storyCopy.gameObject);
                _storyCopy = null;
            }

            if (_storyRoot == null || _blurMaterial == null || _content == null)
            {
                return; // no material: Focus View's blurred snapshot of the game stays at the sides
            }

            if (_blurPlain == null)
            {
                _blurPlain = new Material(_blurMaterial) { name = "InvestigateBackdropBlur" };
                _blurKeyed = new Material(_blurMaterial) { name = "InvestigateBackdropBlurKeyed" };
                _blurKeyed.SetFloat("_Key", 1f);
            }

            _blurPlain.SetFloat("_BlurRadius", _backdropBlur);
            _blurKeyed.SetFloat("_BlurRadius", _backdropBlur);
            _storyCopy = (RectTransform)Instantiate(_content.gameObject, _storyRoot, false).transform;
            _storyCopy.name = "PictureCopy";
            string videoPath = _video != null ? PathUnder(_content, _video.transform) : null;
            foreach (RawImage image in _storyCopy.GetComponentsInChildren<RawImage>(true))
            {
                if (image.name.StartsWith(GlowPrefix, System.StringComparison.Ordinal))
                {
                    // Spot glows never show in the blurred backdrop.
                    image.transform.SetParent(null, false);
                    DestroyObject(image.gameObject);
                    continue;
                }

                image.raycastTarget = false;
                image.material = videoPath != null && PathUnder(_storyCopy, image.transform) == videoPath ? _blurKeyed : _blurPlain;
            }

            _storyRoot.gameObject.SetActive(true);
            SyncStoryCopy();
        }

        private void SyncStoryCopy()
        {
            if (_storyCopy == null || _content == null)
            {
                return;
            }

            Sync(_content, _storyCopy);
            // The whole picture is centred on the screen (not on the panel's view) and sways with the panel.
            _storyCopy.anchoredPosition = _motion;
        }

        /// <summary>Copies layout, rotation, visibility, texture and colour (tinted) from a panel object to its blurred copy, recursively.</summary>
        private void Sync(Transform from, Transform to)
        {
            if (to.gameObject.activeSelf != from.gameObject.activeSelf)
            {
                to.gameObject.SetActive(from.gameObject.activeSelf);
            }

            if (from is RectTransform a && to is RectTransform b)
            {
                b.anchorMin = a.anchorMin;
                b.anchorMax = a.anchorMax;
                b.pivot = a.pivot;
                b.sizeDelta = a.sizeDelta;
                b.anchoredPosition = a.anchoredPosition;
            }

            to.localRotation = from.localRotation;
            to.localScale = from.localScale;
            if (from.TryGetComponent(out RawImage source) && to.TryGetComponent(out RawImage copy))
            {
                copy.texture = source.texture;
                copy.uvRect = source.uvRect;
                copy.color = source.color * _blurBackdropTint;
            }

            int count = Mathf.Min(from.childCount, to.childCount);
            for (int i = 0; i < count; i++)
            {
                Sync(from.GetChild(i), to.GetChild(i));
            }
        }

        private static string PathUnder(Transform root, Transform target)
        {
            var path = new System.Text.StringBuilder();
            for (Transform t = target; t != null && t != root; t = t.parent)
            {
                path.Insert(0, "/" + t.GetSiblingIndex());
            }

            return path.ToString();
        }

        private Vector2 PictureOffset()
        {
            if (_visual == null || _content == null)
            {
                return Vector2.zero;
            }

            Rect view = _visual.ViewRect;
            Vector2 size = _content.sizeDelta;
            return -Vector2.Scale(view.center - new Vector2(0.5f, 0.5f), size);
        }

        private void AnimatePanel(float dt)
        {
            // Front layer (rail, handles, character) is nearer the camera: it moves a little more than the wall.
            if (_front != null)
            {
                _front.anchoredPosition = _motion * (_frontDepth - 1f);
            }

            // Free handles: a slow pendulum each, plus a lag against the sideways sway of the train.
            for (int i = 0; i < _handleRects.Count; i++)
            {
                float phase = _handlePhases[i];
                float angle = float.IsNaN(phase) ? 0f
                    : _handleSwing * (Mathf.PerlinNoise(phase, _time * 0.35f) - 0.5f) * 2f + _swayNow.x * _handleSwayCoupling;
                _handleRects[i].localEulerAngles = new Vector3(0f, 0f, angle);
            }

            float speed = _scroller != null ? _scroller.SpeedFactor : 1f;
            Vector2 picture = _content != null ? _content.sizeDelta : Vector2.zero;

            // Window light: soft warm patches drifting to the left with the train, flickering a little (trees, clouds).
            for (int i = 0; i < LightPatchCount; i++)
            {
                if (_lights[i] == null)
                {
                    continue;
                }

                // Alpha 0 = no light patches at all (user 2026-12-11: the drifting glow is removed).
                bool lit = _lightColor.a > 0f && (_scroller == null || _scroller.WeatherDay != 2);
                if (_lights[i].gameObject.activeSelf != lit)
                {
                    _lights[i].gameObject.SetActive(lit);
                }

                if (!lit)
                {
                    continue;
                }

                _lightX[i] -= _lightSpeed * speed * dt;
                if (_lightX[i] < -0.35f)
                {
                    _lightX[i] += 1.7f;
                }

                _lights[i].sizeDelta = new Vector2(picture.x * 0.42f, picture.y * 0.3f);
                _lights[i].anchoredPosition = new Vector2(_lightX[i] * picture.x, picture.y * (i == 0 ? -0.05f : 0.12f));
                _lights[i].localEulerAngles = new Vector3(0f, 0f, -8f);
                var image = _lights[i].GetComponent<RawImage>();
                float flicker = 0.55f + 0.45f * Mathf.PerlinNoise(i * 13.1f, _time * 0.6f);
                image.color = new Color(_lightColor.r, _lightColor.g, _lightColor.b, _lightColor.a * flicker);
            }

            // A pole passing the window: a soft dark band sweeps across the panel, right to left, now and then while the train moves.
            if (_poleShadow == null || _panelMask == null)
            {
                return;
            }

            float width = _panelMask.sizeDelta.x;
            if (_poleTime < 0f)
            {
                _nextPole -= dt * Mathf.Clamp01(speed);
                if (_nextPole <= 0f && speed > 0.2f)
                {
                    _poleTime = 0f;
                    _poleShadow.gameObject.SetActive(true);
                }
            }

            if (_poleTime >= 0f)
            {
                _poleTime += dt * Mathf.Max(0.2f, speed);
                float t = _poleTime / Mathf.Max(0.05f, _poleSweepSeconds);
                float bandWidth = width * 0.3f;
                _poleShadow.sizeDelta = new Vector2(bandWidth, 0f);
                _poleShadow.anchoredPosition = new Vector2(Mathf.Lerp(width + bandWidth, -bandWidth, t), 0f);
                if (t >= 1f)
                {
                    _poleTime = -1f;
                    _poleShadow.gameObject.SetActive(false);
                    _nextPole = Random.Range(_poleInterval.x, Mathf.Max(_poleInterval.x, _poleInterval.y));
                }
            }
        }

        // ---------------------------------------------------------------- detail card (panel mode)

        /// <summary>
        /// Builds the close-up card once under the detail group, back to front: the cone's faint fill, its two lines (strips of the comic
        /// frame's own border), the picture, the frame (the panel's comic frame cut into 8 pieces, never stretched), the dot on the spot.
        /// </summary>
        private bool EnsureDetailCard()
        {
            if (_frame == null || _detailGroup == null)
            {
                return false; // no frame art: the old full-screen detail
            }

            if (_card != null)
            {
                return true;
            }

            _card = NewRect("DetailCard", _detailGroup.transform);
            _card.anchorMin = _card.anchorMax = _card.pivot = new Vector2(0.5f, 0.5f);
            _card.sizeDelta = Vector2.zero;
            _card.anchoredPosition = Vector2.zero;

            RectTransform fillRect = NewRect("ConeFill", _card);
            fillRect.anchorMin = fillRect.anchorMax = fillRect.pivot = new Vector2(0.5f, 0.5f);
            fillRect.sizeDelta = Vector2.zero;
            _coneFill = fillRect.gameObject.AddComponent<ConeFill>();
            _coneFill.color = _coneFillColor;
            _coneFill.raycastTarget = false;

            for (int i = 0; i < _coneLines.Length; i++)
            {
                _coneLines[i] = NewImage("ConeLine " + i, _card, _frame);
                RectTransform line = _coneLines[i].rectTransform;
                line.anchorMin = line.anchorMax = new Vector2(0.5f, 0.5f);
                line.pivot = new Vector2(0f, 0.5f);
            }

            _cardPicture = NewImage("Picture", _card, null);
            Center(_cardPicture.rectTransform);
            for (int i = 0; i < _cardFrame.Length; i++)
            {
                _cardFrame[i] = NewImage("Frame " + i, _card, _frame);
                Center(_cardFrame[i].rectTransform);
            }

            // The frame texture has a stray cream pixel on its top-left vertex, right where the upper line meets it: ink it.
            _cardCornerFix = NewImage("FrameCornerFix", _card, null);
            _cardCornerFix.color = FrameNavy;
            Center(_cardCornerFix.rectTransform);

            _dotTexture = MakeDotTexture(64, _coneDotRadius / (_coneDotRadius + DotInk));
            _coneDot = NewImage("ConeDot", _card, _dotTexture);
            Center(_coneDot.rectTransform);
            _card.gameObject.SetActive(false);
            return true;
        }

        /// <summary>
        /// Places the card the first time (right column, centred level with the spot, kept clear of the result line and the screen edges),
        /// then every frame redraws the cone from the spot (which sways with the picture) to the card's two left corners.
        /// </summary>
        private void UpdateDetailCard()
        {
            if (_card == null || _visual == null || _video == null || _panelMask == null || _detailSpot == null ||
                !(_detailGroup.transform is RectTransform root))
            {
                return;
            }

            float s = _frameScale;
            Vector2 half = root.rect.size * 0.5f;
            Vector2 spot = SpotInCard(_detailSpot);
            if (!_cardPlaced)
            {
                var corners = new Vector3[4];
                _panelMask.GetWorldCorners(corners);
                float panelRight = _card.InverseTransformPoint(corners[2]).x + (FrameInset - FrameBorderOut) * s;
                float columnLeft = panelRight;
                float columnRight = half.x;
                _cardSize = Mathf.Min(_detailCardSize * s, columnRight - columnLeft - 2f * _detailEdgeMargin);
                _cardSize = Mathf.Max(_cardSize, 2f * (FrameCorner - FrameInset) * s + 4f);
                float top = half.y - _detailTopMargin - _cardSize * 0.5f;
                float bottom = -half.y + _detailEdgeMargin + _cardSize * 0.5f;
                float y = bottom <= top ? Mathf.Clamp(spot.y, bottom, top) : (top + bottom) * 0.5f;
                _cardCenter = new Vector2((columnLeft + columnRight) * 0.5f, y);
                LayoutCardFrame(s);
                _cardPlaced = true;
            }

            float visHalf = _cardSize * 0.5f;
            var topLeft = new Vector2(_cardCenter.x - visHalf, _cardCenter.y + visHalf);
            var bottomLeft = new Vector2(_cardCenter.x - visHalf, _cardCenter.y - visHalf);
            _coneFill.SetPoints(spot, topLeft, bottomLeft);

            float lineWidth = _coneLineWidth * s;
            float dotOut = (_coneDotRadius + DotInk) * s;
            PlaceConeLine(_coneLines[0], spot, topLeft, lineWidth, dotOut, s);
            PlaceConeLine(_coneLines[1], spot, bottomLeft, lineWidth, dotOut, s);
            _coneDot.rectTransform.anchoredPosition = spot;
            _coneDot.rectTransform.sizeDelta = Vector2.one * dotOut * 2f;
        }

        /// <summary>
        /// One cone line: shifted into the cone by half its width so its OUTER ink edge runs from the dot's rim straight to the frame's
        /// vertex (and carries on as the frame's outer edge); its end slips under the frame. The two lines leave the dot on opposite sides.
        /// </summary>
        private void PlaceConeLine(RawImage line, Vector2 spot, Vector2 vertex, float width, float dotOut, float s)
        {
            Vector2 u = (vertex - spot).normalized;
            var n = new Vector2(-u.y, u.x);
            if ((_cardCenter.y - vertex.y) * n.y < 0f)
            {
                n = -n; // into the cone
            }

            Vector2 start = spot - n * (dotOut - width * 0.5f);
            Vector2 end = vertex + n * (width * 0.5f - s);
            Vector2 d = end - start;
            float length = d.magnitude;
            RectTransform rect = line.rectTransform;
            rect.anchoredPosition = start;
            rect.sizeDelta = new Vector2(length, width);
            rect.localEulerAngles = new Vector3(0f, 0f, Mathf.Atan2(d.y, d.x) * Mathf.Rad2Deg);

            // A piece of the frame's top border band, from the middle of the edge, as long as the line (in texture pixels).
            float fw = _frame.width;
            float fh = _frame.height;
            float pixels = Mathf.Min(length / Mathf.Max(0.01f, s), fw - 2f * FrameCorner);
            line.uvRect = new Rect((fw - pixels) * 0.5f / fw, 1f - FrameBandBottom / fh, pixels / fw, (FrameBandBottom - FrameBandTop) / fh);
        }

        /// <summary>The picture and the 8 frame pieces: corners kept, edges cut from the middle of the frame's sides at the needed length.</summary>
        private void LayoutCardFrame(float s)
        {
            float ring = (FrameInset - FrameBorderOut) * s;
            float open = _cardSize - 2f * ring;
            _cardPicture.rectTransform.anchoredPosition = _cardCenter;
            _cardPicture.rectTransform.sizeDelta = new Vector2(open, open);

            float fw = _frame.width;
            float fh = _frame.height;
            float full = open / s + 2f * FrameInset; // frame size in texture pixels
            float c = FrameCorner;
            float mid = Mathf.Max(0f, full - 2f * c);
            Vector2 topLeft = _cardCenter + new Vector2(-full, full) * 0.5f * s;
            SetFramePiece(0, 0f, 0f, c, c, 0f, 0f, topLeft, s, fw, fh);
            SetFramePiece(1, fw - c, 0f, c, c, full - c, 0f, topLeft, s, fw, fh);
            SetFramePiece(2, 0f, fh - c, c, c, 0f, full - c, topLeft, s, fw, fh);
            SetFramePiece(3, fw - c, fh - c, c, c, full - c, full - c, topLeft, s, fw, fh);
            SetFramePiece(4, (fw - mid) * 0.5f, 0f, mid, c, c, 0f, topLeft, s, fw, fh);
            SetFramePiece(5, (fw - mid) * 0.5f, fh - c, mid, c, c, full - c, topLeft, s, fw, fh);
            SetFramePiece(6, 0f, (fh - mid) * 0.5f, c, mid, 0f, c, topLeft, s, fw, fh);
            SetFramePiece(7, fw - c, (fh - mid) * 0.5f, c, mid, full - c, c, topLeft, s, fw, fh);

            // Ink over the stray pixel: texture pixels 40..42 of the top-left corner (inside the visible border only).
            RectTransform fix = _cardCornerFix.rectTransform;
            fix.sizeDelta = Vector2.one * 2f * s;
            fix.anchoredPosition = topLeft + new Vector2(FrameBorderOut + 1f, -(FrameBorderOut + 1f)) * s;
        }

        /// <summary>One frame piece: source and destination in texture pixels from the top-left corner.</summary>
        private void SetFramePiece(int index, float srcX, float srcY, float w, float h, float dstX, float dstY, Vector2 topLeft, float s,
            float fw, float fh)
        {
            RawImage piece = _cardFrame[index];
            piece.uvRect = new Rect(srcX / fw, 1f - (srcY + h) / fh, w / fw, h / fh);
            RectTransform rect = piece.rectTransform;
            rect.sizeDelta = new Vector2(w, h) * s;
            rect.anchoredPosition = topLeft + new Vector2(dstX + w * 0.5f, -(dstY + h * 0.5f)) * s;
        }

        /// <summary>Centre of the spot (its hover rectangle) in the card's space; it moves with the picture's sway.</summary>
        private Vector2 SpotInCard(string spotId)
        {
            Rect r = _video.rectTransform.rect;
            Vector2 c = _visual.TryGetSpotRect(spotId, out Rect spot) ? spot.center : new Vector2(0.5f, 0.5f);
            var local = new Vector3(Mathf.Lerp(r.xMin, r.xMax, c.x), Mathf.Lerp(r.yMin, r.yMax, c.y), 0f);
            return _card.InverseTransformPoint(_video.rectTransform.TransformPoint(local));
        }

        private static void Center(RectTransform rect)
        {
            rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(0.5f, 0.5f);
        }

        /// <summary>The cone's start: a cream dot with a navy ink ring (core = <paramref name="core"/> of the radius), soft edges.</summary>
        private static Texture2D MakeDotTexture(int size, float core)
        {
            var texture = new Texture2D(size, size, TextureFormat.RGBA32, false)
            {
                name = "InvestigateConeDot",
                wrapMode = TextureWrapMode.Clamp,
                filterMode = FilterMode.Bilinear,
            };
            Color32 cream = new Color32(0xFF, 0xF1, 0xE6, 0xFF);
            Color32 navy = FrameNavy;
            var pixels = new Color32[size * size];
            float radius = size * 0.5f;
            float aa = 1.2f;
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float d = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), new Vector2(radius, radius));
                    float alpha = Mathf.Clamp01((radius - d) / aa);
                    float inner = Mathf.Clamp01((radius * core - d) / aa);
                    Color32 color = Color32.Lerp(navy, cream, inner);
                    color.a = (byte)Mathf.RoundToInt(alpha * 255f);
                    pixels[y * size + x] = color;
                }
            }

            texture.SetPixels32(pixels);
            texture.Apply(false, true);
            return texture;
        }

        /// <summary>The faint triangle between the cone lines (spot → the card's two left corners).</summary>
        private sealed class ConeFill : MaskableGraphic
        {
            private Vector2 _a;
            private Vector2 _b;
            private Vector2 _c;

            public void SetPoints(Vector2 a, Vector2 b, Vector2 c)
            {
                if (a == _a && b == _b && c == _c)
                {
                    return;
                }

                _a = a;
                _b = b;
                _c = c;
                SetVerticesDirty();
            }

            protected override void OnPopulateMesh(VertexHelper vh)
            {
                vh.Clear();
                vh.AddVert(_a, color, Vector4.zero);
                vh.AddVert(_b, color, Vector4.zero);
                vh.AddVert(_c, color, Vector4.zero);
                vh.AddTriangle(0, 1, 2);
            }
        }

        // ---------------------------------------------------------------- spot glow

        /// <summary>
        /// One image per spot that has a glow cell: a child of the video (so it moves with it), showing the cell of the atlas packed under the
        /// picture in the same video texture, so the glow always matches the frame on screen. Hidden until <see cref="SetSpotGlow"/>.
        /// </summary>
        private void BuildGlows(InvestigateVisual visual)
        {
            ClearGlows();
            if (_spotGlowMaterial == null || _video == null || visual == null)
            {
                return;
            }

            foreach (string spotId in visual.SpotIds)
            {
                if (!visual.TryGetSpotGlow(spotId, out Rect rect, out Rect uv))
                {
                    continue;
                }

                // Hold fill (below): its own material (mode 1, alpha blend), carrying this spot's progress only.
                RawImage fill = NewImage(GlowPrefix + spotId + " Fill", _video.transform, _video.texture);
                SetAnchors(fill.rectTransform, rect);
                fill.uvRect = uv;
                var material = new Material(_spotGlowMaterial) { name = _spotGlowMaterial.name + " Fill " + spotId };
                material.SetFloat(ModeId, 1f);
                material.SetFloat(SrcBlendId, (float)UnityEngine.Rendering.BlendMode.One);
                material.SetFloat(DstBlendId, (float)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
                float margin = visual.Overview != null && visual.Overview.width > 0 ? visual.GlowCellMargin / visual.Overview.width : 0f;
                material.SetVector(FillRangeId, new Vector4(uv.xMin + margin, uv.xMax - margin, 0f, 0f));
                material.SetFloat(FillId, 0f);
                fill.material = material;
                fill.enabled = false;

                // Glow (above): the shared material (mode 0, screen blend).
                RawImage image = NewImage(GlowPrefix + spotId, _video.transform, _video.texture);
                SetAnchors(image.rectTransform, rect);
                image.uvRect = uv;
                image.material = _spotGlowMaterial;
                image.color = new Color(1f, 1f, 1f, 0f);
                image.enabled = false;
                _glows.Add(spotId, new SpotGlow(image, fill, material));
            }
        }

        private void AnimateGlows(float dt)
        {
            float step = dt / Mathf.Max(0.01f, _glowFadeSeconds);
            float breath = 1f - _glowBreath * 0.5f * (1f - Mathf.Cos(_time * Mathf.PI * 2f / Mathf.Max(0.1f, _glowBreathPeriod)));
            foreach (SpotGlow glow in _glows.Values)
            {
                if (glow.Image == null)
                {
                    continue;
                }

                glow.Now = Mathf.MoveTowards(glow.Now, glow.Target, step);
                glow.Image.texture = _video.texture;
                glow.Image.enabled = glow.Now > 0.001f && glow.Image.texture != null;
                if (glow.FillImage != null)
                {
                    glow.FillImage.texture = _video.texture;
                    glow.FillImage.enabled = glow.Fill > 0f && glow.FillImage.texture != null;
                }
                glow.Image.color = new Color(1f, 1f, 1f, glow.Now * breath);
            }
        }

        private void ClearGlows()
        {
            foreach (SpotGlow glow in _glows.Values)
            {
                if (glow.Image != null)
                {
                    glow.Image.transform.SetParent(null, false); // gone at once, so a story copy made this frame does not clone it
                    DestroyObject(glow.Image.gameObject);
                }

                if (glow.FillImage != null)
                {
                    glow.FillImage.transform.SetParent(null, false);
                    DestroyObject(glow.FillImage.gameObject);
                }

                DestroyObject(glow.Material);
            }

            _glows.Clear();
        }

        private sealed class SpotGlow
        {
            public SpotGlow(RawImage image, RawImage fillImage, Material material)
            {
                Image = image;
                FillImage = fillImage;
                Material = material;
            }

            public RawImage Image { get; }

            public RawImage FillImage { get; }

            /// <summary>The fill image's own material (hold progress of this spot).</summary>
            public Material Material { get; }

            public float Fill { get; set; }

            public float Now { get; set; }

            public float Target { get; set; }
        }

        private static RectTransform NewRect(string name, Transform parent)
        {
            var go = new GameObject(name, typeof(RectTransform));
            var rect = (RectTransform)go.transform;
            rect.SetParent(parent, false);
            return rect;
        }

        private static RawImage NewImage(string name, Transform parent, Texture texture)
        {
            RectTransform rect = NewRect(name, parent);
            var image = rect.gameObject.AddComponent<RawImage>();
            image.texture = texture;
            image.raycastTarget = false;
            return image;
        }

        private static void Stretch(RectTransform rect)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = rect.offsetMax = Vector2.zero;
        }

        private static void SetAnchors(RectTransform rect, Rect normalized)
        {
            rect.anchorMin = normalized.min;
            rect.anchorMax = normalized.max;
            rect.offsetMin = rect.offsetMax = Vector2.zero;
            rect.anchoredPosition = Vector2.zero;
        }

        /// <summary>White texture with soft edges: an elliptic blob (light patch) or a band soft on the left and right (pole shadow).</summary>
        private static Texture2D MakeSoftTexture(int width, int height, bool blob)
        {
            var texture = new Texture2D(width, height, TextureFormat.RGBA32, false)
            {
                name = blob ? "InvestigateLightPatch" : "InvestigatePoleShadow",
                wrapMode = TextureWrapMode.Clamp,
                filterMode = FilterMode.Bilinear,
            };
            var pixels = new Color32[width * height];
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    float u = (x + 0.5f) / width * 2f - 1f;
                    float v = (y + 0.5f) / height * 2f - 1f;
                    float d = blob ? Mathf.Sqrt(u * u + v * v) : Mathf.Abs(u);
                    float a = Mathf.SmoothStep(1f, 0f, Mathf.InverseLerp(0.35f, 1f, d));
                    pixels[y * width + x] = new Color32(255, 255, 255, (byte)Mathf.RoundToInt(a * 255f));
                }
            }

            texture.SetPixels32(pixels);
            texture.Apply(false, true);
            return texture;
        }

        private static void DestroyAll(List<RectTransform> rects)
        {
            foreach (RectTransform rect in rects)
            {
                if (rect != null)
                {
                    DestroyObject(rect.gameObject);
                }
            }

            rects.Clear();
        }

        private static void DestroyObject(Object target)
        {
            if (target == null)
            {
                return;
            }

            if (Application.isPlaying)
            {
                Destroy(target);
            }
            else
            {
                DestroyImmediate(target); // EditMode tests
            }
        }

        private static RenderTexture Play(VideoPlayer player, VideoClip clip, RawImage target, System.Action onReady)
        {
            if (player == null || clip == null || target == null)
            {
                return null;
            }

            // Mipmapped + trilinear: the detail card shows a ~1254 px clip at ~396 px; without mips the fine hatching aliases and
            // "bleeds"/crawls while the picture moves (user 2026-12-12). At 1:1 or larger the GPU still samples mip 0.
            var texture = new RenderTexture((int)clip.width, (int)clip.height, 0)
            {
                name = "Investigate " + clip.name,
                useMipMap = true,
                autoGenerateMips = true,
                filterMode = FilterMode.Trilinear,
            };
            player.playOnAwake = false;
            player.isLooping = true;
            player.audioOutputMode = VideoAudioOutputMode.None;
            player.renderMode = VideoRenderMode.RenderTexture;
            player.targetTexture = texture;
            player.clip = clip;
            target.texture = texture;
            player.prepareCompleted -= OnPrepared;
            player.prepareCompleted += OnPrepared;
            player.Prepare();
            return texture;

            void OnPrepared(VideoPlayer source)
            {
                source.prepareCompleted -= OnPrepared;
                source.Play();
                onReady?.Invoke();
            }
        }

        private void StopDetail()
        {
            _detailWanted = false;
            _detailTarget = 0f;
            if (_detailPlayer != null)
            {
                _detailPlayer.Stop();
                _detailPlayer.targetTexture = null;
            }

            Release(ref _detailTexture);
            if (_detail != null)
            {
                _detail.texture = null;
            }

            if (_cardPicture != null)
            {
                _cardPicture.texture = null;
            }

            _detailSpot = null;

            if (_detailGroup != null)
            {
                SetAlpha(_detailGroup, 0f);
                _detailGroup.gameObject.SetActive(false);
            }
        }

        private void Fade(CanvasGroup group, float target, float dt)
        {
            if (group != null)
            {
                group.alpha = Mathf.MoveTowards(group.alpha, target, dt / Mathf.Max(0.01f, _fadeSeconds));
            }
        }

        private static void SetAlpha(CanvasGroup group, float alpha)
        {
            if (group != null)
            {
                group.alpha = alpha;
            }
        }

        private static void Release(ref RenderTexture texture)
        {
            if (texture == null)
            {
                return;
            }

            texture.Release();
            if (Application.isPlaying)
            {
                Destroy(texture);
            }
            else
            {
                DestroyImmediate(texture);
            }

            texture = null;
        }
    }
}
