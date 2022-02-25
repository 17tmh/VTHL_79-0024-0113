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
        public string Product { get { return _label1.Text; } set { _label1.Text = value; } }
        public string Version { get { return _label2.Text; } set { _label2.Text = value; } }
        public string HlelNumber { get { return _label3.Text; } set { _label3.Text = value; } }
        public string SupportEmail { get { return _label4.Text; } set { _label4.Text = value; } }
        public string Company { get { return _label5.Text; } set { _label5.Text = value; } }
        public string Copyright { get { return _label6.Text; } set { _label6.Text = value; } }

        public InfoView()
        {
            InitializeComponent();
            Icon = Resources.voith_logo_icon;
            _closeButton.Click += (_, _) => DialogResult = DialogResult.OK;
        }

        public new void Show()
        {
            var dialogResult = ShowDialog();
            Debug.Assert(dialogResult == DialogResult.OK);
        }
    }
}
