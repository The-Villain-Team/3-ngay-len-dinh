namespace CongQuaExpress.Systems
{
    public enum CommandResult
    {
        Executed = 0,
        UnknownCommand = 1,

        /// <summary>The handler threw; the exception was logged and the caller continues.</summary>
        Failed = 2,
    }
}
