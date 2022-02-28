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
        public ToolsViewPresenter(IToolsView toolsView, IToolsCommand[] toolsCommands)
        {
            toolsView.ConfigShowInfoViewCommand(toolsCommands[0]);
        }
    }
}
