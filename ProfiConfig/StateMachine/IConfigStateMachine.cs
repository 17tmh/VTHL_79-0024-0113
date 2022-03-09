using ProfiConfig.StateMachine;

namespace ProfiConfig.StateMachine
{
    public interface IConfigStateMachine
    {
        ConfigStateMachine.ConfigMode Mode { get; set; }

        void ModeSelected();
        void ForceStart();
        void UserAbort();
    }
}