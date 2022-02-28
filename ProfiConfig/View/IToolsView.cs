using ProfiConfig.Commands;
using System;

namespace ProfiConfig.View
{
    public interface IToolsView
    {
        public void WireInfoCommand(IToolsCommand _showInfoViewCommand);
        public void WireSelectSerialPortCommand(IToolsCommand _showInfoViewCommand);
        public void WireCloseSerialPortCommand(IToolsCommand _showInfoViewCommand);
        public void WireEraseFlashCommand(IToolsCommand _showInfoViewCommand);
        public void WireFullInitCommand(IToolsCommand _showInfoViewCommand);
        public void WireForceStartCommand(IToolsCommand _showInfoViewCommand);
    }
}