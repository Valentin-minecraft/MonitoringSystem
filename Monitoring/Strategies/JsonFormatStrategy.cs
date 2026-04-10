using System;


namespace Monitoring.Strategies
{
    public class JsonFormatStrategy : IFormatStrategy
    {
        public string Format(string message, DateTime timestamp)
        {
            // Создаем JSON строку вручную
            // Обрати внимание на кавычки внутри строки - их нужно экранировать \"
            return $"{{\"timestamp\":\"{timestamp:HH:mm:ss}\",\"message\":\"{message}\"}}";
        }
    }
}
