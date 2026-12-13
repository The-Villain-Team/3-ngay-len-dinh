using System;
using System.Collections;
using System.Collections.Generic;
using CongQuaExpress.Systems;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using static CongQuaExpress.UI.ClockRepairUi;

namespace CongQuaExpress.UI
{
    /// <summary>
    /// Screen of Anh Hưng's clock repair (DL-517; three stages since 2026-11-29; reworked 2026-11-30). Built in code on the UI canvas like
    /// <see cref="PhotoMinigameView"/>, in the shared minigame frame (<see cref="MinigameFrame"/>: blurred train behind, title chip, step
    /// pips, timer, hint, instruction card, stamp, result card, "Bỏ cuộc"). UI pass 2026-12-13 (fe-experiment/work/minigame_ui/
    /// INPUT_02_clock.md, user-approved): the clock is Anh Hưng's own wooden mantel clock (<see cref="ClockMinigameArt"/>); amber = right,
    /// coral = wrong.
    /// <list type="bullet">
    /// <item>First (only when starting at gear level 1) the card "MỞ NẮP", then the player clicks the 4 screws of the back cover; the
    /// cover drops off the open back where the gears go. Stages 1 – 2 work on the brass plate inside (<see cref="ClockGearStage"/>,
    /// <see cref="ClockOilStage"/>); before stage 3 the clock flips over to its face (the hands, here).</item>
    /// <item>Three step pips in the top bar (small dots under the first one = gear levels), an instruction card with Anh Hưng's face, one
    /// short line and one short hint before each stage (gear level 2 starts at once), big stamps for feedback ("CHẠY RỒI!", "NGON!",
    /// "HẮT XÌ!", ...), a result card at the end.</item>
    /// <item>Stage 3 keeps the DL-517 hands (press on the dial and drag; the hand nearest to the pointer's angle is grabbed, the hour
    /// hand only within the inner dial) and the countdown that starts on "Bắt đầu"; the target time sits in a chip next to the timer.</item>
    /// </list>
    /// "Bỏ cuộc" closes the screen without a win. Sounds are synthesised (<see cref="ClockRepairSounds"/>).
    /// </summary>
    public sealed class ClockMinigameView : MonoBehaviour, IClockMinigameView
    {
        private const float DialRadius = 225f; // radius of the cream dial on screen
        private static readonly Vector2 ClockCentre = new Vector2(0f, -8f); // centre of the clock picture (hands stage)
        private const float RoundDialRadius = 260f; // the old round greybox clock (no art)
        private const float HourGrabRadius = 0.62f; // fraction of the dial radius
        private const float StageClearedSeconds = 1.8f;
        private const float ClosingSeconds = 1.4f;
        private const float FlipSeconds = 0.7f;
        private const float StampSeconds = 1.1f;
        private const float ScrewSpinSeconds = 1.2f; // user 2026-11-30: slower
        private const float CoverLiftSeconds = 0.55f;
        private const float InputDelay = 0.35f;
        private const int WarningSeconds = 10;
        private const string HungName = "Anh Hưng";

        private enum Phase
        {
            Opening,
            Intro,
            Playing,
            Cleared,
            Flipping,
            Closing,
            Result,
        }

        private MinigameFrameArt _frameArt = new MinigameFrameArt();
        private ClockMinigameArt _art = new ClockMinigameArt();

        private RectTransform _root;
        private RectTransform _stageHolder;
        private MinigameFrame _frame;
        private MinigameFrame.IntroCard _introCard;
        private MinigameFrame.Stamp _stamp;
        private MinigameFrame.ResultCard _result;
        private MinigameFrame.HintPill _hint;
        private GameObject _giveUp;
        private List<Image> _pips;
        private readonly List<TMP_Text> _pipNumbers = new List<TMP_Text>();
        private Image[] _levelDots;
        private TMP_Text _timer;
        private TMP_Text _target;
        private RectTransform _handsPanel;
        private RectTransform _dial;
        private float _dialRadius;
        private RectTransform _minuteHand;
        private RectTransform _hourHand;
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
        private bool _closeNextFrame;
        private float _wait;
        private int _dragging; // 0 none, 1 minute hand, 2 hour hand
        private float _lastAngle;
        private int _lastWarning;
        private float _flip = -1f;
        private bool _flipPending;
        private float _coverLift = -1f;
        private Vector2 _coverHome;

        public static ClockMinigameView Create(Transform parent, MinigameFrameArt frameArt = null, ClockMinigameArt art = null)
        {
            var go = new GameObject("ClockMinigameView", typeof(RectTransform));
            go.layer = parent.gameObject.layer;
            var rect = (RectTransform)go.transform;
            rect.SetParent(parent, false);
            Stretch(rect);
            rect.SetAsLastSibling();
            ClockMinigameView view = go.AddComponent<ClockMinigameView>();
            view._frameArt = frameArt ?? new MinigameFrameArt();
            view._art = art ?? new ClockMinigameArt();
            return view;
        }

        public void Play(ClockRepairSession session, Action<bool> finished)
        {
            Build();
            _session = session ?? throw new ArgumentNullException(nameof(session));
            _finished = finished;
            transform.SetAsLastSibling();
            _stageHolder.localScale = Vector3.one;
            _flip = -1f;
            _flipPending = false;
            _closeNextFrame = false;
            _stamp.Hide();
            _result.Hide();
            _hint.Hide();
            _introCard.Hide();
            _giveUp.SetActive(true);
            StopAllCoroutines();
            StartCoroutine(OpenAfterSnapshot());
        }

        public void Stop()
        {
            StopAllCoroutines();
            _session?.Hands.StopTimer();
            _session = null;
            _finished = null;
            if (_root != null)
            {
                _gears.Hide();
                _oil.Hide();
                _introCard.Hide();
                _root.gameObject.SetActive(false);
                _frame.ReleaseBackdrop();
            }
        }

        /// <summary>Same as a click on "Bắt đầu" of the instruction card; for tools and tests.</summary>
        public void StartStage() => _introCard?.Start();

        private void OnDestroy() => _frame?.ReleaseBackdrop();

        private IEnumerator OpenAfterSnapshot()
        {
            _root.gameObject.SetActive(false);
            yield return _frame.CaptureBackdrop();
            if (_session == null)
            {
                yield break;
            }

            _root.gameObject.SetActive(true);
            if (_session.Stage == ClockRepairStage.Gears && _session.GearLevel == 0)
            {
                ShowOpening();
            }
            else
            {
                ShowStage();
            }
        }

        private void Update()
        {
            if (_session == null || _root == null || !_root.gameObject.activeSelf)
            {
                return;
            }

            float deltaTime = Time.unscaledDeltaTime;
            Mouse mouse = Mouse.current;
            _wait = Mathf.Max(0f, _wait - deltaTime);
            _introCard.Tick(deltaTime);
            _stamp.Tick(deltaTime);
            _result.Tick(deltaTime);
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
                    UpdateStage(mouse, deltaTime, _wait <= 0f);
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
                        ShowResult();
                    }

                    break;
                case Phase.Result:
                    // Closed one frame after the click, so the same click does not also reach the train.
                    if (_closeNextFrame)
                    {
                        Close(_closeResult);
                    }
                    else if (_wait <= 0f && mouse != null && mouse.leftButton.wasPressedThisFrame)
                    {
                        _closeNextFrame = true;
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
                    Stamp($"MÁY {_session.GearLevel + 1}!", true);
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

        /// <summary>The open back with the gears is laid out first; the cover sits on its plate, held by 4 screws; the card goes first.</summary>
        private void ShowOpening()
        {
            _oil.Hide();
            _handsPanel.gameObject.SetActive(false);
            _gears.Show(_session.Gears);
            RefreshTopBar();
            PlaceCover(_gears.PlateScreenCentre, _gears.PlateScreenRadius);
            _cover.gameObject.SetActive(true);
            _cover.SetAsLastSibling();
            _coverGroup.alpha = 1f;
            _coverLift = -1f;
            for (int i = 0; i < _screws.Length; i++)
            {
                _screwTime[i] = -1f;
                _screws[i].gameObject.SetActive(true);
                _screws[i].localScale = Vector3.one;
                _screws[i].localEulerAngles = new Vector3(0f, 0f, 45f * i);
            }

            _phase = Phase.Intro;
            ShowCard("MỞ NẮP", "“Đồng hồ đứng rồi, em mở giúp anh!”", "Bấm 4 con ốc", () =>
            {
                _phase = Phase.Opening;
                _wait = InputDelay;
                _hint.Show("Bấm vào ốc");
            });
        }

        /// <summary>The cover a little larger than the plate, over it; the screws on its 4 diagonal holes.</summary>
        private void PlaceCover(Vector2 centre, float plateRadius)
        {
            float radius = plateRadius * 1.08f;
            _coverHome = centre;
            _cover.anchoredPosition = centre;
            _cover.sizeDelta = Vector2.one * radius * 2f * (456f / ClockArtGeometry.CoverRadius);
            float holes = _art.Cover != null ? radius * ClockArtGeometry.CoverHoleRadius / ClockArtGeometry.CoverRadius : radius - 50f;
            for (int i = 0; i < _screws.Length; i++)
            {
                float angle = (45f + 90f * i) * Mathf.Deg2Rad;
                _screws[i].anchoredPosition = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * holes;
                _screws[i].sizeDelta = Vector2.one * Mathf.Max(34f, radius * 0.15f);
            }
        }

        private void OnScrewPressed(int index)
        {
            if (_session == null || _phase != Phase.Opening || _wait > 0f || _screwTime[index] >= 0f)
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
                _hint.Hide();
                PlaySound(ClockSound.Place);
            }

            _coverLift += deltaTime;
            float lift = Mathf.Clamp01(_coverLift / CoverLiftSeconds);
            _cover.anchoredPosition = _coverHome + new Vector2(0f, -lift * lift * 500f);
            _coverGroup.alpha = 1f - lift;
            if (lift >= 1f)
            {
                _cover.gameObject.SetActive(false);
                ShowStage();
            }
        }

        // ---------- Stages ----------

        /// <param name="withIntro">Show the instruction card; false for gear level 2 (it starts at once).</param>
        private void ShowStage(bool withIntro = true)
        {
            _gears.Hide();
            _oil.Hide();
            _handsPanel.gameObject.SetActive(false);
            _cover.gameObject.SetActive(false);
            RefreshTopBar();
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
                    _target.text = ClockPuzzle.Format(_session.Hands.TargetMinutes);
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

        /// <summary>Step pips (hidden when the run is the hands only, DL-574), gear level dots, the target time and the timer.</summary>
        private void RefreshTopBar()
        {
            bool hands = _session.Stage == ClockRepairStage.Hands;
            _target.transform.parent.gameObject.SetActive(hands);
            _timer.transform.parent.gameObject.SetActive(hands && _session.Hands.TimeLimitSeconds > 0f);

            _pips[0].transform.parent.gameObject.SetActive(_session.FirstStage != ClockRepairStage.Hands);
            int current = _session.StageNumber - 1;
            bool gears = _session.Stage == ClockRepairStage.Gears;
            for (int i = 0; i < _pips.Count; i++)
            {
                bool done = i < current || _session.IsComplete;
                bool now = i == current && !_session.IsComplete;
                _pips[i].sprite = done ? _frameArt.PipDone : now ? _frameArt.PipNow : _frameArt.PipTodo;
                _pips[i].color = _pips[i].sprite != null ? Color.white : done ? MinigameFrame.Amber : now ? MinigameFrame.Cream : new Color(1f, 1f, 1f, 0.3f);
                _pips[i].rectTransform.localScale = Vector3.one * (now ? 1.15f : 1f);
                _pips[i].rectTransform.anchoredPosition = new Vector2(_pips[i].rectTransform.anchoredPosition.x, gears ? 7f : 0f);
                _pipNumbers[i].gameObject.SetActive(!done);
                _pipNumbers[i].color = now ? MinigameFrame.Navy : new Color(1f, 0.95f, 0.9f, 0.55f);
            }

            for (int i = 0; i < _levelDots.Length; i++)
            {
                _levelDots[i].gameObject.SetActive(gears && i < _session.GearLevelCount);
                _levelDots[i].color = i < _session.GearLevel ? MinigameFrame.Amber : i == _session.GearLevel ? MinigameFrame.Cream
                    : new Color(1f, 1f, 1f, 0.3f);
            }
        }

        private void ShowIntro()
        {
            _phase = Phase.Intro;
            switch (_session.Stage)
            {
                case ClockRepairStage.Gears:
                    ShowCard("BÁNH RĂNG", "“Bánh răng rớt hết, lắp lại giúp anh nha!”", "Kéo bánh vào trục", () => BeginPlaying());
                    break;
                case ClockRepairStage.Oil:
                    ShowCard("TRA DẦU", "“Khô dầu rồi, tra vừa đủ thôi nha!”", "Giữ chuột để nhỏ dầu", () => BeginPlaying());
                    break;
                default:
                    string time = ClockPuzzle.Format(_session.Hands.TargetMinutes);
                    string line = _session.FirstStage == ClockRepairStage.Hands
                        ? $"“Em chỉnh về {time} giúp anh nhé!”"
                        : $"“Cuối cùng, chỉnh về {time} giúp anh!”";
                    ShowCard("CHỈNH KIM", line, "Kéo kim", () => BeginPlaying());
                    break;
            }
        }

        private void ShowCard(string banner, string line, string hint, Action start)
        {
            _hint.Hide();
            Sprite face = _art.Hung;
            _introCard.Show(banner, face, face != null ? ClockArtGeometry.HungFace : Rect.zero, HungName, line, hint, start);
        }

        private void BeginPlaying()
        {
            _phase = Phase.Playing;
            _wait = InputDelay;
            switch (_session.Stage)
            {
                case ClockRepairStage.Gears:
                    _hint.Show("Kéo bánh răng");
                    break;
                case ClockRepairStage.Oil:
                    _hint.Show("Giữ chuột để nhỏ");
                    break;
                default:
                    _hint.Show("Kéo kim");
                    _session.Hands.StartTimer();
                    break;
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
                    Stamp("CHẠY RỒI!", true);
                    EnterCleared();
                    break;
                case ClockRepairStage.Oil when _oil.Completed:
                    EnterCleared(); // the oil stage already stamped "CÚC CU!"
                    break;
                case ClockRepairStage.Hands when _session.Hands.IsSolved:
                    Stamp("CHUẨN!", true);
                    PlaySound(ClockSound.Success);
                    _session.CompleteStage();
                    EnterClosing(true);
                    break;
                case ClockRepairStage.Hands when _session.Hands.IsTimedOut:
                    Stamp("HẾT GIỜ!", false);
                    PlaySound(ClockSound.Fail);
                    EnterClosing(false);
                    break;
            }
        }

        private void EnterCleared()
        {
            _phase = Phase.Cleared;
            _phaseTimer = StageClearedSeconds;
            _hint.Hide();
        }

        private void EnterClosing(bool solved)
        {
            _phase = Phase.Closing;
            _phaseTimer = ClosingSeconds;
            _closeResult = solved;
            _hint.Hide();
        }

        /// <summary>The result card: ✓ "SỬA XONG!" or ✕ "HẾT GIỜ…", the step pips (none for a hands-only run); waits for a click.</summary>
        private void ShowResult()
        {
            _phase = Phase.Result;
            _giveUp.SetActive(false);
            _closeNextFrame = false;
            _wait = 0.6f;
            RefreshTopBar();
            List<bool> steps = null;
            if (_session.FirstStage != ClockRepairStage.Hands)
            {
                int done = _session.IsComplete ? 3 : _session.StageNumber - 1;
                steps = new List<bool> { done > 0, done > 1, done > 2 };
            }

            _result.Show(_closeResult ? "SỬA XONG!" : "HẾT GIỜ…", _closeResult, steps, _frameArt.PipDone, _frameArt.PipTodo);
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

            distance = local.magnitude / _dialRadius;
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
            if (puzzle.TimeLimitSeconds > 0f)
            {
                int seconds = Mathf.CeilToInt(puzzle.RemainingSeconds);
                _timer.text = $"0:{seconds:00}";
                _timer.color = seconds <= WarningSeconds ? MinigameFrame.Coral : MinigameFrame.Cream;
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

        private void Stamp(string text, bool good) => _stamp.Show(text, good, StampSeconds - 0.2f, good ? -6f : 5f);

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
            _frame = new MinigameFrame(_root, _frameArt, fontSource != null ? fontSource.font : null);
            _frame.BuildBackdrop();

            _stageHolder = NewRect("Clock", _root);
            Stretch(_stageHolder);
            _gears = new ClockGearStage(this, _stageHolder, fontSource, PlaySound, _frame, _art);
            _oil = new ClockOilStage(this, _stageHolder, PlaySound, Stamp, _art);
            BuildHands();
            BuildCover();

            float right = _frame.BuildTitle("ĐỒNG HỒ", _frameArt.IconClock);
            BuildPips(right);
            _timer = _frame.BuildTimer();
            _target = _frame.BuildInfoPill("Target", 1126f - 18f - 200f, 200f, _frameArt.IconClock, "0:00", true);
            _hint = _frame.BuildHint();
            _giveUp = _frame.BuildGiveUp(OnGiveUpPressed).gameObject;
            _stamp = _frame.BuildStamp();
            _introCard = _frame.BuildIntroCard();
            _result = _frame.BuildResult();

            _root.gameObject.SetActive(false);
        }

        /// <summary>Three step pips (Bánh răng · Tra dầu · Chỉnh kim) in the token tray; small dots under the first one for the gear levels.</summary>
        private void BuildPips(float right)
        {
            _pips = _frame.BuildTokens(right, 3, _frameArt.PipTodo, new Vector2(36f, 36f), 24f);
            for (int i = 0; i < _pips.Count; i++)
            {
                TMP_Text number = _frame.Text(MinigameFrame.Stretch(NewRect("Number", _pips[i].transform)), (i + 1).ToString(), 22f, MinigameFrame.Navy,
                    true);
                _pipNumbers.Add(number);
            }

            RectTransform tray = (RectTransform)_pips[0].transform.parent;
            Vector2 first = _pips[0].rectTransform.anchoredPosition;
            _levelDots = new Image[2];
            for (int i = 0; i < _levelDots.Length; i++)
            {
                RectTransform dot = MinigameFrame.Place(NewRect("Level" + i, tray), new Vector2(0f, 0.5f), new Vector2(first.x + (i - 0.5f) * 14f, -21f),
                    new Vector2(8f, 8f), new Vector2(0.5f, 0.5f));
                _levelDots[i] = AddImage(dot, Color.white, Circle());
            }
        }

        /// <summary>The back cover (brass disc) held by 4 screws; laid over the gear stage's plate by <see cref="PlaceCover"/>.</summary>
        private void BuildCover()
        {
            _cover = Place(NewRect("BackCover", _stageHolder), Vector2.zero, new Vector2(600f, 600f));
            _coverGroup = _cover.gameObject.AddComponent<CanvasGroup>();
            if (_art.Cover != null)
            {
                AddImage(_cover, Color.white, _art.Cover);
            }
            else
            {
                AddImage(_cover, new Color(0.5f, 0.3f, 0.17f), Circle());
            }

            _screws = new RectTransform[4];
            _screwTime = new float[4];
            for (int i = 0; i < _screws.Length; i++)
            {
                RectTransform screw = Place(NewRect("Screw" + i, _cover), Vector2.zero, new Vector2(48f, 48f));
                Image head = AddImage(screw, Color.white, ScrewHead());
                head.raycastTarget = true;
                Button button = screw.gameObject.AddComponent<Button>();
                button.targetGraphic = head;
                int index = i;
                button.onClick.AddListener(() => OnScrewPressed(index));
                _screws[i] = screw;
            }

            _cover.gameObject.SetActive(false);
        }

        /// <summary>The clock face (Anh Hưng's clock, or the old round greybox clock without art), the two hands and the centre pin.</summary>
        private void BuildHands()
        {
            _handsPanel = NewRect("HandsStage", _stageHolder);
            Stretch(_handsPanel);
            Vector2 dialCentre;
            if (_art.Front != null)
            {
                _dialRadius = DialRadius;
                float scale = DialRadius / ClockArtGeometry.DialRadius;
                dialCentre = ClockCentre + ClockArtGeometry.DialOffset * scale;
                AddClockPicture(_handsPanel, "Case", _art.Front, dialCentre, DialRadius, ClockArtGeometry.DialOffset, ClockArtGeometry.DialRadius);
                _dial = Place(NewRect("Dial", _handsPanel), dialCentre, Vector2.one * DialRadius * 2f);
            }
            else
            {
                _dialRadius = RoundDialRadius;
                dialCentre = new Vector2(0f, -30f);
                AddClockCase(_handsPanel, "Case", dialCentre, RoundDialRadius - 14f, new Color(0.97f, 0.94f, 0.86f), out _);
                _dial = Place(NewRect("Dial", _handsPanel), dialCentre, Vector2.one * RoundDialRadius * 2f);
                // No numbers (user 2026-11-30, DL-524: harder); only the ticks, the hour ticks longer.
                for (int i = 0; i < 60; i++)
                {
                    RectTransform tick = NewRect("Tick", _dial);
                    tick.anchorMin = tick.anchorMax = new Vector2(0.5f, 0.5f);
                    tick.pivot = new Vector2(0.5f, 0f);
                    tick.sizeDelta = new Vector2(i % 5 == 0 ? 7f : 3f, i % 15 == 0 ? 40f : i % 5 == 0 ? 26f : 12f);
                    tick.localEulerAngles = new Vector3(0f, 0f, -i * 6f);
                    tick.anchoredPosition = (Vector2)(tick.localRotation * Vector2.up) * (RoundDialRadius - 36f - tick.sizeDelta.y);
                    AddImage(tick, new Color(0.3f, 0.25f, 0.2f));
                }
            }

            _hourHand = Hand("HourHand", _dialRadius * 0.55f, true);
            _minuteHand = Hand("MinuteHand", _dialRadius * 0.84f, false);
            AddImage(Place(NewRect("Pin", _dial), Vector2.zero, new Vector2(30f, 30f)), new Color(0.95f, 0.78f, 0.45f), Knob());
            _handsPanel.gameObject.SetActive(false);
        }

        /// <summary>A hand of <paramref name="length"/> from the centre to its tip (the sprite's pivot is at 12 % of its height).</summary>
        private RectTransform Hand(string name, float length, bool hour)
        {
            RectTransform hand = NewRect(name, _dial);
            hand.anchorMin = hand.anchorMax = new Vector2(0.5f, 0.5f);
            hand.pivot = new Vector2(0.5f, 0.12f);
            float height = length / 0.88f;
            hand.sizeDelta = new Vector2(height * 64f / ClockHandHeight(hour), height);
            hand.anchoredPosition = Vector2.zero;
            AddImage(hand, Color.white, ClockHand(hour));
            return hand;
        }
    }
}
