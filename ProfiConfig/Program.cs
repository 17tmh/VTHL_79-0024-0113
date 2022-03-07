using ProfiConfig.Services;
using ProfiConfig.Commands;
using ProfiConfig.Presenter;
using ProfiConfig.View;
using System;
using System.Threading;
using System.Windows.Forms;
using ProfiConfig.Provider;
using System.Collections.Generic;
using System.Globalization;
using ProfiConfig.StateMachine;

namespace ProfiConfig
{
    static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
            Application.ThreadException += ApplicationOnThreadException;
            AppDomain.CurrentDomain.UnhandledException += CurrentDomainOnUnhandledException;

            Application.SetHighDpiMode(HighDpiMode.SystemAware);
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            //Thread.CurrentThread.CurrentCulture = CultureInfo.InvariantCulture;
            //Thread.CurrentThread.CurrentUICulture = CultureInfo.InvariantCulture;
            //CultureInfo.DefaultThreadCurrentCulture = CultureInfo.InvariantCulture;
            //CultureInfo.DefaultThreadCurrentUICulture = CultureInfo.InvariantCulture;

            var _toolsView = new ToolsView();
            var _statusAndTps1View = new StatusAndTps1View();
            var _mainView = new MainView(_toolsView, _statusAndTps1View);

            var _serialProvider = new SerialProvider();
            var _tps1UartParser = new Tps1UartParser(_serialProvider);

            var _messageBoxDisplayService = new MessageBoxDisplayService();
            var _sessionService = new SessionService();
            var _infoViewService = new InfoService();
            var _profiConfigSettingsService = new ProfiConfigSettingsService();
            var _tps1BootLoaderService = new Tps1BootLoaderService(_serialProvider, _tps1UartParser);
            var _tps1ConfigService = new Tps1ConfigService();
            var _tps1UpdaterService = new Tps1UpdaterService();
            var _reportingService = new ReportingService();

            var _configStateMachine = new ConfigStateMachine(_tps1UartParser,
                                                             _tps1BootLoaderService,
                                                             _tps1ConfigService,
                                                             _tps1UpdaterService,
                                                             _reportingService);
            

            var _openSerialPortCommand = new OpenSerialPortCommand(_serialProvider);
            var _closeSerialPortCommand = new CloseSerialPortCommand(_serialProvider);
            var _showInfoViewCommand = new ShowInfoCommand(_infoViewService, _openSerialPortCommand);
            var _selectModeCommand = new SelectModeCommand(_configStateMachine);
            var _startCommand = new StartCommand(_configStateMachine);

            var _toolsCommands = new Dictionary<Type, IToolsCommand>();
            _toolsCommands.Add(_openSerialPortCommand.GetType(), _openSerialPortCommand);
            _toolsCommands.Add(_closeSerialPortCommand.GetType(), _closeSerialPortCommand);
            _toolsCommands.Add(_showInfoViewCommand.GetType(), _showInfoViewCommand);
            _toolsCommands.Add(_selectModeCommand.GetType(), _selectModeCommand);
            _toolsCommands.Add(_startCommand.GetType(), _startCommand);

            var _toolsViewPresenter = new ToolsViewPresenter(_toolsView, _toolsCommands);
            
            
            var _statusAndTps1ViewPresenter = new StatusAndTps1ViewPresenter(_statusAndTps1View);

            
            var _mainViewPresenter = new MainViewPresenter(_mainView,
                                                           _messageBoxDisplayService,
                                                           _profiConfigSettingsService,
                                                           _sessionService,
                                                           _tps1BootLoaderService,
                                                           _tps1ConfigService,
                                                           _tps1UpdaterService,
                                                           _reportingService);

            Application.Run(_mainView);
        }

        private static void CurrentDomainOnUnhandledException(object sender, UnhandledExceptionEventArgs e)
        {
            ShowUnexpectedError(((Exception)e.ExceptionObject).Message);
        }

        private static void ApplicationOnThreadException(object sender, ThreadExceptionEventArgs e)
        {
            ShowUnexpectedError(e.Exception.Message);
        }

        private static void ShowUnexpectedError(string message)
        {
            var text = String.Format($"Sorry, something went wrong.\r\n" +
                            $"{message}\r\n" +
                            $"Please contact VTHL.");

            MessageBox.Show(text, "Unexpected Error");
        }
    }
}
