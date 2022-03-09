using System;

namespace ProfiConfig.StateMachine
{
    public interface IConfigStateMachine
    {
        public event EventHandler EnterWaitForStart;
        public event EventHandler LeaveWaitForStart;
        public event EventHandler EraseFlashSuccess;
        public event EventHandler FullInitSuccess;

        void ExternalModeSelected(ConfigStateMachineMode mode);
        void ExternalForceStart();
    }
}