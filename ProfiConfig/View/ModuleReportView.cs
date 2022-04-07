using System;
using System.Windows.Forms;

namespace ProfiConfig.View
{
    public partial class ModuleReportView : Form
    {
        public ModuleReportView()
        {
            InitializeComponent();
        }

        public void WriteModuleReport(string text)
        {
            _moduleReportTextBox.Text = text;
        }

        private void _continueButton_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.OK;
        }

        private void _cancelButton_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Abort;
        }
    }
}
