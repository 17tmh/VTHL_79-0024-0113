using ProfiConfig.Common.Events;
using System.Reflection;
using System.Text;

namespace ProfiConfig.Common.ViewModel
{
    public class StatusAndTps1ViewModel : ViewModelBase, IStatusAndTps1ViewModel
    {
        private StringBuilder _statusText = new(string.Empty);
        private StringBuilder _tps1UartText = new(string.Empty);

        public string StatusText { get => _statusText.ToString(); }
        public string Tps1UartText { get => _tps1UartText.ToString(); }

        public StatusAndTps1ViewModel()
        {
            SetUpStatusLog();
            SetUpTps1UartLog();
        }

        private void SetUpStatusLog()
        {
            EventAggregator.Instance.Subscribe<InitializationCompletedEvent>(
                _ => StatusTextAppendLine(GetWelcomeMessage()));

            EventAggregator.Instance.Subscribe<LogInfoEvent>(
                ea => StatusTextAppendLine(ea.Message));

            EventAggregator.Instance.Subscribe<LogErrorEvent>(ea =>
            {
                if (ea is not null)
                {
                    StatusTextAppendLine(ea.Message);
                }
            });

            EventAggregator.Instance.Subscribe<SerialOpenedEvent>(
                ea => StatusTextAppendLine($"Opened serial port {ea.Port}."));

            EventAggregator.Instance.Subscribe<SerialClosedEvent>(
                _ => StatusTextAppendLine($"Closed serial port."));
        }
        private void SetUpTps1UartLog()
        {
            EventAggregator.Instance.Subscribe<SerialDataReceivedEvent>(
                ea => Tps1UartTextAppend(ea.Data.Replace("\n\r", "\r\n")));
        }

        private void StatusTextAppend(string s)
        {
            if (!string.IsNullOrEmpty(s))
            {
                _statusText.Append(s);
                RaisePropertyChanged(nameof(StatusText));
            }
        }
        private void StatusTextAppendLine(string s)
        {
            if (!string.IsNullOrEmpty(s))
            {
                _statusText.AppendLine(s);
                RaisePropertyChanged(nameof(StatusText));
            }
        }
        private void Tps1UartTextAppend(string s)
        {
            if (!string.IsNullOrEmpty(s))
            {
                _tps1UartText.Append(s);
                RaisePropertyChanged(nameof(Tps1UartText));
            }
        }
        private void Tps1UartTextAppendLine(string s)
        {
            if (!string.IsNullOrEmpty(s))
            {
                _tps1UartText.AppendLine(s);
                RaisePropertyChanged(nameof(Tps1UartText));
            }
        }

        private static string GetWelcomeMessage()
        {
            return $"###################################\r\n" +
                   $"\r\n" +
                   $"Welcome to {Assembly.GetExecutingAssembly().GetCustomAttribute<AssemblyProductAttribute>().Product}.\r\n" +
                   $"Click button \"Info\" to get further information.\r\n" +
                   $"\r\n" +
                   $"###################################";
        }

    }
}
