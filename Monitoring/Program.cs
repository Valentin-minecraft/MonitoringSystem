using Monitoring.Handlers;
using Monitoring.Monitors;
using Monitoring.Strategies;
using System;
using System.IO;

namespace Monitoring
{
    internal class Program
    {
        static void Main(string[] args)
        {


            var reader = new SystemMetricsReader();


            var (cpu, memory, network) = reader.GetAllMetrics();


            double networkMBps = network / 1_000_000.0;


            Console.WriteLine($"  Загрузка CPU:     {cpu:F1}%");
            Console.WriteLine($"  Использование RAM: {memory:F1}%");
            Console.WriteLine($"  Сетевой трафик:   {networkMBps:F2} МБ/с");

            var consoleHandler = new ConsoleHandler(new HtmlFormatStrategy());
            


            var fileHandler = new FileHandler(new HtmlFormatStrategy(), "system_report.html");


            var cpuData = new MetricData("CPU", cpu, 80.0, DateTime.Now);
            var memoryData = new MetricData("Memory", memory, 85.0, DateTime.Now);
            var networkData = new MetricData("Network", networkMBps, 10.0, DateTime.Now);

            var cpuEvent = new MetricEventArgs("CPU_Текущее_значение", cpuData);
            var memoryEvent = new MetricEventArgs("Memory_Текущее_значение", memoryData);
            var networkEvent = new MetricEventArgs("Network_Текущее_значение", networkData);

            consoleHandler.ProcessEvent(cpuEvent);
            consoleHandler.ProcessEvent(memoryEvent);
            consoleHandler.ProcessEvent(networkEvent);

            fileHandler.ProcessEvent(cpuEvent);
            fileHandler.ProcessEvent(memoryEvent);
            fileHandler.ProcessEvent(networkEvent);


            Console.WriteLine("\n========================================");
            Console.WriteLine("   ГОТОВО!");
            Console.WriteLine("========================================");
            Console.WriteLine($"\nОтчет сохранен в файл: system_report.html");
            Console.WriteLine($"Путь: {Path.GetFullPath("system_report.html")}");
            Console.WriteLine("\nНажмите любую клавишу для выхода...");
            Console.ReadKey();
        }
    }
}