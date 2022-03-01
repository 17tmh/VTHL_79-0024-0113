using ProfiConfig.BusinessLogic;
using ProfiConfig.Events;
using System;
using System.Threading;

namespace ProfiConfig.Commands
{
    public class SelectSerialPortCommand : CommandBase
    {
        private ISerialProvider _serialProvider;

        public SelectSerialPortCommand(ISerialProvider serialProvider)
        {
            _serialProvider = serialProvider;
        }

        public override async void Execute(object argument)
        {
            string port = (string)argument;
            try
            {
                await _serialProvider.OpenSerialPortAsync(port, new CancellationToken(), OnDataReceived, null, new Progress<object>(Progress));
                EventAggregator.Instance.Publish(new StatusMessage($"Port {port} is open"));
            }
            catch (Exception ex)
            {
                EventAggregator.Instance.Publish(new StatusMessage(ex.Message));
            }
            
        }

        private void OnDataReceived(string data)
        {
            EventAggregator.Instance.Publish(new Tps1UartDataReceivedMessage(data.Replace("\n\r", "\r\n")));
        }

        private void Progress(object _)
        {
            EventAggregator.Instance.Publish(new StatusMessage("wait..."));
        }
    }
}
