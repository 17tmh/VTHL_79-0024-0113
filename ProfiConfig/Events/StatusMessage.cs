using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProfiConfig.Events
{
    public class StatusMessage : IApplicationEvent
    {
        public string StatusText { get; private set; }
        public bool AddNewLine { get; private set; }

        public StatusMessage(string statusText, bool addNewLine = true)
        {
            StatusText = statusText;
            AddNewLine = addNewLine;
        }
    }
}
