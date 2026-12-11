using System;
using CongQuaExpress.Systems;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using static CongQuaExpress.UI.ClockRepairUi;

namespace CongQuaExpress.UI
{
    /// <summary>
    /// Screen of Anh Hưng's clock repair (DL-517; three stages since 2026-11-29; reworked 2026-11-30; look PROPOSED, flat greybox).
    /// Built in code on the UI canvas like <see cref="PhotoMinigameView"/>, over a see-through dark layer (the train stays visible
    /// behind, 88 % like the photo mini game).
    /// <list type="bullet">
    /// <item>One real clock: first the player clicks the 4 screws of its back cover to open it (only when starting at gear level 1);
    /// stages 1 – 2 work on the round brass movement inside (<see cref="ClockGearStage"/>, <see cref="ClockOilStage"/>); before
    /// stage 3 the clock flips over to its face (the hands, here).</item>
    /// <item>Little text: three progress pips at the top (small dots under the first one = gear levels), an instruction card with
    /// Anh Hưng's line and "Bắt đầu" before each stage (gear levels 2 and 3 start at once), and big short stamps for feedback
    /// ("CHẠY RỒI!", "NGON!", "HẮT XÌ!", ...), like "NÉT!" in the photo mini game.</item>
    /// <item>Stage 3 keeps the DL-517 hands (press on the dial and drag; the hand nearest to the pointer's angle is grabbed, the hour
    /// hand only within the inner dial) and the countdown that starts on "Bắt đầu".</item>
    /// </list>
    /// "Bỏ cuộc" closes the screen without a win. Sounds are synthesised (<see cref="ClockRepairSounds"/>).
    /// </summary>
    public sealed class ClockMinigameView : MonoBehaviour, IClockMinigameView
    {
        private const float DialRadius = 260f;
        private static readonly Vector2 DialCentre = new Vector2(0f, -30f);
        private const float HourGrabRadius = 0.62f; // fraction of the dial radius
        private const float StageClearedSeconds = 1.8f;
        private const float ClosingSeconds = 1.6f;
        private const float FlipSeconds = 0.7f;
        private const float StampSeconds = 1.1f;
        private const float CoverRadius = 300f;
        private const float ScrewSpinSeconds = 1.2f; // user 2026-11-30: slower
        private const float CoverLiftSeconds = 0.55f;
        private const int WarningSeconds = 10;
        private static readonly Color Good = new Color(0.55f, 1f, 0.55f);
        private static readonly Color Bad = new Color(1f, 0.45f, 0.4f);
        private static readonly Color PipIdle = new Color(1f, 1f, 1f, 0.25f);
        private static readonly Color PipNow = new Color(1f, 0.85f, 0.35f);

        private enum Phase
        {
            Opening,
            Intro,
            Playing,
            Cleared,
            Flipping,
            Closing,
        }

        private RectTransform _root;
        private RectTransform _stageHolder;
        private Image[] _pips;
        private Image[] _levelDots;
        private TMP_Text _stamp;
        private TMP_Text _stampShadow;
        private RectTransform _intro;
        private TMP_Text _introRequest;
        private TMP_Text _introText;
        private RectTransform _handsPanel;
        private RectTransform _dial;
        private RectTransform _minuteHand;
        private RectTransform _hourHand;
        private TMP_Text _timer;
        private TMP_Text _target;
        private RectTransform _cover;
        private CanvasGroup _coverGroup;
        private RectTransform[] _screws;
        private float[] _screwTime;
        private ClockGearStage _gears;
        private ClockOilStage _oil;
        private AudioSource _audio;

        private ClockRepairSession _session;
        private Action<bool> _finished;
        private Phase _phase;
        private float _phaseTimer;
        private bool _closeResult;
        private int _dragging; // 0 none, 1 minute hand, 2 hour hand
        private float _lastAngle;
        private int _lastWarning;
        private float _stampTime = -1f;
        private float _flip = -1f;
        private bool _flipPending;
        private float _coverLift = -1f;

        public static ClockMinigameView Create(Transform parent)
        {
            var go = new GameObject("ClockMinigameView", typeof(RectTransform));
            go.layer = parent.gameObject.layer;
            var rect = (RectTransform)go.transform;
            rect.SetParent(parent, false);
            Stretch(rect);
            rect.SetAsLastSibling();
            return go.AddComponent<ClockMinigameView>();
        }

        public void Play(ClockRepairSession session, Action<bool> finished)
        {
            Build();
            _session = session ?? throw new ArgumentNullException(nameof(session));
            _finished = finished;
            transform.SetAsLastSibling();
            _root.gameObject.SetActive(true);
            _stageHolder.localScale = Vector3.one;
            _flip = -1f;
            _flipPending = false;
            HideStamp();
            if (_session.Stage == ClockRepairStage.Gears && _session.GearLevel == 0)
            {
                ShowOpening();
            }
            else
            {
                ShowStage();
            }
        }

        public void Stop()
        {
            _session?.Hands.StopTimer();
            _session = null;
            _finished = null;
            if (_root != null)
            {
                _gears.Hide();
                _oil.Hide();
                _root.gameObject.SetActive(false);
            }
        }

        private void Update()
        {
            if (_session == null)
            {
                return;
            }

            float deltaTime = Time.unscaledDeltaTime;
            Mouse mouse = Mouse.current;
            AnimateStamp(deltaTime);
            AnimateFlip(deltaTime);
            switch (_phase)
            {
                case Phase.Opening:
                    UpdateOpening(deltaTime);
                    break;
                case Phase.Intro:
                    if (_session.Stage == ClockRepairStage.Gears)
                    {
                        _gears.Update(mouse, deltaTime, false); // the crank already turns behind the card
                    }

                    break;
                case Phase.Playing:
                    UpdateStage(mouse, deltaTime, true);
                    CheckStageEnd();
                    break;
                case Phase.Cleared:
                    UpdateStage(mouse, deltaTime, false);
                    _phaseTimer -= deltaTime;
                    if (_phaseTimer <= 0f)
                    {
                        NextStep();
                    }

                    break;
                case Phase.Flipping:
                    break;
                case Phase.Closing:
                    UpdateStage(mouse, deltaTime, false);
                    _phaseTimer -= deltaTime;
                    if (_phaseTimer <= 0f)
                    {
                        Close(_closeResult);
                    }

                    break;
            }
        }

        /// <summary>After a cleared step: the next gear level (no card), the next stage, or (oil → hands) the clock flips over first.</summary>
        private void NextStep()
        {
            if (_session.Stage == ClockRepairStage.Oil)
            {
                _phase = Phase.Flipping;
                _flip = 0f;
                _flipPending = true;
                PlaySound(ClockSound.Thud);
                return;
            }

            bool sameStage = _session.Stage == ClockRepairStage.Gears && _session.GearLevel < _session.GearLevelCount - 1;
            if (_session.CompleteStage())
            {
                ShowStage(!sameStage);
                if (sameStage)
                {
                    Stamp($"MÁY {_session.GearLevel + 1}!", PipNow);
                }
            }
        }

        /// <summary>The stages squeeze to nothing horizontally, swap to the clock face at the middle, and open again.</summary>
        private void AnimateFlip(float deltaTime)
        {
            if (_flip < 0f)
            {
                return;
            }

            _flip += deltaTime;
            float half = FlipSeconds / 2f;
            if (_flipPending && _flip >= half)
            {
                _flipPending = false;
                if (_session.CompleteStage())
                {
                    ShowStage();
                }
            }

            if (_flip >= FlipSeconds)
            {
                _flip = -1f;
                _stageHolder.localScale = Vector3.one;
                return;
            }

            float width = Mathf.Abs(Mathf.Cos(_flip / FlipSeconds * Mathf.PI));
            _stageHolder.localScale = new Vector3(Mathf.Max(0.02f, width), 1f, 1f);
        }

        // ---------- Opening the back cover ----------

        private void ShowOpening()
        {
            _phase = Phase.Opening;
            _gears.Hide();
            _oil.Hide();
            _handsPanel.gameObject.SetActive(false);
            _intro.gameObject.SetActive(false);
            RefreshPips();
            _cover.gameObject.SetActive(true);
            _cover.anchoredPosition = Vector2.zero;
            _coverGroup.alpha = 1f;
            _coverLift = -1f;
            for (int i = 0; i < _screws.Length; i++)
            {
                _screwTime[i] = -1f;
                _screws[i].gameObject.SetActive(true);
                _screws[i].localScale = Vector3.one;
                _screws[i].localEulerAngles = new Vector3(0f, 0f, 45f * i);
            }
        }

        private void OnScrewPressed(int index)
        {
            if (_session == null || _phase != Phase.Opening || _screwTime[index] >= 0f)
            {
                return;
            }

            _screwTime[index] = 0f;
            PlaySound(ClockSound.Unscrew);
        }

        private void UpdateOpening(float deltaTime)
        {
            bool allOut = true;
            for (int i = 0; i < _screws.Length; i++)
            {
                if (_screwTime[i] < 0f)
                {
                    allOut = false;
                    continue;
                }

                _screwTime[i] += deltaTime;
                float t = Mathf.Clamp01(_screwTime[i] / ScrewSpinSeconds);
                _screws[i].localEulerAngles = new Vector3(0f, 0f, 45f * i + 720f * t);
                _screws[i].localScale = Vector3.one * (t < 0.7f ? 1f + 0.3f * t : Mathf.Lerp(1.2f, 0f, (t - 0.7f) / 0.3f));
                if (t >= 1f)
                {
                    _screws[i].gameObject.SetActive(false);
                }
                else
                {
                    allOut = false;
                }
            }

            if (!allOut)
            {
                return;
            }

            if (_coverLift < 0f)
            {
                _coverLift = 0f;
                PlaySound(ClockSound.Place);
            }

            _coverLift += deltaTime;
            float lift = Mathf.Clamp01(_coverLift / CoverLiftSeconds);
            _cover.anchoredPosition = new Vector2(0f, -lift * lift * 500f);
            _coverGroup.alpha = 1f - lift;
            if (lift >= 1f)
            {
                _cover.gameObject.SetActive(false);
                ShowStage();
            }
        }

        // ---------- Stages ----------

        /// <param name="withIntro">Show the instruction card; false for gear levels 2 and 3 (they start at once).</param>
        private void ShowStage(bool withIntro = true)
        {
            _gears.Hide();
            _oil.Hide();
            _handsPanel.gameObject.SetActive(false);
            _cover.gameObject.SetActive(false);
            RefreshPips();
            switch (_session.Stage)
            {
                case ClockRepairStage.Gears:
                    _gears.Show(_session.Gears);
                    break;
                case ClockRepairStage.Oil:
                    _oil.Show(_session.Oil);
                    break;
                default:
                    _dragging = 0;
                    _lastWarning = int.MaxValue;
                    _target.text = $"Chỉnh về {ClockPuzzle.Format(_session.Hands.TargetMinutes)}";
                    _handsPanel.gameObject.SetActive(true);
                    RefreshHands();
                    break;
            }

            if (withIntro)
            {
                ShowIntro();
            }
            else
            {
                BeginPlaying();
            }
        }

        private void RefreshPips()
        {
            int current = _session.StageNumber - 1;
            for (int i = 0; i < _pips.Length; i++)
            {
                _pips[i].color = i < current ? Good : i == current ? PipNow : PipIdle;
                _pips[i].rectTransform.localScale = Vector3.one * (i == current ? 1.25f : 1f);
            }

            // DL-574: a run that starts at the hands has one step only, so no progress pips.
            _pips[0].transform.parent.gameObject.SetActive(_session.FirstStage != ClockRepairStage.Hands);
            bool gears = _session.Stage == ClockRepairStage.Gears;
            for (int i = 0; i < _levelDots.Length; i++)
            {
                _levelDots[i].gameObject.SetActive(i < _session.GearLevelCount);
                _levelDots[i].color = !gears || i < _session.GearLevel ? Good : i == _session.GearLevel ? PipNow : PipIdle;
            }
        }

        private void ShowIntro()
        {
            _phase = Phase.Intro;
            _intro.gameObject.SetActive(true);
            _intro.SetAsLastSibling();
            switch (_session.Stage)
            {
                case ClockRepairStage.Gears:
                    _introRequest.text = "Anh Hưng: \"Bánh răng rớt ra hết rồi, em lắp lại giúp anh nha.\"";
                    _introText.text = "Kéo bánh răng lên trục để bánh có cóc hãm quay theo mũi tên xanh.";
                    break;
                case ClockRepairStage.Oil:
                    _introRequest.text = "Anh Hưng: \"Máy khô dầu kêu cót két quá. Tra vừa đủ thôi nha!\"";
                    _introText.text = "Giữ chuột trên lỗ để nhỏ dầu. Ống bên cạnh lên tới vạch xanh thì buông, chạm đỏ là tràn!";
                    break;
                default:
                    ClockPuzzle hands = _session.Hands;
                    _introRequest.text = _session.FirstStage == ClockRepairStage.Hands
                        ? $"Anh Hưng: \"Em chỉnh giúp anh về {ClockPuzzle.Format(hands.TargetMinutes)} nhé.\""
                        : $"Anh Hưng: \"Cuối cùng, em chỉnh giúp anh về {ClockPuzzle.Format(hands.TargetMinutes)} nhé.\"";
                    _introText.text = hands.TimeLimitSeconds > 0f
                        ? $"Hai kim bị lệch, kéo kim này kim kia cũng chạy theo. Chỉnh cả hai về đúng chỗ. Em có {Mathf.CeilToInt(hands.TimeLimitSeconds)} giây."
                        : "Hai kim bị lệch, kéo kim này kim kia cũng chạy theo. Chỉnh cả hai về đúng chỗ.";
                    break;
            }
        }

        private void OnStartPressed()
        {
            if (_session != null && _phase == Phase.Intro)
            {
                BeginPlaying();
            }
        }

        private void BeginPlaying()
        {
            _intro.gameObject.SetActive(false);
            _phase = Phase.Playing;
            if (_session.Stage == ClockRepairStage.Hands)
            {
                _session.Hands.StartTimer();
            }
        }

        private void OnGiveUpPressed()
        {
            if (_session != null && (_phase == Phase.Opening || _phase == Phase.Intro || _phase == Phase.Playing))
            {
                Close(false);
            }
        }

        private void UpdateStage(Mouse mouse, float deltaTime, bool inputEnabled)
        {
            switch (_session.Stage)
            {
                case ClockRepairStage.Gears: _gears.Update(mouse, deltaTime, inputEnabled); break;
                case ClockRepairStage.Oil: _oil.Update(mouse, deltaTime, inputEnabled); break;
                case ClockRepairStage.Hands: UpdateHands(mouse, deltaTime, inputEnabled); break;
            }
        }

        private void CheckStageEnd()
        {
            switch (_session.Stage)
            {
                case ClockRepairStage.Gears when _gears.Completed:
                    PlaySound(ClockSound.Success);
                    Stamp("CHẠY RỒI!", Good);
                    EnterCleared();
                    break;
                case ClockRepairStage.Oil when _oil.Completed:
                    EnterCleared(); // the oil stage already stamped "CÚC CU!"
                    break;
                case ClockRepairStage.Hands when _session.Hands.IsSolved:
                    Stamp("CHUẨN!", Good);
                    PlaySound(ClockSound.Success);
                    _session.CompleteStage();
                    EnterClosing(true);
                    break;
                case ClockRepairStage.Hands when _session.Hands.IsTimedOut:
                    Stamp("HẾT GIỜ!", Bad);
                    PlaySound(ClockSound.Fail);
                    EnterClosing(false);
                    break;
            }
        }

        private void EnterCleared()
        {
            _phase = Phase.Cleared;
            _phaseTimer = StageClearedSeconds;
        }

        private void EnterClosing(bool solved)
        {
            _phase = Phase.Closing;
            _phaseTimer = ClosingSeconds;
            _closeResult = solved;
        }

        // ---------- Stage 3: clock hands + countdown ----------

        private void UpdateHands(Mouse mouse, float deltaTime, bool inputEnabled)
        {
            ClockPuzzle puzzle = _session.Hands;
            if (inputEnabled)
            {
                puzzle.Tick(deltaTime);
                int seconds = Mathf.CeilToInt(puzzle.RemainingSeconds);
                if (puzzle.IsTimerRunning && seconds <= WarningSeconds && seconds < _lastWarning)
                {
                    _lastWarning = seconds;
                    PlaySound(ClockSound.Warning);
                }
            }

            if (inputEnabled && !puzzle.IsOver && mouse != null && TryPointer(mouse, out float angle, out float distance))
            {
                if (mouse.leftButton.wasPressedThisFrame && distance <= 1.15f)
                {
                    _dragging = PickHand(puzzle, angle, distance);
                    _lastAngle = angle;
                }
                else if (_dragging != 0 && mouse.leftButton.isPressed)
                {
                    float delta = ClockPuzzle.DeltaAngle(_lastAngle, angle);
                    _lastAngle = angle;
                    if (_dragging == 1)
                    {
                        puzzle.TurnMinuteHand(delta);
                    }
                    else
                    {
                        puzzle.TurnHourHand(delta);
                    }
                }
                else if (_dragging != 0 && !mouse.leftButton.isPressed)
                {
                    _dragging = 0;
                    puzzle.Release();
                }
            }

            RefreshHands();
        }

        /// <summary>1 = minute hand, 2 = hour hand: the hand whose angle is nearest; the hour hand only inside the inner dial.</summary>
        private static int PickHand(ClockPuzzle puzzle, float angle, float distance)
        {
            float toMinute = Mathf.Abs(ClockPuzzle.DeltaAngle(puzzle.MinuteHandAngle, angle));
            float toHour = Mathf.Abs(ClockPuzzle.DeltaAngle(puzzle.HourHandAngle, angle));
            return distance <= HourGrabRadius && toHour < toMinute ? 2 : 1;
        }

        /// <summary>Pointer angle (degrees clockwise from 12) and distance from the centre in dial radii.</summary>
        private bool TryPointer(Mouse mouse, out float angle, out float distance)
        {
            angle = 0f;
            distance = 0f;
            if (!PointerLocal(this, _dial, mouse, out Vector2 local))
            {
                return false;
            }

            distance = local.magnitude / DialRadius;
            angle = Mathf.Atan2(local.x, local.y) * Mathf.Rad2Deg;
            if (angle < 0f)
            {
                angle += 360f;
            }

            return true;
        }

        private void RefreshHands()
        {
            ClockPuzzle puzzle = _session.Hands;
            _minuteHand.localEulerAngles = new Vector3(0f, 0f, -puzzle.MinuteHandAngle);
            _hourHand.localEulerAngles = new Vector3(0f, 0f, -puzzle.HourHandAngle);
            bool limited = puzzle.TimeLimitSeconds > 0f;
            _timer.gameObject.SetActive(limited);
            if (limited)
            {
                int seconds = Mathf.CeilToInt(puzzle.RemainingSeconds);
                _timer.text = $"{seconds}s";
                _timer.color = seconds <= WarningSeconds ? new Color(1f, 0.4f, 0.35f) : Color.white;
            }
        }

        private void Close(bool solved)
        {
            Action<bool> finished = _finished;
            Stop();
            finished?.Invoke(solved);
        }

        private void PlaySound(ClockSound sound)
        {
            if (_audio != null)
            {
                _audio.PlayOneShot(ClockRepairSounds.Clip(sound));
            }
        }

        // ---------- Stamps ("NÉT!"-style feedback) ----------

        private void Stamp(string text, Color color)
        {
            _stamp.text = text;
            _stampShadow.text = text;
            _stamp.color = color;
            _stampTime = 0f;
            _stamp.transform.parent.SetAsLastSibling();
            AnimateStamp(0f);
        }

        private void HideStamp()
        {
            _stampTime = -1f;
            _stamp.transform.parent.gameObject.SetActive(false);
        }

        private void AnimateStamp(float deltaTime)
        {
            if (_stampTime < 0f)
            {
                return;
            }

            _stampTime += deltaTime;
            if (_stampTime >= StampSeconds)
            {
                HideStamp();
                return;
            }

            Transform holder = _stamp.transform.parent;
            holder.gameObject.SetActive(true);
            float pop = Mathf.Clamp01(_stampTime / 0.12f);
            holder.localScale = Vector3.one * Mathf.Lerp(1.8f, 1f, pop);
            float alpha = _stampTime > 0.7f ? 1f - (_stampTime - 0.7f) / (StampSeconds - 0.7f) : 1f;
            _stamp.alpha = alpha;
            _stampShadow.alpha = alpha * 0.7f;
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

            _audio = gameObject.AddComponent<AudioSource>();
            _audio.playOnAwake = false;
            _audio.spatialBlend = 0f;

            _root = NewRect("Root", transform);
            Stretch(_root);
            AddImage(_root, new Color(0f, 0f, 0f, 0.88f)).raycastTarget = true; // the train shows through; blocks clicks to it

            _stageHolder = NewRect("Clock", _root);
            Stretch(_stageHolder);
            _gears = new ClockGearStage(this, _stageHolder, fontSource, PlaySound);
            _oil = new ClockOilStage(this, _stageHolder, PlaySound, Stamp);
            BuildHands(fontSource);
            BuildCover(fontSource);
            BuildPips();

            AddButton(_root, "GiveUp", new Vector2(720f, -300f), new Vector2(220f, 64f), "Bỏ cuộc", new Color(0.35f, 0.2f, 0.2f), fontSource,
                OnGiveUpPressed);

            _intro = Place(NewRect("Intro", _root), new Vector2(0f, -20f), new Vector2(1000f, 300f));
            AddImage(_intro, new Color(0.14f, 0.12f, 0.1f, 0.96f)).raycastTarget = true;
            _introRequest = AddText(Place(NewRect("Request", _intro), new Vector2(0f, 90f), new Vector2(920f, 70f)), fontSource, string.Empty, 28f,
                new Color(1f, 0.9f, 0.55f));
            _introRequest.textWrappingMode = TextWrappingModes.Normal;
            _introText = AddText(Place(NewRect("Text", _intro), new Vector2(0f, 10f), new Vector2(920f, 80f)), fontSource, string.Empty, 28f, Color.white);
            _introText.textWrappingMode = TextWrappingModes.Normal;
            AddButton(_intro, "Start", new Vector2(0f, -95f), new Vector2(240f, 70f), "Bắt đầu", new Color(0.2f, 0.45f, 0.3f), fontSource, OnStartPressed);

            RectTransform stampHolder = Place(NewRect("Stamp", _root), new Vector2(0f, 60f), new Vector2(1200f, 160f));
            stampHolder.localEulerAngles = new Vector3(0f, 0f, 6f);
            _stampShadow = AddText(Place(NewRect("Shadow", stampHolder), new Vector2(6f, -6f), new Vector2(1200f, 160f)), fontSource, string.Empty, 110f,
                new Color(0f, 0f, 0f, 0.7f));
            _stamp = AddText(Place(NewRect("Text", stampHolder), Vector2.zero, new Vector2(1200f, 160f)), fontSource, string.Empty, 110f, Color.white);
            _stamp.fontStyle = FontStyles.Bold;
            _stampShadow.fontStyle = FontStyles.Bold;
            stampHolder.gameObject.SetActive(false);

            _root.gameObject.SetActive(false);
        }

        /// <summary>Three stage pips at the top; small dots under the first one for the gear levels.</summary>
        private void BuildPips()
        {
            RectTransform bar = Place(NewRect("Progress", _root), new Vector2(0f, 495f), new Vector2(300f, 60f));
            _pips = new Image[3];
            for (int i = 0; i < _pips.Length; i++)
            {
                _pips[i] = AddImage(Place(NewRect("Pip" + i, bar), new Vector2((i - 1) * 80f, 6f), new Vector2(30f, 30f)), PipIdle, Circle());
            }

            _levelDots = new Image[3];
            for (int i = 0; i < _levelDots.Length; i++)
            {
                _levelDots[i] = AddImage(Place(NewRect("Level" + i, bar), new Vector2(-80f + (i - 1) * 16f, -24f), new Vector2(10f, 10f)), PipIdle,
                    Circle());
            }
        }

        /// <summary>The closed back of the clock: a wooden cover held by 4 screws (click each one to take it out).</summary>
        private void BuildCover(TMP_Text fontSource)
        {
            _cover = NewRect("BackCover", _stageHolder);
            Stretch(_cover);
            _coverGroup = _cover.gameObject.AddComponent<CanvasGroup>();
            AddClockCase(_cover, "Case", Vector2.zero, CoverRadius, new Color(0.5f, 0.3f, 0.17f), out RectTransform back);
            AddImage(Place(NewRect("Groove", back), Vector2.zero, Vector2.one * (CoverRadius - 120f) * 2f), new Color(0.44f, 0.26f, 0.14f), Circle());
            AddImage(Place(NewRect("Centre", back), Vector2.zero, Vector2.one * (CoverRadius - 130f) * 2f), new Color(0.5f, 0.3f, 0.17f), Circle());

            _screws = new RectTransform[4];
            _screwTime = new float[4];
            for (int i = 0; i < _screws.Length; i++)
            {
                float angle = (45f + 90f * i) * Mathf.Deg2Rad;
                Vector2 at = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * (CoverRadius - 70f);
                RectTransform screw = AddScrew(back, "Screw" + i, at, 64f);
                Image head = screw.GetComponent<Image>();
                head.raycastTarget = true;
                Button button = screw.gameObject.AddComponent<Button>();
                button.targetGraphic = head;
                int index = i;
                button.onClick.AddListener(() => OnScrewPressed(index));
                _screws[i] = screw;
            }

            AddText(Place(NewRect("Hint", _cover), new Vector2(0f, -CoverRadius - 100f), new Vector2(900f, 40f)), fontSource,
                "Bấm vào 4 con ốc để mở nắp", 26f, new Color(1f, 1f, 1f, 0.75f));
            _cover.gameObject.SetActive(false);
        }

        private void BuildHands(TMP_Text fontSource)
        {
            _handsPanel = NewRect("HandsStage", _stageHolder);
            Stretch(_handsPanel);
            _target = AddText(Place(NewRect("Target", _handsPanel), new Vector2(620f, 270f), new Vector2(380f, 60f)), fontSource, string.Empty, 36f,
                PipNow);
            _timer = AddText(Place(NewRect("Timer", _handsPanel), new Vector2(620f, 195f), new Vector2(380f, 80f)), fontSource, string.Empty, 60f,
                Color.white);

            AddClockCase(_handsPanel, "Case", DialCentre, DialRadius - 14f, new Color(0.97f, 0.94f, 0.86f), out _);
            _dial = Place(NewRect("Dial", _handsPanel), DialCentre, new Vector2(DialRadius * 2f, DialRadius * 2f));

            // No numbers (user 2026-11-30, DL-524: harder); only the ticks, the hour ticks longer.
            for (int i = 0; i < 60; i++)
            {
                RectTransform tick = NewRect("Tick", _dial);
                tick.anchorMin = tick.anchorMax = new Vector2(0.5f, 0.5f);
                tick.pivot = new Vector2(0.5f, 0f);
                tick.sizeDelta = new Vector2(i % 5 == 0 ? 7f : 3f, i % 15 == 0 ? 40f : i % 5 == 0 ? 26f : 12f);
                tick.localEulerAngles = new Vector3(0f, 0f, -i * 6f);
                tick.anchoredPosition = (Vector2)(tick.localRotation * Vector2.up) * (DialRadius - 36f - tick.sizeDelta.y);
                AddImage(tick, new Color(0.3f, 0.25f, 0.2f));
            }

            _hourHand = Hand("HourHand", DialRadius * 0.5f, 16f, new Color(0.15f, 0.15f, 0.18f));
            _minuteHand = Hand("MinuteHand", DialRadius * 0.8f, 9f, new Color(0.65f, 0.15f, 0.12f));
            AddImage(Place(NewRect("Pin", _dial), Vector2.zero, new Vector2(28f, 28f)), new Color(0.1f, 0.1f, 0.1f), Circle());
            _handsPanel.gameObject.SetActive(false);
        }

        private RectTransform Hand(string name, float length, float width, Color color)
        {
            RectTransform hand = NewRect(name, _dial);
            hand.anchorMin = hand.anchorMax = new Vector2(0.5f, 0.5f);
            hand.pivot = new Vector2(0.5f, 0.1f);
            hand.sizeDelta = new Vector2(width, length);
            hand.anchoredPosition = Vector2.zero;
            AddImage(hand, color);
            return hand;
        }
    }
}
