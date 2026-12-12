using System;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

namespace CongQuaExpress.Systems
{
    /// <summary>
    /// Day 1 journey and station time (integrated slice, DL-488). Plain C#; owned by the <see cref="StorySystemsHost"/>.
    /// <list type="bullet">
    /// <item><b>One station = one time unit.</b> Time passes only when a deliberate gameplay action is completed and charges its cost
    /// through <see cref="Spend"/> (refusing a seat request, sitting down after giving one's seat away, chosen dialogue options). Reading
    /// dialogue, walking, UI and waiting never advance the train.</item>
    /// <item><b>Single mechanism:</b> every advance goes through this class and raises <see cref="StationArrived"/> once for every station
    /// reached, in order (an advance by 2 reports both stations), so station-triggered events never miss their station.</item>
    /// <item><b>No double charge:</b> a charge may carry a once-key (for example an event ID); a second charge with the same key changes
    /// nothing. Callers charge only after their action completed successfully, so cancelled, failed and aborted actions cost nothing.</item>
    /// <item>A charge made while arrivals are being reported (from a <see cref="StationArrived"/> handler) is queued and applied after
    /// the current advance, never recursively.</item>
    /// <item>The train never passes the final station (Bến xe Suối Tiên). What happens there is <see cref="DayEndFlow"/> (DL-534).</item>
    /// </list>
    /// Station list: the last 9 stations of GDD §3.1 (DL-119, shortened by the user to 9, DL-534), index 0 = Thảo Điền.
    /// </summary>
    public sealed class TrainJourney
    {
        /// <summary>The 9 stations of every day, in order (user 2026-12-09, DL-534: the last 9 of the 14 of GDD §3.1 / DL-119).</summary>
        public static readonly IReadOnlyList<string> Day1Stations = new[]
        {
            "Thảo Điền", "An Phú", "Rạch Chiếc", "Phước Long", "Bình Thái", "Thủ Đức", "Khu Công nghệ cao", "Đại học Quốc gia",
            "Bến xe Suối Tiên",
        };

        /// <summary>
        /// The station before Thảo Điền on the real Metro line 1 (Bến Thành … Tân Cảng, Thảo Điền … Bến xe Suối Tiên). Day 3 starts here
        /// when Anh Hưng's clock was fixed on day 2: one station more for the day (user 2026-12-13, DAY2_PLAN §3.4).
        /// </summary>
        public const string BonusStartStation = "Tân Cảng";

        /// <summary>The day's stations: <see cref="Day1Stations"/>, or with <see cref="BonusStartStation"/> in front (10 stations).</summary>
        public static IReadOnlyList<string> StationsFor(bool bonusStation)
        {
            if (!bonusStation)
            {
                return Day1Stations;
            }

            var stations = new List<string>(Day1Stations.Count + 1) { BonusStartStation };
            stations.AddRange(Day1Stations);
            return stations;
        }

        private readonly IReadOnlyList<string> _stations;
        private readonly HashSet<string> _spentKeys = new HashSet<string>(StringComparer.Ordinal);
        private bool _advancing;
        private int _queued;

        public TrainJourney() : this(Day1Stations)
        {
        }

        public TrainJourney(IReadOnlyList<string> stations, int startIndex = 0)
        {
            if (stations == null || stations.Count < 2)
            {
                throw new ArgumentException("A journey needs at least two stations.", nameof(stations));
            }

            _stations = stations;
            CurrentStationIndex = Mathf.Clamp(startIndex, 0, stations.Count - 1);
        }

        /// <summary>Raised once for every station reached, in order, with its index.</summary>
        public event Action<int> StationArrived;

        public int CurrentStationIndex { get; private set; }

        public string CurrentStationName => _stations[CurrentStationIndex];

        public int FinalStationIndex => _stations.Count - 1;

        public bool IsAtFinalStation => CurrentStationIndex >= FinalStationIndex;

        /// <summary>Stations charged by gameplay actions so far (not counting scripted moves such as the opening departure).</summary>
        public int StationsSpent { get; private set; }

        /// <summary>
        /// Station holds left (user 2026-12-13, DAY2_PLAN §3.4: Anh Hưng's reward on day 2). The next gameplay advance by one or more
        /// stations — a charge through <see cref="Spend"/> or a holdable <see cref="AdvanceTo"/> (the seated clock) — moves one station
        /// fewer: the train "waits for a signal" instead. Scripted moves (dev panel, stubs) are never held.
        /// </summary>
        public int HeldStations { get; private set; }

        /// <summary>Raised when a hold was used, with the index of the station where the train waited.</summary>
        public event Action<int> StationHeld;

        /// <summary>Adds <paramref name="count"/> station holds (see <see cref="HeldStations"/>).</summary>
        public void GrantHold(int count = 1)
        {
            if (count > 0)
            {
                HeldStations += count;
                Debug.Log($"[TrainJourney] {count} station hold(s) granted ({HeldStations} left).");
            }
        }

        /// <summary>The last charge's reason (debug view).</summary>
        public string LastReason { get; private set; } = string.Empty;

        public string GetStationName(int index) => index >= 0 && index < _stations.Count ? _stations[index] : string.Empty;

        /// <summary>True when a charge with that once-key has been made.</summary>
        public bool HasSpent(string onceKey) => !string.IsNullOrEmpty(onceKey) && _spentKeys.Contains(onceKey);

        /// <summary>
        /// Charges <paramref name="stations"/> time units for a completed action and advances the train. Call it only after the action has
        /// completed successfully.
        /// </summary>
        /// <param name="reason">What the time was spent on (log, debug view).</param>
        /// <param name="onceKey">Optional: the action's key; a second charge with the same key is ignored.</param>
        public JourneySpendResult Spend(int stations, string reason, string onceKey = null)
        {
            if (stations < 1)
            {
                Debug.LogWarning($"[TrainJourney] Charge of {stations} station(s) for '{reason}' ignored: invalid cost.");
                return JourneySpendResult.InvalidCost;
            }

            if (HasSpent(onceKey))
            {
                Debug.Log($"[TrainJourney] Charge for '{reason}' ignored: '{onceKey}' was already charged.");
                return JourneySpendResult.AlreadySpent;
            }

            if (IsAtFinalStation && !_advancing)
            {
                Debug.Log($"[TrainJourney] Charge for '{reason}' ignored: the train is at the final station.");
                return JourneySpendResult.AtFinalStation;
            }

            if (!string.IsNullOrEmpty(onceKey))
            {
                _spentKeys.Add(onceKey);
            }

            LastReason = reason ?? string.Empty;
            if (TryUseHold(reason))
            {
                stations--;
                if (stations == 0)
                {
                    return JourneySpendResult.Held;
                }
            }

            StationsSpent += stations;
            Debug.Log($"[TrainJourney] {stations} station(s) spent: {reason}.");
            Advance(stations);
            return JourneySpendResult.Advanced;
        }

        /// <summary>
        /// Scripted move to <paramref name="stationIndex"/> that is not a player action (the opening departure from Bến Thành; until P1-40
        /// the temporary stub reports it, DL-474). Never moves backwards; not counted in <see cref="StationsSpent"/>.
        /// </summary>
        /// <param name="holdable">True for a gameplay move (the seated clock): a station hold (<see cref="HeldStations"/>) keeps the
        /// train one station back.</param>
        /// <returns>True when the train moved.</returns>
        public bool AdvanceTo(int stationIndex, string reason, bool holdable = false)
        {
            int target = Mathf.Min(stationIndex, FinalStationIndex);
            int pending = CurrentStationIndex + (_advancing ? _queued : 0);
            if (target <= pending)
            {
                Debug.Log($"[TrainJourney] Move to station {stationIndex} ({reason}) ignored: the train is already at or past it.");
                return false;
            }

            if (holdable && TryUseHold(reason))
            {
                target--;
                if (target <= pending)
                {
                    return false;
                }
            }

            Debug.Log($"[TrainJourney] Scripted move to station {target} ({reason}).");
            Advance(target - pending);
            return true;
        }

        /// <summary>One line for the debug view.</summary>
        public string Describe() =>
            $"Ga {CurrentStationIndex + 1}/{_stations.Count}: {CurrentStationName} · đã dùng {StationsSpent} ga" +
            (LastReason.Length > 0 ? $" (lần cuối: {LastReason})" : string.Empty);

        /// <summary>
        /// Registers <see cref="SpendCommand"/> as the immediate handler of <c>SPEND_STATIONS</c> (DL-580, user 2026-12-12, replaces DL-488's
        /// "after the dialogue completed"): the train moves on the moment the costly choice is picked, while the conversation goes on.
        /// </summary>
        public bool RegisterSpendCommand(ICommandRegistry commands) =>
            commands != null && commands.Register(new CongQuaExpress.Core.CommandId(CommandIds.SpendStations), argument => SpendCommand(argument));

        /// <summary>
        /// Handler of the <c>SPEND_STATIONS</c> command (DL-580: runs at once, inside the choice, see <see cref="RegisterSpendCommand"/>).
        /// Argument: <c>"&lt;count&gt;"</c> or <c>"&lt;count&gt;:&lt;onceKey&gt;"</c>.
        /// </summary>
        public JourneySpendResult SpendCommand(string argument)
        {
            if (!TryParseCost(argument, out int stations, out string onceKey))
            {
                Debug.LogError($"[TrainJourney] SPEND_STATIONS '{argument}': invalid argument (\"<count>\" or \"<count>:<onceKey>\").");
                return JourneySpendResult.InvalidCost;
            }

            return Spend(stations, "lựa chọn hội thoại" + (onceKey != null ? " " + onceKey : string.Empty), onceKey);
        }

        /// <summary>
        /// Parses a <c>SPEND_STATIONS</c> command argument: <c>"&lt;count&gt;"</c> or <c>"&lt;count&gt;:&lt;onceKey&gt;"</c>.
        /// </summary>
        public static bool TryParseCost(string argument, out int stations, out string onceKey)
        {
            stations = 0;
            onceKey = null;
            if (string.IsNullOrWhiteSpace(argument))
            {
                return false;
            }

            string text = argument.Trim();
            int colon = text.IndexOf(':');
            if (colon >= 0)
            {
                onceKey = text.Substring(colon + 1).Trim();
                text = text.Substring(0, colon).Trim();
                if (onceKey.Length == 0)
                {
                    onceKey = null;
                }
            }

            return int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out stations) && stations >= 1;
        }

        private bool TryUseHold(string reason)
        {
            if (HeldStations <= 0 || IsAtFinalStation)
            {
                return false;
            }

            HeldStations--;
            Debug.Log($"[TrainJourney] Station hold used ({reason}): the train waits at {CurrentStationName} ({HeldStations} left).");
            foreach (Delegate subscriber in StationHeld?.GetInvocationList() ?? Array.Empty<Delegate>())
            {
                try
                {
                    ((Action<int>)subscriber).Invoke(CurrentStationIndex);
                }
                catch (Exception exception)
                {
                    Debug.LogException(exception);
                }
            }

            return true;
        }

        private void Advance(int stations)
        {
            if (_advancing)
            {
                _queued += stations; // charged from a StationArrived handler: applied after the current advance
                return;
            }

            _advancing = true;
            try
            {
                _queued = stations;
                while (_queued > 0 && CurrentStationIndex < FinalStationIndex)
                {
                    _queued--;
                    CurrentStationIndex++;
                    Debug.Log($"[TrainJourney] Arrived at station {CurrentStationIndex}: {CurrentStationName}.");
                    Raise(CurrentStationIndex);
                }
            }
            finally
            {
                _queued = 0;
                _advancing = false;
            }
        }

        private void Raise(int index)
        {
            if (StationArrived == null)
            {
                return;
            }

            foreach (Delegate subscriber in StationArrived.GetInvocationList())
            {
                try
                {
                    ((Action<int>)subscriber).Invoke(index);
                }
                catch (Exception exception)
                {
                    Debug.LogException(exception);
                }
            }
        }
    }
}
