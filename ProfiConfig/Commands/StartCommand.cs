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

            EventAggregator.Instance.Subscribe<EnterStateEvent>(ea =>
            {
                if (ea.NewState == ConfigStateMachine.State.WaitingForStart)
                {
                    IsEnabled = true;
                }
            });

            EventAggregator.Instance.Subscribe<LeaveStateEvent>(ea =>
            {
                if (ea.OldState == ConfigStateMachine.State.WaitingForStart)
                {
                    IsEnabled = false;
                }
            });
        }

        public override void Execute(object _)
        {
            Debug.Assert(IsEnabled);
            //_configStateMachine.Fire(ConfigStateMachine.Event.Start);
        }
    }
}
