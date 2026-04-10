using Monitoring.Strategies;
using System;


namespace Monitoring.Handlers
{
    public abstract class EventHandlerBase
    {

        protected IFormatStrategy _formatStrategy;


        protected EventHandlerBase(IFormatStrategy strategy)
        {
            _formatStrategy = strategy ?? throw new ArgumentNullException(nameof(strategy));
        }


        public void SetStrategy(IFormatStrategy strategy)
        {
            if (strategy == null)
                throw new ArgumentNullException(nameof(strategy));

            _formatStrategy = strategy;
            Console.WriteLine($"[{GetType().Name}] Стратегия изменена на {strategy.GetType().Name}");
        }


        public void ProcessEvent(MetricEventArgs e)
        {

            string formattedMessage = FormatMessage(e);


            SendMessage(formattedMessage);


            LogResult();
        }

        private string FormatMessage(MetricEventArgs e)
        {
            // Создаем текст сообщения
            string message = $"{e.EventType}: {e.Data.MetricName} = {e.Data.Value:F1}% (порог: {e.Data.Threshold}%)";

            // Применяем стратегию форматирования
            return _formatStrategy.Format(message, e.Data.Timestamp);
        }


        protected abstract void SendMessage(string formattedMessage);


        protected virtual void LogResult()
        {
            Console.WriteLine($"[{GetType().Name}] Уведомление обработано");
        }
    }
}
