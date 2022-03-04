using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProfiConfig.Events
{
    public class LogInfoEvent : IApplicationEvent
    {
        public string InfoText { get; private set; }

        public LogInfoEvent(string infoText)
        {
            InfoText = infoText;
        }
    }
}
