using ProfiConfig.Commands;
using System;
using System.Collections.Generic;

namespace ProfiConfig.View
{
    public interface IToolsView
    {
        public void WireControlsWithCommands(Dictionary<Type, IToolsCommand> commands);
    }
}