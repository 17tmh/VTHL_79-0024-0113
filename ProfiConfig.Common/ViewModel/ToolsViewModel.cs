using ProfiConfig.Common.Events;
using ProfiConfig.Common.Services;
using ProfiConfig.Common.Tps1;
using ProfiConfig.Common.UiServices;
using ProfiConfig.Utils;
using ProfiConfig.Utils.Events;
using ProfiConfig.Utils.Exceptions;
using ProfiConfig.Utils.Serial;
using System.Diagnostics;
using System.Text;

namespace ProfiConfig.Common.ViewModel
{
    public class ToolsViewModel : ViewModelBase
    {
        private readonly ISerialConnection _serialConnection;
        private readonly IInfoService _infoViewService;
        private readonly CleanupService _cleanupService;
        private readonly NewModuleService _newModuleService;
        private readonly IMessageBoxDisplayService _messageBoxDisplayService;
        private readonly StatusLoggerViewModel _statusLoggerViewModel;
        private readonly Tps1UartLoggerViewModel _tps1UartLoggerViewModel;

        public ToolsViewModel(ISerialConnection serialConnection,
                              IInfoService infoViewService,
                              CleanupService cleanupService,
                              NewModuleService newModuleService,
                              IMessageBoxDisplayService messageBoxDisplayService,
                              StatusLoggerViewModel statusLoggerViewModel,
                              Tps1UartLoggerViewModel tps1UartLoggerViewModel)
        {
            _serialConnection = serialConnection;
            _infoViewService = infoViewService;
            _cleanupService = cleanupService;
            _newModuleService = newModuleService;
            _messageBoxDisplayService = messageBoxDisplayService;
            _statusLoggerViewModel = statusLoggerViewModel;
            _tps1UartLoggerViewModel = tps1UartLoggerViewModel;

            EventAggregator.Instance.Subscribe<InitCompleteEvent>(_ => CanOpenSerialPort = true);
            EventAggregator.Instance.Subscribe<SerialOpenedEvent>(_ => CanNewModule = true);
            EventAggregator.Instance.Subscribe<SerialOpenedEvent>(_ => CanReset = true);
            EventAggregator.Instance.Subscribe<SerialClosedEvent>(_ => CanNewModule = false);

            EventAggregator.Instance.Subscribe<SerialClosedEvent>(_ => ResetSerialPortDropDown?.Invoke(this, EventArgs.Empty));

            _cleanupService.ErrorStateChanged += (_, _) =>
            {
                if (cleanupService.ErrorDetected != ErrorDetected)
                {
                    ErrorDetected = cleanupService.ErrorDetected;
                    RaisePropertyChanged(nameof(_cleanupService.ErrorDetected));
                }
            };

            OpenSerialPortCommand = new DelegateCommand(OpenSerialPortAsync, _ => CanOpenSerialPort);
            ResetCommand = new DelegateCommand(Reset, _ => CanReset);
            NewModuleCommand = new DelegateCommand(NewModule, _ => CanNewModule);
            SaveLogsCommand = new DelegateCommand(SaveLogs, _ => CanSaveLogs);
            ShowInfoCommand = new DelegateCommand(ShowInfo, _ => CanShowInfo);
        }

        // Already implement commands for future WPF application.
        public DelegateCommand OpenSerialPortCommand { get; }
        public DelegateCommand ResetCommand { get; }
        public DelegateCommand NewModuleCommand { get; }
        public DelegateCommand SaveLogsCommand { get; }
        public DelegateCommand ShowInfoCommand { get; }


        public string[] AvailablePorts { get { return _serialConnection.AvailablePorts; } }
        public event EventHandler? ResetSerialPortDropDown;

        public bool ErrorDetected { get; private set; }

        private bool _canOpenSerialPort;
        private bool _canReset;
        private bool _canNewModule;

        public bool CanOpenSerialPort
        {
            get => _canOpenSerialPort;
            protected set
            {
                if (_canOpenSerialPort != value)
                {
                    _canOpenSerialPort = value;

                    RaisePropertyChanged();
                    RaisePropertyChanged(nameof(CanSaveLogs));
                    RaisePropertyChanged(nameof(CanShowInfo));

                    OpenSerialPortCommand.RaiseCanExecuteChanged();
                    SaveLogsCommand.RaiseCanExecuteChanged();
                    ShowInfoCommand.RaiseCanExecuteChanged();
                }
            }
        }

        public bool CanReset
        {
            get => _canReset;
            protected set
            {
                if (_canReset != value)
                {
                    _canReset = value;
                    RaisePropertyChanged();
                    ResetCommand.RaiseCanExecuteChanged();
                }
            }
        }

        public bool CanNewModule
        {
            get => _canNewModule;
            protected set
            {
                if (_canNewModule != value)
                {
                    _canNewModule = value;
                    RaisePropertyChanged();
                    NewModuleCommand.RaiseCanExecuteChanged();
                }
            }
        }

        public bool CanSaveLogs { get => CanOpenSerialPort; }
        public bool CanShowInfo { get => CanOpenSerialPort; }

        public async void OpenSerialPortAsync(object? argument)
        {
            Debug.Assert(CanOpenSerialPort);

            string port = argument != null ? (string)argument : string.Empty;

            try
            {
                CanOpenSerialPort = false;
                var baudrate = int.Parse(Properties.Resources.Tps1UartBaudrate);
                var onProgress = new Progress<object>(_ => EventAggregator.Instance.Publish(new StatusEvent("Please wait...")));
                var onDataReceived = new Action<byte[]>(
                array => EventAggregator.Instance.Publish(new SerialDataReceivedEvent(Encoding.UTF8.GetString(array))));

                EventAggregator.Instance.Publish(new StatusEvent($"Try to open serial port {port}"));
                await _serialConnection.Open(port, baudrate, 300, onProgress);
                EventAggregator.Instance.Publish(new SerialOpenedEvent(port));

                await _serialConnection.Read(onDataReceived);
            }
            catch (Exception ex)
            {
                if (!IsExpectedException(ex))
                    throw;

                EventAggregator.Instance.Publish(new StatusEvent(GetExceptionMessage(ex, port)));
            }
            finally
            {
                ResetSerialPortDropDown?.Invoke(this, EventArgs.Empty);
                CanOpenSerialPort = true;
            }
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

        public async void Reset(object? _)
        {
            Debug.Assert(CanReset);
            CanReset = false;
            await _cleanupService.Reset();
        }


        public async void NewModule(object? _)
        {
            Debug.Assert(CanNewModule);

            try
            {
                CanNewModule = false;
                EventAggregator.Instance.Publish(new StatusEvent("\r\n### New module: Start. ###"));
                await _newModuleService.Run();
                CanNewModule = true;
            }
            catch (OperationCanceledException ex)
            {
                EventAggregator.Instance.Publish(new StatusEvent(ex.Message));
                CanNewModule = true;
            }
            catch (Exception ex) when (ex is InvalidOperationException ||
                                       ex is TimeoutException ||
                                       ex is Tps1Exception)
            {
                EventAggregator.Instance.Publish(new ErrorEvent(ex.Message));
            }
            finally
            {
                EventAggregator.Instance.Publish(new StatusEvent("### New module: Finished. ###"));
            }
        }
        public void ShowInfo(object? _)
        {
            Debug.Assert(CanShowInfo);
            _infoViewService.ShowInfo();
        }

        public void SaveLogs(object? _)
        {
            Debug.Assert(CanSaveLogs);

            if (!Directory.Exists(Properties.Resources.SavedLogsDirectory))
                Directory.CreateDirectory(Properties.Resources.SavedLogsDirectory);

            var timestampLocal = DateTimeOffset.Now.ToString("yyyy-MM-dd_HHmmss");

            var statusLogFilePath = Properties.Resources.SavedLogsDirectory + @$"\{timestampLocal}_ProfiConfigStatusLog.txt";
            File.WriteAllText(statusLogFilePath, _statusLoggerViewModel.Text);

            var tps1UartLogFilePath = Properties.Resources.SavedLogsDirectory + @$"\{timestampLocal}_ProfiConfigTps1UartLog.txt";
            File.WriteAllText(tps1UartLogFilePath, _tps1UartLoggerViewModel.Text);

            _messageBoxDisplayService.ShowInformation($"Saved log files:\r\n\r\n" +
                                                      $"{statusLogFilePath}\r\n" +
                                                      $"{tps1UartLogFilePath}\r\n");
        }



    }
}
