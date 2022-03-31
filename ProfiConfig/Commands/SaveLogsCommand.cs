using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProfiConfig.View;
using System.IO;
using ProfiConfig.Properties;
using System.Diagnostics;
using ProfiConfig.Services;

namespace ProfiConfig.Commands
{
    public class SaveLogsCommand : CommandBase
    {
        private readonly IStatusAndTps1View _statusAndTps1View;
        private readonly IMessageBoxDisplayService _messageBoxDisplayService;

        public SaveLogsCommand(IStatusAndTps1View statusAndTps1View, IMessageBoxDisplayService messageBoxDisplayService, IToolsCommand otherCommand)
        {
            _statusAndTps1View = statusAndTps1View;
            _messageBoxDisplayService = messageBoxDisplayService;

            WireIsEnabledSymmetricWith(otherCommand);
        }

        public override void ExecuteAsync(object argument)
        {
            Debug.Assert(IsEnabled);

            if (!Directory.Exists(Resources.SavedLogsDirectoryPath))
                Directory.CreateDirectory(Resources.SavedLogsDirectoryPath);

            var timestampLocal = DateTimeOffset.Now.ToString("yyyy-MM-dd_HHmmss");

            var statusLogFilePath = Resources.SavedLogsDirectoryPath + @$"\{timestampLocal}_ProfiConfigStatusLog.txt";
            File.WriteAllText(statusLogFilePath, _statusAndTps1View.StatusText);

            var tps1UartLogFilePath = Resources.SavedLogsDirectoryPath + @$"\{timestampLocal}_ProfiConfigTps1UartLog.txt";
            File.WriteAllText(tps1UartLogFilePath, _statusAndTps1View.Tps1UartText);

            _messageBoxDisplayService.ShowInformation($"Saved log files:\r\n\r\n" +
                                                      $"{statusLogFilePath}\r\n" +
                                                      $"{tps1UartLogFilePath}\r\n");
        }
    }
}
