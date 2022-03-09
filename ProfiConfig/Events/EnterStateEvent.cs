using ProfiConfig.StateMachine;

namespace ProfiConfig.Events
{
    public class EnterStateEvent : IApplicationEvent
    {
        public ConfigStateMachineState NewState { get; private set; }

        public EnterStateEvent(ConfigStateMachineState newState)
        {
            NewState = newState;
        }
    }
}
