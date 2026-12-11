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

        public bool IsShowing => _visual != null;

        public InvestigateVisual Visual => _visual;

        /// <summary>True from ShowDetail until HideDetail, including while the detail clip is still preparing.</summary>
        public bool IsDetailShowing => _detailWanted;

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

            _overviewTexture = Play(_overviewPlayer, visual.Overview, _video, () => _targetAlpha = 1f);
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
        /// Hold progress shown inside the item (DL-568): the item fills with <paramref name="color"/> from its left edge to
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

        /// <summary>Fades in the spot's detail loop full screen; false when the spot has no detail video.</summary>
        public bool ShowDetail(string spotId)
        {
            VideoClip clip = _visual != null ? _visual.GetDetail(spotId) : null;
            if (clip == null || _detailPlayer == null || _detail == null)
            {
                return false;
            }

            StopDetail();
            _detailAspect = clip.height > 0 ? (float)clip.width / clip.height : 1f;
            _detailGroup.gameObject.SetActive(true);
            SetAlpha(_detailGroup, 0f);
            _detailWanted = true;
            _detailTexture = Play(_detailPlayer, clip, _detail, () => _detailTarget = _detailWanted ? 1f : 0f);
            Layout();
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
            if (_overviewPlayer != null)
            {
                _overviewPlayer.Stop();
                _overviewPlayer.targetTexture = null;
            }

            StopDetail();
            ClearGlows();
            Release(ref _overviewTexture);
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
        }

        private void Update()
        {
            if (_visual == null)
            {
                return;
            }

            float dt = Time.unscaledDeltaTime;
            _time += dt;
            Fade(_group, _targetAlpha, dt);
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

            _panelMask.anchorMin = _panelMask.anchorMax = _panelMask.pivot = new Vector2(0.5f, 0.5f);
            _panelMask.sizeDelta = new Vector2(panelWidth, panelHeight);
            _panelMask.anchoredPosition = _canvasOffset;
            _content.sizeDelta = new Vector2(pictureWidth, pictureHeight);
            _content.anchoredPosition = PictureOffset() + _motion;

            if (_storyRoot != null && _storyCopy != null)
            {
                // The whole picture, covering the screen (a little extra so the sway never shows an edge): farther away than the panel.
                Vector2 picture = _content.sizeDelta;
                float scale = Mathf.Max(screen.x / Mathf.Max(1f, picture.x), screen.y / Mathf.Max(1f, picture.y)) * 1.03f;
                _storyRoot.anchorMin = _storyRoot.anchorMax = _storyRoot.pivot = new Vector2(0.5f, 0.5f);
                _storyRoot.sizeDelta = Vector2.zero;
                _storyRoot.anchoredPosition = _canvasOffset;
                _storyRoot.localScale = new Vector3(scale, scale, 1f);
            }

            if (_frameImage != null && _frame != null && _framePanelHeight > 0f)
            {
                float scale = panelHeight / _framePanelHeight;
                RectTransform frame = _frameImage.rectTransform;
                frame.anchorMin = frame.anchorMax = frame.pivot = new Vector2(0.5f, 0.5f);
                frame.sizeDelta = new Vector2(_frame.width, _frame.height) * scale;
                frame.anchoredPosition = _canvasOffset;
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
                bool lit = _lightColor.a > 0f;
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

            var texture = new RenderTexture((int)clip.width, (int)clip.height, 0) { name = "Investigate " + clip.name };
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
