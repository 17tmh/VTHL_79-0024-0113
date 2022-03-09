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

            foreach (var command in commands)
            {
                command.Value.Init();
            }
        }
    }
}
