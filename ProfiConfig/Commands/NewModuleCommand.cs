using System;
using System.Diagnostics;
using ProfiConfig.Events;
using ProfiConfig.Services;

namespace ProfiConfig.Commands
{
    public class NewModuleCommand : CommandBase
    {

        NewModuleService _newModuleService;

        public NewModuleCommand(NewModuleService newModuleService)
        {
            _newModuleService = newModuleService;

            //_configStateMachine = configStateMachine;

            EventAggregator.Instance.Subscribe<SerialOpenedEvent>(_ => IsEnabled = true);
            EventAggregator.Instance.Subscribe<SerialClosedEvent>(_ => IsEnabled = false);

            //_configStateMachine.EraseFlashSuccess += (_, _) => IsEnabled = true;
            //_configStateMachine.FullInitSuccess += (_, _) => IsEnabled = true;
        }

        public override async void Execute(object modeObject)
        {
            //throw new NotImplementedException();
            //Debug.Assert(IsEnabled);
            //IsEnabled = false;

            //Debug.Assert(modeObject is ConfigStateMachineMode);
            //_configStateMachine.ExternalModeSelected((ConfigStateMachineMode)modeObject);

            Debug.Assert(IsEnabled);
            IsEnabled = false;
            EventAggregator.Instance.Publish(new LogInfoEvent("Start new module!"));
            await _newModuleService.Start();
            IsEnabled = true;
        }

    }
}
