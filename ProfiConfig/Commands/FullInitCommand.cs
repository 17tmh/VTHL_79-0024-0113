using ProfiConfig.Events;
using System;
using System.Diagnostics;

namespace ProfiConfig.Commands
{
    public class FullInitCommand : CommandBase
    {
        public FullInitCommand()
        {
            //EventAggregator.Instance.Subscribe<InitializationCompletedEvent>(_ => IsEnabled = false);
        }

        public override void Execute(object _)
        {
            Debug.Assert(IsEnabled == true);
            throw new NotImplementedException();
        }
    }
}
