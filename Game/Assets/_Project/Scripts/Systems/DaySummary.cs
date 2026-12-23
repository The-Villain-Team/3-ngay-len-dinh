using System;
using System.Collections.Generic;
using CongQuaExpress.Core;

namespace CongQuaExpress.Systems
{
    /// <summary>One line of the end-of-day summary: what happened and the Merit it gave (negative = lost).</summary>
    public readonly struct DaySummaryRow
    {
        public DaySummaryRow(string label, int value)
        {
            Label = label;
            Value = value;
        }

        public string Label { get; }

        public int Value { get; }
    }

    /// <summary>
    /// Data of the end-of-day "Hệ thống Tích Đức" summary window (user 2026-12-06; UI only, nothing triggers it automatically yet:
    /// Day End is not built, DL-519). Today's Merit = the awards recorded since the day's scene loaded (the ledger breakdown is empty
    /// at the start of every day); the threshold comes from <see cref="MeritConfig"/> (7, DL-116). No concrete reward or punishment
    /// exists yet (ST-05), so the result is only "enough / not enough" (PROPOSED).
    /// </summary>
    public sealed class DaySummary
    {
        /// <summary>Sharp photos needed for Quỳnh Anh's day-1 reward (all three, user 2026-12-13, PROPOSED).</summary>
        public const int QuynhAnhPhotos = 3;

        public DaySummary(int day, IReadOnlyList<DaySummaryRow> rows, int threshold, int sharpPhotos = 0, string place = null,
            bool thuShipperBonus = false, bool nguyenExposed = false, bool gamerKidWon = false, bool anHelped = false,
            bool thuScoreUpdateSeen = false)
        {
            Day = day;
            Rows = rows ?? Array.Empty<DaySummaryRow>();
            Threshold = Math.Max(0, threshold);
            SharpPhotos = Math.Max(0, sharpPhotos);
            Place = place ?? string.Empty;
            ThuShipperBonus = thuShipperBonus && !thuScoreUpdateSeen;
            NguyenExposed = nguyenExposed;
            GamerKidWon = gamerKidWon;
            AnHelped = anHelped;
            foreach (DaySummaryRow row in Rows)
            {
                if (row.Value > 0)
                {
                    Earned += row.Value;
                }
                else
                {
                    Lost += -row.Value;
                }
            }
        }

        public int Day { get; }

        public IReadOnlyList<DaySummaryRow> Rows { get; }

        public int Threshold { get; }

        public int Earned { get; }

        public int Lost { get; }

        /// <summary>Earned − Lost for the day.</summary>
        public int Total => Earned - Lost;

        /// <summary>True when today's Merit reaches the threshold (reward); otherwise the punishment result.</summary>
        public bool Eligible => Total >= Threshold;

        /// <summary>Day 1: sharp photos taken for Quỳnh Anh in the photo mini game (0–3, flags <c>D1_PHOTO_SHARP_n</c>).</summary>
        public int SharpPhotos { get; }

        /// <summary>Where the day ended (the final station's name); may be empty.</summary>
        public string Place { get; }

        /// <summary>Day 2: Thư was helped and the school score update has not been shown yet.</summary>
        public bool ThuShipperBonus { get; }

        /// <summary>
        /// Day 2: Nguyên was exposed (<c>D2_NGUYEN_EXPOSED</c>). The day-end phone then ends with the news of his arrest, with or without
        /// enough Merit (user 2026-12-13).
        /// </summary>
        public bool NguyenExposed { get; }

        /// <summary>Day 3: the kid's phone game was won (<c>D3_GAMER_KID_WON</c>): with enough Merit, his lottery ticket wins 10 million (user 2026-12-14).</summary>
        public bool GamerKidWon { get; }

        /// <summary>Day 3: Thiên Ân got his wallet back (<c>D3_AN_HELPED</c>): with enough Merit, he refers the player to an IT job (user 2026-12-14).</summary>
        public bool AnHelped { get; }

        /// <summary>
        /// Day 1 resolves the photo or crush story. Day 2 reaches the school notification when the daily threshold is met. Day 3
        /// (user 2026-12-14): enough Merit = the 5-million scholarship, not enough = the player drops his wallet.
        /// </summary>
        public DayEndOutcome Outcome
        {
            get
            {
                if (Day == 2 && Eligible)
                {
                    return DayEndOutcome.HighTestScore;
                }

                if (Day == 3)
                {
                    return Eligible ? DayEndOutcome.Scholarship : DayEndOutcome.WalletLost;
                }

                if (Day != 1)
                {
                    return DayEndOutcome.None;
                }

                if (!Eligible)
                {
                    return DayEndOutcome.CrushTaken;
                }

                return SharpPhotos >= QuynhAnhPhotos ? DayEndOutcome.QuynhAnh : DayEndOutcome.CrushYes;
            }
        }

        /// <summary>Builds the summary from the ledger's recorded awards (zero-value awards are skipped).</summary>
        public static DaySummary FromLedger(int day, IMeritLedger ledger, int threshold, int sharpPhotos = 0, string place = null,
            bool thuShipperBonus = false, bool nguyenExposed = false, bool gamerKidWon = false, bool anHelped = false,
            bool thuScoreUpdateSeen = false)
        {
            var rows = new List<DaySummaryRow>();
            if (ledger != null)
            {
                foreach (MeritEntry entry in ledger.Breakdown)
                {
                    if (entry.Value != 0)
                    {
                        rows.Add(new DaySummaryRow(MeritLabels.For(entry.Award), entry.Value));
                    }
                }
            }

            return new DaySummary(day, rows, threshold, sharpPhotos, place, thuShipperBonus, nguyenExposed, gamerKidWon, anHelped,
                thuScoreUpdateSeen);
        }
    }

    /// <summary>The concrete end-of-day result shown after the Merit summary.</summary>
    public enum DayEndOutcome
    {
        /// <summary>No concrete content for this day yet: only the Merit summary.</summary>
        None,

        /// <summary>Enough Merit and three sharp photos: Quỳnh Anh writes back ("cua được Quỳnh Anh").</summary>
        QuynhAnh,

        /// <summary>Enough Merit: the crush agrees to a date ("quen được crush").</summary>
        CrushYes,

        /// <summary>Not enough Merit: the crush already has a partner ("crush có bồ").</summary>
        CrushTaken,

        HighTestScore,

        /// <summary>Day 3, enough Merit: a 5-million scholarship (+ the kid's lottery ticket / Thiên Ân's job referral as follow-ups).</summary>
        Scholarship,

        /// <summary>Day 3, not enough Merit: the player drops his wallet and loses the money in it.</summary>
        WalletLost,
    }

    /// <summary>Player-facing names of the Merit awards (wording PROPOSED); unknown IDs show their ID.</summary>
    public static class MeritLabels
    {
        private static readonly Dictionary<string, string> Names = new Dictionary<string, string>
        {
            { MeritAwards.BaoSeatGiven.ToString(), "Nhường ghế cho Báo" },
            { MeritAwards.KhanhEnding1.ToString(), "Khuyên anh Khánh cầu hôn" },
            { MeritAwards.KhanhEnding2.ToString(), "An ủi anh Khánh" },
            { MeritAwards.QuanSeatGiven.ToString(), "Nhường ghế cho Quân" },
            { MeritAwards.GirlWarned.ToString(), "Cảnh báo Nhi về Quân" },
            { MeritAwards.PhotoSharp.ToString(), "Chụp ảnh đẹp cho Quỳnh Anh" },
            { MeritAwards.WorkerSeatGiven.ToString(), "Nhường ghế cho anh công nhân" },
            { MeritAwards.WorkerRefused.ToString(), "Từ chối nhường ghế anh công nhân" },
            { MeritAwards.HanhSeatGiven.ToString(), "Nhường ghế cho cô Hạnh" },
            { MeritAwards.HanhRefused.ToString(), "Từ chối nhường ghế cô Hạnh" },
            { MeritAwards.HanhCleaned.ToString(), "Giúp cô Hạnh nhặt đồ bị rơi" },
            { MeritAwards.ThuShipperHelped.ToString(), "Giúp Thư tìm chỗ shipper đợi" },
            { MeritAwards.CatReturned.ToString(), "Bắt mèo Mướp về cho bà cụ" },
            { MeritAwards.NguyenSeatGiven.ToString(), "Nhường ghế cho Nguyên" },
            { MeritAwards.LanSeatGiven.ToString(), "Nhường ghế cho cô Lan" },
            { MeritAwards.LanRefused.ToString(), "Từ chối nhường ghế cô Lan" },
            { MeritAwards.KhangExposed.ToString(), "Vạch trần Khang" },
            { MeritAwards.KhangBackedOff.ToString(), "Bênh vực Hoa Mai trước Khang" },
            { MeritAwards.NguyenExposed.ToString(), "Vạch trần quỹ từ thiện giả của Nguyên" },
            { MeritAwards.DungConvinced.ToString(), "Thuyết phục anh Dũng" },
            { MeritAwards.ThievesAccused.ToString(), "Đối chất Thiên Bảo về cái ví" },
            { MeritAwards.AnHelped.ToString(), "Trả ví cho Thiên Ân" },
            { MeritAwards.WalletTheftReported.ToString(), "Báo chú Chương về vụ mất ví" },
            { MeritAwards.HuyTattooPrejudice.ToString(), "Đánh giá Gia Huy qua hình xăm" },
            { MeritAwards.XuanSeatGiven.ToString(), "Nhường ghế cho chị Xuân" },
            { MeritAwards.XuanIgnored.ToString(), "Không để tâm chị Xuân" },
        };

        public static string For(MeritAwardId award)
        {
            string id = award.ToString();
            return Names.TryGetValue(id, out string name) ? name : id;
        }
    }

    /// <summary>The window that shows a <see cref="DaySummary"/>; implemented by the UI.</summary>
    public interface IDaySummaryView
    {
        /// <summary>Shows the summary; calls <paramref name="closed"/> once when the player closes it.</summary>
        void Show(DaySummary summary, Action closed);

        void Hide();
    }

    /// <summary>
    /// Shows the end-of-day summary in the Cutscene mode (like the opening scene, so events wait) and ends when it is closed.
    /// Plain C#; the story host owns it.
    /// </summary>
    public sealed class DaySummaryFlow : IDisposable
    {
        private readonly IGameState _gameState;
        private readonly IDaySummaryView _view;
        private GameModeHandle _mode;

        public DaySummaryFlow(IGameState gameState, IDaySummaryView view)
        {
            _gameState = gameState ?? throw new ArgumentNullException(nameof(gameState));
            _view = view ?? throw new ArgumentNullException(nameof(view));
        }

        public bool IsShowing { get; private set; }

        /// <summary>The summary currently shown (or shown last).</summary>
        public DaySummary Current { get; private set; }

        /// <summary>Raised once when the player closes the window.</summary>
        public event Action Closed;

        /// <summary>Shows <paramref name="summary"/>; false while a summary is already open.</summary>
        public bool Show(DaySummary summary)
        {
            if (summary == null)
            {
                throw new ArgumentNullException(nameof(summary));
            }

            if (IsShowing)
            {
                return false;
            }

            IsShowing = true;
            Current = summary;
            _mode = _gameState.EnterMode(GameMode.Cutscene, this);
            _view.Show(summary, OnClosed);
            return true;
        }

        /// <summary>Closes the window at once (tests, dev panel). False when nothing is shown.</summary>
        public bool Close()
        {
            if (!IsShowing)
            {
                return false;
            }

            _view.Hide();
            OnClosed();
            return true;
        }

        public void Dispose()
        {
            if (IsShowing)
            {
                IsShowing = false;
                _view.Hide();
            }

            ReleaseMode();
        }

        private void OnClosed()
        {
            if (!IsShowing)
            {
                return;
            }

            IsShowing = false;
            ReleaseMode();
            Closed?.Invoke();
        }

        private void ReleaseMode()
        {
            GameModeHandle mode = _mode;
            _mode = null;
            if (mode != null)
            {
                _gameState.ExitMode(mode);
            }
        }
    }
}
