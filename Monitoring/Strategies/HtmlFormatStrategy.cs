using System;


namespace Monitoring.Strategies
{
public class HtmlFormatStrategy : IFormatStrategy
{
    public string Format(string message, DateTime timestamp)
    {
        // Оборачиваем сообщение в HTML теги
        // <div> - блок, <b> - жирный текст
        return $"<div class=\"monitoring-event\"><b>[{timestamp:HH:mm:ss}]</b> {message}</div>";
    }
}
}
