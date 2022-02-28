using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProfiConfig.Events
{
    public class Tps1UartDataReceivedMessage : IApplicationEvent
    {
        public string Tps1UartDataAsString { get; private set; }
        public bool AddNewLine { get; private set; }

        public Tps1UartDataReceivedMessage(string tps1UartDataAsString, bool addNewLine = false)
        {
            Tps1UartDataAsString = tps1UartDataAsString;
            AddNewLine = addNewLine;
        }
    }
}
