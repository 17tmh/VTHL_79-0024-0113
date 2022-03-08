using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProfiConfig.Events
{
    public class SerialErrorReceivedEvent : IApplicationEvent
    {
        public string ErrorName { get; private set; }

        public SerialErrorReceivedEvent(string errorName)
        {
            ErrorName = errorName;
        }
    }
}
