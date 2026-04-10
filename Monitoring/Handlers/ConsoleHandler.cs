using Monitoring.Strategies;
using System;


namespace Monitoring.Handlers
{
    public class ConsoleHandler : EventHandlerBase
    {

        public ConsoleHandler(IFormatStrategy strategy) : base(strategy)
        {

        }


        protected override void SendMessage(string formattedMessage)
        {

            var originalColor = Console.ForegroundColor;

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"[КОНСОЛЬ] {formattedMessage}");

            Console.ForegroundColor = originalColor;
        }

        protected override void LogResult()
        {

        }
    }
}
