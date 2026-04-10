using System;





public class MetricEventArgs : EventArgs
{
   
    public string EventType { get; }


    public MetricData Data { get; }

    // Конструктор
    public MetricEventArgs(string eventType, MetricData data)
    {
        EventType = eventType ?? throw new ArgumentNullException(nameof(eventType));
        Data = data ?? throw new ArgumentNullException(nameof(data));
    }


}