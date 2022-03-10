using System;
using System.Diagnostics;
using ProfiConfig.Events;

namespace ProfiConfig.Commands
{
    public class NewModuleCommand : CommandBase
    {

        public NewModuleCommand()
        {
            //_configStateMachine = configStateMachine;

            EventAggregator.Instance.Subscribe<SerialOpenedEvent>(_ => IsEnabled = true);
            EventAggregator.Instance.Subscribe<SerialClosedEvent>(_ => IsEnabled = false);

            //_configStateMachine.EraseFlashSuccess += (_, _) => IsEnabled = true;
            //_configStateMachine.FullInitSuccess += (_, _) => IsEnabled = true;
        }

        public override void Execute(object modeObject)
        {
            throw new NotImplementedException();
            //Debug.Assert(IsEnabled);
            //IsEnabled = false;

            //Debug.Assert(modeObject is ConfigStateMachineMode);
            //_configStateMachine.ExternalModeSelected((ConfigStateMachineMode)modeObject);
        }

    }
}
