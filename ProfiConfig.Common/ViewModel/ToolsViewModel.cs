using ProfiConfig.Common.Exceptions;

namespace ProfiConfig.Common.ViewModel
{
    public class ToolsViewModel : ViewModelBase
    {
        private readonly ISerialConnection _serialConnection;

        public ToolsViewModel(ISerialConnection serialConnection)
        {
            _serialConnection = serialConnection;
        }

        public string[] AvailableSerialPorts { get => _serialConnection.AvailablePorts; }

        public bool CanOpenSerialPort { get; set; }
        public void OpenSerialPort()
        {
            //Debug.Assert(IsEnabled);
            //string port = (string)argument;

            //try
            //{
            //    IsEnabled = false;
            //    var baudrate = int.Parse(Resources.Tps1UartBaudrate);
            //    var onProgress = new Progress<object>(_ => EventAggregator.Instance.Publish(new LogInfoEvent("Please wait...")));
            //    var onDataReceived = new Action<byte[]>(
            //    array => EventAggregator.Instance.Publish(new SerialDataReceivedEvent(Encoding.UTF8.GetString(array))));

            //    EventAggregator.Instance.Publish(new LogInfoEvent($"Try to open serial port {port}"));
            //    await _serialProvider.Open(port, baudrate, 300, onProgress);
            //    EventAggregator.Instance.Publish(new SerialOpenedEvent(port));

            //    await _serialProvider.Read(onDataReceived);
            //}
            //catch (Exception ex)
            //{
            //    if (!IsExpectedException(ex))
            //        throw;

            //    EventAggregator.Instance.Publish(new LogInfoEvent(GetExceptionMessage(ex, port)));
            //}
            //finally
            //{
            //    IsEnabled = true;
            //}
        }

        private static bool IsExpectedException(Exception ex)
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

        public bool CanReset { get; set; }
        public void Reset()
        {
            //Debug.Assert(IsEnabled);

            //IsEnabled = false;
            //await _cleanupService.Reset();
        }

        public bool CanNewModule { get; set; }
        public void NewModule()
        {
            //Debug.Assert(IsEnabled);

            //try
            //{
            //    IsEnabled = false;
            //    EventAggregator.Instance.Publish(new LogInfoEvent("\r\n### New module: Start. ###"));
            //    await _newModuleService.Run();
            //    IsEnabled = true;
            //}
            //catch (OperationCanceledException ex)
            //{
            //    EventAggregator.Instance.Publish(new LogInfoEvent(ex.Message));
            //    IsEnabled = true;
            //}
            //catch (Exception ex) when (ex is InvalidOperationException ||
            //                           ex is TimeoutException ||
            //                           ex is Tps1Exception)
            //{
            //    EventAggregator.Instance.Publish(new LogErrorEvent(ex.Message));
            //}
            //finally
            //{
            //    EventAggregator.Instance.Publish(new LogInfoEvent("### New module: Finished. ###"));
            //}
        }

        public bool CanInfo { get; set; }
        public void Info()
        {
            //Debug.Assert(IsEnabled);
            //_infoViewService.ShowInfo();
        }

        public bool CanSaveLogs { get; set; }
        public void SaveLogs()
        {
            //Debug.Assert(IsEnabled);

            //if (!Directory.Exists(Resources.SavedLogsDirectory))
            //    Directory.CreateDirectory(Resources.SavedLogsDirectory);

            //var timestampLocal = DateTimeOffset.Now.ToString("yyyy-MM-dd_HHmmss");

            //var statusLogFilePath = Resources.SavedLogsDirectory + @$"\{timestampLocal}_ProfiConfigStatusLog.txt";
            //File.WriteAllText(statusLogFilePath, statusAndTps1ViewModel.StatusText);

            //var tps1UartLogFilePath = Resources.SavedLogsDirectory + @$"\{timestampLocal}_ProfiConfigTps1UartLog.txt";
            //File.WriteAllText(tps1UartLogFilePath, statusAndTps1ViewModel.Tps1UartText);

            //_messageBoxDisplayService.ShowInformation($"Saved log files:\r\n\r\n" +
            //                                          $"{statusLogFilePath}\r\n" +
            //                                          $"{tps1UartLogFilePath}\r\n");
        }

    }
}
