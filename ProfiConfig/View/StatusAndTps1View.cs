using ProfiConfig.Utils;
using System;
using System.Windows.Forms;

namespace ProfiConfig.View
{
    public partial class StatusAndTps1View : UserControl, IStatusAndTps1View
    {
        public string StatusText { get => _statusTextBox.Text; }
        public string Tps1UartText { get => _tps1UartTextBox.Text;}

        public StatusAndTps1View()
        {
            InitializeComponent();
        }

        public void StatusTextBoxAppendLine(string s) => _statusTextBox.AppendLineThreadSafe(s, false);
        public void StatusTextBoxAppend(string s) => _statusTextBox.AppendThreadSafe(s, false);
        public void StatusTextBoxClear() => _statusTextBox.ClearThreadSafe(false);

        public void Tps1UartTextBoxAppendLine(string s) => _tps1UartTextBox.AppendLineThreadSafe(s, false);
        public void Tps1UartTextBoxAppend(string s) => _tps1UartTextBox.AppendThreadSafe(s, false);
        public void Tps1UartTextBoxClear() => _tps1UartTextBox.ClearThreadSafe(false);
    }
}
