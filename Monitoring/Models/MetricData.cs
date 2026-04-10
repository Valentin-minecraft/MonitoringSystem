using System;


public class MetricData
{

    public string MetricName { get; }


    public double Value { get; }


    public double Threshold { get; }


    public DateTime Timestamp { get; }

    public MetricData(string metricName, double value, double threshold, DateTime timestamp)
    {

        if (string.IsNullOrWhiteSpace(metricName))
            throw new ArgumentException("Название метрики не может быть пустым");

        // Сохраняем значения в свойства
        MetricName = metricName;
        Value = value;
        Threshold = threshold;
        Timestamp = timestamp;
    }



}
