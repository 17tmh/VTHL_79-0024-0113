using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ProfiConfig.View
{
    public interface IMainView
    {
        bool Enabled { set; }

        event EventHandler Shown;
        event FormClosingEventHandler FormClosing;
        event HelpEventHandler HelpRequested;
    }
}
