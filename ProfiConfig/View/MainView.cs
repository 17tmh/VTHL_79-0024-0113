using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ProfiConfig.View
{
    public partial class MainView : Form, IMainView
    {
        public MainView(ToolsView toolsView, StatusAndTps1View statusAndTps1View)
        {
            InitializeComponent();
            Icon = Properties.Resources.voith_logo_icon;

            toolsView.Dock = DockStyle.Fill;
            statusAndTps1View.Dock = DockStyle.Fill;

            tableLayoutPanel1.Controls.Add(toolsView, 0, 0);
            tableLayoutPanel1.Controls.Add(statusAndTps1View, 0, 1);
        }

    }
}
