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
            //EventAggregator.Instance.Subscribe<SerialOpenedEvent>(_ => IsEnabled = true);
            //EventAggregator.Instance.Subscribe<SerialClosedEvent>(_ => IsEnabled = false);
            EventAggregator.Instance.Subscribe<InitializationCompletedEvent>(_ => IsEnabled = true);
        }

        public override void Execute(object _)
        {
            Debug.Assert(IsEnabled);
            if(_serialProvider.TryCloseSerialPort())
            {
                EventAggregator.Instance.Publish(new SerialClosedEvent());
            }
        }
    }
}
