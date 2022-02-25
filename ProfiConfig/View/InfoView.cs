using ProfiConfig.Properties;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ProfiConfig.View
{
    public partial class InfoView : Form
    {
        public InfoView()
        {
            InitializeComponent();

            Icon = Resources.voith_logo_icon;

            _label1.Text = Assembly.GetExecutingAssembly().GetCustomAttribute<AssemblyProductAttribute>().Product;
            _label2.Text = $"Version {Assembly.GetExecutingAssembly().GetCustomAttribute<AssemblyInformationalVersionAttribute>().InformationalVersion}";
            _label3.Text = $"HL_EL: {Resources.HlelNumber}";
            _label4.Text = $"Contact: {Resources.SupportEmail}";
            _label5.Text = Assembly.GetExecutingAssembly().GetCustomAttribute<AssemblyCompanyAttribute>().Company;
            _label6.Text = Assembly.GetExecutingAssembly().GetCustomAttribute<AssemblyCopyrightAttribute>().Copyright;

            _closeButton.Click += (_, _) => DialogResult = DialogResult.OK;
        }
    }
}
