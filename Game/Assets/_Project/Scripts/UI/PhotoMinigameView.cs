using System;
using System.Collections.Generic;
using CongQuaExpress.Systems;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace CongQuaExpress.UI
{
    /// <summary>
    /// Greybox screen of the photo mini game (DL-507, DL-514; layout and art PROPOSED placeholders). Builds its own UI in code under the
    /// RectTransform it sits on (a full-screen child of a Screen Space canvas), so the scene needs no extra set-up.
    /// <list type="bullet">
    /// <item>Shot 1 (<see cref="PhotoShotKind.Focus"/>): the blur of <see cref="PhotoFocusModel"/> is drawn as ghost copies of her
    /// picture plus a shake; the focus frame turns green while sharp. A left click shoots.</item>
    /// <item>Shot 2 (<see cref="PhotoShotKind.Track"/>): her icon moves up and down; holding the left mouse button lifts the blurry
    /// frame, releasing lets it fall (DL-515, DL-516); the bar fills while she is inside; full bar = sharp, time out = blurry.</item>
    /// <item>Shot 3 (<see cref="PhotoShotKind.Align"/>): two faint white circles; the player's circle follows the mouse onto the
    /// wandering one; a left click shoots.</item>
    /// <item>After each shot: a white flash and "NÉT!" / "NHÒE..."; after the last one the score, then the screen closes.</item>
    /// <item><see cref="ShowSelfie"/>: the photo of the player and her, framed like a post on a photo-sharing app; a click closes it.</item>
    /// </list>
    /// Input: mouse only (DL-516, user 2026-11-27), New Input System <see cref="Mouse.current"/>, read only while the screen is open.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class PhotoMinigameView : MonoBehaviour, IPhotoMinigameView
    {
        private const string Title = "Chụp ảnh giúp Quỳnh Anh";
        private const string FocusHint = "Ảnh 1: Tàu rung làm máy mất nét. Click chuột trái đúng lúc khung chuyển XANH để chụp!";
        private const string TrackHint = "Ảnh 2: Giữ chuột trái để khung bay lên, thả ra thì khung rơi xuống. Giữ Quỳnh Anh trong khung cho tới khi thanh đầy!";
        private const string AlignHint = "Ảnh 3: Rê chuột đưa vòng tròn của bạn khớp vào tâm đang di chuyển, rồi click chuột trái để chụp!";
        private const string SelfieName = "Quỳnh Anh";
        private const string SelfieTime = "vừa xong";
        private const string SelfieCaption = "thợ chụp đại tài";
        private const string SelfieHint = "Click để đóng";

        [Header("Feel (PROPOSED)")]
        [SerializeField] private float _maxGhostOffset = 26f;
        [SerializeField] private float _maxShake = 18f;
        [SerializeField] private float _shotPause = 0.6f;
        [SerializeField] private float _resultPause = 1.8f;
        [SerializeField] private float _stageIntro = 1.2f;
        [SerializeField] private float _inputDelay = 0.35f;

        private static readonly Color Sharp = new Color(0.3f, 0.95f, 0.4f);
        private static readonly Color Blurry = new Color(1f, 0.35f, 0.3f);
        private static readonly Color Faint = new Color(1f, 1f, 1f, 0.55f);

        private const float LaneHalfHeight = 230f;
        private const float AlignHalfWidth = 400f;
        private const float AlignHalfHeight = 250f;

        private static Sprite _girlSprite;
        private static Sprite _playerSprite;
        private static Sprite _cornerSprite;
        private static Sprite _ringSprite;
        private static Sprite _discSprite;
        private static Sprite _roundedSprite;

        private RectTransform _root;
        private RectTransform _subject;
        private Image _girl;
        private readonly List<Image> _ghosts = new List<Image>();
        private readonly List<RectTransform> _trees = new List<RectTransform>();
        private Image _flash;
        private TMP_Text _hint;
        private TMP_Text _counter;
        private TMP_Text _big;
        private readonly List<Image> _thumbs = new List<Image>();
        private readonly List<TMP_Text> _thumbLabels = new List<TMP_Text>();

        // Shot 1.
        private GameObject _focusScene;
        private GameObject _focusHud;
        private readonly List<Image> _corners = new List<Image>();
        private Image _focusFill;
        private TMP_Text _focusStatus;

        // Shot 2.
        private GameObject _trackScene;
        private GameObject _trackHud;
        private RectTransform _icon;
        private RectTransform _frame;
        private readonly List<Image> _frameSides = new List<Image>();
        private Image _trackFill;
        private TMP_Text _trackStatus;

        // Shot 3.
        private GameObject _alignScene;
        private GameObject _alignHud;
        private RectTransform _alignArea;
        private RectTransform _target;
        private RectTransform _reticle;
        private readonly List<Image> _alignMarks = new List<Image>();
        private TMP_Text _alignStatus;

        // Selfie.
        private RectTransform _selfieRoot;

        private PhotoShootSession _session;
        private Action<int> _finished;
        private PhotoShotKind _shownKind;
        private float _pause;
        private float _intro;
        private float _wait;
        private float _flashTime;
        private bool _closing;
        private float _treeScroll;
        private Action _selfieClosed;
        private bool _selfieOpen;
        private bool _selfieCloseNextFrame;

        public bool IsPlaying => _session != null;

        public bool IsShowingSelfie => _selfieOpen;

        /// <summary>Creates the view as a full-screen child of <paramref name="parent"/> (the canvas of the dialogue box).</summary>
        public static PhotoMinigameView Create(Transform parent)
        {
            var go = new GameObject("PhotoMinigameView", typeof(RectTransform));
            go.layer = parent.gameObject.layer;
            var rect = (RectTransform)go.transform;
            rect.SetParent(parent, false);
            Stretch(rect);
            rect.SetAsLastSibling();
            return go.AddComponent<PhotoMinigameView>();
        }

        public void Play(PhotoShootSession session, Action<int> finished)
        {
            Build();
            _session = session ?? throw new ArgumentNullException(nameof(session));
            _finished = finished;
            _pause = 0f;
            _flashTime = 0f;
            _wait = _inputDelay;
            _closing = false;
            transform.SetAsLastSibling();
            _selfieRoot.gameObject.SetActive(false);
            _root.gameObject.SetActive(true);
            for (int i = 0; i < _thumbs.Count; i++)
            {
                _thumbs[i].color = new Color(1f, 1f, 1f, 0.15f);
                _thumbLabels[i].text = (i + 1).ToString();
            }

            _big.text = string.Empty;
            EnterStage(session.CurrentKind);
            Refresh();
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
            _selfieRoot.gameObject.SetActive(true);
        }

        public void Stop()
        {
            _session = null;
            _finished = null;
            _selfieOpen = false;
            _selfieCloseNextFrame = false;
            _selfieClosed = null;
            if (_root != null)
            {
                _root.gameObject.SetActive(false);
                _selfieRoot.gameObject.SetActive(false);
            }
        }

        /// <summary>Same as a left click on shots 1 and 3; for tools and tests.</summary>
        public void Shoot()
        {
            if (_session == null || _closing || _pause > 0f || _intro > 0f || !_session.CanShoot)
            {
                return;
            }

            int index = _session.ShotsTaken;
            bool sharp = _session.TakeShot();
            OnShot(index, sharp);
        }

        /// <summary>Closes the selfie (same as a click on it); for tools and tests.</summary>
        public void CloseSelfie()
        {
            if (!_selfieOpen)
            {
                return;
            }

            _selfieOpen = false;
            _selfieRoot.gameObject.SetActive(false);
            Action closed = _selfieClosed;
            _selfieClosed = null;
            closed?.Invoke();
        }

        private void Awake() => Build();

        private void Update()
        {
            float dt = Time.deltaTime;
            _wait = Mathf.Max(0f, _wait - dt);
            if (_selfieOpen)
            {
                // Closed one frame after the click, so the same click does not also reach the train (gameplay resumes after it).
                if (_selfieCloseNextFrame)
                {
                    CloseSelfie();
                }
                else if (_wait <= 0f && ShootPressed())
                {
                    _selfieCloseNextFrame = true;
                }

                return;
            }

            if (_session == null)
            {
                return;
            }

            _flashTime = Mathf.Max(0f, _flashTime - dt);
            if (_pause > 0f)
            {
                _pause -= dt;
                if (_closing && _pause <= _resultPause && _session.IsFinished)
                {
                    _big.text = $"Ảnh đẹp: {_session.SharpShots}/{PhotoShootSession.ShotCount}";
                    _big.color = Color.white;
                }

                if (_pause <= 0f)
                {
                    _big.text = string.Empty;
                    if (_closing)
                    {
                        Finish();
                        return;
                    }

                    EnterStage(_session.CurrentKind);
                }
            }
            else if (_intro > 0f)
            {
                _intro -= dt;
                _big.text = _intro > 0f ? "Chuẩn bị..." : string.Empty;
                _big.color = Color.white;
            }
            else if (_session.Advance(dt, _shownKind == PhotoShotKind.Track ? new Vector2(0f, HoldUp() ? 1f : 0f) : ReadAim(), out bool sharp))
            {
                OnShot(_session.ShotsTaken - 1, sharp);
            }
            else if (_wait <= 0f && ShootPressed())
            {
                Shoot();
            }

            _treeScroll += dt * 520f;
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

        private void OnShot(int index, bool sharp)
        {
            _flashTime = 0.18f;
            _pause = _shotPause;
            if (index >= 0 && index < _thumbs.Count)
            {
                _thumbs[index].color = sharp ? Sharp : Blurry;
                _thumbLabels[index].text = sharp ? "Nét" : "Nhòe";
            }

            _big.text = sharp ? "NÉT!" : "NHÒE...";
            _big.color = sharp ? Sharp : Blurry;
            if (_session.IsFinished)
            {
                _closing = true;
                _pause = _shotPause + _resultPause;
            }
        }

        private void EnterStage(PhotoShotKind kind)
        {
            _shownKind = kind;
            _intro = kind == PhotoShotKind.Focus ? 0f : _stageIntro;
            _wait = Mathf.Max(_wait, _inputDelay);
            _focusScene.SetActive(kind == PhotoShotKind.Focus);
            _focusHud.SetActive(kind == PhotoShotKind.Focus);
            _trackScene.SetActive(kind == PhotoShotKind.Track);
            _trackHud.SetActive(kind == PhotoShotKind.Track);
            _alignScene.SetActive(kind == PhotoShotKind.Align);
            _alignHud.SetActive(kind == PhotoShotKind.Align);
            _hint.text = kind == PhotoShotKind.Focus ? FocusHint : kind == PhotoShotKind.Track ? TrackHint : AlignHint;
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
            switch (_shownKind)
            {
                case PhotoShotKind.Focus:
                {
                    PhotoFocusModel focus = _session.Focus;
                    SetSubject(focus.Blur, 1f);
                    _subject.anchoredPosition = new Vector2(focus.ShakeX, focus.ShakeY) * _maxShake + bob;
                    Color frame = focus.IsSharp ? Sharp : Blurry;
                    foreach (Image corner in _corners)
                    {
                        corner.color = frame;
                    }

                    ((RectTransform)_focusFill.transform).anchorMax = new Vector2(1f - focus.Blur, 1f);
                    _focusFill.color = frame;
                    _focusStatus.text = focus.IsSharp ? "ĐÃ LẤY NÉT" : "Đang lấy nét...";
                    _focusStatus.color = frame;
                    break;
                }

                case PhotoShotKind.Track:
                {
                    PhotoTrackModel track = _session.Track;
                    SetSubject(0.8f, 0.35f);
                    _subject.anchoredPosition = bob;
                    _icon.anchoredPosition = new Vector2(0f, track.IconY * LaneHalfHeight);
                    _frame.anchoredPosition = new Vector2(0f, track.FrameY * LaneHalfHeight);
                    _frame.sizeDelta = new Vector2(220f, track.FrameHalfHeight * 2f * LaneHalfHeight);
                    Color frame = track.IconInFrame ? Sharp : Faint;
                    foreach (Image side in _frameSides)
                    {
                        side.color = frame;
                    }

                    ((RectTransform)_trackFill.transform).anchorMax = new Vector2(track.Fill, 1f);
                    _trackStatus.text = $"Còn {track.TimeLeft:0.0} giây";
                    _trackStatus.color = track.TimeLeft < 2f ? Blurry : Color.white;
                    break;
                }

                default:
                {
                    PhotoAlignModel align = _session.Align;
                    SetSubject(Mathf.Clamp01(align.Distance / 0.6f), 1f);
                    _subject.anchoredPosition = bob;
                    _target.anchoredPosition = Scale(align.Target);
                    _reticle.anchoredPosition = Scale(align.Reticle);
                    Color mark = align.IsAligned ? Sharp : Faint;
                    foreach (Image image in _alignMarks)
                    {
                        image.color = mark;
                    }

                    _alignStatus.text = align.IsAligned ? "KHỚP RỒI, CHỤP!" : "Đưa vòng tròn vào tâm...";
                    _alignStatus.color = align.IsAligned ? Sharp : Color.white;
                    break;
                }
            }

            _counter.text = $"Ảnh: {Mathf.Min(_session.ShotsTaken, PhotoShootSession.ShotCount)}/{PhotoShootSession.ShotCount}";
            _flash.color = new Color(1f, 1f, 1f, Mathf.Clamp01(_flashTime / 0.18f) * 0.9f);

            for (int i = 0; i < _trees.Count; i++)
            {
                float x = Mathf.Repeat(-_treeScroll + i * 320f, 1280f) - 640f;
                _trees[i].anchoredPosition = new Vector2(x, _trees[i].anchoredPosition.y);
            }
        }

        private static Vector2 Scale(Vector2 point) => new Vector2(point.x * AlignHalfWidth, point.y * AlignHalfHeight);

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

        // ---------- UI construction ----------

        private void Build()
        {
            if (_root != null)
            {
                return;
            }

            Canvas canvas = GetComponentInParent<Canvas>();
            TMP_Text fontSource = canvas != null ? canvas.rootCanvas.GetComponentInChildren<TMP_Text>(true) : null;

            _root = NewRect("Root", transform);
            Stretch(_root);
            AddImage(_root, new Color(0f, 0f, 0f, 0.88f));

            // Viewfinder: the train window behind her.
            RectTransform finder = NewRect("Viewfinder", _root);
            Center(finder, new Vector2(0f, 30f), new Vector2(980f, 640f));
            finder.gameObject.AddComponent<RectMask2D>();
            AddImage(finder, new Color(0.18f, 0.2f, 0.24f));

            RectTransform window = NewRect("Window", finder);
            Center(window, new Vector2(0f, 90f), new Vector2(1280f, 300f));
            AddImage(window, new Color(0.62f, 0.82f, 0.96f));
            for (int i = 0; i < 4; i++)
            {
                RectTransform tree = NewRect("Tree " + i, window);
                Center(tree, new Vector2(0f, -70f + (i % 2) * 20f), new Vector2(90f + (i % 3) * 30f, 120f + (i % 2) * 40f));
                AddImage(tree, new Color(0.25f, 0.55f, 0.3f));
                _trees.Add(tree);
            }

            RectTransform frameBar = NewRect("WindowFrame", finder);
            Center(frameBar, new Vector2(0f, -70f), new Vector2(1280f, 26f));
            AddImage(frameBar, new Color(0.75f, 0.76f, 0.8f));

            _subject = NewRect("Subject", finder);
            Center(_subject, Vector2.zero, new Vector2(330f, 420f));
            for (int i = 0; i < 4; i++)
            {
                RectTransform ghost = NewRect("Ghost " + i, _subject);
                Stretch(ghost);
                Image image = AddImage(ghost, Color.white);
                image.sprite = GirlSprite();
                image.preserveAspect = true;
                _ghosts.Add(image);
            }

            _girl = AddImage(Stretch(NewRect("Girl", _subject)), Color.white);
            _girl.sprite = GirlSprite();
            _girl.preserveAspect = true;

            BuildFocusStage(finder, fontSource);
            BuildTrackStage(finder, fontSource);
            BuildAlignStage(finder, fontSource);

            _flash = AddImage(Stretch(NewRect("Flash", finder)), Color.clear);

            // Shared texts and the three shot slots.
            AddText(Center(NewRect("Title", _root), new Vector2(0f, 440f), new Vector2(1200f, 60f)), fontSource, Title, 44f, Color.white);
            _hint = AddText(Center(NewRect("Hint", _root), new Vector2(0f, 378f), new Vector2(1500f, 70f)), fontSource, FocusHint, 26f,
                new Color(0.85f, 0.85f, 0.85f));
            _hint.textWrappingMode = TextWrappingModes.Normal;
            _counter = AddText(Center(NewRect("Counter", _root), new Vector2(640f, 330f), new Vector2(260f, 44f)), fontSource, string.Empty, 32f, Color.white);
            _big = AddText(Center(NewRect("Big", _root), new Vector2(0f, 30f), new Vector2(900f, 120f)), fontSource, string.Empty, 84f, Color.white);

            for (int i = 0; i < PhotoShootSession.ShotCount; i++)
            {
                RectTransform thumb = Center(NewRect("Shot " + i, _root), new Vector2(-150f + i * 150f, -450f), new Vector2(120f, 64f));
                _thumbs.Add(AddImage(thumb, new Color(1f, 1f, 1f, 0.15f)));
                _thumbLabels.Add(AddText(Stretch(NewRect("Label", thumb)), fontSource, (i + 1).ToString(), 28f, Color.black));
            }

            BuildSelfie(fontSource);

            // Only the two full-screen backgrounds catch the pointer, so clicks never reach the world behind.
            foreach (Graphic graphic in GetComponentsInChildren<Graphic>(true))
            {
                graphic.raycastTarget = graphic.gameObject == _root.gameObject || graphic.gameObject == _selfieRoot.gameObject;
            }

            _root.gameObject.SetActive(false);
            _selfieRoot.gameObject.SetActive(false);
        }

        private void BuildFocusStage(RectTransform finder, TMP_Text fontSource)
        {
            RectTransform scene = Stretch(NewRect("FocusScene", finder));
            _focusScene = scene.gameObject;
            Vector2[] cornerPositions = { new Vector2(-120f, 150f), new Vector2(120f, 150f), new Vector2(120f, -70f), new Vector2(-120f, -70f) };
            for (int i = 0; i < 4; i++)
            {
                RectTransform corner = NewRect("Corner " + i, scene);
                Center(corner, cornerPositions[i], new Vector2(56f, 56f));
                corner.localEulerAngles = new Vector3(0f, 0f, -90f * i);
                Image image = AddImage(corner, Blurry);
                image.sprite = CornerSprite();
                _corners.Add(image);
            }

            RectTransform hud = Stretch(NewRect("FocusHud", _root));
            _focusHud = hud.gameObject;
            _focusStatus = AddText(Center(NewRect("Status", hud), new Vector2(0f, -330f), new Vector2(600f, 44f)), fontSource, string.Empty, 30f, Color.white);
            RectTransform bar = Center(NewRect("FocusBar", hud), new Vector2(0f, -378f), new Vector2(600f, 22f));
            AddImage(bar, new Color(1f, 1f, 1f, 0.15f));
            _focusFill = AddImage(Stretch(NewRect("Fill", bar)), Blurry);
            RectTransform mark = Center(NewRect("SharpMark", bar), new Vector2(300f * (1f - 2f * PhotoFocusModel.DefaultSharpThreshold), 0f),
                new Vector2(4f, 34f));
            AddImage(mark, Color.white);
        }

        private void BuildTrackStage(RectTransform finder, TMP_Text fontSource)
        {
            RectTransform scene = Stretch(NewRect("TrackScene", finder));
            _trackScene = scene.gameObject;
            RectTransform lane = Center(NewRect("Lane", scene), Vector2.zero, new Vector2(260f, LaneHalfHeight * 2f + 130f));
            AddImage(lane, new Color(0f, 0f, 0f, 0.25f));

            _icon = Center(NewRect("Icon", scene), Vector2.zero, new Vector2(100f, 128f));
            Image icon = AddImage(_icon, Color.white);
            icon.sprite = GirlSprite();
            icon.preserveAspect = true;

            _frame = Center(NewRect("Frame", scene), Vector2.zero, new Vector2(220f, 100f));
            AddImage(Stretch(NewRect("Haze", _frame)), new Color(1f, 1f, 1f, 0.12f));
            AddFrameSide(_frame, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0f, 6f));
            AddFrameSide(_frame, new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(0f, 6f));
            AddFrameSide(_frame, new Vector2(0f, 0f), new Vector2(0f, 1f), new Vector2(6f, 0f));
            AddFrameSide(_frame, new Vector2(1f, 0f), new Vector2(1f, 1f), new Vector2(6f, 0f));

            RectTransform hud = Stretch(NewRect("TrackHud", _root));
            _trackHud = hud.gameObject;
            _trackStatus = AddText(Center(NewRect("Status", hud), new Vector2(0f, -330f), new Vector2(600f, 44f)), fontSource, string.Empty, 30f, Color.white);
            RectTransform bar = Center(NewRect("FillBar", hud), new Vector2(0f, -378f), new Vector2(600f, 22f));
            AddImage(bar, new Color(1f, 1f, 1f, 0.15f));
            _trackFill = AddImage(Stretch(NewRect("Fill", bar)), Sharp);
        }

        private void AddFrameSide(RectTransform frame, Vector2 anchorMin, Vector2 anchorMax, Vector2 thickness)
        {
            RectTransform side = NewRect("Side", frame);
            side.anchorMin = anchorMin;
            side.anchorMax = anchorMax;
            side.pivot = new Vector2(0.5f, 0.5f);
            side.anchoredPosition = Vector2.zero;
            side.sizeDelta = thickness;
            _frameSides.Add(AddImage(side, Faint));
        }

        private void BuildAlignStage(RectTransform finder, TMP_Text fontSource)
        {
            RectTransform scene = Stretch(NewRect("AlignScene", finder));
            _alignScene = scene.gameObject;
            _alignArea = scene;
            _target = Center(NewRect("Target", scene), Vector2.zero, new Vector2(120f, 120f));
            _reticle = Center(NewRect("Reticle", scene), Vector2.zero, new Vector2(120f, 120f));
            foreach (RectTransform circle in new[] { _target, _reticle })
            {
                Image ring = AddImage(Stretch(NewRect("Ring", circle)), Faint);
                ring.sprite = RingSprite();
                _alignMarks.Add(ring);
                Image dot = AddImage(Center(NewRect("Dot", circle), Vector2.zero, new Vector2(14f, 14f)), Faint);
                dot.sprite = DiscSprite();
                _alignMarks.Add(dot);
            }

            RectTransform hud = Stretch(NewRect("AlignHud", _root));
            _alignHud = hud.gameObject;
            _alignStatus = AddText(Center(NewRect("Status", hud), new Vector2(0f, -340f), new Vector2(700f, 44f)), fontSource, string.Empty, 30f, Color.white);
        }

        /// <summary>The post: a rounded square photo with a caption bubble, the poster's avatar, name and time below.</summary>
        private void BuildSelfie(TMP_Text fontSource)
        {
            _selfieRoot = Stretch(NewRect("Selfie", transform));
            AddImage(_selfieRoot, new Color(0.07f, 0.07f, 0.08f, 0.97f));

            RectTransform photo = Center(NewRect("Photo", _selfieRoot), new Vector2(0f, 50f), new Vector2(640f, 640f));
            Image photoMask = AddImage(photo, Color.white);
            photoMask.sprite = RoundedSprite();
            photoMask.type = Image.Type.Sliced;
            photo.gameObject.AddComponent<Mask>().showMaskGraphic = true;

            // Inside the photo: the train window, then the two of them side by side.
            AddImage(Stretch(NewRect("Wall", photo)), new Color(0.93f, 0.9f, 0.84f));
            RectTransform window = Center(NewRect("Window", photo), new Vector2(0f, 150f), new Vector2(560f, 260f));
            AddImage(window, new Color(0.62f, 0.82f, 0.96f));
            AddImage(Center(NewRect("Hill", window), new Vector2(-120f, -110f), new Vector2(420f, 90f)), new Color(0.45f, 0.72f, 0.45f));
            AddImage(Center(NewRect("Hill2", window), new Vector2(170f, -120f), new Vector2(360f, 70f)), new Color(0.35f, 0.62f, 0.38f));
            AddImage(Center(NewRect("Sill", photo), new Vector2(0f, 12f), new Vector2(640f, 22f)), new Color(0.75f, 0.76f, 0.8f));

            Image player = AddImage(Center(NewRect("Player", photo), new Vector2(140f, -130f), new Vector2(330f, 420f)), Color.white);
            player.sprite = PlayerSprite();
            player.preserveAspect = true;
            Image girl = AddImage(Center(NewRect("Girl", photo), new Vector2(-130f, -150f), new Vector2(310f, 395f)), Color.white);
            girl.sprite = GirlSprite();
            girl.preserveAspect = true;

            RectTransform caption = Center(NewRect("Caption", photo), new Vector2(0f, -262f), new Vector2(330f, 58f));
            Image captionBack = AddImage(caption, new Color(0f, 0f, 0f, 0.45f));
            captionBack.sprite = RoundedSprite();
            captionBack.type = Image.Type.Sliced;
            AddText(Stretch(NewRect("Text", caption)), fontSource, SelfieCaption, 30f, Color.white);

            // Poster line under the photo.
            RectTransform avatar = Center(NewRect("Avatar", _selfieRoot), new Vector2(-120f, -320f), new Vector2(56f, 56f));
            Image ring = AddImage(avatar, new Color(1f, 0.78f, 0.25f));
            ring.sprite = DiscSprite();
            Image face = AddImage(Center(NewRect("Face", avatar), new Vector2(0f, -4f), new Vector2(48f, 48f)), Color.white);
            face.sprite = GirlSprite();
            face.preserveAspect = true;
            TMP_Text name = AddText(Center(NewRect("Name", _selfieRoot), new Vector2(10f, -320f), new Vector2(180f, 44f)), fontSource, SelfieName, 30f,
                Color.white);
            name.fontStyle = FontStyles.Bold;
            AddText(Center(NewRect("Time", _selfieRoot), new Vector2(150f, -320f), new Vector2(140f, 44f)), fontSource, SelfieTime, 26f,
                new Color(0.6f, 0.6f, 0.62f));

            AddText(Center(NewRect("Hint", _selfieRoot), new Vector2(0f, -440f), new Vector2(600f, 40f)), fontSource, SelfieHint, 24f,
                new Color(0.55f, 0.55f, 0.58f));
        }

        private static RectTransform NewRect(string name, Transform parent)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.layer = parent.gameObject.layer;
            var rect = (RectTransform)go.transform;
            rect.SetParent(parent, false);
            return rect;
        }

        private static RectTransform Stretch(RectTransform rect)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = rect.offsetMax = Vector2.zero;
            return rect;
        }

        private static RectTransform Center(RectTransform rect, Vector2 position, Vector2 size)
        {
            rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = position;
            rect.sizeDelta = size;
            return rect;
        }

        private static Image AddImage(RectTransform rect, Color color)
        {
            Image image = rect.gameObject.AddComponent<Image>();
            image.color = color;
            return image;
        }

        private static TMP_Text AddText(RectTransform rect, TMP_Text fontSource, string text, float size, Color color)
        {
            TextMeshProUGUI label = rect.gameObject.AddComponent<TextMeshProUGUI>();
            if (fontSource != null && fontSource.font != null)
            {
                label.font = fontSource.font;
            }

            UiText.ShowLiterally(label);
            label.text = text;
            label.fontSize = size;
            label.color = color;
            label.alignment = TextAlignmentOptions.Center;
            label.textWrappingMode = TextWrappingModes.NoWrap;
            return label;
        }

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
        private static Sprite RoundedSprite()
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
