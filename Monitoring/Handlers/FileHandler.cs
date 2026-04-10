using System;
using System.IO;
using Monitoring.Strategies;


namespace Monitoring.Handlers
{
    public class FileHandler : EventHandlerBase
    {
        private readonly string _filePath;
        
  
        
        public FileHandler(IFormatStrategy strategy, string filePath = "monitoring.log") : base(strategy)
        {
            _filePath = filePath;
            Console.WriteLine($"[FileHandler] Создан. Будет писать в файл: {_filePath}");
            

            File.AppendAllText(_filePath, $"========== ЛОГ МОНИТОРИНГА =========={Environment.NewLine}");
            File.AppendAllText(_filePath, $"Запуск: {DateTime.Now}{Environment.NewLine}");
            File.AppendAllText(_filePath, $"====================================={Environment.NewLine}{Environment.NewLine}");
        }
        

        protected override void SendMessage(string formattedMessage)
        {
            // AppendAllText добавляет текст в конец файла
            File.AppendAllText(_filePath, formattedMessage + Environment.NewLine);
        }
        

        protected override void LogResult()
        {
            Console.WriteLine($"[FileHandler] Сообщение записано в файл {_filePath}");
        }
    }
}
