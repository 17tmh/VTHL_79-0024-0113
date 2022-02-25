using ProfiConfig.BusinessLogic;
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
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
            Application.ThreadException += ApplicationOnThreadException;
            AppDomain.CurrentDomain.UnhandledException += CurrentDomainOnUnhandledException;

            Application.SetHighDpiMode(HighDpiMode.SystemAware);
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            var toolsView = new ToolsView();
            var statusAndTps1View = new StatusAndTps1View();
            var mainView = new MainView(toolsView, statusAndTps1View);

            var serialProvider = new SerialProvider();
            var tps1EraseFlashService = new Tps1EraseFlashService();
            var tps1StarterService = new Tps1StarterService();

            var toolsCommands = new IToolsCommand[]
            {
                new ShowInfoViewCommand(),
                new OpenSerialPortCommand(),
                new CloseSerialPortCommand(),
            };

            toolsView.Tag = new ToolsViewPresenter(toolsView, toolsCommands);
            statusAndTps1View.Tag = new StatusAndTps1ViewPresenter();
            mainView.Tag = new MainViewPresenter();

            Application.Run(mainView);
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
