using ProfiConfig.StateMachine;

namespace ProfiConfig.StateMachine
{
    public interface IConfigStateMachine
    {
        ConfigStateMachine.ConfigMode Mode { get; set; }
        void Fire(ConfigStateMachine.Event @event);
    }
}