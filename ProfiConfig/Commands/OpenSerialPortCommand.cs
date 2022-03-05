using System;
using ProfiConfig.Events;
using System.Threading;
using ProfiConfig.Provider;
using System.Diagnostics;
using System.IO;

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
                EventAggregator.Instance.Publish(new SerialPortOpenedEvent(port));
                //EventAggregator.Instance.Publish(new EnterTps1UpdaterServiceEvent());
            }
            catch (Exception ex)
            {
                IsEnabled = true;
                EventAggregator.Instance.Publish(new LogInfoEvent(GetExceptionMessage(ex)));
            }
        }

        private void Waiting(object _)
        {
            EventAggregator.Instance.Publish(new LogInfoEvent("Please wait..."));
        }

        private static string GetExceptionMessage(Exception ex)
        {
            if (ex is UnauthorizedAccessException)
            {
                return "Serial port is already open.";
            }
            else if (ex is IOException)
            {
                return "Serial port IOException.";
            }
            else if (ex is OperationCanceledException)
            {
                return ex.Message;
            }
            else
            {
                return ex.Message;
            }
        }
    }
}
