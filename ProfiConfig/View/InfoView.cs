using ProfiConfig.Properties;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ProfiConfig.View
{
    public partial class InfoView : Form, IInfoView
    {
        public string Product { set { _label1.Text = value; } }
        public string Version { set { _label2.Text = value; } }
        public string HlelNumber { set { _label3.Text = value; } }
        public string SupportEmail { set { _label4.Text = value; } }
        public string Company { set { _label5.Text = value; } }
        public string Copyright { set { _label6.Text = value; } }

        public InfoView()
        {
            InitializeComponent();
            //Icon = Resources.voith_logo_icon;
            _closeButton.Click += (_, _) => DialogResult = DialogResult.OK;
        }

        public new void Show()
        {
            var dialogResult = ShowDialog();
            Debug.Assert(dialogResult == DialogResult.OK);
        }
    }
}
