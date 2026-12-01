using System;

namespace CarLogger
{
    public class MidnightDateTimeGenerator : IDateTimeGenerator
    {
        public DateTime GetLogDateTime()
        {
            DateTime now = DateTime.Now;

            return new DateTime(now.Year, now.Month, now.Day, 0, 0, 0);
        }
    }
}