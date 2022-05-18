using ProfiConfig.Common.Events;
using ProfiConfig.Common.Services;
using ProfiConfig.Common.TempCommand;
using ProfiConfig.Common.Tps1;
using ProfiConfig.Common.ViewModel;
using ProfiConfig.Utils.Serial;
using ProfiConfig.WinForms.Presenter;
using ProfiConfig.WinForms.UiServices;
using ProfiConfig.WinForms.View;
using System.Reflection;

namespace ProfiConfig.WinForms
{
    static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
#if RELEASE
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
            Application.ThreadException += ApplicationOnThreadException;
            AppDomain.CurrentDomain.UnhandledException += CurrentDomainOnUnhandledException;
#endif
            Application.SetHighDpiMode(HighDpiMode.SystemAware);
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            var _serialProvider = new SerialConnection();
            var _tps1SerialParser = new Tps1SerialParser(EventAggregator.Instance);


            var _appService = new AppService();
            var _messageBoxDisplayService = new MessageBoxDisplayService();
            var _sessionService = new SessionService();
            var _infoViewService = new InfoService();
            var _getNewModuleModeService = new GetNewModuleModeService();
            var _moduleReportVisualizerService = new ModuleReportVisualizerService();
            var _launcherService = new LauncherService(_tps1SerialParser);

            var _reportingService = new ReportingService();
            var _tps1BootLoaderService = new Tps1BootLoaderService(_serialProvider, _tps1SerialParser);
            var _tps1ConfigService = new Tps1ConfigService(_reportingService);
            var _tps1UpdaterService = new Tps1UpdaterService();
            var _newModuleService = new NewModuleService(_tps1SerialParser,
                                                         _tps1BootLoaderService,
                                                         _tps1ConfigService,
                                                         _tps1UpdaterService,
                                                         _reportingService,
                                                         _messageBoxDisplayService,
                                                         _getNewModuleModeService,
                                                         _moduleReportVisualizerService,
                                                         _launcherService,
                                                         _appService);
            var _cleanupService = new CleanupService(_serialProvider, _newModuleService, _messageBoxDisplayService, _appService);

            var _mainView = new MainView();
            var _statusAndTps1ViewModel = new StatusAndTps1ViewModel();
            _mainView.StatusAndTps1View1.HookUp(_statusAndTps1ViewModel);

            //var _openSerialPortCommand = new OpenSerialPortCommand(_serialProvider);
            //var _resetCommand = new ResetCommand(_cleanupService);
            //var _showInfoViewCommand = new ShowInfoCommand(_infoViewService, _openSerialPortCommand);
            //var _selectModeCommand = new NewModuleCommand(_newModuleService);
            //var _saveLogsCommand = new SaveLogsCommand(_statusAndTps1ViewModel, _messageBoxDisplayService, _openSerialPortCommand);

            //var _toolsCommands = new Dictionary<Type, IToolsCommand>
            //{
            //    { _openSerialPortCommand.GetType(), _openSerialPortCommand },
            //    { _resetCommand.GetType(), _resetCommand },
            //    { _showInfoViewCommand.GetType(), _showInfoViewCommand },
            //    { _selectModeCommand.GetType(), _selectModeCommand },
            //    { _saveLogsCommand.GetType(), _saveLogsCommand }
            //};

            var _toolsViewModel = new ToolsViewModel(_serialProvider,
                                                     _infoViewService,
                                                     _cleanupService,
                                                     _newModuleService,
                                                     _messageBoxDisplayService,
                                                     _statusAndTps1ViewModel);
            _mainView.ToolsView.HookUp(_toolsViewModel);
            //var _toolsViewPresenter = new ToolsViewPresenter(_mainView.ToolsView, _toolsCommands, _cleanupService);



            var _mainViewPresenter = new MainViewPresenter(_mainView,
                                                           _messageBoxDisplayService,
                                                           _sessionService,
                                                           _tps1BootLoaderService,
                                                           _tps1ConfigService,
                                                           _tps1UpdaterService,
                                                           _reportingService,
                                                           _cleanupService);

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
            var caption = Assembly.GetExecutingAssembly().GetCustomAttribute<AssemblyProductAttribute>().Product + " Unexpected Error";
            var text = $"Sorry, something went wrong.\r\n\r\n" +
                       $"{message}\r\n\r\n" +
                       $"Please contact VTHL and report the error message." +
                       $"The application will be closed";

            MessageBox.Show(text, caption, MessageBoxButtons.OK, MessageBoxIcon.Error);
            Application.Exit();
        }
    }
}
