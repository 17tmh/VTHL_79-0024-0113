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
            toolsView.WireControlsWithCommands(commands);
            WireCommandsInternally(commands);

            foreach (var command in commands)
            {
                command.Value.Init();
            }
        }

        private void WireCommandsInternally(Dictionary<Type, IToolsCommand> commands)
        {
            WireIsEnabledAntiSymmetric(commands[typeof(OpenSerialPortCommand)], commands[typeof(CloseSerialPortCommand)]);
            WireIsEnabledSymmetric(commands[typeof(OpenSerialPortCommand)], commands[typeof(InfoCommand)]);
            WireIsEnabledSymmetric(commands[typeof(EraseFlashCommand)], commands[typeof(FullInitCommand)]);
        }

        private void WireIsEnabledSymmetric(IToolsCommand master, IToolsCommand slave)
        {
            master.PropertyChanged += (_, ea) =>
            {
                if(ea.PropertyName == "IsEnabled")
                {
                    slave.IsEnabled = master.IsEnabled;
                }
            };
        }

        private void WireIsEnabledAntiSymmetric(IToolsCommand master, IToolsCommand slave)
        {
            master.PropertyChanged += (_, ea) =>
            {
                if (ea.PropertyName == "IsEnabled")
                {
                    slave.IsEnabled = !master.IsEnabled;
                }
            };
        }
    }
}
