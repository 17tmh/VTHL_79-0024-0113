using ProfiConfig.Events;
using ProfiConfig.View;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace ProfiConfig.Presenter
{
    public class StatusAndTps1ViewPresenter
    {
        IStatusAndTps1View _statusAndTps1View;

        public StatusAndTps1ViewPresenter(IStatusAndTps1View statusAndTps1View)
        {
            _statusAndTps1View = statusAndTps1View;

            SetUpStatusLog();
            SetUpTps1UartLog();
        }

        private void SetUpStatusLog()
        {
            EventAggregator.Instance.Subscribe<InitializationCompletedEvent>(
                _ => _statusAndTps1View.StatusTextBoxAppendLine(GetWelcomeMessage()));

            EventAggregator.Instance.Subscribe<LogInfoEvent>(
                ea => _statusAndTps1View.StatusTextBoxAppendLine(ea.Message));

            EventAggregator.Instance.Subscribe<LogErrorEvent>( ea => 
            {
                if (ea is not null)
                    _statusAndTps1View.StatusTextBoxAppendLine(ea.Message);
            });

            EventAggregator.Instance.Subscribe<SerialOpenedEvent>(
                ea => _statusAndTps1View.StatusTextBoxAppendLine($"Opened serial port {ea.Port}."));

            EventAggregator.Instance.Subscribe<SerialClosedEvent>(
                _ => _statusAndTps1View.StatusTextBoxAppendLine($"Closed serial port."));
        }

        private void SetUpTps1UartLog()
        {
            EventAggregator.Instance.Subscribe<SerialDataReceivedEvent>(
                ea => _statusAndTps1View.Tps1UartTextBoxAppend(ea.Data.Replace("\n\r", "\r\n")));
        }

        private string GetWelcomeMessage()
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
