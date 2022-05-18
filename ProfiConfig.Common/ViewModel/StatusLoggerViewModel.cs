using ProfiConfig.Common.Events;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProfiConfig.Common.ViewModel
{
    public class StatusLoggerViewModel : LoggerViewModel
    {
        public StatusLoggerViewModel() : base("ProfiConfig Status Log")
        {
            SetUpStatusLog();
        }

        private void SetUpStatusLog()
        {
            EventAggregator.Instance.Subscribe<InitializationCompletedEvent>(
                _ => TextAppendLine(GetWelcomeMessage()));

            EventAggregator.Instance.Subscribe<LogInfoEvent>(
                ea => TextAppendLine(ea.Message));

            EventAggregator.Instance.Subscribe<LogErrorEvent>(ea =>
            {
                if (ea is not null)
                {
                    TextAppendLine(ea.Message);
                }
            });

            EventAggregator.Instance.Subscribe<SerialOpenedEvent>(
                ea => TextAppendLine($"Opened serial port {ea.Port}."));

            EventAggregator.Instance.Subscribe<SerialClosedEvent>(
                _ => TextAppendLine($"Closed serial port."));
        }

        private static string GetWelcomeMessage()
        {
            return $"###################################\r\n" +
                   $"\r\n" +
                   $"Welcome to {Properties.Resources.ProductName}.\r\n" +
                   $"Click button \"Info\" to get further information.\r\n" +
                   $"\r\n" +
                   $"###################################";
        }
    }
}
