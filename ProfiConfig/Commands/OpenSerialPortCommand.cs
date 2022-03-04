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
                await _serialProvider.OpenSerialPortAsync(port, 1000, new Progress<object>(Waiting));
            }
            catch (Exception)
            {
                IsEnabled = true;
            }
            
        }

        private void Waiting(object _)
        {
            EventAggregator.Instance.Publish(new LogInfoEvent("Please wait..."));
        }
    }
}
