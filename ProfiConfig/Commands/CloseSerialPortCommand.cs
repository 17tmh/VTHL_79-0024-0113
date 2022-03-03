using ProfiConfig.Events;
using ProfiConfig.Provider;
using System.Diagnostics;

namespace ProfiConfig.Commands
{
    public class CloseSerialPortCommand : CommandBase
    {
        private ISerialProvider _serialProvider;

        public CloseSerialPortCommand(ISerialProvider serialProvider)
        {
            _serialProvider = serialProvider;
        }

        public override void Execute(object _)
        {
            Debug.Assert(IsEnabled == true);
            _serialProvider.CloseSerialPort();
        }
    }
}
