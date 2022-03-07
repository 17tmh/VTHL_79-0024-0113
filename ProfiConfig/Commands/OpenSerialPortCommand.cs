using System;
using System.Diagnostics;
using System.IO;
using ProfiConfig.Events;
using ProfiConfig.Provider;
using ProfiConfig.Properties;

namespace ProfiConfig.Commands
{
    public class OpenSerialPortCommand : CommandBase
    {
        private readonly ISerialProvider _serialProvider;

        public OpenSerialPortCommand(ISerialProvider serialProvider)
        {
            _serialProvider = serialProvider;

            EventAggregator.Instance.Subscribe<InitializationCompletedEvent>(_ => IsEnabled = true);
            EventAggregator.Instance.Subscribe<SerialPortClosedEvent>(_ => IsEnabled = true);
        }

        public override async void Execute(object argument)
        {
            Debug.Assert(IsEnabled);
            IsEnabled = false;

            string port = (string)argument;
            int baudrate = int.Parse(Resources.Tps1UartBaudrate);
            var onProgress = new Progress<object>(_ => EventAggregator.Instance.Publish(new LogInfoEvent("Please wait...")));

            try
            {
                EventAggregator.Instance.Publish(new LogInfoEvent($"Try to open serial port {port}"));
                await _serialProvider.OpenSerialPortAsync(port, baudrate, 1000, 300, onProgress);
                EventAggregator.Instance.Publish(new SerialPortOpenedEvent(port));
                EventAggregator.Instance.Publish(new ReadyForNewModuleEvent());
            }
            catch (Exception ex)
            {
                IsEnabled = true;
                EventAggregator.Instance.Publish(new LogInfoEvent(GetExceptionMessage(ex)));
            }
        }

        private static string GetExceptionMessage(Exception ex)
        {
            if (ex is UnauthorizedAccessException)
                return "Serial port is already open.";
            else if (ex is IOException)
                return "IOException. Something is wrong with the selected serial port.";
            else
                return ex.Message;
        }
    }
}
