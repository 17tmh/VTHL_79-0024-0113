using ProfiConfig.Events;
using ProfiConfig.StateMachine;
using System.Diagnostics;

namespace ProfiConfig.Commands
{
    public class StartCommand : CommandBase
    {
        IConfigStateMachine _configStateMachine;

        public StartCommand(IConfigStateMachine configStateMachine)
        {
            _configStateMachine = configStateMachine;

            //EventAggregator.Instance.Subscribe<StateMachineTransitionEvent>(ea =>
            //{
            //    if (ea.State == ConfigStateMachineState.Idle &&
            //        ea.Event == ConfigStateMachineEvent.ModeSelected)
            //    {
            //        IsEnabled = true;
            //    }
            //});

            //EventAggregator.Instance.Subscribe<StateMachineTransitionEvent>(ea =>
            //{
            //    if (ea.State == ConfigStateMachineState.WaitForStart &&
            //        ea.Event == ConfigStateMachineEvent.ModeSelected)
            //    {
            //        IsEnabled = true;
            //    }
            //});
        }

        public override void Execute(object _)
        {
            Debug.Assert(IsEnabled);
            _configStateMachine.ForceStart();
        }
    }
}
