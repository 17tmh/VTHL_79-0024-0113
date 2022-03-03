using ProfiConfig.Services;
using ProfiConfig.Events;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProfiConfig.Provider;

namespace ProfiConfig.Commands
{
    public class CloseSerialPortCommand : CommandBase
    {
        private ISerialProvider _serialProvider;

        public CloseSerialPortCommand(ISerialProvider serialProvider)
        {
            _serialProvider = serialProvider;

            EventAggregator.Instance.Subscribe<InitializationCompletedEvent>(_ => IsEnabled = false);
            EventAggregator.Instance.Subscribe<SerialPortOpenedEvent>(_ => IsEnabled = true);
            EventAggregator.Instance.Subscribe<SerialPortClosedEvent>(_ => IsEnabled = false);
        }

        public override void Execute(object argument)
        {
            _serialProvider.CloseSerialPort();
        }
    }
}
