using ProfiConfig.StateMachine;

namespace ProfiConfig.Events
{
    public class LeaveStateEvent : IApplicationEvent
    {
        public ConfigStateMachineState OldState { get; private set; }

        public LeaveStateEvent(ConfigStateMachineState oldState)
        {
            OldState = oldState;
        }
    }
}
