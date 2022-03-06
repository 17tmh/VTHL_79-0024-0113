using ProfiConfig.StateMachine;

namespace ProfiConfig.Events
{
    public class LeaveStateEvent : IApplicationEvent
    {
        public ConfigStateMachine.State OldState { get; private set; }

        public LeaveStateEvent(ConfigStateMachine.State oldState)
        {
            OldState = oldState;
        }
    }
}
