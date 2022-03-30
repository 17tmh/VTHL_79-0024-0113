using System;
using System.Diagnostics;
using System.IO;
using ProfiConfig.Events;
using ProfiConfig.Provider;
using ProfiConfig.Properties;
using System.Text;
using System.Threading.Tasks;
using ProfiConfig.Utils;

namespace ProfiConfig.Commands
{
    public class OpenSerialPortCommand : CommandBase
    {
        private readonly ISerialProvider _serialProvider;

        public OpenSerialPortCommand(ISerialProvider serialProvider)
        {
            _serialProvider = serialProvider;
            EventAggregator.Instance.Subscribe<InitializationCompletedEvent>(_ => IsEnabled = true);
        }

        public override async void Execute(object argument)
        {
            Debug.Assert(IsEnabled);
            string port = (string)argument;

            try
            {
                IsEnabled = false;
                var baudrate = int.Parse(Resources.Tps1UartBaudrate);
                var onProgress = new Progress<object>(_ => EventAggregator.Instance.Publish(new LogInfoEvent("Please wait...")));
                var onDataReceived = new Action<byte[]>(
                array => EventAggregator.Instance.Publish(new SerialDataReceivedEvent(Encoding.UTF8.GetString(array))));

                EventAggregator.Instance.Publish(new LogInfoEvent($"Try to open serial port {port}"));
                await _serialProvider.Open(port, baudrate, 3000, 300, onProgress);
                EventAggregator.Instance.Publish(new SerialOpenedEvent(port));

                var onReadCancellation = new Action(() => EventAggregator.Instance.Publish(new LogInfoEvent("Reading stopped...")));
                await _serialProvider.Read(onDataReceived, onReadCancellation);
            }
            catch (Exception ex)
            {
                if (!IsExpectedException(ex))
                    throw;

                EventAggregator.Instance.Publish(new LogInfoEvent(GetExceptionMessage(ex, port)));
            }
            finally
            {
                IsEnabled = true;
            }
        }

        private bool IsExpectedException(Exception ex)
        {
            return ex is TimeoutException ||
                   ex is CanceledAwaitException ||
                   ex is UnauthorizedAccessException ||
                   ex is IOException;
        }

        private static string GetExceptionMessage(Exception ex, string port)
        {
            switch (ex)
            {
                case TimeoutException:
                    return ex.Message;
                case CanceledAwaitException:
                    return $"The attempt to open the port {port} was cancelled.";
                case UnauthorizedAccessException:
                    return $"Could not open port {port}. It is is opened by another application.";
                case IOException:
                    return $"IOException. Something is wrong with the selected serial port {port}.";
                default:
                    throw new UnreachableCodeException();
            }   
        }
    }
}
