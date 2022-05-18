using ProfiConfig.Common.Services;
using ProfiConfig.Common.UiServices;
using ProfiConfig.WinForms.Properties;

namespace ProfiConfig.WinForms.View
{
    public partial class MainView : Form
    {
        private readonly IMessageBoxDisplayService _messageBoxDisplayService;
        private readonly CleanupService _cleanupService;
        private readonly StartupService _startupService;

        public MainView(IMessageBoxDisplayService messageBoxDisplayService, CleanupService cleanupService, StartupService startupService)
        {
            _messageBoxDisplayService = messageBoxDisplayService;
            _cleanupService = cleanupService;
            _startupService = startupService;

            InitializeComponent();
            Icon = Resources.voith_logo_icon;

            Shown += MainView_Shown;
            FormClosing += MainView_FormClosing;
        }

        public ToolsView GetToolsView() => _toolsView;
        public  LoggerView GetStatusLoggerView() => _statusLoggerView;
        public LoggerView GetTps1UartLoggerView() => _tps1UartLoggerView;

        private void MainView_Shown(object sender, EventArgs e)
        {
            Enabled = false;
            _startupService.Startup();
            Enabled = true;
        }

        private async void MainView_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (e.CloseReason == CloseReason.ApplicationExitCall)
            {
                _messageBoxDisplayService.ShowInformation("ProfiConfig will be closed.\r\n\r\n" +
                                                          "Goodbye!");
            }
            else // Usually CloseReason.UserClosing
            {
                e.Cancel = true;
                await _cleanupService.Exit();
                await Task.Delay(100); // Short break to make logging possible.
                Application.Exit();
            }
        }
    }
}
