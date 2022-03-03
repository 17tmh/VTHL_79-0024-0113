using ProfiConfig.Services;
using ProfiConfig.Events;
using System;
using System.Threading;
using ProfiConfig.Provider;

namespace ProfiConfig.Commands
{
    public class SelectSerialPortCommand : CommandBase
    {
        private ISerialProvider _serialProvider;

        public SelectSerialPortCommand(ISerialProvider serialProvider)
        {
            _serialProvider = serialProvider;
            EventAggregator.Instance.Subscribe<InitializationCompletedEvent>(_ => IsEnabled = true);
            EventAggregator.Instance.Subscribe<SerialPortOpenedEvent>(_ => IsEnabled = false);
            EventAggregator.Instance.Subscribe<SerialPortClosedEvent>(_ => IsEnabled = true);
        }

        public override async void Execute(object argument)
        {
            if(!IsEnabled)
            {
                throw new InvalidOperationException("Calling Execute should not be possible");
            }

            string port = (string)argument;
            try
            {
                await _serialProvider.OpenSerialPortAsync(port, new CancellationToken(), OnDataReceived, null, new Progress<object>(Progress));
            }
            catch (Exception ex)
            {
                EventAggregator.Instance.Publish(new StatusMessageEvent(ex.Message));
            }
            
        }

        private void OnDataReceived(string data)
        {
            EventAggregator.Instance.Publish(new Tps1UartDataReceivedEvent(data.Replace("\n\r", "\r\n")));
        }

        private void Progress(object _)
        {
            EventAggregator.Instance.Publish(new StatusMessageEvent("wait..."));
        }
    }
}
