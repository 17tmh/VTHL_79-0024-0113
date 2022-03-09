using System;
using System.Diagnostics;
using ProfiConfig.Events;
using ProfiConfig.StateMachine;

namespace ProfiConfig.Commands
{
    public class SelectModeCommand : CommandBase
    {
        IConfigStateMachine _configStateMachine;

        public SelectModeCommand(IConfigStateMachine configStateMachine)
        {
            _configStateMachine = configStateMachine;

            EventAggregator.Instance.Subscribe<SerialOpenedEvent>(_ => IsEnabled = true);
            EventAggregator.Instance.Subscribe<SerialClosedEvent>(_ => IsEnabled = false);

            _configStateMachine.EraseFlashSuccess += (_, _) => IsEnabled = true;
            _configStateMachine.FullInitSuccess += (_, _) => IsEnabled = true;
        }

        public override void Execute(object modeObject)
        {
            Debug.Assert(IsEnabled);
            IsEnabled = false;

            Debug.Assert(modeObject is ConfigStateMachineMode);
            _configStateMachine.ExternalModeSelected((ConfigStateMachineMode)modeObject);
        }

    }
}
