using System;
using System.Collections;
using System.Collections.Generic;
using CongQuaExpress.Systems;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace CongQuaExpress.UI
{
    /// <summary>
    /// Screen of the photo mini game (DL-507, DL-514; UI skin user 2026-12-13, mockup v2 in fe-experiment/work/minigame_ui; values PROPOSED).
    /// Builds its own UI in code under the RectTransform it sits on (a full-screen child of a Screen Space canvas), with the shared
    /// <see cref="MinigameFrame"/>: blurred train behind a navy dim, the "CHỤP ẢNH" chip, three camera tokens, an instruction card before
    /// each shot (Quỳnh Anh's face, one short line, one short hint, "Bắt đầu"), a stamp after each shot and a result card at the end.
    /// <list type="bullet">
    /// <item>The viewfinder: the carriage window (<see cref="PhotoMinigameArt.Background"/>) with Quỳnh Anh posing in front
    /// (<see cref="PhotoMinigameArt.Girl"/>), 4 cream corner marks, a faint rule-of-thirds grid and a blinking dot.</item>
    /// <item>Shot 1 (<see cref="PhotoShotKind.Focus"/>): the blur of <see cref="PhotoFocusModel"/> is drawn as ghost copies of her picture
    /// plus a shake; the corner marks turn amber and pop while sharp. A left click shoots.</item>
    /// <item>Shot 2 (<see cref="PhotoShotKind.Track"/>): her face moves up and down in a lane on the right; holding the left mouse button
    /// lifts the frame, releasing lets it fall (DL-515, DL-516); the bar fills while she is inside; the timer pill counts down.</item>
    /// <item>Shot 3 (<see cref="PhotoShotKind.Align"/>): a faint white ring wanders; the player's amber ring follows the mouse; a left click
    /// shoots.</item>
    /// <item>After each shot: a white flash and the stamp "NÉT!" (amber) / "NHÒE…" (coral). After the last one the result card; a click
    /// closes the screen.</item>
    /// <item><see cref="ShowSelfie"/>: the selfie (<see cref="PhotoMinigameArt.Selfie"/>) framed like a post; a click closes it.</item>
    /// </list>
    /// Empty art slots fall back to the old code-drawn placeholders. Input: mouse only (DL-516), New Input System <see cref="Mouse.current"/>.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class PhotoMinigameView : MonoBehaviour, IPhotoMinigameView
    {
        private const string Title = "CHỤP ẢNH";
        private const string GirlName = "Quỳnh Anh";
        // One short line + one short hint per shot (user 2026-12-13: "text hơi nhiều"; wording PROPOSED).
        private static readonly string[] IntroLines = { "“Chụp giúp mình tấm nha!”", "“Tàu lắc quá, giữ chắc nha!”", "“Tấm cuối, lấy nét vào mình!”" };
        private static readonly string[] IntroHints = { "Bấm khi khung sáng", "Giữ chuột để nâng khung", "Rê vòng vào tâm rồi bấm" };
        private static readonly string[] PlayHints = { "Bấm khi khung sáng", "Giữ để nâng khung", "Rê vòng vào tâm" };
        private const string SelfieTime = "vừa xong";
        private const string SelfieCaption = "thợ chụp đại tài";

        [Header("Feel (PROPOSED)")]
        [SerializeField] private float _maxGhostOffset = 26f;
        [SerializeField] private float _maxShake = 18f;
        [SerializeField] private float _shotPause = 0.9f;
        [SerializeField] private float _inputDelay = 0.35f;

        private static readonly Color Faint = new Color(1f, 1f, 1f, 0.55f);
        private static readonly Color RecRed = new Color(0.92f, 0.33f, 0.31f);

        // Viewfinder geometry (canvas units, 1920 × 1080 reference).
        private static readonly Vector2 FinderSize = new Vector2(1300f, 800f);
        private const float FinderY = -20f;
        private const float LaneX = 515f;
        private const float LaneHalfHeight = 230f;
        /// <summary>Face disc of shot 2 (px).</summary>
        private const float IconSize = 92f;
        /// <summary>Visible frame height of shot 2 at the model's default band: band (2 × 0.2 × lane) + one face.</summary>
        private const float FrameBand = 2f * PhotoTrackModel.DefaultFrameHalfHeight * LaneHalfHeight + IconSize;
        private const float AlignHalfWidth = 400f;
        private const float AlignHalfHeight = 250f;

        private static Sprite _girlSprite;
        private static Sprite _playerSprite;
        private static Sprite _cornerSprite;
        private static Sprite _ringSprite;
        private static Sprite _discSprite;
        private static Sprite _roundedSprite;

        private MinigameFrameArt _frameArt = new MinigameFrameArt();
        private PhotoMinigameArt _art = new PhotoMinigameArt();
        private TMP_FontAsset _font;

        private RectTransform _root;
        private MinigameFrame _frame;
        private MinigameFrame.IntroCard _introCard;
        private MinigameFrame.Stamp _stamp;
        private MinigameFrame.ResultCard _result;
        private MinigameFrame.HintPill _hint;
        private TMP_Text _timer;
        private List<Image> _tokens;
        private readonly List<bool> _shotSharp = new List<bool>();

        private RectTransform _subject;
        private Image _girl;
        private readonly List<Image> _ghosts = new List<Image>();
        private Image _flash;
        private Image _rec;

        // Shot 1.
        private GameObject _focusScene;
        private readonly List<Image> _corners = new List<Image>();
        private RectTransform _cornerBox;
        private Image _focusFill;
        private float _sharpAge = -1f;

        // Shot 2.
        private GameObject _trackScene;
        private RectTransform _icon;
        private RectTransform _frameRect;
        private Image _frameImage;
        private Image _trackFill;

        // Shot 3.
        private GameObject _alignScene;
        private RectTransform _alignArea;
        private RectTransform _target;
        private RectTransform _reticle;
        private readonly List<Image> _alignMarks = new List<Image>();

        // Selfie.
        private RectTransform _selfieRoot;
        private MinigameFrame _selfieFrame;
        private RectTransform _selfieCard;
        private float _selfieAge;

        private PhotoShootSession _session;
        private Action<int> _finished;
        private PhotoShotKind _shownKind;
        private bool _showing;
        private bool _resultOpen;
        private bool _closeNextFrame;
        private float _pause;
        private float _wait;
        private float _flashTime;
        private Action _selfieClosed;
        private bool _selfieOpen;
        private bool _selfieCloseNextFrame;

        public bool IsPlaying => _session != null;

        public bool IsShowingSelfie => _selfieOpen;

        /// <summary>Creates the view as a full-screen child of <paramref name="parent"/> (the canvas of the dialogue box).</summary>
        public static PhotoMinigameView Create(Transform parent, MinigameFrameArt frameArt = null, PhotoMinigameArt art = null)
        {
            var go = new GameObject("PhotoMinigameView", typeof(RectTransform));
            go.layer = parent.gameObject.layer;
            go.SetActive(false);
            var rect = (RectTransform)go.transform;
            rect.SetParent(parent, false);
            Stretch(rect);
            rect.SetAsLastSibling();
            PhotoMinigameView view = go.AddComponent<PhotoMinigameView>();
            view._frameArt = frameArt ?? new MinigameFrameArt();
            view._art = art ?? new PhotoMinigameArt();
            go.SetActive(true);
            return view;
        }

        public void Play(PhotoShootSession session, Action<int> finished)
        {
            Build();
            _session = session ?? throw new ArgumentNullException(nameof(session));
            _finished = finished;
            _pause = 0f;
            _flashTime = 0f;
            _wait = _inputDelay;
            _resultOpen = false;
            _closeNextFrame = false;
            _shotSharp.Clear();
            transform.SetAsLastSibling();
            _selfieRoot.gameObject.SetActive(false);
            _stamp.Hide();
            _result.Hide();
            _hint.Hide();
            RefreshTokens();
            _showing = false;
            StartCoroutine(OpenAfterSnapshot(_frame, () =>
            {
                _root.gameObject.SetActive(true);
                _showing = true;
                ShowIntro(_session.CurrentKind);
                Refresh();
            }));
        }

        public void ShowSelfie(Action closed)
        {
            Build();
            _selfieClosed = closed;
            _selfieOpen = true;
            _selfieCloseNextFrame = false;
            _wait = Mathf.Max(_inputDelay, 0.6f);
            transform.SetAsLastSibling();
            _root.gameObject.SetActive(false);
            StartCoroutine(OpenAfterSnapshot(_selfieFrame, () =>
            {
                _selfieAge = 0f;
                _selfieRoot.gameObject.SetActive(true);
            }));
        }

        public void Stop()
        {
            StopAllCoroutines();
            _session = null;
            _finished = null;
            _showing = false;
            _resultOpen = false;
            _selfieOpen = false;
            _selfieCloseNextFrame = false;
            _selfieClosed = null;
            if (_root != null && _introCard != null)
            {
                _introCard.Hide();
                _root.gameObject.SetActive(false);
                _selfieRoot.gameObject.SetActive(false);
                _frame.ReleaseBackdrop();
                _selfieFrame.ReleaseBackdrop();
            }
        }

        /// <summary>Same as a left click on shots 1 and 3; for tools and tests.</summary>
        public void Shoot()
        {
            if (_session == null || !_showing || _resultOpen || _introCard.IsOpen || _pause > 0f || !_session.CanShoot)
            {
                return;
            }

            int index = _session.ShotsTaken;
            bool sharp = _session.TakeShot();
            OnShot(index, sharp);
        }

        /// <summary>Same as a click on "Bắt đầu" of the instruction card; for tools and tests.</summary>
        public void StartShot() => _introCard?.Start();

        /// <summary>Closes the selfie (same as a click on it); for tools and tests.</summary>
        public void CloseSelfie()
        {
            if (!_selfieOpen)
            {
                return;
            }

            _selfieOpen = false;
            _selfieRoot.gameObject.SetActive(false);
            _selfieFrame.ReleaseBackdrop();
            Action closed = _selfieClosed;
            _selfieClosed = null;
            closed?.Invoke();
        }

        private void Awake() => Build();

        private void OnDestroy()
        {
            _frame?.ReleaseBackdrop();
            _selfieFrame?.ReleaseBackdrop();
        }

        private IEnumerator OpenAfterSnapshot(MinigameFrame frame, Action open)
        {
            yield return frame.CaptureBackdrop();
            open();
        }

        private void Update()
        {
            float dt = Time.deltaTime;
            _wait = Mathf.Max(0f, _wait - dt);
            if (_selfieOpen)
            {
                TickSelfie(dt);
                // Closed one frame after the click, so the same click does not also reach the train (gameplay resumes after it).
                if (_selfieCloseNextFrame)
                {
                    CloseSelfie();
                }
                else if (_wait <= 0f && _selfieRoot.gameObject.activeSelf && ShootPressed())
                {
                    _selfieCloseNextFrame = true;
                }

                return;
            }

            if (_session == null || !_showing)
            {
                return;
            }

            _introCard.Tick(dt);
            _stamp.Tick(dt);
            _result.Tick(dt);
            _flashTime = Mathf.Max(0f, _flashTime - dt);

            if (_resultOpen)
            {
                if (_closeNextFrame)
                {
                    Finish();
                    return;
                }

                if (_wait <= 0f && ShootPressed())
                {
                    _closeNextFrame = true;
                }
            }
            else if (_introCard.IsOpen)
            {
                // Nothing moves until "Bắt đầu".
            }
            else if (_pause > 0f)
            {
                _pause -= dt;
                if (_pause <= 0f)
                {
                    if (_session.IsFinished)
                    {
                        ShowResult();
                    }
                    else
                    {
                        ShowIntro(_session.CurrentKind);
                    }
                }
            }
            else if (_session.Advance(dt, _shownKind == PhotoShotKind.Track ? new Vector2(0f, _wait <= 0f && HoldUp() ? 1f : 0f) : ReadAim(),
                         out bool sharp))
            {
                OnShot(_session.ShotsTaken - 1, sharp);
            }
            else if (_wait <= 0f && ShootPressed())
            {
                Shoot();
            }

            Refresh();
        }

        private static bool ShootPressed()
        {
            Mouse mouse = Mouse.current;
            return mouse != null && mouse.leftButton.wasPressedThisFrame;
        }

        /// <summary>Shot 2's one button (DL-515, DL-516): the left mouse button held.</summary>
        private static bool HoldUp()
        {
            Mouse mouse = Mouse.current;
            return mouse != null && mouse.leftButton.isPressed;
        }

        /// <summary>Shot 3 (DL-516): where the mouse points, in the align model's −1 … 1 box; the reticle stays put without a mouse.</summary>
        private Vector2 ReadAim()
        {
            Mouse mouse = Mouse.current;
            if (mouse == null || _alignArea == null)
            {
                return _session.Align.Reticle;
            }

            Canvas canvas = GetComponentInParent<Canvas>();
            Camera eventCamera = canvas == null || canvas.rootCanvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : canvas.rootCanvas.worldCamera;
            if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(_alignArea, mouse.position.ReadValue(), eventCamera, out Vector2 local))
            {
                return _session.Align.Reticle;
            }

            Vector2 centre = _alignArea.rect.center;
            return new Vector2((local.x - centre.x) / AlignHalfWidth, (local.y - centre.y) / AlignHalfHeight);
        }

        private void ShowIntro(PhotoShotKind kind)
        {
            EnterStage(kind);
            int i = (int)kind;
            _hint.Hide();
            _introCard.Show("ẢNH " + (i + 1), Face(), FaceCrop(), GirlName, IntroLines[i], IntroHints[i], () =>
            {
                _wait = Mathf.Max(_wait, _inputDelay);
                _hint.Show(PlayHints[i]);
            });
        }

        private void OnShot(int index, bool sharp)
        {
            _flashTime = 0.18f;
            _pause = _shotPause;
            _shotSharp.Add(sharp);
            RefreshTokens();
            _hint.Hide();
            _stamp.Show(sharp ? "NÉT!" : "NHÒE…", sharp, _shotPause - 0.15f, sharp ? -6f : 5f);
        }

        private void ShowResult()
        {
            int sharp = _session.SharpShots;
            string banner = sharp == PhotoShootSession.ShotCount ? "HOÀN HẢO!" : sharp > 0 ? "XONG!" : "NHÒE HẾT…";
            _result.Show(banner, sharp > 0, _shotSharp, _frameArt.TokenCameraOn, _frameArt.TokenCameraOff);
            _resultOpen = true;
            _closeNextFrame = false;
            _wait = 0.6f;
        }

        private void RefreshTokens()
        {
            for (int i = 0; i < _tokens.Count; i++)
            {
                bool taken = i < _shotSharp.Count;
                bool lit = taken && _shotSharp[i];
                _tokens[i].sprite = lit ? _frameArt.TokenCameraOn : _frameArt.TokenCameraOff;
                _tokens[i].color = _tokens[i].sprite == null ? (lit ? MinigameFrame.Amber : Faint) : taken && !lit ? new Color(1f, 0.6f, 0.58f, 1f) : Color.white;
            }
        }

        private void EnterStage(PhotoShotKind kind)
        {
            _shownKind = kind;
            _wait = Mathf.Max(_wait, _inputDelay);
            _sharpAge = -1f;
            _focusScene.SetActive(kind == PhotoShotKind.Focus);
            _trackScene.SetActive(kind == PhotoShotKind.Track);
            _alignScene.SetActive(kind == PhotoShotKind.Align);
            _timer.transform.parent.gameObject.SetActive(kind == PhotoShotKind.Track);
        }

        private void Finish()
        {
            int sharp = _session.SharpShots;
            Action<int> finished = _finished;
            Stop();
            finished?.Invoke(sharp);
        }

        private void Refresh()
        {
            if (_session == null)
            {
                return;
            }

            float time = _session.Focus.Time + _session.Track.Time + _session.Align.Time;
            Vector2 bob = new Vector2(0f, Mathf.Sin(time * 2f) * 4f);
            Vector2 home = SubjectHome();
            switch (_shownKind)
            {
                case PhotoShotKind.Focus:
                {
                    PhotoFocusModel focus = _session.Focus;
                    SetSubject(focus.Blur, 1f);
                    _subject.anchoredPosition = home + new Vector2(focus.ShakeX, focus.ShakeY) * _maxShake + bob;
                    bool sharp = focus.IsSharp;
                    if (sharp && _sharpAge < 0f)
                    {
                        _sharpAge = 0f;
                    }
                    else if (!sharp)
                    {
                        _sharpAge = -1f;
                    }

                    if (_sharpAge >= 0f)
                    {
                        _sharpAge += Time.deltaTime;
                    }

                    float pop = _sharpAge >= 0f ? 1f + 0.08f * Mathf.Sin(Mathf.Clamp01(_sharpAge / 0.18f) * Mathf.PI) : 1f;
                    _cornerBox.localScale = Vector3.one * pop;
                    foreach (Image corner in _corners)
                    {
                        corner.color = sharp ? MinigameFrame.Amber : MinigameFrame.Cream;
                    }

                    ((RectTransform)_focusFill.transform).anchorMax = new Vector2(Mathf.Max(0.02f, 1f - focus.Blur), 1f);
                    _focusFill.color = sharp ? MinigameFrame.Amber : new Color(1f, 0.95f, 0.9f, 0.6f);
                    break;
                }

                case PhotoShotKind.Track:
                {
                    PhotoTrackModel track = _session.Track;
                    SetSubject(0.8f, 0.45f);
                    _subject.anchoredPosition = home + bob;
                    _icon.anchoredPosition = new Vector2(0f, track.IconY * LaneHalfHeight);
                    _frameRect.anchoredPosition = new Vector2(0f, track.FrameY * LaneHalfHeight);
                    _frameRect.sizeDelta = new Vector2(_frameRect.sizeDelta.x, track.FrameHalfHeight * 2f * LaneHalfHeight + IconSize + 36f);
                    _frameImage.color = track.IconInFrame ? MinigameFrame.Amber : MinigameFrame.Cream;
                    ((RectTransform)_trackFill.transform).anchorMax = new Vector2(Mathf.Max(0.02f, track.Fill), 1f);
                    int seconds = Mathf.CeilToInt(Mathf.Max(0f, track.TimeLeft));
                    _timer.text = $"0:{seconds:00}";
                    _timer.color = track.TimeLeft < 2f ? MinigameFrame.Coral : MinigameFrame.Cream;
                    break;
                }

                default:
                {
                    PhotoAlignModel align = _session.Align;
                    SetSubject(Mathf.Clamp01(align.Distance / 0.6f), 1f);
                    _subject.anchoredPosition = home + bob;
                    _target.anchoredPosition = Scale(align.Target);
                    _reticle.anchoredPosition = Scale(align.Reticle);
                    _alignMarks[0].color = align.IsAligned ? MinigameFrame.Amber : Faint;
                    _alignMarks[1].color = align.IsAligned ? MinigameFrame.Amber : Faint;
                    break;
                }
            }

            _rec.color = new Color(RecRed.r, RecRed.g, RecRed.b, Mathf.Repeat(time, 1.2f) < 0.7f ? 1f : 0.25f);
            _flash.color = new Color(1f, 1f, 1f, Mathf.Clamp01(_flashTime / 0.18f) * 0.9f);
        }

        /// <summary>Her face for the discs: a square of the posing picture (pixels from its top-left), else the day-end avatar.</summary>
        private static readonly Rect GirlFaceCrop = new Rect(45f, 40f, 360f, 360f);

        private Sprite Face() => _art.Girl != null ? _art.Girl : _art.Avatar != null ? _art.Avatar : GirlSprite();

        private Rect FaceCrop() => _art.Girl != null ? GirlFaceCrop : Rect.zero;

        private static Vector2 Scale(Vector2 point) => new Vector2(point.x * AlignHalfWidth, point.y * AlignHalfHeight);

        /// <summary>Where her picture rests: head near the top of the viewfinder, cut below the knees (real art) or centred (placeholder).</summary>
        private Vector2 SubjectHome() => _art.Girl != null ? new Vector2(-40f, -215f) : Vector2.zero;

        /// <summary>Draws her picture with a blur (0 sharp … 1 very blurry) and an overall opacity.</summary>
        private void SetSubject(float blur, float alpha)
        {
            float d = blur * _maxGhostOffset;
            Vector2[] directions = { new Vector2(1f, 0.3f), new Vector2(-1f, -0.3f), new Vector2(0.4f, 1f), new Vector2(-0.4f, -1f) };
            for (int i = 0; i < _ghosts.Count; i++)
            {
                ((RectTransform)_ghosts[i].transform).anchoredPosition = directions[i] * d;
                _ghosts[i].color = new Color(1f, 1f, 1f, 0.32f * Mathf.Clamp01(blur * 3f) * alpha);
            }

            _girl.color = new Color(1f, 1f, 1f, Mathf.Lerp(1f, 0.45f, blur) * alpha);
        }

        private void TickSelfie(float dt)
        {
            if (_selfieCard == null || !_selfieRoot.gameObject.activeSelf)
            {
                return;
            }

            _selfieAge += dt;
            float k = Mathf.Clamp01(_selfieAge / 0.3f);
            _selfieCard.anchoredPosition = new Vector2(0f, Mathf.Lerp(-40f, 0f, MinigameFrame.BackOut(k)));
        }

        // ---------- UI construction ----------

        private void Build()
        {
            if (_root != null)
            {
                return;
            }

            Canvas canvas = GetComponentInParent<Canvas>();
            TMP_Text fontSource = canvas != null ? canvas.rootCanvas.GetComponentInChildren<TMP_Text>(true) : null;
            _font = fontSource != null ? fontSource.font : null;

            _root = Stretch(NewRect("Root", transform));
            _frame = new MinigameFrame(_root, _frameArt, _font);
            _frame.BuildBackdrop();

            BuildViewfinder();

            float right = _frame.BuildTitle(Title, _frameArt.IconCamera);
            _tokens = _frame.BuildTokens(right, PhotoShootSession.ShotCount, _frameArt.TokenCameraOff, new Vector2(48f, 37f), 14f);
            _timer = _frame.BuildTimer();
            _hint = _frame.BuildHint();
            _stamp = _frame.BuildStamp();
            _introCard = _frame.BuildIntroCard();
            _result = _frame.BuildResult();

            BuildSelfie();

            _root.gameObject.SetActive(false);
            _selfieRoot.gameObject.SetActive(false);
        }

        private void BuildViewfinder()
        {
            // Bezel: the kit panel a little larger than the viewfinder; the viewfinder clips to a rounded rectangle.
            RectTransform bezel = MinigameFrame.Place(NewRect("Bezel", _root), new Vector2(0.5f, 0.5f), new Vector2(0f, FinderY),
                FinderSize + new Vector2(28f + 56f, 28f + 56f), new Vector2(0.5f, 0.5f));
            _frame.Sliced(bezel, _frameArt.Panel, MinigameFrame.Navy);

            RectTransform finder = MinigameFrame.Place(NewRect("Viewfinder", _root), new Vector2(0.5f, 0.5f), new Vector2(0f, FinderY), FinderSize,
                new Vector2(0.5f, 0.5f));
            Image clip = _frame.Img(finder, _frameArt.Round, new Color(0.18f, 0.2f, 0.24f));
            clip.type = _frameArt.Round != null ? Image.Type.Sliced : Image.Type.Simple;
            clip.pixelsPerUnitMultiplier = 0.6f;
            finder.gameObject.AddComponent<Mask>().showMaskGraphic = true;

            if (_art.Background != null)
            {
                RectTransform back = Stretch(NewRect("Background", finder));
                _frame.Img(back, _art.Background, Color.white);
                var fitter = back.gameObject.AddComponent<AspectRatioFitter>();
                fitter.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent;
                fitter.aspectRatio = _art.Background.rect.width / _art.Background.rect.height;
            }
            else
            {
                _frame.Img(MinigameFrame.Place(NewRect("Window", finder), new Vector2(0.5f, 0.5f), new Vector2(0f, 90f), new Vector2(1400f, 300f),
                    new Vector2(0.5f, 0.5f)), null, new Color(0.62f, 0.82f, 0.96f));
            }

            Sprite girlSprite = _art.Girl != null ? _art.Girl : GirlSprite();
            Vector2 subjectSize = _art.Girl != null ? new Vector2(380f, 380f * _art.Girl.rect.height / _art.Girl.rect.width) : new Vector2(330f, 420f);
            _subject = MinigameFrame.Place(NewRect("Subject", finder), new Vector2(0.5f, 0.5f), SubjectHome(), subjectSize, new Vector2(0.5f, 0.5f));
            for (int i = 0; i < 4; i++)
            {
                Image ghost = _frame.Img(Stretch(NewRect("Ghost " + i, _subject)), girlSprite, Color.white);
                ghost.preserveAspect = true;
                _ghosts.Add(ghost);
            }

            _girl = _frame.Img(Stretch(NewRect("Girl", _subject)), girlSprite, Color.white);
            _girl.preserveAspect = true;

            // Camera screen marks: rule-of-thirds grid and the blinking dot.
            for (int i = -1; i <= 1; i += 2)
            {
                _frame.Img(MinigameFrame.Place(NewRect("GridV", finder), new Vector2(0.5f, 0.5f), new Vector2(i * FinderSize.x / 6f, 0f),
                    new Vector2(2f, FinderSize.y), new Vector2(0.5f, 0.5f)), null, new Color(1f, 1f, 1f, 0.12f));
                _frame.Img(MinigameFrame.Place(NewRect("GridH", finder), new Vector2(0.5f, 0.5f), new Vector2(0f, i * FinderSize.y / 6f),
                    new Vector2(FinderSize.x, 2f), new Vector2(0.5f, 0.5f)), null, new Color(1f, 1f, 1f, 0.12f));
            }

            _rec = _frame.Img(MinigameFrame.Place(NewRect("Rec", finder), new Vector2(0f, 1f), new Vector2(46f, -42f), new Vector2(20f, 20f),
                new Vector2(0.5f, 0.5f)), DiscSprite(), RecRed);
            _rec.color = RecRed;

            BuildFocusStage(finder);
            BuildTrackStage(finder);
            BuildAlignStage(finder);

            _flash = _frame.Img(Stretch(NewRect("Flash", finder)), null, Color.clear);
        }

        private void BuildFocusStage(RectTransform finder)
        {
            RectTransform scene = Stretch(NewRect("FocusScene", finder));
            _focusScene = scene.gameObject;
            _cornerBox = MinigameFrame.Place(NewRect("Corners", scene), new Vector2(0.5f, 0.5f), new Vector2(-40f, 150f), new Vector2(380f, 400f),
                new Vector2(0.5f, 0.5f));
            Vector2[] anchors = { new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(1f, 0f), new Vector2(0f, 0f) };
            for (int i = 0; i < 4; i++)
            {
                RectTransform corner = MinigameFrame.Place(NewRect("Corner " + i, _cornerBox), anchors[i], Vector2.zero, new Vector2(64f, 64f),
                    new Vector2(0.5f, 0.5f));
                corner.localEulerAngles = new Vector3(0f, 0f, -90f * i);
                _corners.Add(_frame.Img(corner, CornerSprite(), MinigameFrame.Cream));
                _corners[i].color = MinigameFrame.Cream;
            }

            _focusFill = BuildBar(scene, "FocusBar", out RectTransform bar);
            RectTransform mark = MinigameFrame.Place(NewRect("SharpMark", bar), new Vector2(0.5f, 0.5f),
                new Vector2(210f * (1f - 2f * PhotoFocusModel.DefaultSharpThreshold), 0f), new Vector2(4f, 30f), new Vector2(0.5f, 0.5f));
            _frame.Img(mark, null, MinigameFrame.Cream);
        }

        /// <summary>A thin rounded bar at the bottom of the viewfinder (420 × 16); returns the fill (anchorMax.x = 0 … 1).</summary>
        private Image BuildBar(RectTransform scene, string name, out RectTransform bar)
        {
            bar = MinigameFrame.Place(NewRect(name, scene), new Vector2(0.5f, 0f), new Vector2(0f, 46f), new Vector2(420f, 16f), new Vector2(0.5f, 0.5f));
            Image back = _frame.Img(bar, _frameArt.Round, new Color(0.1f, 0.12f, 0.3f, 0.6f));
            back.type = _frameArt.Round != null ? Image.Type.Sliced : Image.Type.Simple;
            back.color = new Color(0.1f, 0.12f, 0.3f, 0.6f);
            back.pixelsPerUnitMultiplier = 6f;
            RectTransform fillRect = NewRect("Fill", bar);
            fillRect.anchorMin = Vector2.zero;
            fillRect.anchorMax = new Vector2(0f, 1f);
            fillRect.offsetMin = fillRect.offsetMax = Vector2.zero;
            Image fill = _frame.Img(fillRect, _frameArt.Round, MinigameFrame.Amber);
            fill.type = _frameArt.Round != null ? Image.Type.Sliced : Image.Type.Simple;
            fill.color = MinigameFrame.Amber;
            fill.pixelsPerUnitMultiplier = 6f;
            return fill;
        }

        private void BuildTrackStage(RectTransform finder)
        {
            RectTransform scene = Stretch(NewRect("TrackScene", finder));
            _trackScene = scene.gameObject;
            RectTransform lane = MinigameFrame.Place(NewRect("Lane", scene), new Vector2(0.5f, 0.5f), new Vector2(LaneX, 20f),
                new Vector2(150f, LaneHalfHeight * 2f + FrameBand + 2f * 18f), new Vector2(0.5f, 0.5f));
            Image laneImage = _frame.Img(lane, _frameArt.Round, new Color(0.1f, 0.12f, 0.3f, 0.45f));
            laneImage.type = _frameArt.Round != null ? Image.Type.Sliced : Image.Type.Simple;
            laneImage.color = new Color(0.1f, 0.12f, 0.3f, 0.45f);

            RectTransform track = MinigameFrame.Place(NewRect("Track", lane), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(150f, LaneHalfHeight * 2f),
                new Vector2(0.5f, 0.5f));
            _icon = MinigameFrame.Place(_frame.Portrait("Icon", track, IconSize, Face(), FaceCrop()), new Vector2(0.5f, 0.5f), Vector2.zero,
                new Vector2(IconSize, IconSize),
                new Vector2(0.5f, 0.5f));

            // The frame (user fix pass 2026-12-13, Fix2.png: it read as a thin halo above her face): a crisp cream capsule 128 px wide
            // around the face, as tall as the "in frame" band plus one face, so the face sits fully inside it exactly when it counts.
            // Drawn behind the face disc.
            _frameRect = MinigameFrame.Place(NewRect("Frame", track), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(128f + 36f, 100f),
                new Vector2(0.5f, 0.5f));
            _frameRect.SetAsFirstSibling();
            _frameImage = _frame.Img(_frameRect, _frameArt.PillOutline, Color.white);
            _frameImage.type = _frameArt.PillOutline != null ? Image.Type.Sliced : Image.Type.Simple;

            _trackFill = BuildBar(scene, "FillBar", out _);
        }

        private void BuildAlignStage(RectTransform finder)
        {
            RectTransform scene = Stretch(NewRect("AlignScene", finder));
            _alignScene = scene.gameObject;
            _alignArea = scene;
            _target = MinigameFrame.Place(NewRect("Target", scene), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(120f, 120f), new Vector2(0.5f, 0.5f));
            _alignMarks.Add(_frame.Img(Stretch(NewRect("Ring", _target)), RingSprite(), Faint));
            _reticle = MinigameFrame.Place(NewRect("Reticle", scene), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(120f, 120f), new Vector2(0.5f, 0.5f));
            _alignMarks.Add(_frame.Img(Stretch(NewRect("Ring", _reticle)), RingSprite(), Faint));
            _frame.Img(MinigameFrame.Place(NewRect("PlusH", _reticle), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(26f, 4f), new Vector2(0.5f, 0.5f)),
                null, MinigameFrame.Amber);
            _frame.Img(MinigameFrame.Place(NewRect("PlusV", _reticle), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(4f, 26f), new Vector2(0.5f, 0.5f)),
                null, MinigameFrame.Amber);
            foreach (Image mark in _alignMarks)
            {
                mark.color = Faint;
            }
        }

        /// <summary>The post: the selfie in a rounded frame on a kit panel, the poster line, the caption with a heart, "Đóng" with the mouse.</summary>
        private void BuildSelfie()
        {
            _selfieRoot = Stretch(NewRect("Selfie", transform));
            _selfieFrame = new MinigameFrame(_selfieRoot, _frameArt, _font);
            _selfieFrame.BuildBackdrop();
            MinigameFrame f = _selfieFrame;

            _selfieCard = MinigameFrame.Place(NewRect("Card", _selfieRoot), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(700f + 56f, 720f + 56f),
                new Vector2(0.5f, 0.5f));
            f.Sliced(_selfieCard, _frameArt.Panel, MinigameFrame.Navy);

            // Poster line on top: avatar, name, time.
            MinigameFrame.Place(f.Portrait("Avatar", _selfieCard, 64f, Face(), FaceCrop()), new Vector2(0f, 1f), new Vector2(28f + 66f, -28f - 58f),
                new Vector2(64f, 64f), new Vector2(0.5f, 0.5f));
            TMP_Text name = f.Text(MinigameFrame.Place(NewRect("Name", _selfieCard), new Vector2(0f, 1f), new Vector2(28f + 118f, -28f - 42f),
                new Vector2(300f, 40f), new Vector2(0f, 0.5f)), GirlName, 30f, MinigameFrame.Cream, true);
            name.alignment = TextAlignmentOptions.Left;
            TMP_Text time = f.Text(MinigameFrame.Place(NewRect("Time", _selfieCard), new Vector2(0f, 1f), new Vector2(28f + 118f, -28f - 76f),
                new Vector2(300f, 32f), new Vector2(0f, 0.5f)), SelfieTime, 22f, new Color(1f, 0.95f, 0.9f, 0.55f), false);
            time.alignment = TextAlignmentOptions.Left;

            // The photo.
            Vector2 photoSize = new Vector2(640f, 640f / 1.4526f);
            RectTransform photo = MinigameFrame.Place(NewRect("Photo", _selfieCard), new Vector2(0.5f, 1f), new Vector2(0f, -28f - 130f), photoSize,
                new Vector2(0.5f, 1f));
            Image photoMask = f.Img(photo, _frameArt.Round != null ? _frameArt.Round : RoundedSprite(), Color.white);
            photoMask.type = Image.Type.Sliced;
            photoMask.color = Color.white;
            photo.gameObject.AddComponent<Mask>().showMaskGraphic = true;
            if (_art.Selfie != null)
            {
                RectTransform picture = Stretch(NewRect("Picture", photo));
                f.Img(picture, _art.Selfie, Color.white);
                var fitter = picture.gameObject.AddComponent<AspectRatioFitter>();
                fitter.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent;
                fitter.aspectRatio = _art.Selfie.rect.width / _art.Selfie.rect.height;
            }
            else
            {
                f.Img(Stretch(NewRect("Wall", photo)), null, new Color(0.93f, 0.9f, 0.84f));
                Image player = f.Img(MinigameFrame.Place(NewRect("Player", photo), new Vector2(0.5f, 0.5f), new Vector2(120f, -20f), new Vector2(260f, 330f),
                    new Vector2(0.5f, 0.5f)), PlayerSprite(), Color.white);
                player.preserveAspect = true;
                Image girl = f.Img(MinigameFrame.Place(NewRect("Girl", photo), new Vector2(0.5f, 0.5f), new Vector2(-120f, -30f), new Vector2(250f, 320f),
                    new Vector2(0.5f, 0.5f)), GirlSprite(), Color.white);
                girl.preserveAspect = true;
            }

            // Caption with a heart under the photo.
            RectTransform heart = MinigameFrame.Place(NewRect("Heart", _selfieCard), new Vector2(0f, 1f),
                new Vector2(28f + 50f, -28f - 130f - photoSize.y - 52f), new Vector2(44f, 40f), new Vector2(0.5f, 0.5f));
            f.Img(heart, _frameArt.Heart, MinigameFrame.Coral).preserveAspect = true;
            TMP_Text caption = f.Text(MinigameFrame.Place(NewRect("Caption", _selfieCard), new Vector2(0f, 1f),
                new Vector2(28f + 88f, -28f - 130f - photoSize.y - 52f), new Vector2(520f, 44f), new Vector2(0f, 0.5f)), SelfieCaption, 30f,
                MinigameFrame.Cream, false);
            caption.alignment = TextAlignmentOptions.Left;

            // "Đóng" with the mouse icon, bottom right (a control icon always says what it does).
            Image mouse = f.Img(MinigameFrame.Place(NewRect("Mouse", _selfieCard), new Vector2(1f, 0f), new Vector2(-28f - 96f, 28f + 22f),
                new Vector2(18f, 24f), new Vector2(0.5f, 0f)), _frameArt.IconMouse, Color.white);
            mouse.preserveAspect = true;
            mouse.color = new Color(1f, 1f, 1f, 0.6f);
            TMP_Text close = f.Text(MinigameFrame.Place(NewRect("Close", _selfieCard), new Vector2(1f, 0f), new Vector2(-28f - 24f, 28f + 16f),
                new Vector2(60f, 34f), new Vector2(1f, 0f)), "Đóng", 22f, new Color(1f, 0.95f, 0.9f, 0.6f), false);
            close.alignment = TextAlignmentOptions.Right;
        }

        private static RectTransform NewRect(string name, Transform parent) => MinigameFrame.NewRect(name, parent);

        private static RectTransform Stretch(RectTransform rect) => MinigameFrame.Stretch(rect);

        // ---------- Placeholder art, drawn once in code until real art exists ----------

        /// <summary>An "L" corner (top-left) of the focus frame.</summary>
        private static Sprite CornerSprite()
        {
            if (_cornerSprite != null)
            {
                return _cornerSprite;
            }

            const int size = 32;
            var pixels = new Color32[size * size];
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    bool on = x < 6 || y >= size - 6;
                    pixels[y * size + x] = new Color32(255, 255, 255, (byte)(on ? 255 : 0));
                }
            }

            _cornerSprite = MakeSprite("PhotoCorner", size, size, pixels);
            return _cornerSprite;
        }

        /// <summary>A white ring (shot 3).</summary>
        private static Sprite RingSprite()
        {
            if (_ringSprite != null)
            {
                return _ringSprite;
            }

            const int size = 128;
            var pixels = new Color32[size * size];
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float d = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), new Vector2(64f, 64f));
                    float a = Mathf.Clamp01(5f - Mathf.Abs(d - 58f)) ;
                    pixels[y * size + x] = new Color32(255, 255, 255, (byte)(a * 255f));
                }
            }

            _ringSprite = MakeSprite("PhotoRing", size, size, pixels);
            return _ringSprite;
        }

        /// <summary>A filled white disc.</summary>
        private static Sprite DiscSprite()
        {
            if (_discSprite != null)
            {
                return _discSprite;
            }

            const int size = 64;
            var pixels = new Color32[size * size];
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float d = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), new Vector2(32f, 32f));
                    pixels[y * size + x] = new Color32(255, 255, 255, (byte)(Mathf.Clamp01(31f - d) * 255f));
                }
            }

            _discSprite = MakeSprite("PhotoDisc", size, size, pixels);
            return _discSprite;
        }

        /// <summary>A white rounded square with a 9-slice border (photo frame and caption bubble).</summary>
        internal static Sprite RoundedSprite()
        {
            if (_roundedSprite != null)
            {
                return _roundedSprite;
            }

            const int size = 128;
            const float radius = 40f;
            var pixels = new Color32[size * size];
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float d = RoundBox(new Vector2(x + 0.5f, y + 0.5f), new Vector2(64f, 64f), new Vector2(64f, 64f), radius);
                    pixels[y * size + x] = new Color32(255, 255, 255, (byte)(Mathf.Clamp01(0.5f - d) * 255f));
                }
            }

            var texture = new Texture2D(size, size, TextureFormat.RGBA32, false)
            {
                name = "PhotoRounded", hideFlags = HideFlags.DontSave, filterMode = FilterMode.Bilinear, wrapMode = TextureWrapMode.Clamp,
            };
            texture.SetPixels32(pixels);
            texture.Apply(false, true);
            _roundedSprite = Sprite.Create(texture, new Rect(0f, 0f, size, size), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect,
                new Vector4(48f, 48f, 48f, 48f));
            _roundedSprite.hideFlags = HideFlags.DontSave;
            return _roundedSprite;
        }

        /// <summary>
        /// Quỳnh Anh (DL-514): small, blonde shoulder-length hair, round glasses, a simple dreamy cream dress, a pink camera on a strap,
        /// posing with a "V".
        /// </summary>
        private static Sprite GirlSprite()
        {
            if (_girlSprite != null)
            {
                return _girlSprite;
            }

            const int w = 220;
            const int h = 280;
            var pixels = new Color32[w * h];
            Color hair = new Color(0.98f, 0.84f, 0.42f);
            Color hairShade = new Color(0.9f, 0.72f, 0.3f);
            Color skin = new Color(1f, 0.87f, 0.76f);
            Color dress = new Color(0.99f, 0.96f, 0.9f);
            Color ribbon = new Color(0.98f, 0.75f, 0.82f);
            Color camera = new Color(1f, 0.55f, 0.72f);
            Color lens = new Color(0.25f, 0.22f, 0.28f);
            Color glasses = new Color(0.35f, 0.25f, 0.22f);
            Color eye = new Color(0.15f, 0.1f, 0.1f);
            Color blush = new Color(1f, 0.62f, 0.66f);
            Color mouth = new Color(0.85f, 0.3f, 0.35f);

            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    var p = new Vector2(x + 0.5f, y + 0.5f);
                    Color c = Color.clear;

                    // Blonde hair behind, down to the shoulders.
                    if (Circle(p, new Vector2(110f, 180f), 60f) < 0f || RoundBox(p, new Vector2(110f, 140f), new Vector2(60f, 40f), 22f) < 0f)
                    {
                        c = hairShade;
                    }

                    // Simple dreamy dress with a pink ribbon at the waist.
                    if (RoundBox(p, new Vector2(110f, 42f), new Vector2(62f, 46f), 24f) < 0f)
                    {
                        c = dress;
                    }

                    if (Mathf.Abs(p.y - 30f) < 5f && Mathf.Abs(p.x - 110f) < 60f)
                    {
                        c = ribbon;
                    }

                    // Neck, then the camera strap and the pink camera on her chest.
                    if (RoundBox(p, new Vector2(110f, 98f), new Vector2(12f, 15f), 4f) < 0f)
                    {
                        c = skin;
                    }

                    if (Segment(p, new Vector2(94f, 98f), new Vector2(102f, 64f)) < 2f || Segment(p, new Vector2(126f, 98f), new Vector2(118f, 64f)) < 2f)
                    {
                        c = camera;
                    }

                    if (RoundBox(p, new Vector2(110f, 56f), new Vector2(22f, 15f), 5f) < 0f)
                    {
                        c = camera;
                    }

                    if (Circle(p, new Vector2(110f, 55f), 8f) < 0f)
                    {
                        c = lens;
                    }

                    // Raised hand making a "V" beside her face.
                    if (Segment(p, new Vector2(160f, 62f), new Vector2(174f, 146f)) < 8f)
                    {
                        c = skin;
                    }

                    if (Segment(p, new Vector2(174f, 146f), new Vector2(166f, 176f)) < 4f || Segment(p, new Vector2(174f, 146f), new Vector2(186f, 174f)) < 4f)
                    {
                        c = skin;
                    }

                    // Face.
                    if (Ellipse(p, new Vector2(110f, 166f), new Vector2(42f, 48f)) < 0f)
                    {
                        c = skin;
                    }

                    // Bangs and the side locks over the cheeks.
                    if (Circle(p, new Vector2(110f, 190f), 46f) < 0f && p.y > 194f + 8f * Mathf.Sin((p.x - 70f) * 0.11f))
                    {
                        c = hair;
                    }

                    if (RoundBox(p, new Vector2(70f, 150f), new Vector2(9f, 36f), 8f) < 0f || RoundBox(p, new Vector2(150f, 150f), new Vector2(9f, 36f), 8f) < 0f)
                    {
                        c = hair;
                    }

                    // Eyes (one winking), round glasses, blush and smile.
                    if (Circle(p, new Vector2(95f, 168f), 5f) < 0f || (Mathf.Abs(p.y - 168f) < 2f && Mathf.Abs(p.x - 125f) < 6f))
                    {
                        c = eye;
                    }

                    if (Mathf.Abs(Circle(p, new Vector2(95f, 168f), 13f)) < 1.8f || Mathf.Abs(Circle(p, new Vector2(125f, 168f), 13f)) < 1.8f
                        || (Mathf.Abs(p.y - 170f) < 1.5f && p.x > 107f && p.x < 113f))
                    {
                        c = glasses;
                    }

                    if (Circle(p, new Vector2(86f, 150f), 6f) < 0f || Circle(p, new Vector2(134f, 150f), 6f) < 0f)
                    {
                        c = Color.Lerp(skin, blush, 0.7f);
                    }

                    float smile = Mathf.Abs(Vector2.Distance(p, new Vector2(110f, 152f)) - 11f);
                    if (smile < 2f && p.y < 148f)
                    {
                        c = mouth;
                    }

                    pixels[y * w + x] = c;
                }
            }

            _girlSprite = MakeSprite("PhotoGirl", w, h, pixels);
            return _girlSprite;
        }

        /// <summary>The player in the selfie (placeholder look, PROPOSED): short dark hair, light blue shirt, a big smile.</summary>
        private static Sprite PlayerSprite()
        {
            if (_playerSprite != null)
            {
                return _playerSprite;
            }

            const int w = 220;
            const int h = 280;
            var pixels = new Color32[w * h];
            Color hair = new Color(0.16f, 0.12f, 0.1f);
            Color skin = new Color(0.98f, 0.82f, 0.68f);
            Color shirt = new Color(0.55f, 0.75f, 0.95f);
            Color eye = new Color(0.12f, 0.08f, 0.08f);
            Color mouth = new Color(0.8f, 0.3f, 0.32f);

            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    var p = new Vector2(x + 0.5f, y + 0.5f);
                    Color c = Color.clear;
                    if (RoundBox(p, new Vector2(110f, 46f), new Vector2(76f, 50f), 26f) < 0f)
                    {
                        c = shirt;
                    }

                    if (RoundBox(p, new Vector2(110f, 104f), new Vector2(14f, 16f), 4f) < 0f)
                    {
                        c = skin;
                    }

                    if (Ellipse(p, new Vector2(110f, 170f), new Vector2(46f, 52f)) < 0f)
                    {
                        c = skin;
                    }

                    if (Circle(p, new Vector2(110f, 192f), 50f) < 0f && p.y > 196f + 6f * Mathf.Sin(p.x * 0.3f))
                    {
                        c = hair;
                    }

                    if ((Mathf.Abs(p.y - 170f) < 2.5f && (Mathf.Abs(p.x - 94f) < 7f || Mathf.Abs(p.x - 126f) < 7f)))
                    {
                        c = eye;
                    }

                    if (Ellipse(p, new Vector2(110f, 146f), new Vector2(14f, 9f)) < 0f && p.y < 148f)
                    {
                        c = mouth;
                    }

                    pixels[y * w + x] = c;
                }
            }

            _playerSprite = MakeSprite("PhotoPlayer", w, h, pixels);
            return _playerSprite;
        }

        private static Sprite MakeSprite(string name, int w, int h, Color32[] pixels)
        {
            var texture = new Texture2D(w, h, TextureFormat.RGBA32, false)
            {
                name = name, hideFlags = HideFlags.DontSave, filterMode = FilterMode.Bilinear, wrapMode = TextureWrapMode.Clamp,
            };
            texture.SetPixels32(pixels);
            texture.Apply(false, true);
            Sprite sprite = Sprite.Create(texture, new Rect(0f, 0f, w, h), new Vector2(0.5f, 0.5f));
            sprite.hideFlags = HideFlags.DontSave;
            return sprite;
        }

        private static float Circle(Vector2 p, Vector2 c, float r) => Vector2.Distance(p, c) - r;

        private static float Ellipse(Vector2 p, Vector2 c, Vector2 r)
        {
            Vector2 q = new Vector2((p.x - c.x) / r.x, (p.y - c.y) / r.y);
            return q.magnitude - 1f;
        }

        private static float RoundBox(Vector2 p, Vector2 c, Vector2 half, float radius)
        {
            Vector2 q = new Vector2(Mathf.Abs(p.x - c.x), Mathf.Abs(p.y - c.y)) - half + new Vector2(radius, radius);
            return new Vector2(Mathf.Max(q.x, 0f), Mathf.Max(q.y, 0f)).magnitude + Mathf.Min(Mathf.Max(q.x, q.y), 0f) - radius;
        }

        private static float Segment(Vector2 p, Vector2 a, Vector2 b)
        {
            Vector2 ab = b - a;
            float t = Mathf.Clamp01(Vector2.Dot(p - a, ab) / ab.sqrMagnitude);
            return Vector2.Distance(p, a + ab * t);
        }
    }
}
