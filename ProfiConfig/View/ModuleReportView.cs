using System;
using System.Windows.Forms;

namespace ProfiConfig.View
{
    public partial class ModuleReportView : Form
    {
        public ModuleReportView()
        {
            InitializeComponent();
            _continueButton.Click += (_, _) => DialogResult = DialogResult.OK;
            _cancelButton.Click += (_, _) => DialogResult = DialogResult.Abort;
        }

        public void WriteModuleReport(string text)
        {
            _moduleReportTextBox.Text = text;
        }
    }
}
