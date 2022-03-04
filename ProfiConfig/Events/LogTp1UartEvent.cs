using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProfiConfig.Events
{
    public class LogTp1UartEvent : IApplicationEvent
    {
        public string Tps1UartText { get; private set; }

        public LogTp1UartEvent(string tps1UartText)
        {
            Tps1UartText = tps1UartText;
        }
    }
}
