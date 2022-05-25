using ProfiConfig.Common.Events;
using ProfiConfig.Common.Properties;
using ProfiConfig.Utils.Events;

namespace ProfiConfig.Common.ViewModel
{
    public class StatusLoggerViewModel : LoggerViewModelBase
    {
        public StatusLoggerViewModel() : base("ProfiConfig Status Log")
        {
            SetUpStatusLog();
        }

        private void SetUpStatusLog()
        {
            EventAggregator.Instance.Subscribe<InitCompleteEvent>(_ => TextAppendLine(GetWelcomeMessage()));

            EventAggregator.Instance.Subscribe<StatusEvent>(ea => TextAppendLine(ea.Message));

            EventAggregator.Instance.Subscribe<ErrorEvent>(ea => TextAppendLine(ea.Message));

            EventAggregator.Instance.Subscribe<SerialOpenedEvent>(ea => TextAppendLine($"Opened serial port {ea.Port}."));

            EventAggregator.Instance.Subscribe<SerialClosedEvent>(_ => TextAppendLine($"Closed serial port."));
        }

        private static string GetWelcomeMessage()
        {
            return $"###################################\r\n" +
                   $"\r\n" +
                   $"Welcome to {Resources.ProductName}.\r\n" +
                   $"Click button \"Info\" to get further information.\r\n" +
                   $"\r\n" +
                   $"###################################";
        }
    }
}
