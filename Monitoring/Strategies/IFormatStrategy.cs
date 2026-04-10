using System;

namespace Monitoring.Strategies
{


    public interface IFormatStrategy
    {

        string Format(string message, DateTime timestamp);
    }
}
