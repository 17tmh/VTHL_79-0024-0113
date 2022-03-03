using ProfiConfig.Services;
using ProfiConfig.Commands;
using ProfiConfig.Presenter;
using ProfiConfig.View;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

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
            //Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
            //Application.ThreadException += ApplicationOnThreadException;
            //AppDomain.CurrentDomain.UnhandledException += CurrentDomainOnUnhandledException;

            Application.SetHighDpiMode(HighDpiMode.SystemAware);
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            var _toolsView = new ToolsView();
            var _statusAndTps1View = new StatusAndTps1View();
            var _mainView = new MainView(_toolsView, _statusAndTps1View);

            var _infoViewService = new InfoService();

            var _serialProvider = new SerialProvider();

            var _messageBoxDisplayService = new MessageBoxDisplayService();
            var _profiConfigSettingsService = new ProfiConfigSettingsService();
            var _tps1BootLoaderService = new Tps1BootLoaderService();
            var _tps1ConfigService = new Tps1ConfigService();
            var _tps1UpdaterService = new Tps1UpdaterService();
            var _reportingService = new ReportingService();
            var _sessionService = new SessionService();

            var _toolsCommands = new IToolsCommand[]{
                new InfoCommand(_infoViewService),
                new SelectSerialPortCommand(_serialProvider),
                new CloseSerialPortCommand(_serialProvider),
                new EraseFlashCommand(),
                new FullInitCommand(),
                new ForceStartCommand(),
            };

            var _toolsViewPresenter = new ToolsViewPresenter(_toolsView, _toolsCommands);
            
            
            var _statusAndTps1ViewPresenter = new StatusAndTps1ViewPresenter(_statusAndTps1View);

            
            var _mainViewPresenter = new MainViewPresenter(_mainView, _messageBoxDisplayService, _profiConfigSettingsService, _sessionService, _tps1BootLoaderService, _tps1ConfigService, _tps1UpdaterService,_reportingService);

            //var _serialProvider = new SerialProvider();
            //var _tps1EraseFlashService = new Tps1EraseFlashService();
            //var _tps1StarterService = new Tps1StarterService();

            Application.Run(_mainView);
        }

        private static void CurrentDomainOnUnhandledException(object sender, UnhandledExceptionEventArgs e)
        {
            var message = String.Format("Sorry, something went wrong.\r\n" +
                "{0}\r\n" +
                "Please contact VTHL.",
                ((Exception)e.ExceptionObject).Message);

            Console.WriteLine("ERROR {0}: {1}",
                DateTimeOffset.Now, e.ExceptionObject);

            MessageBox.Show(message, "Unexpected Error");
        }

        private static void ApplicationOnThreadException(object sender, ThreadExceptionEventArgs e)
        {
            var message = String.Format("Sorry, something went wrong.\r\n" +
              "{0}\r\n" +
              "Please contact VTHL.",
                e.Exception.Message);

            Console.WriteLine("ERROR {0}: {1}",
                DateTimeOffset.Now, e.Exception);

            MessageBox.Show(message, "Unexpected Error");
        }
    }
}
