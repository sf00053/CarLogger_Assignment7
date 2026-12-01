using System;

namespace CarLogger
{
    public interface IDateTimeGenerator
    {
        DateTime GetLogDateTime();
    }
}