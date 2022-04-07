using System;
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
