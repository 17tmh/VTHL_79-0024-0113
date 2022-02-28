using ProfiConfig.Events;
using ProfiConfig.View;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProfiConfig.Presenter
{
    public class StatusAndTps1ViewPresenter
    {
        private readonly IStatusAndTps1View _statusAndTps1View;

        public StatusAndTps1ViewPresenter(IStatusAndTps1View statusAndTps1View)
        {
            _statusAndTps1View = statusAndTps1View;
            EventAggregator.Instance.Subscribe<StatusMessage>(OnStatus);
            EventAggregator.Instance.Subscribe<Tps1UartDataReceivedMessage>(OnTps1UartDataReceived);

#if !RELEASE
            EventAggregator.Instance.Subscribe<TestMessage>(OnTest);
#endif
        }

        private void OnTps1UartDataReceived(Tps1UartDataReceivedMessage message)
        {
            if (message.AddNewLine)
            {
                _statusAndTps1View.Tps1UartTextBoxAppendLine(message.Tps1UartDataAsString);
            }
            else
            {
                _statusAndTps1View.Tps1UartTextBoxAppend(message.Tps1UartDataAsString);
            }
        }

        private void OnStatus(StatusMessage message)
        {
            if (message.AddNewLine)
            {
                _statusAndTps1View.StatusTextBoxAppendLine(message.StatusText);
            }
            else
            {
                _statusAndTps1View.StatusTextBoxAppend(message.StatusText);
            }
        }

        private void OnTest(TestMessage message)
        {
            if (message.AddNewLine)
            {
                _statusAndTps1View.StatusTextBoxAppendLine(message.StatusText);
            }
            else
            {
                _statusAndTps1View.StatusTextBoxAppend(message.StatusText);
            }
        }

    }
}
