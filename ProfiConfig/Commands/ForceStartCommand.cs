using ProfiConfig.Events;
//using ProfiConfig.StateMachine;
using System;
using System.Diagnostics;

namespace ProfiConfig.Commands
{
    public class ForceStartCommand : CommandBase
    {
        //IConfigStateMachine _configStateMachine;

        public ForceStartCommand()
        {
            //_configStateMachine = configStateMachine;
            //_configStateMachine.EnterWaitForStart += (_, _) => IsEnabled = true;
            //_configStateMachine.LeaveWaitForStart += (_, _) => IsEnabled = false;
        }

        public override void Execute(object _)
        {
            Debug.Assert(IsEnabled);
            throw new NotImplementedException();
            //_configStateMachine.ExternalForceStart();
        }
    }
}
