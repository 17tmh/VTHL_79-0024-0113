using ProfiConfig.StateMachine;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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
