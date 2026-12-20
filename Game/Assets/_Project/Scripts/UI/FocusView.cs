using System;
using System.Collections;
using System.Collections.Generic;
using CongQuaExpress.Core;
using CongQuaExpress.Interaction;
using CongQuaExpress.NPC;
using CongQuaExpress.Systems;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace CongQuaExpress.UI
{
    /// <summary>
    /// Focus View, the Investigate screen (P1-31; rules DL-477; presentation DL-486): a centred inspection window over the gameplay scene,
    /// which stays visible behind it, blurred and darkened (a blurred snapshot taken when the window opens). Inside the window: the
    /// investigated NPC alone and enlarged (rendered by the <see cref="InvestigateStage"/> into a picture), the spots on it, the attempt
    /// counter, the result line, the thought and the instructions. Generic and data-driven: one highlight per spot of the active set, placed
    /// from the spot's NPC-local region (<see cref="SpotDefinition.Region"/>, the only spot field the view reads, so it never learns which
    /// spot is the clue) through the stage camera into the picture. The session (P1-30) still owns the FocusView mode, the input lock and its
    /// camera override.
    /// <list type="bullet">
    /// <item>Shows spot state: Available, held (fill = hold progress), Investigated, or blocked (<see cref="IInvestigateSession.CanInvestigate"/>
    /// false: the attempt rule). Unseen spots are hidden.</item>
    /// <item>Hold with the left mouse button on a spot; release or leaving the spot cancels (INT-09). The session allows one hold at a time.</item>
    /// <item>On completion: the info line (<see cref="SpotResult.InfoText"/>) appears on the screen, then the thought opens in the existing
    /// Thought UI (<see cref="ThoughtView"/>, P1-23). While a thought is open, holds are ignored.</item>
    /// <item>ESC (UI/Cancel): closes an open thought first; otherwise leaves Investigate (<see cref="IInvestigateSession.Exit"/>, which restores
    /// mode, camera, seat and pose).</item>
    /// <item>Left click outside (user 2026-12-11): a press and release outside the window (graphic B video: anywhere off a spot)
    /// also leaves Investigate. It leaves on the release, so the same click never reaches the world behind.</item>
    /// <item>First-use tutorial banner on the first session of the run (GDD §8.1 text, DL-477).</item>
    /// </list>
    /// The owner calls <see cref="Bind"/> once; the session is ticked by its owner, not by the view.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class FocusView : MonoBehaviour
    {
        [SerializeField] private GameObject _root;
        [SerializeField] private RectTransform _spotContainer;
        [SerializeField] private RectTransform _spotTemplate;
        [SerializeField] private GameObject _tutorialBanner;
        [SerializeField] private TMP_Text _tutorialText;
        [SerializeField] private GameObject _infoPanel;
        [SerializeField] private TMP_Text _infoText;
        [SerializeField] private TMP_Text _attemptsText;
        [SerializeField] private TMP_Text _hintText;
        [SerializeField] private InvestigateStage _stage;
        [SerializeField] private ThoughtView _thoughtView;
        [SerializeField] private RawImage _npcView;
        [SerializeField] private RawImage _backdrop;
        [SerializeField] private CanvasGroup _screenGroup;
        [SerializeField] private InputActionReference _point;
        [SerializeField] private InputActionReference _click;
        [SerializeField] private InputActionReference _cancel;
        [Header("Graphic B video (optional, per NPC)")]
        [Tooltip("Full-screen video presentation; used instead of the window + stage for NPCs listed in Visuals.")]
        [SerializeField] private InvestigateVideoView _videoView;
        [Tooltip("The centred greybox window (hidden while a video is shown).")]
        [SerializeField] private GameObject _window;
        [SerializeField] private InvestigateVisual[] _visuals;
        [SerializeField] private Color _availableColor = new Color(0.35f, 0.9f, 1f, 0.08f);
        [SerializeField] private Color _blockedColor = new Color(0.55f, 0.55f, 0.55f, 0.05f);
        [SerializeField] private Color _investigatedColor = new Color(0.4f, 0.85f, 0.5f, 0.08f);
        [SerializeField] private Color _heldColor = new Color(1f, 0.9f, 0.3f, 0.15f);
        [SerializeField] private Color _hoverColor = new Color(0.6f, 0.95f, 1f, 0.22f);
        [Header("Spot glow over the video (user 2026-12-11: only while the pointer is on the spot)")]
        [Tooltip("Glow strength while the pointer is on a spot that can be investigated.")]
        [SerializeField, Range(0f, 1f)] private float _glowHover = 0.75f;
        [Tooltip("Glow strength while the spot is held.")]
        [SerializeField, Range(0f, 1f)] private float _glowHeld = 1f;
        [Tooltip("Glow strength while the pointer is on a spot that cannot be investigated now (PROPOSED). An investigated spot shows no glow.")]
        [SerializeField, Range(0f, 1f)] private float _glowDim = 0.35f;
        [Header("Right column of the video screen (DL-579; sprites optional)")]
        [Tooltip("UI_Kit_Panel: background of the cards (28 units of baked shadow).")]
        [SerializeField] private Sprite _cardSprite;
        [Tooltip("UI_Kit_IconMouseLeft.")]
        [SerializeField] private Sprite _mouseIcon;
        [Tooltip("UI_Kit_PillOutline: the Esc keycap.")]
        [SerializeField] private Sprite _keySprite;
        [Tooltip("UI_Kit_Dot: one dot per investigation left today.")]
        [SerializeField] private Sprite _dotSprite;
        [Tooltip("Nguyên's comparison screen (user 2026-12-13): blank summary sheet art; the words are placed by code.")]
        [SerializeField] private Sprite _nguyenSummaryPaper;
        [Tooltip("Nguyên's comparison screen: blank handover sheet art.")]
        [SerializeField] private Sprite _nguyenHandoverPaper;
        [Tooltip("Nguyên's comparison screen: the red pen loop placed on each paper.")]
        [SerializeField] private Sprite _nguyenPenCircle;
        [Tooltip("Opacity of the BACKGROUNDS of the side cards (attempts, controls); the text stays opaque (user 2026-12-11: more " +
                 "see-through, less in the way). Keep equal to MascotGuideView.BackgroundAlpha (the guide bubble).")]
        [SerializeField, Range(0f, 1f)] private float _sideBackgroundAlpha = 0.7f;
        [Tooltip("Opacity of the clue lines' orange background (user 2026-12-11: lighter than the cards).")]
        [SerializeField, Range(0f, 1f)] private float _clueBackgroundAlpha = 0.5f;
        [Header("Open / close transition (user 2026-12-12, PROPOSED)")]
        [Tooltip("Seconds the blurred, darkened snapshot takes to cover the live game when Investigate opens.")]
        [SerializeField] private float _backdropFadeSeconds = 0.25f;
        [Tooltip("Seconds the video screen takes to fade out to the game when Investigate closes (0 = at once).")]
        [SerializeField] private float _closeSeconds = 0.22f;
        [Tooltip("Seconds after the Investigate icon appears before its video is prepared (lets the choices finish their fade first).")]
        [SerializeField] private float _prewarmDelay = 0.35f;

        private readonly Dictionary<string, SpotWidget> _widgets = new Dictionary<string, SpotWidget>();
        private NguyenComparisonView _nguyenComparison;
        private IStoryState _nguyenStory;
        private readonly Dictionary<NpcId, InvestigateSet> _sets = new Dictionary<NpcId, InvestigateSet>();
        private IInvestigateSession _session;
        private ThoughtView _thought;
        private bool _tutorialUsed;
        private bool _thoughtOpenedByView;

        // The thought and the detail card appear and disappear together (user 2026-12-12): the thought's opacity follows the card's.
        private bool _thoughtLinked;
        private float _thoughtLinkTime;
        private const float ThoughtLinkTimeout = 1.5f; // if the detail clip never shows, the thought appears anyway
        private bool _initialized;
        private int _openCount;
        private RenderTexture _backdropTexture;
        private string _hoveredSpotId;
        private bool _exitClickArmed;

        // Open / close transition (Play Mode only).
        private float _backdropShown = 1f;   // 0..1: the snapshot (and its dim) fading in over the live game
        private float _closeTime = -1f;      // >= 0 while the video screen fades out after the session ended
        private Graphic _dim;
        private Color _backdropColor = Color.white;
        private Color _dimColor;
        private bool _screenBlocksRaycasts = true;
        private readonly List<CanvasGroup> _chrome = new List<CanvasGroup>();
        private NpcId? _prewarmNpc;
        private float _prewarmAt;

        // Clue list of the video screen (user 2026-12-11): one orange line per investigated spot, top-right, in the order found;
        // hidden while the detail card shows. The order is remembered per NPC while the game runs (re-opening shows the lines again).
        private readonly Dictionary<NpcId, List<string>> _clueOrder = new Dictionary<NpcId, List<string>>();

        // The line shown for each completed spot, from its SpotResult (a spot text variant may replace the data text, user 2026-12-12).
        private readonly Dictionary<(NpcId, string), string> _clueTexts = new Dictionary<(NpcId, string), string>();
        private readonly List<GameObject> _clueLines = new List<GameObject>();
        private const float ClueGap = 22f; // user 2026-12-11: 8 looked cramped
        private int _clueCount;
        private TextWrappingModes? _infoWrapHome;

        /// <summary>True while a session is shown (false during the short fade-out after it ended).</summary>
        public bool IsShowing => _root != null && _root.activeSelf && _closeTime < 0f;

        /// <summary>
        /// Prepares the NPC's graphic B video a moment ahead (the story host calls it when the Investigate icon appears), so the screen
        /// opens without waiting for the video decoder. Play Mode only; no effect for NPCs without a video or while a session is shown.
        /// </summary>
        public void Prewarm(NpcId npc)
        {
            if (!Application.isPlaying || _videoView == null || IsShowing)
            {
                return;
            }

            _prewarmNpc = npc;
            _prewarmAt = Time.unscaledTime + _prewarmDelay;
        }

        /// <summary>
        /// DL-559: the first-use tutorial banner (GDD §8.1). The story host turns it off: the "Hệ thống" guide window
        /// (<c>Systems/InvestigateGuide</c>) explains Investigate instead, because the banner covered the character.
        /// </summary>
        public bool ShowTutorialBanner { get; set; } = true;

        /// <summary>
        /// DL-559: set by the story host; while it returns true (a system window is over the Focus View) the view ignores the pointer
        /// and ESC. Null = never blocked.
        /// </summary>
        public Func<bool> InputBlocked { get; set; }

        public bool IsTutorialShowing => _tutorialBanner != null && _tutorialBanner.activeSelf;

        public string InfoText => _infoPanel != null && _infoPanel.activeSelf ? _infoText.text : string.Empty;

        public string AttemptsText => _attemptsText != null && _attemptsText.gameObject.activeSelf ? _attemptsText.text : string.Empty;

        public int SpotWidgetCount => _widgets.Count;

        /// <summary>
        /// DL-579: true while the video screen (portrait panel) is shown: the attempts and controls cards sit top-left beside the panel,
        /// the result line top-right, instead of over the panel (the HUD stays hidden).
        /// </summary>
        public bool IsSideLayout { get; private set; }

        /// <summary>Investigations left as shown in the right column: the number of dots (tests).</summary>
        public int SideAttemptDots
        {
            get
            {
                int count = 0;
                foreach (Image dot in _sideDots)
                {
                    count += dot.gameObject.activeSelf ? 1 : 0;
                }

                return IsSideLayout ? count : 0;
            }
        }

        /// <param name="sets">Spot layout data; the view reads only <see cref="SpotDefinition.Region"/>.</param>
        /// <param name="stage">The isolated NPC presentation; null = the view's own serialized stage.</param>
        /// <param name="thought">The game's normal Thought UI (P1-23) for result thoughts (the Investigate window has no thought panel of its own).</param>
        public void Bind(IInvestigateSession session, IEnumerable<InvestigateSet> sets, InvestigateStage stage = null, ThoughtView thought = null)
        {
            Initialize();
            Unbind();
            _session = session;
            if (stage != null)
            {
                _stage = stage;
            }

            _thought = thought != null ? thought : _thoughtView;
            _sets.Clear();
            if (sets != null)
            {
                foreach (InvestigateSet set in sets)
                {
                    if (set != null)
                    {
                        _sets[set.Npc] = set;
                    }
                }
            }

            if (_session == null)
            {
                return;
            }

            _session.Started += OnStarted;
            _session.SpotStateChanged += OnSpotChanged;
            _session.HoldProgressChanged += OnHoldChanged;
            _session.RemainingAttemptsChanged += OnAttemptsChanged;
            _session.SpotCompleted += OnSpotCompleted;
            _session.Exited += OnExited;
            if (_session.IsActive)
            {
                OnStarted(_session.Npc);
            }
        }

        public void BindNguyenComparison(IStoryState story, MinigameFrameArt frameArt = null)
        {
            _nguyenStory = story;
            _nguyenComparison = CreateNguyenComparison(_root.transform, frameArt, () =>
            {
                if (_session != null && _session.IsActive && _session.Npc == new NpcId(NpcIds.Nguyen)
                    && NguyenPapersFound() && _nguyenStory.Set(StoryFlags.NguyenPapersCompared, true))
                {
                    _session.Exit();
                }
            });
        }

        internal NguyenComparisonView CreateNguyenComparison(Transform parent, MinigameFrameArt frameArt, Action solved) =>
            new NguyenComparisonView(parent, _hintText != null ? _hintText.font : TMP_Settings.defaultFontAsset, solved,
                _nguyenSummaryPaper, _nguyenHandoverPaper, _nguyenPenCircle, frameArt, _sideBackgroundAlpha);

        private bool NguyenPapersFound() => _nguyenStory.Get(StoryFlags.NguyenPapersFound);

        /// <summary>Screen-space rectangle of a spot (null when the spot or the NPC position is unknown). Also used by tests.</summary>
        public Rect? GetSpotScreenRect(string spotId)
        {
            if (_session == null || !_session.IsActive)
            {
                return null;
            }

            if (IsVideoShowing)
            {
                // Graphic B video: the spot's own rectangle in the video picture (Frontend data, not the JSON region).
                return _videoView.Visual.TryGetSpotRect(spotId, out Rect normalized)
                    ? InvestigateVisual.MapToScreen(normalized, _videoView.PictureScreenRect)
                    : (Rect?)null;
            }

            if (!_sets.TryGetValue(_session.Npc, out InvestigateSet set)
                || !set.TryGetSpot(spotId, out SpotDefinition spot) || _stage == null || !_stage.TryGetAnchor(out Vector2 npc))
            {
                return null;
            }

            Camera camera = ViewCamera();
            if (camera == null)
            {
                return null;
            }

            // Stage camera viewport (0..1 inside the NPC picture) → the picture's rectangle on the screen.
            Rect region = spot.Region;
            Rect picture = NpcViewScreenRect;
            Vector3 a = camera.WorldToViewportPoint(new Vector3(npc.x + region.xMin, npc.y + region.yMin, 0f));
            Vector3 b = camera.WorldToViewportPoint(new Vector3(npc.x + region.xMax, npc.y + region.yMax, 0f));
            Vector2 min = picture.min + Vector2.Scale(new Vector2(Mathf.Min(a.x, b.x), Mathf.Min(a.y, b.y)), picture.size);
            Vector2 max = picture.min + Vector2.Scale(new Vector2(Mathf.Max(a.x, b.x), Mathf.Max(a.y, b.y)), picture.size);
            return Rect.MinMaxRect(min.x, min.y, max.x, max.y);
        }

        /// <summary>Screen rectangle of the enlarged NPC picture inside the window.</summary>
        public Rect NpcViewScreenRect
        {
            get
            {
                if (_npcView == null)
                {
                    return new Rect(0f, 0f, Screen.width, Screen.height);
                }

                var corners = new Vector3[4];
                _npcView.rectTransform.GetWorldCorners(corners);
                Canvas canvas = _npcView.canvas;
                Camera uiCamera = canvas != null && canvas.renderMode != RenderMode.ScreenSpaceOverlay ? canvas.worldCamera : null;
                Vector2 min = RectTransformUtility.WorldToScreenPoint(uiCamera, corners[0]);
                Vector2 max = RectTransformUtility.WorldToScreenPoint(uiCamera, corners[2]);
                return Rect.MinMaxRect(min.x, min.y, max.x, max.y);
            }
        }

        /// <summary>True once the blurred snapshot of the gameplay screen is behind the window (Play Mode only).</summary>
        public bool HasBlurredBackdrop => _backdrop != null && _backdrop.enabled && _backdrop.texture != null;

        /// <summary>
        /// One frame of pointer input (called from <see cref="Update"/> with the Input System values; public for tests). A press on a spot
        /// starts a hold; releasing, or leaving the held spot, cancels it. Ignored while a thought is open or over other UI.
        /// </summary>
        public void HandlePointer(Vector2 screenPosition, bool pressedThisFrame, bool isPressed)
        {
            if (_session == null || !_session.IsActive)
            {
                return;
            }

            if (IsThoughtShowing || (_nguyenComparison != null && (_nguyenComparison.IsOpen
                || (_nguyenComparison.OpenButton.gameObject.activeInHierarchy && ScreenRectOf(_nguyenComparison.OpenButton).Contains(screenPosition)))))
            {
                _exitClickArmed = false;
                SetHovered(null);
                _session.CancelHold();
                return;
            }

            SetHovered(SpotAt(screenPosition));
            if (HandleOutsideClick(screenPosition, pressedThisFrame, isPressed))
            {
                return;
            }

            string held = _session.HeldSpotId;
            if (held != null)
            {
                Rect? rect = GetSpotScreenRect(held);
                if (!isPressed || rect == null || !rect.Value.Contains(screenPosition))
                {
                    _session.CancelHold();
                }

                return;
            }

            if (pressedThisFrame && !UiPointerGuard.IsOverUi(screenPosition))
            {
                string spot = SpotAt(screenPosition);
                if (spot != null)
                {
                    _session.BeginHold(spot);
                }
            }
        }

        /// <summary>ESC: closes an open thought first, otherwise leaves Investigate (called from <see cref="Update"/>; public for tests).</summary>
        public void HandleCancel()
        {
            if (_session == null || !_session.IsActive)
            {
                return;
            }

            if (_nguyenComparison != null && _nguyenComparison.IsOpen)
            {
                _nguyenComparison.Close();
                return;
            }

            if (IsThoughtShowing)
            {
                _thought.RequestClose();
                return;
            }

            _session.Exit();
        }

        /// <summary>
        /// Left click outside: a press outside arms the exit, the release outside leaves Investigate (true = left). A press or release
        /// elsewhere disarms it.
        /// </summary>
        private bool HandleOutsideClick(Vector2 screenPosition, bool pressedThisFrame, bool isPressed)
        {
            if (pressedThisFrame)
            {
                _exitClickArmed = _session.HeldSpotId == null && IsOutside(screenPosition);
                return false;
            }

            if (!_exitClickArmed || isPressed)
            {
                return false;
            }

            _exitClickArmed = false;
            if (!IsOutside(screenPosition))
            {
                return false;
            }

            _session.Exit();
            return true;
        }

        /// <summary>Greybox window: outside the window. Graphic B video (full screen): not on any spot.</summary>
        private bool IsOutside(Vector2 screenPosition)
        {
            if (SpotAt(screenPosition) != null)
            {
                return false;
            }

            if (IsVideoShowing)
            {
                return true;
            }

            Rect inside = _window != null && _window.transform is RectTransform window ? ScreenRectOf(window) : NpcViewScreenRect;
            return !inside.Contains(screenPosition);
        }

        private static Rect ScreenRectOf(RectTransform rect)
        {
            var corners = new Vector3[4];
            rect.GetWorldCorners(corners);
            Canvas canvas = rect.GetComponentInParent<Canvas>();
            Camera uiCamera = canvas != null && canvas.renderMode != RenderMode.ScreenSpaceOverlay ? canvas.worldCamera : null;
            Vector2 min = RectTransformUtility.WorldToScreenPoint(uiCamera, corners[0]);
            Vector2 max = RectTransformUtility.WorldToScreenPoint(uiCamera, corners[2]);
            return Rect.MinMaxRect(min.x, min.y, max.x, max.y);
        }

        /// <summary>The spot under the pointer (highlighted, P1-31 "highlight Spot đang được trỏ tới"); null when none.</summary>
        public string HoveredSpotId => _hoveredSpotId;

        private bool IsThoughtShowing => _thought != null && _thought.IsShowing;

        /// <summary>True while the NPC is shown by its graphic B video instead of the greybox window.</summary>
        public bool IsVideoShowing => _videoView != null && _videoView.IsShowing;

        private InvestigateVisual FindVisual(NpcId npc)
        {
            if (_visuals == null)
            {
                return null;
            }

            foreach (InvestigateVisual visual in _visuals)
            {
                if (visual != null && visual.Npc == npc && visual.Overview != null)
                {
                    return visual;
                }
            }

            return null;
        }

        private void SetHovered(string spotId)
        {
            if (_hoveredSpotId == spotId)
            {
                return;
            }

            _hoveredSpotId = spotId;
            RefreshAll();
        }

        private void Awake()
        {
            Initialize();
        }

        /// <summary>One-time set-up; also run by <see cref="Bind"/> so the view works before <c>Awake</c> (EditMode tests).</summary>
        private void Initialize()
        {
            if (_initialized)
            {
                return;
            }

            _initialized = true;
            UiText.ShowLiterally(_tutorialText);
            UiText.ShowLiterally(_infoText);
            UiText.ShowLiterally(_attemptsText);
            UiText.ShowLiterally(_hintText);
            if (_tutorialText != null)
            {
                _tutorialText.text = UiMessages.InvestigateTutorial;
            }

            if (_hintText != null)
            {
                _hintText.text = UiMessages.InvestigateHint;
            }

            if (_spotTemplate != null)
            {
                _spotTemplate.gameObject.SetActive(false);
            }

            if (_screenGroup != null)
            {
                _screenBlocksRaycasts = _screenGroup.blocksRaycasts;
            }

            // The opening fades the snapshot and its darkening (the "Dim" beside it) in from their prefab colours.
            if (_backdrop != null)
            {
                _backdropColor = _backdrop.color;
                Transform dim = _backdrop.transform.parent != null ? _backdrop.transform.parent.Find("Dim") : null;
                _dim = dim != null ? dim.GetComponent<Graphic>() : null;
                if (_dim != null)
                {
                    _dimColor = _dim.color;
                }
            }

            Hide();
        }

        private void OnEnable()
        {
            Enable(_point);
            Enable(_click);
            Enable(_cancel);
        }

        private void OnDestroy()
        {
            Unbind();
            _nguyenComparison?.ReleaseTexture();
        }

        private void Update()
        {
            AnimateTransition(Time.unscaledDeltaTime);
            if (_prewarmNpc.HasValue && Time.unscaledTime >= _prewarmAt)
            {
                InvestigateVisual warm = IsShowing ? null : FindVisual(_prewarmNpc.Value);
                _prewarmNpc = null;
                if (warm != null)
                {
                    _videoView.Prewarm(warm);
                }
            }

            bool interactionBlocked = InputBlocked != null && InputBlocked();
            if (_nguyenComparison != null)
            {
                _nguyenComparison.SetAvailable(!interactionBlocked && _session != null && _session.IsActive
                    && _session.Npc == new NpcId(NpcIds.Nguyen) && !IsThoughtShowing
                    && NguyenPapersFound() && !_nguyenStory.Get(StoryFlags.NguyenPapersCompared));
            }

            if (_session == null || !_session.IsActive || interactionBlocked)
            {
                return;
            }

            if (_cancel != null && _cancel.action != null && _cancel.action.WasPressedThisFrame())
            {
                HandleCancel();
                if (!_session.IsActive)
                {
                    return;
                }
            }

            if (_point != null && _point.action != null && _click != null && _click.action != null)
            {
                Vector2 pointer = _point.action.ReadValue<Vector2>();
                if (IsVideoShowing)
                {
                    _videoView.SetPointer(pointer);
                }

                HandlePointer(pointer, _click.action.WasPressedThisFrame(), _click.action.IsPressed());
            }

            // The detail video stays while the spot's thought is open, then fades back to the overview.
            if (IsVideoShowing && _videoView.IsDetailShowing && !IsThoughtShowing)
            {
                _videoView.HideDetail();
            }

            SyncThoughtWithDetail();
            RefreshClueVisibility();
            if (_spotContainer != null)
            {
                bool showSpots = !(IsVideoShowing && _videoView.IsDetailShowing);
                if (_spotContainer.gameObject.activeSelf != showSpots)
                {
                    _spotContainer.gameObject.SetActive(showSpots);
                }
            }
        }

        private void LateUpdate()
        {
            if (_session == null || !_session.IsActive)
            {
                return;
            }

            // The camera override moves smoothly, so the highlights follow the spots every frame.
            foreach (KeyValuePair<string, SpotWidget> pair in _widgets)
            {
                Place(pair.Key, pair.Value);
            }
        }

        private void OnStarted(NpcId npc)
        {
            if (_closeTime >= 0f)
            {
                FinishClose(); // re-opened during the fade-out of the previous session
            }

            _prewarmNpc = null;
            _backdropShown = Application.isPlaying && _backdrop != null && _screenGroup != null ? 0f : 1f;
            ClearWidgets();
            _root.SetActive(true);
            Canvas.ForceUpdateCanvases();
            InvestigateVisual visual = _videoView != null ? FindVisual(npc) : null;
            if (_window != null)
            {
                _window.SetActive(visual == null);
            }

            ApplySideLayout(visual != null);

            if (visual != null)
            {
                _videoView.Show(visual);
            }
            else if (_stage != null)
            {
                Rect picture = NpcViewScreenRect;
                _stage.Show(npc, new Vector2Int(Mathf.RoundToInt(picture.width), Mathf.RoundToInt(picture.height)));
                if (_npcView != null)
                {
                    _npcView.texture = _stage.Texture;
                }
            }

            if (Application.isPlaying)
            {
                StartCoroutine(CaptureBackdrop(++_openCount));
            }

            _infoPanel.SetActive(false);
            _tutorialBanner.SetActive(ShowTutorialBanner && !_tutorialUsed);
            _tutorialUsed = true;
            foreach (string spotId in _session.SpotIds)
            {
                RectTransform rect = Instantiate(_spotTemplate, _spotContainer);
                rect.name = "Spot " + spotId;
                rect.gameObject.SetActive(true);
                var widget = new SpotWidget(rect, rect.GetComponent<Image>(), FindFill(rect));
                _widgets.Add(spotId, widget);
                Place(spotId, widget);
            }

            if (IsSideLayout)
            {
                RebuildClues();
            }

            CollectChrome();
            AnimateTransition(0f);
            RefreshAll();
        }

        private void OnSpotChanged(string spotId, SpotState state) => RefreshAll();

        private void OnHoldChanged(string spotId, float progress) => RefreshAll();

        private void OnAttemptsChanged(int remaining) => RefreshAll();

        private void OnSpotCompleted(SpotResult result)
        {
            if (_session != null && result.SpotId != null)
            {
                _clueTexts[(_session.Npc, result.SpotId)] = result.InfoText.Length > 0 ? result.InfoText : result.ThoughtText;
            }

            if (IsSideLayout)
            {
                AddClue(result.SpotId);
            }
            else
            {
                _infoPanel.SetActive(result.InfoText.Length > 0);
                _infoText.text = result.InfoText;
            }

            if (_nguyenComparison != null && _session != null && _session.Npc == new NpcId(NpcIds.Nguyen)
                && result.SpotId == "NGUYEN_PAPERS" && NguyenPapersFound() && !_nguyenStory.Get(StoryFlags.NguyenPapersCompared))
            {
                _nguyenComparison.Open();
            }
            else if (result.ThoughtText.Length > 0 && _thought != null)
            {
                _thought.ShowThought(result.ThoughtText);
                _thoughtOpenedByView = true;
                _thoughtLinked = false;
                if (IsVideoShowing && _videoView.ShowDetail(result.SpotId))
                {
                    // Hidden until the detail clip is ready, then fades in and out with the card.
                    _thoughtLinked = true;
                    _thoughtLinkTime = 0f;
                    _thought.SetLinkedAlpha(0f);
                }
            }

            if (IsSideLayout)
            {
                RebuildClues();
            }

            RefreshAll();
        }

        // ---------------------------------------------------------------- clue list (video screen)

        private void AddClue(string spotId)
        {
            if (_session == null || spotId == null)
            {
                return;
            }

            NpcId npc = _session.Npc;
            if (!_clueOrder.TryGetValue(npc, out List<string> order))
            {
                order = new List<string>();
                _clueOrder[npc] = order;
            }

            if (!order.Contains(spotId))
            {
                order.Add(spotId);
            }
        }

        /// <summary>The line of a spot: its clue text, or else the protagonist's thought on it (user 2026-12-11).</summary>
        private string ClueText(string spotId)
        {
            if (_session != null && _clueTexts.TryGetValue((_session.Npc, spotId), out string shown))
            {
                return shown ?? string.Empty;
            }

            if (_session != null && _sets.TryGetValue(_session.Npc, out InvestigateSet set) && set.TryGetSpot(spotId, out SpotDefinition spot))
            {
                return !string.IsNullOrEmpty(spot.InfoText) ? spot.InfoText : spot.ThoughtText ?? string.Empty;
            }

            return string.Empty;
        }

        /// <summary>
        /// One orange line per investigated spot of the current NPC, stacked down from the top-right corner in the order found (spots
        /// investigated before the order was known, e.g. after a load, come after, in data order). Lines are copies of the info panel.
        /// </summary>
        private void RebuildClues()
        {
            if (_session == null || !_session.IsActive || _infoPanel == null || !(_infoPanel.transform is RectTransform))
            {
                return;
            }

            var ids = new List<string>();
            if (_clueOrder.TryGetValue(_session.Npc, out List<string> order))
            {
                foreach (string id in order)
                {
                    if (_session.GetSpotState(id) == SpotState.Investigated)
                    {
                        ids.Add(id);
                    }
                }
            }

            foreach (string id in _session.SpotIds)
            {
                if (!ids.Contains(id) && _session.GetSpotState(id) == SpotState.Investigated)
                {
                    ids.Add(id);
                }
            }

            var texts = new List<string>();
            foreach (string id in ids)
            {
                string text = ClueText(id);
                if (text.Length > 0)
                {
                    texts.Add(text);
                }
            }

            if (_clueLines.Count == 0)
            {
                _clueLines.Add(_infoPanel);
            }

            while (_clueLines.Count < texts.Count)
            {
                GameObject copy = Instantiate(_infoPanel, _infoPanel.transform.parent, false);
                copy.name = "InfoPanel " + _clueLines.Count;
                _clueLines.Add(copy);
            }

            _clueCount = texts.Count;
            float top = InfoTop;
            float maxWidth = ColumnWidth + 2f * PillShadow;
            for (int i = 0; i < _clueLines.Count; i++)
            {
                GameObject line = _clueLines[i];
                bool used = i < texts.Count;
                line.SetActive(used); // active for the layout pass; RefreshClueVisibility hides them again during a detail card
                if (!used)
                {
                    continue;
                }

                var rect = (RectTransform)line.transform;
                var pill = line.GetComponent<Image>();
                if (pill != null)
                {
                    Color c = pill.color;
                    pill.color = new Color(c.r, c.g, c.b, _clueBackgroundAlpha);
                }

                TMP_Text label = i == 0 ? _infoText : line.GetComponentInChildren<TMP_Text>(true);
                if (label != null)
                {
                    if (i == 0 && _infoWrapHome == null)
                    {
                        _infoWrapHome = label.textWrappingMode;
                    }

                    label.text = texts[i];
                    label.textWrappingMode = TextWrappingModes.Normal; // a long thought wraps inside the column
                }

                // As wide as the text (like the single line before), but never wider than the column: then it wraps.
                rect.anchorMin = rect.anchorMax = rect.pivot = Vector2.one;
                var fitter = line.GetComponent<ContentSizeFitter>();
                if (fitter != null)
                {
                    fitter.horizontalFit = ContentSizeFitter.FitMode.PreferredSize;
                }

                LayoutRebuilder.ForceRebuildLayoutImmediate(rect);
                if (rect.rect.width > maxWidth && fitter != null)
                {
                    fitter.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;
                    rect.sizeDelta = new Vector2(maxWidth, rect.sizeDelta.y);
                    LayoutRebuilder.ForceRebuildLayoutImmediate(rect);
                }

                rect.anchoredPosition = new Vector2(-ColumnRight + PillShadow, -top + PillShadow);
                top += rect.rect.height - 2f * PillShadow + ClueGap;
            }

            RefreshClueVisibility();
        }

        /// <summary>
        /// The clue lines hide at once while the detail card is shown (they would overlap) and come back after, fading in (UiFadeIn runs
        /// each time a line is enabled).
        /// </summary>
        private void RefreshClueVisibility()
        {
            if (!IsSideLayout || _clueLines.Count == 0)
            {
                return;
            }

            bool hidden = IsVideoShowing && _videoView.IsDetailShowing;
            for (int i = 0; i < _clueLines.Count && i < _clueCount; i++)
            {
                if (_clueLines[i] != null && _clueLines[i].activeSelf == hidden)
                {
                    _clueLines[i].SetActive(!hidden);
                }
            }
        }

        /// <summary>Back to the single info line of the old window: the copies go, the original gets its own layout back.</summary>
        private void ClearClues()
        {
            for (int i = 1; i < _clueLines.Count; i++)
            {
                if (_clueLines[i] != null)
                {
                    if (Application.isPlaying)
                    {
                        Destroy(_clueLines[i]);
                    }
                    else
                    {
                        DestroyImmediate(_clueLines[i]); // EditMode tests
                    }
                }
            }

            _clueLines.Clear();
            _clueCount = 0;
            if (_infoText != null && _infoWrapHome != null)
            {
                _infoText.textWrappingMode = _infoWrapHome.Value;
            }
            if (_infoPanel != null)
            {
                var fitter = _infoPanel.GetComponent<ContentSizeFitter>();
                if (fitter != null)
                {
                    fitter.horizontalFit = ContentSizeFitter.FitMode.PreferredSize;
                }

                var group = _infoPanel.GetComponent<CanvasGroup>();
                if (group != null)
                {
                    group.alpha = 1f;
                }

                var pill = _infoPanel.GetComponent<Image>();
                if (pill != null)
                {
                    Color c = pill.color;
                    pill.color = new Color(c.r, c.g, c.b, 1f); // the old window keeps its opaque line
                }
            }
        }

        /// <summary>
        /// Keeps the thought's opacity equal to the detail card's (user 2026-12-12): both appear when the clip is ready and fade out
        /// together after the player closes the thought; the thought is hidden for good once the card has faded out.
        /// </summary>
        private void SyncThoughtWithDetail()
        {
            if (!_thoughtLinked || _thought == null)
            {
                return;
            }

            float detailAlpha = IsVideoShowing ? _videoView.DetailAlpha : 0f;
            if (IsThoughtShowing)
            {
                _thoughtLinkTime += Time.unscaledDeltaTime;
                _thought.SetLinkedAlpha(_thoughtLinkTime > ThoughtLinkTimeout ? 1f : detailAlpha);
            }
            else if (_thought.IsFadingOut && detailAlpha > 0f)
            {
                _thought.SetLinkedAlpha(detailAlpha);
            }
            else
            {
                _thoughtLinked = false;
                _thought.Hide();
            }
        }

        private void OnExited(NpcId npc)
        {
            _nguyenComparison?.Close();
            _nguyenComparison?.SetAvailable(false);
            if (_thoughtOpenedByView && _thought != null && (_thought.IsShowing || _thought.IsFadingOut))
            {
                _thought.Hide();
            }

            _thoughtOpenedByView = false;
            _thoughtLinked = false;
            if (_stage != null)
            {
                _stage.Hide();
            }

            if (_npcView != null)
            {
                _npcView.texture = null;
            }

            // Video screen in Play Mode: a short fade-out to the game (the panel shrinks a little) instead of a cut. Clicks already
            // go through to the game (the NPC's dialogue re-opens underneath and shows through the fade).
            if (Application.isPlaying && IsVideoShowing && _closeSeconds > 0f && _root != null && _root.activeSelf)
            {
                ClearWidgets();
                _hoveredSpotId = null;
                _exitClickArmed = false;
                _openCount++; // a snapshot still pending is dropped
                _videoView.BeginClose(_closeSeconds);
                if (_screenGroup != null)
                {
                    _screenGroup.blocksRaycasts = false;
                }

                _closeTime = 0f;
                return;
            }

            FinishClose();
        }

        private void FinishClose()
        {
            _closeTime = -1f;
            if (_videoView != null)
            {
                _videoView.Hide();
            }

            if (_window != null)
            {
                _window.SetActive(true);
            }

            if (_spotContainer != null)
            {
                _spotContainer.gameObject.SetActive(true);
            }

            Hide();
        }

        /// <summary>
        /// The parts of the screen that are not backdrop or picture (side cards, spots, greybox window): they appear with the picture.
        /// Clue lines keep their own fade-in (<see cref="UiFadeIn"/>).
        /// </summary>
        private void CollectChrome()
        {
            _chrome.Clear();
            if (!Application.isPlaying || _screenGroup == null)
            {
                return;
            }

            Transform screen = _screenGroup.transform;
            for (int i = 0; i < screen.childCount; i++)
            {
                Transform child = screen.GetChild(i);
                bool backdrop = _backdrop != null && child == _backdrop.transform;
                bool video = _videoView != null && child == _videoView.transform;
                if (backdrop || video || (_dim != null && child == _dim.transform) || child.GetComponent<UiFadeIn>() != null)
                {
                    continue;
                }

                if (!child.TryGetComponent(out CanvasGroup group))
                {
                    group = child.gameObject.AddComponent<CanvasGroup>();
                }

                _chrome.Add(group);
            }
        }

        /// <summary>
        /// Opening: the blurred snapshot fades in over the live game, then the picture comes in and the side cards with it. Closing
        /// (video screen): everything fades out together. Play Mode only.
        /// </summary>
        private void AnimateTransition(float dt)
        {
            if (!Application.isPlaying || _root == null || !_root.activeSelf)
            {
                return;
            }

            dt = Mathf.Min(dt, InvestigateVideoView.MaxTransitionStep); // a slow frame slows the motion instead of skipping it
            if (_closeTime >= 0f)
            {
                _closeTime += dt;
                float left = 1f - Mathf.Clamp01(_closeTime / _closeSeconds);
                if (_screenGroup != null)
                {
                    _screenGroup.alpha = left * left * (3f - 2f * left);
                }

                if (_closeTime >= _closeSeconds)
                {
                    FinishClose();
                }

                return;
            }

            if (_backdropShown < 1f && HasBlurredBackdrop)
            {
                _backdropShown = Mathf.MoveTowards(_backdropShown, 1f, dt / Mathf.Max(0.01f, _backdropFadeSeconds));
            }

            float shown = 1f - (1f - _backdropShown) * (1f - _backdropShown);
            SetGraphicAlpha(_backdrop, _backdropColor, shown);
            SetGraphicAlpha(_dim, _dimColor, shown);
            float chrome = IsVideoShowing ? _videoView.Reveal * _videoView.Reveal * (3f - 2f * _videoView.Reveal) : shown;
            foreach (CanvasGroup group in _chrome)
            {
                if (group != null)
                {
                    group.alpha = chrome;
                }
            }
        }

        private static void SetGraphicAlpha(Graphic graphic, Color home, float amount)
        {
            if (graphic != null)
            {
                graphic.color = new Color(home.r, home.g, home.b, home.a * amount);
            }
        }

        /// <summary>
        /// Background of the window (DL-486): one snapshot of the gameplay screen taken at the end of the opening frame, while the window is
        /// still transparent, then blurred cheaply (downsampled by 16 in halving steps and upsampled twice with bilinear filtering) and shown
        /// darkened behind the window. A still image, not a live blur: gameplay input is locked during Investigate.
        /// </summary>
        private IEnumerator CaptureBackdrop(int openCount)
        {
            if (_backdrop == null || _screenGroup == null)
            {
                yield break;
            }

            _screenGroup.alpha = 0f;
            yield return new WaitForEndOfFrame();
            if (openCount != _openCount || _session == null || !_session.IsActive)
            {
                _screenGroup.alpha = 1f;
                yield break;
            }

            RenderTexture screen = RenderTexture.GetTemporary(Screen.width, Screen.height, 0);
            ScreenCapture.CaptureScreenshotIntoRenderTexture(screen);
            ReleaseBackdrop();
            _backdropTexture = Blur(screen);
            RenderTexture.ReleaseTemporary(screen);
            _backdrop.texture = _backdropTexture;
            // The captured image is upside down on graphics APIs whose texture origin is at the top (Direct3D, Metal).
            _backdrop.uvRect = SystemInfo.graphicsUVStartsAtTop ? new Rect(0f, 1f, 1f, -1f) : new Rect(0f, 0f, 1f, 1f);
            _backdrop.enabled = true;
            _screenGroup.alpha = 1f;
        }

        /// <summary>Cheap blur of a screen capture (also used by <see cref="DayEndPhoneView"/>). The caller owns the result.</summary>
        internal static RenderTexture Blur(RenderTexture source)
        {
            var temporaries = new List<RenderTexture>();
            RenderTexture current = source;
            int width = source.width;
            int height = source.height;
            for (int i = 0; i < 4; i++)
            {
                width = Mathf.Max(1, width / 2);
                height = Mathf.Max(1, height / 2);
                current = Step(current, width, height, temporaries);
            }

            for (int i = 0; i < 2; i++)
            {
                width *= 2;
                height *= 2;
                current = Step(current, width, height, temporaries);
            }

            var result = new RenderTexture(width, height, 0) { name = "InvestigateBackdrop", filterMode = FilterMode.Bilinear };
            Graphics.Blit(current, result);
            foreach (RenderTexture temporary in temporaries)
            {
                RenderTexture.ReleaseTemporary(temporary);
            }

            return result;
        }

        private static RenderTexture Step(RenderTexture from, int width, int height, List<RenderTexture> temporaries)
        {
            RenderTexture to = RenderTexture.GetTemporary(width, height, 0);
            to.filterMode = FilterMode.Bilinear;
            Graphics.Blit(from, to);
            temporaries.Add(to);
            return to;
        }

        private void ReleaseBackdrop()
        {
            if (_backdropTexture == null)
            {
                return;
            }

            _backdropTexture.Release();
            Destroy(_backdropTexture);
            _backdropTexture = null;
        }

        private void RefreshAll()
        {
            if (_session == null || !_session.IsActive)
            {
                return;
            }

            foreach (KeyValuePair<string, SpotWidget> pair in _widgets)
            {
                string spotId = pair.Key;
                SpotWidget widget = pair.Value;
                SpotState state = _session.GetSpotState(spotId);
                widget.Rect.gameObject.SetActive(state != SpotState.Unseen);
                bool held = _session.HeldSpotId == spotId;
                bool canInvestigate = _session.CanInvestigate(spotId);
                Color color = state == SpotState.Investigated ? _investigatedColor
                    : held ? _heldColor
                    : canInvestigate && _hoveredSpotId == spotId ? _hoverColor
                    : canInvestigate || _session.HeldSpotId != null ? _availableColor
                    : _blockedColor;

                // A light tint keeps the character visible; the solid outline in the same colour marks the spot.
                // Over a graphic B video nothing marks a spot until the pointer is on it (user 2026-12-11): then the glow hugging the item
                // shows (or, for a spot without a glow cell, the outline). The tint is dropped (it would recolour the art).
                // An investigated spot no longer lights up under the pointer (user 2026-12-11).
                bool video = IsVideoShowing;
                bool hovered = _hoveredSpotId == spotId && state != SpotState.Investigated;
                bool emphasised = held || (canInvestigate && hovered);
                bool glow = video && _videoView.HasSpotGlow(spotId);
                if (glow)
                {
                    _videoView.SetSpotGlow(spotId, held ? _glowHeld : emphasised ? _glowHover : hovered ? _glowDim : 0f);
                }

                widget.Frame.color = video ? new Color(color.r, color.g, color.b, 0f) : color;
                Outline outline = widget.Rect.GetComponent<Outline>();
                if (outline != null)
                {
                    outline.effectColor = new Color(color.r, color.g, color.b, !video ? 1f : glow || !(emphasised || hovered) ? 0f : 1f);
                }
                if (widget.Fill != null)
                {
                    // Progress: the fill stretches from the left edge to the hold progress. With a glow (DL-576) the same colour fills
                    // only the inside of the item's outline, so the rectangle stays hidden.
                    RectTransform fill = widget.Fill.rectTransform;
                    fill.anchorMin = Vector2.zero;
                    fill.anchorMax = new Vector2(held ? _session.HoldProgress : 0f, 1f);
                    fill.offsetMin = fill.offsetMax = Vector2.zero;
                    widget.Fill.enabled = !glow;
                    if (glow)
                    {
                        _videoView.SetSpotFill(spotId, held ? _session.HoldProgress : 0f, widget.Fill.color);
                    }
                }
            }

            int remaining = _session.RemainingAttempts;
            _attemptsText.gameObject.SetActive(remaining >= 0);
            // DL-495: the shared daily budget; at zero every spot is greyed out and the counter says so.
            _attemptsText.text = remaining == 0 ? UiMessages.InvestigateAttemptsExhausted : string.Format(UiMessages.InvestigateAttemptsFormat, remaining);
            if (IsSideLayout)
            {
                RefreshSideAttempts(remaining);
            }
        }

        // ----- DL-579: right column of the video screen -----

        // Canvas units (reference 1920 × 1080). The portrait panel spans x 505 … 1415. User 2026-12-11 (round 2): the attempts and
        // controls cards sit at the top of the free space LEFT of the panel (x 32 … 468); the result line at the top of the right side.
        private const float ColumnLeft = 32f;
        private const float ColumnRight = 32f;
        private const float ColumnWidth = 436f;
        private const float AttemptsTop = 42f;
        private const float AttemptsHeight = 92f;
        private const float HintTop = 152f;
        private const float HintHeight = 170f;
        private const float InfoTop = 42f;
        private const float InfoHeight = 70f;
        private const float CardShadow = 28f; // baked into UI_Kit_Panel
        private const float PillShadow = 18f; // baked into the kit pills
        private const int MaxDots = 10;
        private static readonly Color CardNavy = new Color32(0x33, 0x3A, 0x73, 0xF0);
        private static readonly Color Cream = new Color32(0xFF, 0xF1, 0xE6, 0xFF);
        private static readonly Color AmberText = new Color32(0xF8, 0xCD, 0x9E, 0xFF);

        private readonly List<Image> _sideDots = new List<Image>();
        private RectTransform _sideAttempts;
        private RectTransform _sideHint;
        private TMP_Text _sideCount;
        private TMP_Text _sideNone;
        private Placement _infoHome;

        private void ApplySideLayout(bool side)
        {
            IsSideLayout = side;
            if (side)
            {
                EnsureSideCards();
            }

            if (_sideAttempts != null)
            {
                _sideAttempts.gameObject.SetActive(side);
                _sideHint.gameObject.SetActive(side);
            }

            // The old pills over the panel's top edge (the attempts text keeps its value for AttemptsText).
            if (_attemptsText != null && _attemptsText.transform.parent != null && _attemptsText.transform.parent != transform)
            {
                _attemptsText.transform.parent.gameObject.SetActive(!side);
            }

            if (_hintText != null && _hintText.transform.parent != null && _hintText.transform.parent != transform)
            {
                _hintText.transform.parent.gameObject.SetActive(!side);
            }

            if (_infoPanel != null && _infoPanel.transform is RectTransform info)
            {
                if (_infoHome == null)
                {
                    _infoHome = new Placement(info);
                }

                if (side)
                {
                    info.anchorMin = info.anchorMax = info.pivot = Vector2.one;
                    info.anchoredPosition = new Vector2(-ColumnRight + PillShadow, -InfoTop + PillShadow);
                    info.sizeDelta = new Vector2(ColumnWidth + 2f * PillShadow, InfoHeight + 2f * PillShadow);
                }
                else
                {
                    ClearClues();
                    _infoHome.Apply(info);
                }
            }
        }

        private void EnsureSideCards()
        {
            if (_sideAttempts != null || _root == null)
            {
                return;
            }

            TMP_FontAsset font = _attemptsText != null ? _attemptsText.font : null;
            Transform parent = _root.transform;

            // Attempts: caption, one amber dot per investigation left, the number on the right.
            _sideAttempts = Card("SideAttempts", parent, AttemptsTop, AttemptsHeight);
            TMP_Text caption = SideLabel("Caption", _sideAttempts, font, UiMessages.InvestigateAttemptsCaption, 19f, AmberText, TextAlignmentOptions.TopLeft);
            caption.fontStyle = FontStyles.Bold;
            caption.characterSpacing = 3f;
            Place(caption.rectTransform, 24f, 12f, 300f, 28f);
            for (int i = 0; i < MaxDots; i++)
            {
                var go = new GameObject("Dot", typeof(RectTransform), typeof(Image));
                go.transform.SetParent(_sideAttempts, false);
                Image dot = go.GetComponent<Image>();
                dot.sprite = _dotSprite;
                dot.color = new Color32(0xF4, 0xB4, 0x3A, 0xFF);
                dot.raycastTarget = false;
                Place(dot.rectTransform, 26f + i * 34f, 48f, 24f, 24f);
                _sideDots.Add(dot);
            }

            _sideNone = SideLabel("None", _sideAttempts, font, UiMessages.InvestigateAttemptsNone, 22f, Cream, TextAlignmentOptions.MidlineLeft);
            Place(_sideNone.rectTransform, 24f, 44f, 300f, 32f);
            _sideCount = SideLabel("Count", _sideAttempts, font, string.Empty, 44f, Cream, TextAlignmentOptions.MidlineRight);
            _sideCount.fontStyle = FontStyles.Bold;
            Place(_sideCount.rectTransform, ColumnWidth - 24f - 90f, 14f, 90f, 64f);

            // Controls: mouse (hover), mouse (hold), Esc (leave).
            _sideHint = Card("SideHint", parent, HintTop, HintHeight);
            HintRow(_sideHint, font, 0, _mouseIcon, null, UiMessages.InvestigateHintHover);
            HintRow(_sideHint, font, 1, _mouseIcon, null, UiMessages.InvestigateHintHold);
            HintRow(_sideHint, font, 2, null, UiMessages.InvestigateHintExitKey, UiMessages.InvestigateHintExit);
        }

        private void RefreshSideAttempts(int remaining)
        {
            if (_sideAttempts == null)
            {
                return;
            }

            _sideAttempts.gameObject.SetActive(remaining >= 0);
            for (int i = 0; i < _sideDots.Count; i++)
            {
                _sideDots[i].gameObject.SetActive(i < remaining);
            }

            _sideNone.gameObject.SetActive(remaining == 0);
            _sideCount.text = Mathf.Max(0, remaining).ToString();
        }

        /// <summary>A navy kit card in the left column; <paramref name="top"/> / <paramref name="height"/> = its visible box.</summary>
        private RectTransform Card(string name, Transform parent, float top, float height)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            var card = (RectTransform)go.transform;
            card.anchorMin = card.anchorMax = card.pivot = new Vector2(0f, 1f);
            card.anchoredPosition = new Vector2(ColumnLeft, -top);
            card.sizeDelta = new Vector2(ColumnWidth, height);

            var back = new GameObject("Background", typeof(RectTransform), typeof(Image));
            back.transform.SetParent(card, false);
            var rect = (RectTransform)back.transform;
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            Image image = back.GetComponent<Image>();
            image.raycastTarget = false;
            float shadow = _cardSprite != null ? CardShadow : 0f;
            rect.offsetMin = new Vector2(-shadow, -shadow);
            rect.offsetMax = new Vector2(shadow, shadow);
            if (_cardSprite != null)
            {
                image.sprite = _cardSprite;
                image.type = Image.Type.Sliced;
                image.color = new Color(1f, 1f, 1f, _sideBackgroundAlpha);
            }
            else
            {
                image.color = new Color(CardNavy.r, CardNavy.g, CardNavy.b, CardNavy.a * _sideBackgroundAlpha);
            }

            return card;
        }

        private void HintRow(RectTransform card, TMP_FontAsset font, int row, Sprite icon, string key, string text)
        {
            const float rowTop = 20f;
            const float rowHeight = 44f;
            const float slot = 56f;
            float top = rowTop + row * (rowHeight + 1f);
            if (key != null)
            {
                var keyGo = new GameObject("Key", typeof(RectTransform), typeof(Image));
                keyGo.transform.SetParent(card, false);
                Image cap = keyGo.GetComponent<Image>();
                cap.raycastTarget = false;
                if (_keySprite != null)
                {
                    cap.sprite = _keySprite;
                    cap.type = Image.Type.Sliced;
                    Place(cap.rectTransform, 22f - PillShadow * 0.5f, top + 4f - PillShadow * 0.5f, slot + PillShadow, 36f + PillShadow);
                }
                else
                {
                    cap.color = new Color(Cream.r, Cream.g, Cream.b, 0.25f);
                    Place(cap.rectTransform, 22f, top + 4f, slot, 36f);
                }

                TMP_Text keyLabel = SideLabel("Label", card, font, key, 19f, Cream, TextAlignmentOptions.Center);
                keyLabel.fontStyle = FontStyles.Bold;
                Place(keyLabel.rectTransform, 22f, top + 4f, slot, 36f);
            }
            else if (icon != null)
            {
                var iconGo = new GameObject("Icon", typeof(RectTransform), typeof(Image));
                iconGo.transform.SetParent(card, false);
                Image image = iconGo.GetComponent<Image>();
                image.sprite = icon;
                image.preserveAspect = true;
                image.raycastTarget = false;
                Place(image.rectTransform, 22f + (slot - 26f) * 0.5f, top + 4f, 26f, 36f);
            }

            TMP_Text label = SideLabel("Text", card, font, text, 25f, Cream, TextAlignmentOptions.MidlineLeft);
            Place(label.rectTransform, 22f + slot + 14f, top, ColumnWidth - (22f + slot + 14f) - 16f, rowHeight);
        }

        private static TMP_Text SideLabel(string name, Transform parent, TMP_FontAsset font, string text, float size, Color color,
            TextAlignmentOptions alignment)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            TextMeshProUGUI label = go.AddComponent<TextMeshProUGUI>();
            if (font != null)
            {
                label.font = font;
            }

            UiText.ShowLiterally(label);
            label.text = text;
            label.fontSize = size;
            label.color = color;
            label.alignment = alignment;
            label.textWrappingMode = TextWrappingModes.NoWrap;
            label.overflowMode = TextOverflowModes.Ellipsis;
            label.raycastTarget = false;
            return label;
        }

        /// <summary>Places a child by its top-left corner inside the card (canvas units).</summary>
        private static void Place(RectTransform rect, float left, float top, float width, float height)
        {
            rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(0f, 1f);
            rect.anchoredPosition = new Vector2(left, -top);
            rect.sizeDelta = new Vector2(width, height);
        }

        /// <summary>A rect's anchors, pivot, position and size, to put it back.</summary>
        private sealed class Placement
        {
            private readonly Vector2 _anchorMin;
            private readonly Vector2 _anchorMax;
            private readonly Vector2 _pivot;
            private readonly Vector2 _position;
            private readonly Vector2 _size;

            public Placement(RectTransform rect)
            {
                _anchorMin = rect.anchorMin;
                _anchorMax = rect.anchorMax;
                _pivot = rect.pivot;
                _position = rect.anchoredPosition;
                _size = rect.sizeDelta;
            }

            public void Apply(RectTransform rect)
            {
                rect.anchorMin = _anchorMin;
                rect.anchorMax = _anchorMax;
                rect.pivot = _pivot;
                rect.anchoredPosition = _position;
                rect.sizeDelta = _size;
            }
        }

        private void Place(string spotId, SpotWidget widget)
        {
            Rect? screen = GetSpotScreenRect(spotId);
            if (screen == null)
            {
                widget.Rect.gameObject.SetActive(false);
                return;
            }

            Canvas canvas = _spotContainer.GetComponentInParent<Canvas>();
            Camera uiCamera = canvas != null && canvas.renderMode != RenderMode.ScreenSpaceOverlay ? canvas.worldCamera : null;
            RectTransformUtility.ScreenPointToLocalPointInRectangle(_spotContainer, screen.Value.min, uiCamera, out Vector2 min);
            RectTransformUtility.ScreenPointToLocalPointInRectangle(_spotContainer, screen.Value.max, uiCamera, out Vector2 max);
            widget.Rect.anchorMin = widget.Rect.anchorMax = _spotContainer.pivot;
            widget.Rect.pivot = Vector2.zero;
            widget.Rect.anchoredPosition = min;
            widget.Rect.sizeDelta = max - min;
        }

        /// <summary>The smallest spot under the point, so a small spot inside a larger one can still be held.</summary>
        private string SpotAt(Vector2 screenPosition)
        {
            string best = null;
            float bestArea = float.MaxValue;
            foreach (string spotId in _session.SpotIds)
            {
                if (_session.GetSpotState(spotId) == SpotState.Unseen)
                {
                    continue;
                }

                Rect? rect = GetSpotScreenRect(spotId);
                if (rect == null || !rect.Value.Contains(screenPosition))
                {
                    continue;
                }

                float area = rect.Value.width * rect.Value.height;
                if (area < bestArea)
                {
                    bestArea = area;
                    best = spotId;
                }
            }

            return best;
        }

        private Camera ViewCamera() => _stage != null ? _stage.Camera : null;

        private void Hide()
        {
            _hoveredSpotId = null;
            _exitClickArmed = false;
            _openCount++;
            _closeTime = -1f;
            _backdropShown = 1f;
            SetGraphicAlpha(_backdrop, _backdropColor, 1f);
            SetGraphicAlpha(_dim, _dimColor, 1f);
            foreach (CanvasGroup group in _chrome)
            {
                if (group != null)
                {
                    group.alpha = 1f;
                }
            }

            _chrome.Clear();
            if (_backdrop != null)
            {
                _backdrop.enabled = false;
                _backdrop.texture = null;
            }

            if (Application.isPlaying)
            {
                ReleaseBackdrop();
            }

            if (_screenGroup != null)
            {
                _screenGroup.alpha = 1f;
                _screenGroup.blocksRaycasts = _screenBlocksRaycasts;
            }

            ClearWidgets();
            if (_root != null)
            {
                _root.SetActive(false);
            }
        }

        private void ClearWidgets()
        {
            foreach (SpotWidget widget in _widgets.Values)
            {
                if (widget.Rect == null)
                {
                    continue;
                }

                if (Application.isPlaying)
                {
                    Destroy(widget.Rect.gameObject);
                }
                else
                {
                    DestroyImmediate(widget.Rect.gameObject); // EditMode tests
                }
            }

            _widgets.Clear();
        }

        private void Unbind()
        {
            if (_session == null)
            {
                return;
            }

            _session.Started -= OnStarted;
            _session.SpotStateChanged -= OnSpotChanged;
            _session.HoldProgressChanged -= OnHoldChanged;
            _session.RemainingAttemptsChanged -= OnAttemptsChanged;
            _session.SpotCompleted -= OnSpotCompleted;
            _session.Exited -= OnExited;
            _session = null;
        }

        private static Image FindFill(RectTransform spot)
        {
            Transform fill = spot.Find("Fill");
            return fill != null ? fill.GetComponent<Image>() : null;
        }

        private static void Enable(InputActionReference reference)
        {
            if (reference != null && reference.action != null && !reference.action.enabled)
            {
                reference.action.Enable();
            }
        }

        private readonly struct SpotWidget
        {
            public SpotWidget(RectTransform rect, Image frame, Image fill)
            {
                Rect = rect;
                Frame = frame;
                Fill = fill;
            }

            public RectTransform Rect { get; }

            public Image Frame { get; }

            public Image Fill { get; }
        }
    }
}
