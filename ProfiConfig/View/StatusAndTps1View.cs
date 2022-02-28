using ProfiConfig.Events;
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
    public partial class StatusAndTps1View : UserControl, IStatusAndTps1View
    {
        //public string StatusText { get { return _statusTextBox.Text; } }
        //public string Tps1UartText { get { return _tps1UartTextBox.Text; } }

        public StatusAndTps1View()
        {
            InitializeComponent();
            EventAggregator.Instance.Subscribe<NewStatusMessage>(OnNewStatus);
            EventAggregator.Instance.Subscribe<Tps1UartDataReceivedMessage>(OnTps1UartDataReceived);
        }

        private void OnTps1UartDataReceived(Tps1UartDataReceivedMessage message)
        {
            if (message.AddNewLine)
            {
                _tps1UartTextBox.AppendLineThreadSafe(message.Tps1UartDataAsString, true);
            }
            else
            {
                _tps1UartTextBox.AppendThreadSafe(message.Tps1UartDataAsString, true);
            }
        }

        private void OnNewStatus(NewStatusMessage message)
        {
            if(message.AddNewLine)
            {
                _statusTextBox.AppendLineThreadSafe(message.StatusText, true);
            }
            else
            {
                _statusTextBox.AppendThreadSafe(message.StatusText, true);
            }
        }

        //void StatusTextBoxAppendLine(string s) => _statusTextBox.AppendLineThreadSafe(s);
        //public void StatusTextBoxAppend(string s) => _statusTextBox.AppendThreadSafe(s);
        //public void StatusTextBoxClear() => _statusTextBox.ClearThreadSafe();

        //public void Tps1UartTextBoxAppendLine(string s) => _tps1UartTextBox.AppendLineThreadSafe(s);
        //public void Tps1UartTextBoxAppend(string s) => _tps1UartTextBox.AppendThreadSafe(s);
        //public void Tps1UartTextBoxClear() => _tps1UartTextBox.ClearThreadSafe();
    }
}
