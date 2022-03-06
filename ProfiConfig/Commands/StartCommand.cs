using ProfiConfig.Events;
using System;
using System.Diagnostics;

namespace ProfiConfig.Commands
{
    public class StartCommand : CommandBase
    {
        public StartCommand()
        {
        }

        public override void Execute(object _)
        {
            Debug.Assert(IsEnabled);
            throw new NotImplementedException();
        }
    }
}
