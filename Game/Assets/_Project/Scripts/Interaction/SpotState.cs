namespace CongQuaExpress.Interaction
{
    /// <summary>
    /// State of one investigate spot (P1-30). Handoff P1-30 / GDD §10.3 name four states; only the three this package uses are in v1.4:
    /// <c>Unseen → Available → Investigated</c>. "Connected" (linking clues, e.g. Quân / the girl) is out of scope (DL-468) and is not
    /// included; a later version may append it as a new last member (an additive change).
    /// <para>Shared contract v1.4, approved and frozen (DL-480; SHARED_INTERFACES §12). Changes need the user's approval.</para>
    /// </summary>
    public enum SpotState
    {
        Unseen = 0,
        Available = 1,
        Investigated = 2,
    }
}
