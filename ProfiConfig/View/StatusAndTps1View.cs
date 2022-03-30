using System;
using System.Windows.Forms;
using ProfiConfig.Utils;

namespace ProfiConfig.View
{
    public partial class StatusAndTps1View : UserControl, IStatusAndTps1View
    {
        public string StatusText { get { return _statusTextBox.Text; } }
        public string Tps1UartText { get { return _tps1UartTextBox.Text; } }

        private bool _statusRunAsync = false;
        private bool _tps1RunAsync = true; // avoid thread interlock when closing the serial port!

        public StatusAndTps1View()
        {
            InitializeComponent();
        }

        public void StatusTextBoxAppendLine(string s) => _statusTextBox.AppendLineThreadSafe(s, _statusRunAsync);
        public void StatusTextBoxAppend(string s) => _statusTextBox.AppendThreadSafe(s, _statusRunAsync);
        public void StatusTextBoxClear() => _statusTextBox.ClearThreadSafe(_statusRunAsync);

        public void Tps1UartTextBoxAppendLine(string s) => _tps1UartTextBox.AppendLineThreadSafe(s, _tps1RunAsync);
        public void Tps1UartTextBoxAppend(string s) => _tps1UartTextBox.AppendThreadSafe(s, _tps1RunAsync);
        public void Tps1UartTextBoxClear() => _tps1UartTextBox.ClearThreadSafe(_tps1RunAsync);

        private void label2_Click(object sender, EventArgs e)
        {

        }
    }
}
