using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ProfiConfig.View
{
    public partial class SessionView : Form
    {
        public SessionView()
        {
            InitializeComponent();

            // Handle the HelpRequested event, stop it from bubbling up.
            HelpRequested += (_, hlpevent) => hlpevent.Handled = true;
        }
    }
}
