using System;
using ProfiConfig.Events;
using System.Threading;
using ProfiConfig.Provider;
using System.Diagnostics;

namespace ProfiConfig.Commands
{
    public class OpenSerialPortCommand : CommandBase
    {
        private ISerialProvider _serialProvider;

        public OpenSerialPortCommand(ISerialProvider serialProvider)
        {
            _serialProvider = serialProvider;

            EventAggregator.Instance.Subscribe<InitializationCompletedEvent>(_ => IsEnabled = true);
            EventAggregator.Instance.Subscribe<SerialPortOpenedEvent>(_ => IsEnabled = false);
            EventAggregator.Instance.Subscribe<SerialPortClosedEvent>(_ => IsEnabled = true);
        }

        public override async void Execute(object argument)
        {
            Debug.Assert(IsEnabled == true);
            IsEnabled = false;

            string port = (string)argument;
            try
            {
                EventAggregator.Instance.Publish(new LogInfoEvent($"Try to open serial port {port}"));
                await _serialProvider.OpenSerialPortAsync(port, new CancellationToken(), OnDataReceived, null, new Progress<object>(Progress));
            }
            catch (Exception ex)
            {
                EventAggregator.Instance.Publish(new LogInfoEvent(ex.Message));
            }
            
        }

        private void OnDataReceived(string data)
        {
            EventAggregator.Instance.Publish(new LogTp1UartEvent(data.Replace("\n\r", "\r\n")));
        }

        private void Progress(object _)
        {
            EventAggregator.Instance.Publish(new LogInfoEvent("Please wait..."));
        }
    }
}
