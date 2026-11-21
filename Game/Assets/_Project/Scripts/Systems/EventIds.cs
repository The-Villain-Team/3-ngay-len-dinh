namespace CongQuaExpress.Systems
{
    /// <summary>
    /// Event ID strings registered with the <see cref="EventDirector"/> (P1-28 chooses them; SHARED_INTERFACES "Identifier conventions").
    /// Only Prototype 1 events; the full NPC Event Schedule is out of scope (DL-102).
    /// </summary>
    public static class EventIds
    {
        /// <summary>Báo's first seat request (GDD §8.1 "Event ID: D1-E01"). Trigger: arrival at station index 1 (DL-209).</summary>
        public const string BaoSeatRequest = "D1-E01";

        /// <summary>Station index of Nhà hát Thành phố, the station after Bến Thành (index 0), which triggers Báo (DL-209, DL-119).</summary>
        public const int BaoTriggerStation = 1;
    }
}
