using ProfiConfig.Commands;
using ProfiConfig.View;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProfiConfig.Presenter
{
    public class ToolsViewPresenter
    {
        public ToolsViewPresenter(IToolsView toolsView, Dictionary<Type, IToolsCommand> commands)
        {
            toolsView.WireCommandsWithView(commands);
            WireCommandsInternally(commands);

            foreach (var command in commands)
            {
                command.Value.Init();
            }
        }

        private void WireCommandsInternally(Dictionary<Type, IToolsCommand> commands)
        {
            SetIsEnableAsynchronous(commands[typeof(OpenSerialPortCommand)], commands[typeof(CloseSerialPortCommand)]);
            SetIsEnableSynchronous(commands[typeof(OpenSerialPortCommand)], commands[typeof(InfoCommand)]);
            SetIsEnableSynchronous(commands[typeof(EraseFlashCommand)], commands[typeof(FullInitCommand)]);
        }

        private void SetIsEnableSynchronous(IToolsCommand inControl, IToolsCommand dependent)
        {
            inControl.PropertyChanged += (_, ea) =>
            {
                if(ea.PropertyName == "IsEnabled")
                {
                    dependent.IsEnabled = inControl.IsEnabled;
                }
            };
        }

        private void SetIsEnableAsynchronous(IToolsCommand inControl, IToolsCommand dependent)
        {
            inControl.PropertyChanged += (_, ea) =>
            {
                if (ea.PropertyName == "IsEnabled")
                {
                    dependent.IsEnabled = !inControl.IsEnabled;
                }
            };
        }
    }
}
