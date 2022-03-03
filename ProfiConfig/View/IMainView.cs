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
        event EventHandler Shown;
        event FormClosedEventHandler FormClosed;
        event HelpEventHandler HelpRequested;
    }
}
