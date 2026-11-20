namespace CongQuaExpress.Core
{
    /// <summary>
    /// Design status carried by every tuning value in the shared configuration (P1-04: "Ghi rõ nguồn và trạng thái từng giá trị";
    /// DL-122). Same labels as the project documentation (CLAUDE.md).
    /// </summary>
    public enum ConfigValueStatus
    {
        Tbd = 0,
        Proposed = 1,
        BaselineForTesting = 2,
        Provisional = 3,
        Confirmed = 4,
    }
}
