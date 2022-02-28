using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProfiConfig.Events
{
    public class NewStatusMessage : IApplicationEvent
    {
        public string StatusText { get; private set; }
        public bool AddNewLine { get; private set; }

        public NewStatusMessage(string statusText, bool addNewLine = true)
        {
            StatusText = statusText;
            AddNewLine = addNewLine;
        }
    }
}
