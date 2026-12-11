using CongQuaExpress.Core;
using UnityEngine;

namespace CongQuaExpress.Systems
{
    /// <summary>
    /// Event section of the shared tuning configuration (P1-04 / P1-28 / P1-33, DL-443, DL-484): the delay of the temporary station-arrival
    /// stub (DL-474) until the train journey (P1-40) provides real station timing (GD-06 stays open), and the Báo staging values and safety
    /// timeouts (DL-482, DL-484). All values carry their status and source.
    /// </summary>
    [CreateAssetMenu(fileName = "EventConfig", menuName = "Cong Qua Express/Config/Event Config")]
    public sealed class EventConfig : ScriptableObject
    {
        [Tooltip("Seconds after scene start until the temporary stub reports arrival at the station after Bến Thành (DL-474). " +
                 "Not a station timing: GD-06 is open.")]
        [SerializeField] private TunedFloat _stationStubDelaySeconds;

        [Tooltip("Báo's stop point = the player's seat anchor x + this offset, units (DL-482 (2)).")]
        [SerializeField] private TunedFloat _baoStopOffsetX;

        [Tooltip("Seconds to wait for the player's stand-up to free the seat for Báo before the transfer is cancelled (DL-484).")]
        [SerializeField] private TunedFloat _standUpTimeoutSeconds;

        [Tooltip("Seconds to wait for an NPC walk to arrive before the fallback (snap or remove) is used (DL-484).")]
        [SerializeField] private TunedFloat _arrivalTimeoutSeconds;

        [Header("Station time (integrated slice, DL-488)")]
        [Tooltip("Stations charged once Báo's refusal outcome has completed (Báo has left). User rule, DL-488.")]
        [SerializeField] private TunedFloat _baoRefuseStationCost;

        [Tooltip("Stations charged once Báo's Expose outcome has completed (Báo has left). 0 = no charge. PROPOSED, DL-488.")]
        [SerializeField] private TunedFloat _baoExposeStationCost;

        [Tooltip("Stations charged when the player confirms sitting down on another seat after giving a seat away. User rule, DL-492.")]
        [SerializeField] private TunedFloat _seatChangeStationCost;

        [Tooltip("Stations charged once Quân's refusal outcome has completed (he has stepped aside). PROPOSED, DL-490.")]
        [SerializeField] private TunedFloat _quanRefuseStationCost;

        [Tooltip("Stations charged once the girl's seat change and the confrontation have completed. PROPOSED, DL-491.")]
        [SerializeField] private TunedFloat _girlSeatChangeStationCost;

        [Header("Quân and the girl staging (integrated slice, DL-490, DL-491)")]
        [Tooltip("Quân's stop point = the player's seat anchor x + this offset (positive = right of the player; the girl sits on the left, T1-03, DL-498).")]
        [SerializeField] private TunedFloat _quanStopOffsetX;

        [Tooltip("The seat in car 1 that Quân stands beside after the refusal or as a cameo (a position only; it may be occupied, DL-505).")]
        [SerializeField] private string _quanStandSeat = "T1-09";

        [Tooltip("Quân's standing point = the stand seat's anchor x + this offset.")]
        [SerializeField] private TunedFloat _quanStandOffsetX;

        [Tooltip("Nhi's standing point = Quân's position x + this offset (negative = left of him). PROPOSED, DL-505.")]
        [SerializeField] private TunedFloat _girlStandOffsetX =
            new TunedFloat(DefaultGirlStandOffsetX, ConfigValueStatus.Proposed, "DL-505: Nhi stands beside Quân (offset PROPOSED)");

        [Tooltip("Seconds of free, seated gameplay before Anh công nhân may come: after Quân's event ends, whatever the outcome (DL-573), and " +
                 "again after the girl's confrontation (exposing Quân, DL-568), so the events never follow each other at once. 0 = no pause. PROPOSED.")]
        [SerializeField] private TunedFloat _workerAfterExposePauseSeconds =
            new TunedFloat(DefaultWorkerAfterExposePauseSeconds, ConfigValueStatus.Proposed, "User 2026-12-11: a pause before the worker's request, after Quân's event (DL-573) and after exposing Quân (DL-568) (length PROPOSED)");

        /// <summary>Used when no configuration is given.</summary>
        public const float DefaultWorkerAfterExposePauseSeconds = 20f;

        [Tooltip("Seconds of free, seated gameplay after which the train reaches the next station by itself; standing pauses the count, " +
                 "every new station restarts it. 0 = off. User 2026-12-11 (\"khoảng 10 giây\"), DL-571.")]
        [SerializeField] private TunedFloat _seatedStationSeconds =
            new TunedFloat(DefaultSeatedStationSeconds, ConfigValueStatus.BaselineForTesting, "User 2026-12-11: about 10 s seated = next station (DL-571)");

        public const float DefaultSeatedStationSeconds = 10f;

        [Header("Day 2: Khang and Hoa Mai")]
        [Tooltip("The scene between Khang and Hoa Mai starts when the player comes this close on x to either of them (world units). PROPOSED.")]
        [SerializeField] private TunedFloat _khangSceneRangeX =
            new TunedFloat(DefaultKhangSceneRangeX, ConfigValueStatus.Proposed, "User 2026-11-29: walking into Khang and Hoa Mai's area starts their scene (range PROPOSED)");

        /// <summary>Used when no configuration is given.</summary>
        public const float DefaultGirlStandOffsetX = -0.8f;

        [Header("Day 3: the kid with the phone game")]
        [Tooltip("The kid's bump scene starts when the player comes this close on x to him (world units). PROPOSED, DL-527.")]
        [SerializeField] private TunedFloat _gamerKidRangeX =
            new TunedFloat(DefaultGamerKidRangeX, ConfigValueStatus.Proposed, "User 2026-11-30: walking past the kid bumps him (range PROPOSED)");

        /// <summary>Used when no configuration is given.</summary>
        public const float DefaultKhangSceneRangeX = 2.5f;

        /// <summary>Used when no configuration is given.</summary>
        public const float DefaultGamerKidRangeX = 1.2f;

        public TunedFloat GamerKidRangeX => _gamerKidRangeX;

        public TunedFloat KhangSceneRangeX => _khangSceneRangeX;

        public TunedFloat StationStubDelaySeconds => _stationStubDelaySeconds;

        public TunedFloat BaoStopOffsetX => _baoStopOffsetX;

        public TunedFloat StandUpTimeoutSeconds => _standUpTimeoutSeconds;

        public TunedFloat ArrivalTimeoutSeconds => _arrivalTimeoutSeconds;

        public TunedFloat BaoRefuseStationCost => _baoRefuseStationCost;

        public TunedFloat BaoExposeStationCost => _baoExposeStationCost;

        public TunedFloat SeatChangeStationCost => _seatChangeStationCost;

        public TunedFloat QuanRefuseStationCost => _quanRefuseStationCost;

        public TunedFloat GirlSeatChangeStationCost => _girlSeatChangeStationCost;

        public TunedFloat QuanStopOffsetX => _quanStopOffsetX;

        public string QuanStandSeat => _quanStandSeat ?? string.Empty;

        public TunedFloat QuanStandOffsetX => _quanStandOffsetX;

        public TunedFloat GirlStandOffsetX => _girlStandOffsetX;

        public TunedFloat WorkerAfterExposePauseSeconds => _workerAfterExposePauseSeconds;
        public TunedFloat SeatedStationSeconds => _seatedStationSeconds;

        /// <summary>A station cost from a tuned value, rounded; at least 0. Null config = <paramref name="fallback"/>.</summary>
        public static int Stations(EventConfig config, System.Func<EventConfig, TunedFloat> select, int fallback) =>
            config != null ? Mathf.Max(0, Mathf.RoundToInt(select(config).Value)) : fallback;
    }
}
