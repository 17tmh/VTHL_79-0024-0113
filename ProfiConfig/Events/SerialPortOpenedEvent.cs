using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProfiConfig.Events
{
    public class SerialPortOpenedEvent : IApplicationEvent
    {
        public string Port { get; private set; }

        public SerialPortOpenedEvent(string port)
        {
            Port = port;
        }
    }
}
