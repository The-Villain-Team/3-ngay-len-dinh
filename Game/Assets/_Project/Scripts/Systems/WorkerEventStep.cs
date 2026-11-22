namespace CongQuaExpress.Systems
{
    /// <summary>Steps of <see cref="WorkerEventFlow"/> (DL-501).</summary>
    public enum WorkerEventStep
    {
        Waiting = 0,
        Approaching = 1,
        Intro = 2,
        Request = 3,
        AfterChoice = 4,
        Investigating = 5,
        Transfer = 6,
        Leaving = 7,
        Done = 8,
    }
}
