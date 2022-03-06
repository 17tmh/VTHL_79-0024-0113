using ProfiConfig.StateMachine;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProfiConfig.Events
{
    public class LeaveStateEvent : IApplicationEvent
    {
        public ConfigStateMachine.State OldState { get; private set; }

        public LeaveStateEvent(ConfigStateMachine.State newState)
        {
            OldState = newState;
        }
    }
}
