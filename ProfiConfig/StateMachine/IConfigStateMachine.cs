using System;

namespace ProfiConfig.StateMachine
{
    public interface IConfigStateMachine
    {
        public event EventHandler EnterWaitForStart;
        public event EventHandler LeaveWaitForStart;

        void ExternalModeSelected(ConfigStateMachineMode mode);
        void ExternalForceStart();
        void ExternalAbort();
    }
}