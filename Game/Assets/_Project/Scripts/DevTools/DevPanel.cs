using System;
using System.Collections.Generic;
using CongQuaExpress.Core;
using CongQuaExpress.Interaction;
using CongQuaExpress.NPC;
using CongQuaExpress.Player;
using CongQuaExpress.Systems;
using CongQuaExpress.Train;
using CongQuaExpress.UI;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace CongQuaExpress.DevTools
{
    /// <summary>
    /// In-game developer panel (user request 2026-11-25, DL-509; layout and tools PROPOSED). Test only: it exists in the Editor and in
    /// development builds, never in a release build. F1 / F4 or the small "DEV" button opens/closes it. Builds its own canvas in code.
    /// <list type="bullet">
    /// <item><b>Ngày:</b> previous / next day = a real day change with the "Ngày N" screen (<c>StorySystemsHost.TransitionToDay</c>,
    /// DL-517; day 4 reachable here even while locked); "Hồi lượt Investigate" refills the day's budget.</item>
    /// <item><b>Tàu:</b> move to the next station (<see cref="TrainJourney.AdvanceTo"/>, not counted as time spent; station events
    /// trigger as usual).</item>
    /// <item><b>Di chuyển:</b> stand up, jump to a car, or jump next to an NPC and click him/her (the normal click path).</item>
    /// <item><b>Investigate:</b> one button per NPC with a spot set opens its Investigate screen directly (user 2026-12-13).</item>
    /// <item><b>Hội thoại / mini game:</b> abort a stuck dialogue, start the photo mini game, reset its result to replay it (DL-515),
    /// play Khánh's proposal scene at once (user 2026-12-13).</item>
    /// <item><b>Popup Công đức</b> +3 / -2 / spam: preview of the head popup, display only (user 2026-12-13).</item>
    /// <item><b>Tốc độ game</b> ×1 / ×2 / ×4, <b>chơi lại</b> the scene, and a toggle for every stored story flag.</item>
    /// </list>
    /// It only calls public APIs of the production systems; it adds no gameplay rule.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class DevPanel : MonoBehaviour
    {
        private const float PanelWidth = 560f;
        private const float RowHeight = 46f;
        private const float ScrollbarWidth = 14f;
        private const float NpcSideOffset = 1.1f;

        [SerializeField] private StorySystemsHost _story;
        [SerializeField] private PlayerController _player;
        [SerializeField] private InteractionRouterHost _router;
        [Tooltip("Font with Vietnamese glyphs. Empty: taken from the first text in the scene.")]
        [SerializeField] private TMP_FontAsset _font;
        [SerializeField] private int _sortingOrder = 900;

        private static readonly Color PanelColor = new Color(0.08f, 0.09f, 0.12f, 0.94f);
        private static readonly Color ButtonColor = new Color(0.22f, 0.25f, 0.32f, 1f);
        private static readonly Color OnColor = new Color(0.2f, 0.55f, 0.3f, 1f);
        private static readonly Color HeaderColor = new Color(1f, 0.82f, 0.35f, 1f);

        private RectTransform _panel;
        private RectTransform _content;
        private TMP_Text _status;
        private TMP_Text _message;
        private readonly List<(StoryFlagId Flag, Image Background, TMP_Text Label)> _flagRows = new List<(StoryFlagId, Image, TMP_Text)>();
        private readonly List<(float Scale, Image Background)> _speedRows = new List<(float, Image)>();
        private bool _built;
        private OutsideViewScroller _outside;
        private TMP_Text _previewStatus;
        private bool _cycleStations, _cycleWeather;
        private float _nextStationPreview, _nextWeatherPreview;
        private const float PreviewSeconds = 1.5f;

        // Temporary shortcuts for reviewing the day-2 UI changes.
        private ShipperMapView _shipperPreview;
        private NguyenComparisonView _comparisonPreview;
        private DayEndPhoneView _phonePreview;
        private IGameState _previewGame;
        private GameModeHandle _previewMode;
        private Action _hidePreview;
        private Func<bool> _previewClosed;

        public bool IsOpen => _panel != null && _panel.gameObject.activeSelf;

        /// <summary>Opens or closes the panel (F1 / F4 / the DEV button; also for tools).</summary>
        public void Toggle()
        {
            if (_previewMode != null)
            {
                CloseDayTwoPreview();
                return;
            }

            if (!EnsureBuilt())
            {
                return;
            }

            _panel.gameObject.SetActive(!_panel.gameObject.activeSelf);
            Refresh();
        }

        private void Awake()
        {
            if (!Debug.isDebugBuild)
            {
                Destroy(gameObject); // never in a release build
            }
        }

        private void OnDestroy()
        {
            if (_previewMode != null)
            {
                _previewGame.ExitMode(_previewMode);
            }

            _comparisonPreview?.ReleaseTexture();
            Time.timeScale = 1f;
        }

        private void Update()
        {
            if (_cycleStations && Time.unscaledTime >= _nextStationPreview) PreviewBackground(true, true);
            if (_cycleWeather && Time.unscaledTime >= _nextWeatherPreview) PreviewBackground(false, true);
            Keyboard keyboard = Keyboard.current;
            if (_previewMode != null && (keyboard?.escapeKey.wasPressedThisFrame == true || _previewClosed?.Invoke() == true))
            {
                CloseDayTwoPreview();
                return;
            }

            if (keyboard != null && (keyboard.f1Key.wasPressedThisFrame || keyboard.f4Key.wasPressedThisFrame))
            {
                Toggle();
            }

            if (IsOpen)
            {
                Refresh();
            }
        }

        // ---------- Actions ----------

        private bool BeginDayTwoPreview()
        {
            if (_previewMode != null)
            {
                return false;
            }

            GameStateHost host = FindAnyObjectByType<GameStateHost>();
            if (host == null || host.GameState.CurrentMode != GameMode.Gameplay || host.GameState.InputLock.IsLocked
                || _story.Runner.IsRunning || _story.Investigate.IsActive)
            {
                Say("Thoát màn đang mở trước khi thử lại.");
                return false;
            }

            _previewGame = host.GameState;
            _previewMode = _previewGame.EnterMode(GameMode.Cutscene, this);
            _panel.gameObject.SetActive(false);
            return true;
        }

        private void CloseDayTwoPreview()
        {
            if (_previewMode == null)
            {
                return;
            }

            _hidePreview?.Invoke();
            _hidePreview = null;
            _previewClosed = null;
            _previewGame.ExitMode(_previewMode);
            _previewMode = null;
            _previewGame = null;
            _panel.gameObject.SetActive(true);
            Refresh();
        }

        private void PreviewShipperMap()
        {
            if (!BeginDayTwoPreview()) return;

            _shipperPreview ??= _story.CreateShipperMap(transform, _font);
            _hidePreview = _shipperPreview.Hide;
            _shipperPreview.Show(new ShipperMapSession(), CloseDayTwoPreview);
        }

        private void PreviewNguyenComparison()
        {
            if (!BeginDayTwoPreview()) return;

            _comparisonPreview ??= _story.CreateNguyenComparisonPreview(RootCanvas().transform);
            if (_comparisonPreview == null)
            {
                CloseDayTwoPreview();
                Say("Scene này chưa có UI đối chiếu chứng từ.");
                return;
            }

            _hidePreview = _comparisonPreview.Close;
            _previewClosed = () => !_comparisonPreview.IsOpen;
            _comparisonPreview.Open();
        }

        private void PreviewDayTwoPhone(bool enough, bool thu, bool nguyen, int firstStep)
        {
            if (!BeginDayTwoPreview()) return;

            _phonePreview ??= _story.CreateDayEndPhone(transform, _font);
            _hidePreview = _phonePreview.Hide;
            _phonePreview.ShowFromStep(SampleDay2Summary(enough, thu, nguyen), CloseDayTwoPreview, firstStep);
        }

        /// <summary>DL-517: a real day change (black "Ngày N" screen, scene reload; flags and Merit carry over). The dev panel may jump
        /// to day 4 without its two conditions.</summary>
        private void ChangeDay(int delta)
        {
            int day = _story.CurrentDay + delta;
            if (day < 1 || day > StorySystemsHost.LastDay)
            {
                Say(delta < 0 ? "Đang ở ngày đầu tiên." : "Đang ở ngày cuối.");
                return;
            }

            if (_story.Runner.IsRunning)
            {
                _story.Runner.Abort();
            }

            bool secretLocked = day == DayRules.SecretDay && !DayRules.SecretDayUnlocked(_story.StoryState);
            Say(_story.TransitionToDay(day)
                ? $"Chuyển sang ngày {day}{(secretLocked ? " (ngày 4 bí mật CHƯA mở khóa: chỉ để test)" : string.Empty)}..."
                : "Đang chuyển ngày, chờ chút.");
        }

        private void RefillInvestigate()
        {
            _story.InvestigateBudget.StartNewDay();
            Say("Đã hồi lượt Investigate.");
        }

        /// <summary>Opens an NPC's Investigate screen directly (user 2026-12-13, for testing the screens): no dialogue, no unlock check,
        /// works on any day even when the NPC is not in the car (the camera then has no NPC to frame). Completed spots use the daily
        /// budget as usual ("Hồi lượt Investigate" refills it).</summary>
        private void OpenInvestigate(NpcId npc)
        {
            if (_story.Runner.IsRunning)
            {
                Say("Đang có hội thoại: đóng hội thoại trước.");
                return;
            }

            if (_story.Investigate.IsActive)
            {
                Say("Màn Investigate đang mở: thoát (Esc) trước.");
                return;
            }

            _panel.gameObject.SetActive(false); // the panel would cover the screen
            Say(_story.Investigate.Start(npc) ? $"Investigate {npc}: mở." : $"Investigate {npc}: không mở được (xem Console).");
        }

        private void StartClockGame()
        {
            if (_story.ClockMinigame == null)
            {
                Say("Scene không có anh Hưng.");
                return;
            }

            if (_story.Runner.IsRunning)
            {
                Say("Đang có hội thoại: đóng hội thoại trước.");
                return;
            }

            Say(_story.ClockMinigame.StartForDebug() ? "Mini game đồng hồ: bắt đầu." : "Mini game đồng hồ đang mở.");
        }

        /// <summary>Starts Mướp's red light / green light chase at once (no dialogue, no station); walk into car 4 to play it fairly.</summary>
        private void StartCatChase()
        {
            if (_story.CatChase == null)
            {
                Say("Scene không có bà cụ / mèo Mướp.");
                return;
            }

            if (_story.Runner.IsRunning)
            {
                Say("Đang có hội thoại: đóng hội thoại trước.");
                return;
            }

            Say(_story.CatChase.StartForDebug() ? "Bắt mèo: bắt đầu (đi sang toa 4)." : "Bắt mèo đang chạy.");
        }

        private void StartPhoneGame()
        {
            if (_story.GamerKid == null)
            {
                Say("Scene không có thằng nhóc chơi game.");
                return;
            }

            if (_story.Runner.IsRunning)
            {
                Say("Đang có hội thoại: đóng hội thoại trước.");
                return;
            }

            Say(_story.GamerKid.StartForDebug() ? "Game điện thoại: bắt đầu." : "Game điện thoại đang mở.");
        }

        /// <summary>Plays Khánh's proposal scene at once (user 2026-12-13): no advice dialogue, no flags, no Merit. Once per scene load.</summary>
        private void StartKhanhProposal()
        {
            if (_story.KhanhProposal == null)
            {
                Say("Scene không có cảnh cầu hôn (chỉ có ở ngày 1).");
                return;
            }

            if (_story.Runner.IsRunning)
            {
                Say("Đang có hội thoại: đóng hội thoại trước.");
                return;
            }

            if (_story.KhanhProposal.Done || _story.KhanhProposal.IsRunning)
            {
                Say("Cảnh cầu hôn đã chạy rồi: bấm \"Chơi lại scene từ đầu\" để xem lại.");
                return;
            }

            if (_story.KhanhProposal.StartForDebug())
            {
                _panel.gameObject.SetActive(false); // the panel would cover the scene
                Say("Cảnh cầu hôn: bắt đầu.");
            }
            else
            {
                Say("Cảnh cầu hôn: không bắt đầu được.");
            }
        }

        private void SpillHanh()
        {
            if (_story.HanhSpill == null)
            {
                Say("Scene không có cô Hạnh (hoặc chưa có hội thoại).");
                return;
            }

            _story.HanhSpill.SpillForDebug();
            Say("Cô Hạnh: đổ đồ (tiếng động + 2 câu nghĩ).");
        }

        private void StartHanhCatch()
        {
            if (_story.HanhSpill == null)
            {
                Say("Scene không có cô Hạnh (hoặc chưa có hội thoại).");
                return;
            }

            if (_story.Runner.IsRunning)
            {
                Say("Đang có hội thoại: đóng hội thoại trước.");
                return;
            }

            Say(_story.HanhSpill.StartForDebug() ? "Game hứng đồ: bắt đầu." : "Game hứng đồ đang mở.");
        }

        private void StartOpeningSystem()
        {
            if (_story.Runner.IsRunning)
            {
                Say("Đang có hội thoại: đóng hội thoại trước.");
                return;
            }

            Say(_story.StartOpeningSystem() ? "Mở đầu Hệ thống: bắt đầu." : "Mở đầu Hệ thống đang chạy.");
        }

        /// <summary>Plays the Merit popup above the protagonist's head (user 2026-12-13); display only, the ledger is untouched.</summary>
        private void PreviewMerit(int delta)
        {
            HudView hud = FindAnyObjectByType<HudView>();
            if (hud == null || hud.HeadPopups == null)
            {
                Say("Không tìm thấy HUD.");
                return;
            }

            hud.HeadPopups.PlayPreview(delta);
            Say($"Popup Công đức {MeritPopupQueue.FormatNumber(delta)} (chỉ hiển thị, không đổi điểm).");
        }

        private void SpamMeritPopups()
        {
            StopCoroutine(nameof(SpamMeritPopupsRoutine));
            StartCoroutine(nameof(SpamMeritPopupsRoutine));
            Say("Spam popup Công đức: 10 popup trong ~6 s (đóng panel để xem rõ).");
        }

        // Mixed gains and losses, spaced past the merge window so each shows on its own; two quick ones at the end test merging.
        private System.Collections.IEnumerator SpamMeritPopupsRoutine()
        {
            int[] deltas = { 1, 3, -2, 5, -1, 2, -3, 1, 2, 2 };
            float[] waits = { 0.7f, 0.7f, 0.7f, 0.7f, 0.7f, 0.7f, 0.7f, 0.7f, 0.15f, 0f };
            for (int i = 0; i < deltas.Length; i++)
            {
                HudView hud = FindAnyObjectByType<HudView>();
                if (hud != null && hud.HeadPopups != null)
                {
                    hud.HeadPopups.PlayPreview(deltas[i]);
                }

                yield return new WaitForSecondsRealtime(waits[i]);
            }
        }

        private void ShowDaySummary(int sampleMerit, int samplePhotos = 0)
        {
            if (_story.Runner.IsRunning)
            {
                Say("Đang có hội thoại: đóng hội thoại trước.");
                return;
            }

            bool shown = sampleMerit < 0
                ? _story.ShowDaySummary()
                : _story.ShowDaySummary(SampleDaySummary(sampleMerit, samplePhotos));
            Say(shown ? "Tổng kết ngày: hiện." : "Tổng kết ngày đang mở.");
        }

        /// <summary>A fake summary that only the dev panel shows (never touches the ledger): Merit rows adding up to <paramref name="merit"/>.</summary>
        private DaySummary SampleDaySummary(int merit, int photos, int day = -1, bool thu = false, bool nguyen = false)
        {
            var rows = new List<DaySummaryRow>();
            if (merit >= _story.RewardThreshold)
            {
                rows.Add(new DaySummaryRow("Nhường ghế cho Báo", 1));
                rows.Add(new DaySummaryRow("Cảnh báo Nhi về Quân", 3));
                rows.Add(new DaySummaryRow("Khuyên anh Khánh cầu hôn", 3));
            }
            else
            {
                rows.Add(new DaySummaryRow("Nhường ghế cho Báo", 1));
                rows.Add(new DaySummaryRow("Nhường ghế cho Quân", -2));
                rows.Add(new DaySummaryRow("An ủi anh Khánh", 1));
            }

            return new DaySummary(day > 0 ? day : _story.CurrentDay, rows, _story.RewardThreshold, photos, _story.FinalStationName, thu, nguyen);
        }

        private int _dayEndDemoStep;
        /// <summary>Preview the day-2 endings with sample Merit and event outcomes.</summary>
        private void PlayDay2End(string label, bool enough, bool thu, bool nguyen)
        {
            if (_story.Runner.IsRunning)
            {
                Say("Đang có hội thoại: đóng hội thoại trước.");
                return;
            }

            if (_story.ShowDaySummary(SampleDay2Summary(enough, thu, nguyen)))
            {
                _panel.gameObject.SetActive(false);
                Say($"Màn cuối ngày 2: {label}.");
            }
            else
            {
                Say("Màn cuối ngày đang mở.");
            }
        }

        /// <summary>Day-2 sample rows (real labels); "enough" totals 7+ (more with Thư's +1 and Nguyên's +2), "not enough" stays below 7.</summary>
        private DaySummary SampleDay2Summary(bool enough, bool thu, bool nguyen)
        {
            var rows = new List<DaySummaryRow>();
            if (enough)
            {
                rows.Add(new DaySummaryRow("Giúp cô Hạnh nhặt đồ bị rơi", 2));
                rows.Add(new DaySummaryRow("Vạch trần Khang", 2));
                rows.Add(new DaySummaryRow("Thuyết phục anh Dũng", 2));
                rows.Add(new DaySummaryRow("Nhường ghế cho cô Lan", 1));
            }
            else
            {
                rows.Add(new DaySummaryRow("Giúp cô Hạnh nhặt đồ bị rơi", 2));
                rows.Add(new DaySummaryRow("Nhường ghế cho Nguyên", -1));
                rows.Add(new DaySummaryRow("Từ chối nhường ghế cô Lan", -1));
            }

            if (thu)
            {
                rows.Add(new DaySummaryRow("Giúp Thư tìm chỗ shipper đợi", 1));
            }

            if (nguyen)
            {
                rows.Add(new DaySummaryRow("Vạch trần quỹ từ thiện giả của Nguyên", 2));
            }

            return new DaySummary(2, rows, _story.RewardThreshold, 0, _story.FinalStationName, thu, nguyen);
        }

        /// <summary>User 2026-12-14: one button per day-3 ending (sample summary with real labels, display only, no ledger or flag change).</summary>
        private void PlayDay3End(string label, bool enough, bool kid, bool an)
        {
            if (_story.Runner.IsRunning)
            {
                Say("Đang có hội thoại: đóng hội thoại trước.");
                return;
            }

            var rows = new List<DaySummaryRow>();
            if (enough)
            {
                rows.Add(new DaySummaryRow("Nhường ghế cho chị Xuân", 2));
                rows.Add(new DaySummaryRow("Thuyết phục anh Dũng", 2));
                rows.Add(new DaySummaryRow("Đối chất Thiên Bảo về cái ví", 2));
                rows.Add(new DaySummaryRow("Vạch trần lời nói dối của Gia Huy", 1));
            }
            else
            {
                rows.Add(new DaySummaryRow("Nhường ghế cho chị Xuân", 2));
                rows.Add(new DaySummaryRow("Đánh giá Gia Huy qua hình xăm", -1));
            }

            if (an)
            {
                rows.Add(new DaySummaryRow("Trả ví cho Thiên Ân", 2));
            }

            var summary = new DaySummary(3, rows, _story.RewardThreshold, 0, _story.FinalStationName, gamerKidWon: kid, anHelped: an);
            if (_story.ShowDaySummary(summary))
            {
                _panel.gameObject.SetActive(false);
                Say($"Màn cuối ngày 3: {label}.");
            }
            else
            {
                Say("Màn cuối ngày đang mở.");
            }
        }

        /// <summary>User 2026-12-13: one button plays the whole day-end screen (dark intro, phone, result chat, comic reaction, mascot) on a
        /// day-1 sample summary; each press shows the next ending (crush taken → crush yes → Quỳnh Anh). Display only, no ledger change.</summary>
        private void PlayDayEndDemo()
        {
            if (_story.Runner.IsRunning)
            {
                Say("Đang có hội thoại: đóng hội thoại trước.");
                return;
            }

            (string label, int merit, int photos)[] endings =
            {
                ("Crush có bồ", 0, 0),
                ("Crush đồng ý", 7, 0),
                ("Cua được Quỳnh Anh", 7, 3),
            };
            (string label, int merit, int photos) ending = endings[_dayEndDemoStep % endings.Length];
            if (_story.ShowDaySummary(SampleDaySummary(ending.merit, ending.photos, 1)))
            {
                _dayEndDemoStep++;
                _panel.gameObject.SetActive(false); // the panel would cover the screen
                Say($"Màn cuối ngày: {ending.label}. Bấm lần nữa để xem kết cục kế tiếp.");
            }
            else
            {
                Say("Màn cuối ngày đang mở.");
            }
        }

        private void ToggleCycle(bool station)
        {
            if (station ? _cycleStations : _cycleWeather)
            {
                if (station) _cycleStations = false;
                else _cycleWeather = false;
                UpdatePreviewStatus();
                return;
            }
            PreviewBackground(station, true);
        }

        private void PreviewBackground(bool station, bool cycle)
        {
            if (_outside == null) _outside = FindAnyObjectByType<OutsideViewScroller>();
            if (_outside == null)
            {
                ResetBackground();
                Say("Không tìm thấy ngoại cảnh.");
                return;
            }

            if (station)
            {
                _cycleStations = cycle;
                _nextStationPreview = Time.unscaledTime + PreviewSeconds;
                _outside.PreviewLayout = ((_outside.PreviewLayout ?? -1) + 1) % PlatformDressing.LayoutCount;
            }
            else
            {
                _cycleWeather = cycle;
                _nextWeatherPreview = Time.unscaledTime + PreviewSeconds;
                _outside.PreviewDay = (_outside.PreviewDay ?? _outside.WeatherDay) % DayRules.SecretDay + 1;
            }
            UpdatePreviewStatus();
        }

        private void UpdatePreviewStatus()
        {
            if (_outside == null || _previewStatus == null) return;
            string layout = _outside.PreviewLayout is int index ? $"{index + 1}/{PlatformDressing.LayoutCount}" : "thật";
            string weather = _outside.PreviewDay is int day ? $"ngày {day}" : "thật";
            _previewStatus.text = $"Ga {layout}{(_cycleStations ? " (tự đổi)" : "")} · Trời {weather}{(_cycleWeather ? " (tự đổi)" : "")}";
        }

        private void ResetBackground()
        {
            _cycleStations = _cycleWeather = false;
            if (_outside != null)
            {
                _outside.PreviewLayout = null;
                _outside.PreviewDay = null;
            }
            if (_previewStatus != null) _previewStatus.text = "Đang theo hành trình";
        }

        private void NextStation()
        {
            ResetBackground();
            TrainJourney journey = _story.Journey;
            if (journey.IsAtFinalStation)
            {
                Say("Tàu đã ở ga cuối.");
                return;
            }

            journey.AdvanceTo(journey.CurrentStationIndex + 1, "dev panel");
            Say("Tàu đến ga: " + journey.CurrentStationName);
        }

        private void StandUp()
        {
            if (!_player.CurrentSeat.HasValue)
            {
                Say("Nhân vật đang đứng rồi.");
                return;
            }

            _player.RequestStandUp();
            Say("Đang đứng dậy...");
        }

        private void GoToCar(int car)
        {
            Transform floor = FindFloor(car);
            if (floor != null && Teleport(floor.position.x))
            {
                Say($"Đã đến toa {car}.");
            }
        }

        private void TalkTo(NpcActor npc)
        {
            if (npc == null || !Teleport(npc.transform.position.x - NpcSideOffset))
            {
                return;
            }

            InteractionResult result = _router.Router.TryInteract(npc);
            Say(result == InteractionResult.Accepted ? $"Đang nói chuyện với {npc.Npc}." : $"{npc.Npc}: không mở được ({result}).");
        }

        private void AbortDialogue()
        {
            if (!_story.Runner.IsRunning)
            {
                Say("Không có hội thoại nào đang mở.");
                return;
            }

            _story.Runner.Abort();
            Say("Đã đóng hội thoại (Aborted).");
        }

        private void StartPhotoGame()
        {
            if (_story.PhotoMinigame == null)
            {
                Say("Scene không có NPC chụp ảnh.");
                return;
            }

            if (_story.StoryState.Get(StoryFlags.PhotoDone))
            {
                Say("Đã chơi rồi: bấm \"Reset chụp ảnh\" để chơi lại.");
                return;
            }

            if (_story.Runner.IsRunning)
            {
                Say("Đang có hội thoại: đóng hội thoại trước.");
                return;
            }

            // Started directly (not through START_PHOTO_MINIGAME, which runs once per run), so it can be replayed after a reset.
            Say(_story.PhotoMinigame.StartForDebug() ? "Mini game chụp ảnh: bắt đầu." : "Mini game chụp ảnh: không bắt đầu được.");
        }

        /// <summary>DL-515: clears this run's photo result (D1_PHOTO_DONE, D1_PHOTO_SHARP_*) and closes the game if open.</summary>
        private void ResetPhotoGame()
        {
            if (_story.PhotoMinigame == null)
            {
                Say("Scene không có NPC chụp ảnh.");
                return;
            }

            _story.PhotoMinigame.ResetForDebug();
            Refresh();
            Say("Đã reset chụp ảnh: nói chuyện lại với Quỳnh Anh hoặc bấm \"Chơi chụp ảnh\".");
        }

        private void SetSpeed(float scale)
        {
            Time.timeScale = scale;
            Say($"Tốc độ game ×{scale:0}.");
        }

        private void Restart()
        {
            Time.timeScale = 1f;
            DayCarryOver.Clear(); // a full restart begins at day 1
            Scene scene = SceneManager.GetActiveScene();
#if UNITY_EDITOR
            UnityEditor.SceneManagement.EditorSceneManager.LoadSceneInPlayMode(scene.path, new LoadSceneParameters(LoadSceneMode.Single));
#else
            SceneManager.LoadScene(scene.buildIndex);
#endif
        }

        private void ToggleFlag(StoryFlagId flag)
        {
            bool value = !_story.StoryState.Get(flag);
            _story.StoryState.Set(flag, value);
            Say($"{flag} = {(value ? 1 : 0)}");
        }

        /// <returns>False (with a message) while the player is seated or the game is not in Gameplay.</returns>
        private bool Teleport(float x)
        {
            if (_player.CurrentSeat.HasValue || _player.Pose != PlayerPose.Standing)
            {
                Say("Hãy bấm \"Đứng dậy\" trước (nhân vật đang ngồi).");
                return false;
            }

            if (_story.Runner.IsRunning)
            {
                Say("Đang có hội thoại: đóng nó trước.");
                return false;
            }

            Vector3 position = _player.transform.position;
            position.x = x;
            _player.transform.position = position;
            if (_player.TryGetComponent(out Rigidbody2D body))
            {
                body.position = new Vector2(x, body.position.y);
                body.linearVelocity = Vector2.zero;
            }

            return true;
        }

        private void Say(string text)
        {
            if (_message != null)
            {
                _message.text = text;
            }

            Debug.Log("[DevPanel] " + text);
        }

        private void Refresh()
        {
            if (!_built || _story.StoryState == null)
            {
                return;
            }

            TrainJourney journey = _story.Journey;
            string secret = DayRules.SecretDayUnlocked(_story.StoryState) ? "mở" : "khóa";
            _status.text = $"Ngày {_story.CurrentDay} (ngày 4: {secret}) · Ga {journey.CurrentStationIndex + 1}/{journey.FinalStationIndex + 1}: {journey.CurrentStationName}\n" +
                           $"Investigate: {_story.InvestigateBudget.Remaining}/{_story.InvestigateBudget.Limit} · Merit hôm nay: {_story.Merit.DailyMerit}";
            foreach ((StoryFlagId flag, Image background, TMP_Text label) in _flagRows)
            {
                bool on = _story.StoryState.Get(flag);
                background.color = on ? OnColor : ButtonColor;
                label.text = (on ? "[x] " : "[  ] ") + flag;
            }

            foreach ((float scale, Image background) in _speedRows)
            {
                background.color = Mathf.Approximately(Time.timeScale, scale) ? OnColor : ButtonColor;
            }
        }

        // ---------- UI construction ----------

        private bool EnsureBuilt()
        {
            if (_built)
            {
                return true;
            }

            if (_story == null) _story = FindFirstObjectByType<StorySystemsHost>();
            if (_player == null) _player = FindFirstObjectByType<PlayerController>();
            if (_router == null) _router = FindFirstObjectByType<InteractionRouterHost>();
            if (_story == null || _story.StoryState == null || _player == null || _router == null)
            {
                Debug.LogWarning("[DevPanel] The story systems, the player or the interaction router are missing (or not started yet).");
                return false;
            }

            if (_font == null)
            {
                TMP_Text any = FindFirstObjectByType<TMP_Text>(FindObjectsInactive.Include);
                _font = any != null ? any.font : null;
            }

            Build();
            _built = true;
            return true;
        }

        private void Start()
        {
            // The DEV button exists from the start; the panel itself is built on first open.
            BuildToggleButton();
        }

        private Canvas _canvas;

        private Canvas RootCanvas()
        {
            if (_canvas != null)
            {
                return _canvas;
            }

            var go = new GameObject("DevPanelCanvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            go.transform.SetParent(transform, false);
            _canvas = go.GetComponent<Canvas>();
            _canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            _canvas.sortingOrder = _sortingOrder;
            var scaler = go.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;
            return _canvas;
        }

        private void BuildToggleButton()
        {
            if (!DebugVisuals.Show)
            {
                return; // no "DEV" button in the game view; F1 / F4 still open the panel
            }

            if (_font == null)
            {
                TMP_Text any = FindFirstObjectByType<TMP_Text>(FindObjectsInactive.Include);
                _font = any != null ? any.font : null;
            }

            RectTransform button = NewRect("DevToggle", RootCanvas().transform);
            button.anchorMin = button.anchorMax = button.pivot = new Vector2(1f, 0f);
            button.anchoredPosition = new Vector2(-12f, 12f);
            button.sizeDelta = new Vector2(90f, 44f);
            MakeButton(button, "DEV", Toggle, new Color(0.6f, 0.15f, 0.15f, 0.85f));
        }

        private void Build()
        {
            _panel = NewRect("DevPanel", RootCanvas().transform);
            _panel.anchorMin = new Vector2(1f, 0f);
            _panel.anchorMax = new Vector2(1f, 1f);
            _panel.pivot = new Vector2(1f, 0.5f);
            _panel.offsetMin = new Vector2(-PanelWidth - 12f, 70f); // above the DEV button
            _panel.offsetMax = new Vector2(-12f, -64f); // below the Merit counter
            _panel.gameObject.AddComponent<Image>().color = PanelColor;

            // Scroll view.
            RectTransform viewport = NewRect("Viewport", _panel);
            viewport.anchorMin = Vector2.zero;
            viewport.anchorMax = Vector2.one;
            viewport.offsetMin = new Vector2(12f, 12f);
            viewport.offsetMax = new Vector2(-12f - ScrollbarWidth - 6f, -12f); // room for the scrollbar
            viewport.gameObject.AddComponent<RectMask2D>();
            viewport.gameObject.AddComponent<Image>().color = Color.clear;

            _content = NewRect("Content", viewport);
            _content.anchorMin = new Vector2(0f, 1f);
            _content.anchorMax = new Vector2(1f, 1f);
            _content.pivot = new Vector2(0.5f, 1f);
            _content.sizeDelta = Vector2.zero;
            var layout = _content.gameObject.AddComponent<VerticalLayoutGroup>();
            layout.spacing = 6f;
            layout.childControlHeight = true;
            layout.childControlWidth = true;
            layout.childForceExpandHeight = false;
            _content.gameObject.AddComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            var scroll = _panel.gameObject.AddComponent<ScrollRect>();
            scroll.viewport = viewport;
            scroll.content = _content;
            scroll.horizontal = false;
            scroll.scrollSensitivity = 30f;
            scroll.movementType = ScrollRect.MovementType.Clamped;
            scroll.verticalScrollbar = BuildScrollbar();
            scroll.verticalScrollbarVisibility = ScrollRect.ScrollbarVisibility.Permanent;

            Label("DEV PANEL (F1)", 30f, HeaderColor, 40f);
            _status = Label(string.Empty, 22f, Color.white, 60f);
            _message = Label("Chọn một chức năng.", 20f, new Color(0.7f, 0.9f, 1f), 52f);

            Header("Thử nhanh UI ngày 2 (tạm)");
            Row(("Bản đồ shipper", PreviewShipperMap), ("Đối chiếu chứng từ", PreviewNguyenComparison));
            Row(("Tin về Nguyên", () => PreviewDayTwoPhone(false, false, true, 2)),
                ("Thư: điểm và học bổng", () => PreviewDayTwoPhone(true, true, false, 2)));
            Row(("Không giúp Thư: 9/10", () => PreviewDayTwoPhone(true, false, false, 2)),
                ("Thiếu Công đức + Thư", () => PreviewDayTwoPhone(false, true, false, 1)));
            Row(("Thư + tin về Nguyên", () => PreviewDayTwoPhone(true, true, true, 2)),
                ("Rớt môn (3 hình)", () => PreviewDayTwoPhone(false, false, false, 1)));

            Header("Ngày");
            Row(("< Ngày trước", () => ChangeDay(-1)), ("Ngày sau >", () => ChangeDay(1)));
            Row(("Hồi lượt Investigate", RefillInvestigate));

            Header("Tàu");
            Row(("Ga tiếp theo", NextStation));

            Header("Xem thử nền · mỗi 1,5 giây");
            _previewStatus = Label("Đang theo hành trình", 19f, Color.white, 32f);
            Row(("Đổi nền ga", () => PreviewBackground(true, false)),
                ("Spam nền ga", () => ToggleCycle(true)));
            Row(("Đổi thời tiết", () => PreviewBackground(false, false)),
                ("Spam thời tiết", () => ToggleCycle(false)));
            Row(("Trả về nền thật", ResetBackground));

            Header("Di chuyển");
            Row(("Đứng dậy", StandUp));
            var cars = new List<(string, Action)>();
            for (int car = 1; car <= 4; car++)
            {
                int index = car;
                if (FindFloor(index) != null)
                {
                    cars.Add(($"Toa {index}", () => GoToCar(index)));
                }
            }

            Row(cars.ToArray());

            Header("Nói chuyện với NPC (dịch tới cạnh rồi click)");
            var npcs = new List<NpcActor>(FindObjectsByType<NpcActor>(FindObjectsSortMode.None));
            npcs.Sort((a, b) => a.transform.position.x.CompareTo(b.transform.position.x));
            var pair = new List<(string, Action)>();
            foreach (NpcActor npc in npcs)
            {
                if (!npc.IsInteractable)
                {
                    continue;
                }

                NpcActor target = npc;
                pair.Add((npc.Npc.ToString().Replace("NPC_", string.Empty), () => TalkTo(target)));
                if (pair.Count == 2)
                {
                    Row(pair.ToArray());
                    pair.Clear();
                }
            }

            if (pair.Count > 0)
            {
                Row(pair.ToArray());
            }

            Header("Mở thẳng màn Investigate (mọi NPC có spot)");
            var investigateNpcs = new List<NpcId>(_story.Investigate.NpcsWithSets);
            investigateNpcs.Sort((a, b) => string.CompareOrdinal(a.ToString(), b.ToString()));
            var investigateRow = new List<(string, Action)>();
            foreach (NpcId npc in investigateNpcs)
            {
                NpcId target = npc;
                investigateRow.Add((npc.ToString().Replace("NPC_", string.Empty), () => OpenInvestigate(target)));
                if (investigateRow.Count == 3)
                {
                    Row(investigateRow.ToArray());
                    investigateRow.Clear();
                }
            }

            if (investigateRow.Count > 0)
            {
                Row(investigateRow.ToArray());
            }

            Header("Hội thoại / mini game");
            Row(("Đóng hội thoại", AbortDialogue), ("Chơi chụp ảnh", StartPhotoGame));
            Row(("Reset chụp ảnh", ResetPhotoGame), ("Chơi đồng hồ (anh Hưng)", StartClockGame));
            Row(("Game điện thoại (nhóc)", StartPhoneGame), ("Mở đầu Hệ thống", StartOpeningSystem));
            Row(("Bắt mèo (đèn xanh đèn đỏ)", StartCatChase));
            Row(("Cảnh cầu hôn (Khánh)", StartKhanhProposal));
            Row(("Game hứng đồ (cô Hạnh)", StartHanhCatch), ("Cô Hạnh đổ đồ", SpillHanh));
            Row(("Popup Công đức +3", () => PreviewMerit(3)), ("Popup Công đức -2", () => PreviewMerit(-2)), ("Spam popup Công đức", SpamMeritPopups));
            Row(("Màn cuối ngày: cả flow (bấm lần lượt 3 kết cục)", PlayDayEndDemo));
            Row(("Cuối ngày 2: đủ → điểm cao", () => PlayDay2End("đủ công đức: điểm cao", true, false, false)),
                ("Cuối ngày 2: đủ + Thư → cập nhật điểm", () => PlayDay2End("đủ + giúp Thư: cập nhật điểm", true, true, false)));
            Row(("Cuối ngày 2: đủ + vạch trần Nguyên → báo", () => PlayDay2End("đủ + vạch trần Nguyên: tin báo", true, false, true)),
                ("Cuối ngày 2: đủ + Thư + Nguyên → tất cả", () => PlayDay2End("đủ + Thư + Nguyên: cập nhật điểm + tin báo", true, true, true)));
            Row(("Thiếu điểm: báo + rớt môn", () => PlayDay2End("tin Nguyên + rớt môn", false, false, true)),
                ("Thiếu điểm: rớt môn", () => PlayDay2End("rớt môn", false, false, false)));
            Row(("Cuối ngày 3: thiếu → rớt ví", () => PlayDay3End("thiếu công đức: rớt ví", false, false, false)),
                ("Cuối ngày 3: đủ → học bổng", () => PlayDay3End("đủ công đức: học bổng 5 củ", true, false, false)));
            Row(("Cuối ngày 3: đủ + nhóc → vé số", () => PlayDay3End("đủ + giúp nhóc: học bổng + vé số", true, true, false)),
                ("Cuối ngày 3: đủ + Ân → việc IT", () => PlayDay3End("đủ + giúp Thiên Ân: học bổng + việc IT", true, false, true)));
            Row(("Cuối ngày 3: đủ + nhóc + Ân → tất cả", () => PlayDay3End("đủ + nhóc + Thiên Ân: học bổng + vé số + việc IT", true, true, true)));
            Row(("Tổng kết ngày (thật)", () => ShowDaySummary(-1)), ("Tổng kết mẫu: đủ", () => ShowDaySummary(7)), ("Tổng kết mẫu: thiếu", () => ShowDaySummary(0)), ("Tổng kết mẫu: đủ + 3 ảnh", () => ShowDaySummary(7, 3)));

            Header("Tốc độ game");
            RectTransform speedRow = Row(("×1", () => SetSpeed(1f)), ("×2", () => SetSpeed(2f)), ("×4", () => SetSpeed(4f)));
            float[] scales = { 1f, 2f, 4f };
            for (int i = 0; i < scales.Length; i++)
            {
                _speedRows.Add((scales[i], speedRow.GetChild(i).GetComponent<Image>()));
            }

            Header("Chơi lại");
            Row(("Chơi lại scene từ đầu", Restart));

            Header("Cờ cốt truyện (click để bật/tắt)");
            foreach (StoryFlagDefinition definition in StoryFlags.CreatePrototype1Catalog())
            {
                if (definition.IsComposite)
                {
                    continue;
                }

                StoryFlagId flag = definition.Id;
                RectTransform row = Row((flag.ToString(), () => ToggleFlag(flag)));
                Transform button = row.GetChild(0);
                TMP_Text label = button.GetComponentInChildren<TMP_Text>();
                label.alignment = TextAlignmentOptions.MidlineLeft;
                label.fontSize = 18f;
                _flagRows.Add((flag, button.GetComponent<Image>(), label));
            }

            _panel.gameObject.SetActive(false);
        }

        private static Transform FindFloor(int car)
        {
            GameObject floor = GameObject.Find($"Train/Carriage_T{car}/Geometry/Floor");
            return floor != null ? floor.transform : null;
        }

        /// <summary>A draggable bar on the panel's right edge (the mouse wheel also scrolls).</summary>
        private Scrollbar BuildScrollbar()
        {
            RectTransform track = NewRect("Scrollbar", _panel);
            track.anchorMin = new Vector2(1f, 0f);
            track.anchorMax = new Vector2(1f, 1f);
            track.pivot = new Vector2(1f, 0.5f);
            track.offsetMin = new Vector2(-12f - ScrollbarWidth, 12f);
            track.offsetMax = new Vector2(-12f, -12f);
            track.gameObject.AddComponent<Image>().color = new Color(1f, 1f, 1f, 0.08f);

            RectTransform area = NewRect("SlidingArea", track);
            area.anchorMin = Vector2.zero;
            area.anchorMax = Vector2.one;
            area.offsetMin = Vector2.zero;
            area.offsetMax = Vector2.zero;

            RectTransform handle = NewRect("Handle", area);
            handle.offsetMin = Vector2.zero;
            handle.offsetMax = Vector2.zero;
            Image handleImage = handle.gameObject.AddComponent<Image>();
            handleImage.color = new Color(1f, 1f, 1f, 0.45f);

            Scrollbar bar = track.gameObject.AddComponent<Scrollbar>();
            bar.direction = Scrollbar.Direction.BottomToTop;
            bar.handleRect = handle;
            bar.targetGraphic = handleImage;
            return bar;
        }

        private void Header(string text) => Label(text, 24f, HeaderColor, 36f);

        private TMP_Text Label(string text, float size, Color color, float height)
        {
            RectTransform rect = NewRect("Label", _content);
            rect.gameObject.AddComponent<LayoutElement>().preferredHeight = height;
            TMP_Text label = AddText(rect, text, size, color);
            label.alignment = TextAlignmentOptions.MidlineLeft;
            label.textWrappingMode = TextWrappingModes.Normal;
            return label;
        }

        private RectTransform Row(params (string Text, Action Click)[] buttons)
        {
            RectTransform row = NewRect("Row", _content);
            row.gameObject.AddComponent<LayoutElement>().preferredHeight = RowHeight;
            var layout = row.gameObject.AddComponent<HorizontalLayoutGroup>();
            layout.spacing = 6f;
            layout.childControlWidth = true;
            layout.childControlHeight = true;
            layout.childForceExpandWidth = true;
            foreach ((string text, Action click) in buttons)
            {
                MakeButton(NewRect("Button", row), text, click, ButtonColor);
            }

            return row;
        }

        private void MakeButton(RectTransform rect, string text, Action click, Color color)
        {
            Image background = rect.gameObject.AddComponent<Image>();
            background.color = color;
            Button button = rect.gameObject.AddComponent<Button>();
            button.targetGraphic = background;
            button.onClick.AddListener(() => click());
            RectTransform labelRect = NewRect("Text", rect);
            labelRect.anchorMin = Vector2.zero;
            labelRect.anchorMax = Vector2.one;
            labelRect.offsetMin = new Vector2(8f, 0f);
            labelRect.offsetMax = new Vector2(-8f, 0f);
            TMP_Text label = AddText(labelRect, text, 20f, Color.white);
            label.raycastTarget = false;
        }

        private TMP_Text AddText(RectTransform rect, string text, float size, Color color)
        {
            TextMeshProUGUI label = rect.gameObject.AddComponent<TextMeshProUGUI>();
            if (_font != null)
            {
                label.font = _font;
            }

            UiText.ShowLiterally(label);
            label.text = text;
            label.fontSize = size;
            label.color = color;
            label.alignment = TextAlignmentOptions.Center;
            label.textWrappingMode = TextWrappingModes.NoWrap;
            label.overflowMode = TextOverflowModes.Ellipsis;
            return label;
        }

        private static RectTransform NewRect(string name, Transform parent)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.layer = LayerMask.NameToLayer("UI") >= 0 ? LayerMask.NameToLayer("UI") : 0;
            var rect = (RectTransform)go.transform;
            rect.SetParent(parent, false);
            return rect;
        }
    }
}
