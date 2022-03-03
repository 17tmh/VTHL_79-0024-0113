using ProfiConfig.Events;
using System;

namespace ProfiConfig.Commands
{
    public class ForceStartCommand : CommandBase
    {
        public ForceStartCommand()
        {
            EventAggregator.Instance.Subscribe<InitializationCompletedEvent>(_ => IsEnabled = false);
        }

        public override void Execute(object argument)
        {
            throw new NotImplementedException();
        }
    }
}
