using ProfiConfig.Common.ViewModel;
using ProfiConfig.Services;
using ProfiConfig.WinForms.Properties;
using System.Diagnostics;

namespace ProfiConfig.Commands
{
    public class SaveLogsCommand : CommandBase
    {
        //private readonly StatusAndTps1ViewModel _statusAndTps1View;
        private readonly StatusAndTps1ViewModel statusAndTps1ViewModel;
        private readonly IMessageBoxDisplayService _messageBoxDisplayService;

        public SaveLogsCommand(StatusAndTps1ViewModel statusAndTps1ViewModel, IMessageBoxDisplayService messageBoxDisplayService, IToolsCommand otherCommand)
        {
            //_statusAndTps1View = statusAndTps1View;
            this.statusAndTps1ViewModel = statusAndTps1ViewModel;
            _messageBoxDisplayService = messageBoxDisplayService;

            WireIsEnabledSymmetricWith(otherCommand);
        }

        public override void Execute(object argument)
        {
            Debug.Assert(IsEnabled);

            if (!Directory.Exists(Common.Properties.Resources.SavedLogsDirectory))
                Directory.CreateDirectory(Common.Properties.Resources.SavedLogsDirectory);

            var timestampLocal = DateTimeOffset.Now.ToString("yyyy-MM-dd_HHmmss");

            var statusLogFilePath = Common.Properties.Resources.SavedLogsDirectory + @$"\{timestampLocal}_ProfiConfigStatusLog.txt";
            File.WriteAllText(statusLogFilePath, statusAndTps1ViewModel.StatusText);

            var tps1UartLogFilePath = Common.Properties.Resources.SavedLogsDirectory + @$"\{timestampLocal}_ProfiConfigTps1UartLog.txt";
            File.WriteAllText(tps1UartLogFilePath, statusAndTps1ViewModel.Tps1UartText);

            _messageBoxDisplayService.ShowInformation($"Saved log files:\r\n\r\n" +
                                                      $"{statusLogFilePath}\r\n" +
                                                      $"{tps1UartLogFilePath}\r\n");
        }
    }
}
