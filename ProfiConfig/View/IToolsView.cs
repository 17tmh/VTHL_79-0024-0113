using ProfiConfig.Commands;
using System;

namespace ProfiConfig.View
{
    public interface IToolsView
    {
        public void WireCommands(IToolsCommand[] commands);
    }
}