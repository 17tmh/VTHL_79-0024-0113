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
            //WireCommandsInternally(commands);

            foreach (var command in commands)
            {
                command.Value.Init();
            }
        }

        //private void WireCommandsInternally(Dictionary<Type, IToolsCommand> commands)
        //{
        //    WireIsEnabledAntiSymmetricOnTrue(commands[typeof(OpenSerialPortCommand)], commands[typeof(CloseSerialPortCommand)]);
        //    WireIsEnabledAntiSymmetricOnTrue(commands[typeof(CloseSerialPortCommand)], commands[typeof(OpenSerialPortCommand)]);
        //    WireIsEnabledSymmetric(commands[typeof(OpenSerialPortCommand)], commands[typeof(InfoCommand)]);
        //    WireIsEnabledSymmetric(commands[typeof(SelectModeCommand)], commands[typeof(FullInitCommand)]);
        //}

        //private void WireIsEnabledSymmetric(IToolsCommand master, IToolsCommand slave)
        //{
        //    master.PropertyChanged += (_, ea) =>
        //    {
        //        if(ea.PropertyName == "IsEnabled")
        //        {
        //            slave.IsEnabled = master.IsEnabled;
        //        }
        //    };
        //}

        //private void WireIsEnabledAntiSymmetricOnTrue(IToolsCommand master, IToolsCommand slave)
        //{
        //    master.PropertyChanged += (_, ea) =>
        //    {
        //        if (ea.PropertyName == "IsEnabled" && master.IsEnabled == true)
        //        {
        //            slave.IsEnabled = !master.IsEnabled;
        //        }
        //    };
        //}
    }
}
