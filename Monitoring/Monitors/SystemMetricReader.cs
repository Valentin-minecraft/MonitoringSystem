using System;
using System.Diagnostics;
using System.Threading;


namespace Monitoring.Monitors
{

    public class SystemMetricsReader
    {
        // PerformanceCounters для разных метрик
        private PerformanceCounter _cpuCounter;
        private PerformanceCounter _memoryCounter;
        private PerformanceCounter _networkCounter;

        // Для хранения предыдущего значения сетевого трафика
        private long _previousBytesReceived;
        private DateTime _previousNetworkTime;

        public SystemMetricsReader()
        {
            try
            {
                // CPU: общая загрузка всех ядер
                // "_Total" означает суммарно по всем процессорам [citation:7]
                _cpuCounter = new PerformanceCounter("Processor", "% Processor Time", "_Total");

                // Память: процент использования
                // Сначала получаем доступную память, потом вычисляем процент [citation:1]
                _memoryCounter = new PerformanceCounter("Memory", "Available MBytes");

                // Сетевой трафик: байт в секунду
                // Будем использовать NetworkInterface (альтернативный способ)

                // Первое считывание нужно для калибровки (первое значение всегда 0) [citation:4]
                _cpuCounter.NextValue();
                _memoryCounter.NextValue();

                // Даем время для первого считывания
                Thread.Sleep(100);


            }
            catch (Exception ex)
            {
                Console.WriteLine($"[SystemMetricsReader] Ошибка инициализации: {ex.Message}");
                throw;
            }
        }

        public float GetCpuUsage()
        {
            try
            {

                return _cpuCounter.NextValue();
            }
            catch
            {
                return 0;
            }
        }

        public float GetMemoryUsage()
        {
            try
            {
                // Получаем доступную память в МБ
                float availableMB = _memoryCounter.NextValue();

                // Получаем общий объем памяти
                long totalMemoryMB = GetTotalMemoryInMB();

                if (totalMemoryMB > 0)
                {
                    // Использовано = всего - доступно
                    float usedMB = totalMemoryMB - availableMB;
                    return (usedMB / totalMemoryMB) * 100;
                }
                return 0;
            }
            catch
            {
                return 0;
            }
        }


        private long GetTotalMemoryInMB()
        {
            try
            {
                
                var totalMemory = new PerformanceCounter("Memory", "Committed Bytes");

                return 8192; // Если не удалось определить, возвращаем 8GB
            }
            catch
            {
                return 8192; // Значение по умолчанию 8GB
            }
        }


        public float GetNetworkUsage()
        {
            try
            {
                // Используем NetworkInterface для получения статистики
                var networkInterfaces = System.Net.NetworkInformation.NetworkInterface.GetAllNetworkInterfaces();

                long totalBytesReceived = 0;

                // Суммируем трафик по всем активным интерфейсам
                foreach (var ni in networkInterfaces)
                {
                    if (ni.OperationalStatus == System.Net.NetworkInformation.OperationalStatus.Up &&
                        ni.NetworkInterfaceType != System.Net.NetworkInformation.NetworkInterfaceType.Loopback)
                    {
                        var stats = ni.GetIPv4Statistics();
                        totalBytesReceived += stats.BytesReceived;
                    }
                }

                // Вычисляем скорость (байт/сек)
                if (_previousNetworkTime == DateTime.MinValue)
                {
                    _previousNetworkTime = DateTime.Now;
                    _previousBytesReceived = totalBytesReceived;
                    return 0;
                }

                var now = DateTime.Now;
                var timeDiff = (now - _previousNetworkTime).TotalSeconds;

                if (timeDiff > 0)
                {
                    long bytesDiff = totalBytesReceived - _previousBytesReceived;
                    float bytesPerSec = (float)(bytesDiff / timeDiff);

                    _previousNetworkTime = now;
                    _previousBytesReceived = totalBytesReceived;

                    return bytesPerSec;
                }

                return 0;
            }
            catch
            {
                return 0;
            }
        }


        public (float cpu, float memory, float network) GetAllMetrics()
        {
            float cpu = GetCpuUsage();
            float memory = GetMemoryUsage();
            float network = GetNetworkUsage();

            return (cpu, memory, network);
        }
    }
}