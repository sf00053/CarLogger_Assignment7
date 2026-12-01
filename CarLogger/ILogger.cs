namespace CarLogger
{
    public interface ILogger
    {
        void LogMessage(string message, IDateTimeGenerator dt);
    }
}