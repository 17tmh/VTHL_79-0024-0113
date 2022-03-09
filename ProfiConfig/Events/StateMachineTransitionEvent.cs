using ProfiConfig.StateMachine;

namespace ProfiConfig.Events
{
    public class StateMachineTransitionEvent : IApplicationEvent
    {
        public ConfigStateMachineState State { get; private set; }
        public ConfigStateMachineEvent Event { get; private set; }
        public object Arg { get; private set; }

        public StateMachineTransitionEvent(ConfigStateMachineState state, ConfigStateMachineEvent @event, object arg)
        {
            State = state;
            Event = @event;
            Arg = arg;
        }
    }
}
