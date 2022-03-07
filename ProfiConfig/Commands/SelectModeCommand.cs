using System;
using System.Diagnostics;
using ProfiConfig.Events;
using ProfiConfig.StateMachine;

namespace ProfiConfig.Commands
{
    public class SelectModeCommand : CommandBase
    {
        public const string ModeEraseFlash = "EraseFLash";
        public const string ModeFullInit = "FullInit";

        IConfigStateMachine _configStateMachine;

        public SelectModeCommand(IConfigStateMachine configStateMachine)
        {
            _configStateMachine = configStateMachine;
            EventAggregator.Instance.Subscribe<SerialPortClosedEvent>(_ => IsEnabled = false);
            EventAggregator.Instance.Subscribe<ReadyForNewModuleEvent>(_ => IsEnabled = true);
        }

        public override void Execute(object modeObject)
        {
            Debug.Assert(IsEnabled);

            IsEnabled = false;

            string mode = modeObject as string;
            if(mode == ModeEraseFlash)
            {
                _configStateMachine.Mode = ConfigStateMachine.ConfigMode.EraseFlash;
                EventAggregator.Instance.Publish(new LogInfoEvent("Erase Flash selected."));
            }
            else if(mode == ModeFullInit)
            {
                _configStateMachine.Mode = ConfigStateMachine.ConfigMode.FullInit;
                EventAggregator.Instance.Publish(new LogInfoEvent("Full Init selected."));
            }

            //_configStateMachine.Fire(ConfigStateMachine.Event.ModeSelected);
        }

    }
}
