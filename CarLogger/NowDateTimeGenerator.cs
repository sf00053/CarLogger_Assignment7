using System;

namespace CarLogger
{
    public class NowDateTimeGenerator : IDateTimeGenerator
    {
        public DateTime GetLogDateTime()
        {
            return DateTime.Now;
        }
    }
}