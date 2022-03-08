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
        public StatusAndTps1ViewPresenter(IStatusAndTps1View statusAndTps1View)
        {
            EventAggregator.Instance.Subscribe<InitializationCompletedEvent>(
                _ => statusAndTps1View.StatusTextBoxAppendLine(GetWelcomeMessage()));

            EventAggregator.Instance.Subscribe<LogInfoEvent>(
                ea => statusAndTps1View.StatusTextBoxAppendLine(ea.InfoText));

            EventAggregator.Instance.Subscribe<SerialDataReceivedEvent>(
                ea => statusAndTps1View.Tps1UartTextBoxAppend(ea.Data.Replace("\n\r", "\r\n")));

            EventAggregator.Instance.Subscribe<SerialErrorReceivedEvent>(
                ea => statusAndTps1View.StatusTextBoxAppendLine($"Serial error: {ea.ErrorName}"));

            EventAggregator.Instance.Subscribe<SerialOpenedEvent>(
                ea => statusAndTps1View.StatusTextBoxAppendLine($"Opened serial port {ea.Port}."));
            
            EventAggregator.Instance.Subscribe<SerialClosedEvent>(
                _ => statusAndTps1View.StatusTextBoxAppendLine($"Closed serial port."));

            EventAggregator.Instance.Subscribe<LeaveStateEvent>(
                ea => statusAndTps1View.StatusTextBoxAppendLine($"Left state: {ea.OldState}"));

            EventAggregator.Instance.Subscribe<EnterStateEvent>(
                ea => statusAndTps1View.StatusTextBoxAppendLine($"Reached state: {ea.NewState}"));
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
