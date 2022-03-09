using System;

namespace ProfiConfig.StateMachine
{
    public interface IConfigStateMachine
    {
        ConfigStateMachineMode Mode { get; set; }
        public event EventHandler EnterWaitForStart;
        public event EventHandler LeaveWaitForStart;

        void ModeSelected();
        void ForceStart();
        void UserAbort();
    }
}