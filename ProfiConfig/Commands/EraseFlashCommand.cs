using System;
using System.Diagnostics;
using ProfiConfig.Events;

namespace ProfiConfig.Commands
{
    public class EraseFlashCommand : CommandBase
    {
        public EraseFlashCommand()
        {
            EventAggregator.Instance.Subscribe<InitializationCompletedEvent>(_ => IsEnabled = false);
            //EventAggregator.Instance.Subscribe<EnterTps1UpdaterServiceEvent>(_ => IsEnabled = true);
        }

        public override void Execute(object _)
        {
            Debug.Assert(IsEnabled == true);
            throw new NotImplementedException();
        }
    }
}
