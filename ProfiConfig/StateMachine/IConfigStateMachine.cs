namespace ProfiConfig.StateMachine
{
    public interface IConfigStateMachine
    {
        ConfigStateMachineMode Mode { get; set; }

        void ModeSelected();
        void ForceStart();
        void UserAbort();
    }
}