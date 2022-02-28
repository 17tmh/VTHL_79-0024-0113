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
        private readonly IToolsView _toolsView;

        public ToolsViewPresenter(IToolsView toolsView, IToolsCommand[] toolsCommands)
        {
            _toolsView = toolsView;

            _toolsView.WireInfoCommand(toolsCommands[0]);
            _toolsView.WireSelectSerialPortCommand(toolsCommands[1]);
            _toolsView.WireCloseSerialPortCommand(toolsCommands[2]);
            _toolsView.WireEraseFlashCommand(toolsCommands[3]);
            _toolsView.WireFullInitCommand(toolsCommands[4]);
            _toolsView.WireForceStartCommand(toolsCommands[5]);
        }
    }
}
