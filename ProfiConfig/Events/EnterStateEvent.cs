using ProfiConfig.StateMachine;

namespace ProfiConfig.Events
{
    public class EnterStateEvent : IApplicationEvent
    {
        public ConfigStateMachine.State NewState { get; private set; }

        public EnterStateEvent(ConfigStateMachine.State newState)
        {
            NewState = newState;
        }
    }
}
