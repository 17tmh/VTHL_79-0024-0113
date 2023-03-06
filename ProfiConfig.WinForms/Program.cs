using System.Reflection;
using ProfiConfig.Common.Services;
using ProfiConfig.Common.Tps1;
using ProfiConfig.Common.ViewModel;
using ProfiConfig.Utils.Events;
using ProfiConfig.Utils.Serial;
using ProfiConfig.WinForms.UiServices;
using ProfiConfig.WinForms.View;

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
            // Catch unhandled exceptions on the UI thread by routing them to Application.ThreadException.
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
            // Set up handler that catches unhandled exceptions on the UI thread.
            Application.ThreadException += ApplicationOnThreadException;
            // Set up handler that catches unhandled exceptions from other threads.
            // Important: This does *not* apply to threads which are associated with a Task.
            AppDomain.CurrentDomain.UnhandledException += CurrentDomainOnUnhandledException;

            // Just information, this is not used/needed right now:
            // If an exception that is associated with a Task has not been observed, there is no Wait operation,
            // the parent is not attached, and the Task.Exception property was not read
            // the task exception is considered to be unobserved.
            // Such exceptions can be observed in the following event handler, but only *after*
            // the associated Task is garbage collected!
            //TaskScheduler.UnobservedTaskException += TaskSchedulerOnUnobservedTaskException;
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
            var _startupService = new StartupService(_messageBoxDisplayService,
                                                     _sessionService,
                                                     _tps1BootLoaderService,
                                                     _tps1ConfigService,
                                                     _tps1UpdaterService,
                                                     _reportingService,
                                                     _appService);

            var _mainView = new MainView(_messageBoxDisplayService, _cleanupService, _startupService);
            var _statusLoggerViewModel = new StatusLoggerViewModel();
            var _tps1UartLoggerViewModel = new Tps1UartLoggerViewModel();

            var _toolsViewModel = new ToolsViewModel(_serialProvider,
                                                     _infoViewService,
                                                     _cleanupService,
                                                     _newModuleService,
                                                     _messageBoxDisplayService,
                                                     _statusLoggerViewModel,
                                                     _tps1UartLoggerViewModel);

            _mainView.GetStatusLoggerView().HookUp(_statusLoggerViewModel);
            _mainView.GetTps1UartLoggerView().HookUp(_tps1UartLoggerViewModel);
            _mainView.GetToolsView().HookUp(_toolsViewModel);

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
