using System;


namespace Monitoring.Strategies
{
    public class TextFormatStrategy : IFormatStrategy
    {
        public string Format(string message, DateTime timestamp)
        {
            // Форматируем как "[время] сообщение"
            return $"[{timestamp:HH:mm:ss}] {message}";
        }
    }
}
