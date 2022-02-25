using ProfiConfig.Commands;
using System;

namespace ProfiConfig.View
{
    public interface IToolsView
    {
        string SerialPortIdentifier { get; }

        event EventHandler SerialPortSelected;

        void SetCommands(IToolsCommand[] toolsCommands);
    }
}