using System.Diagnostics;

namespace CarLogger
{
    public class TraceLogger : ILogger
    {
        public void LogMessage(string message, IDateTimeGenerator dt)
        {
            Debug.WriteLine($"{message} at {dt.GetLogDateTime()}");
        }
    }
}