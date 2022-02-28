using ProfiConfig.Commands;
using ProfiConfig.Events;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ProfiConfig.View
{
    public partial class ToolsView : UserControl, IToolsView
    {
        public string SerialPortIdentifier { get { return _serialPortComboBox.Text; } }

        public event EventHandler SerialPortSelected;

        public ToolsView()
        {
            InitializeComponent();

            //_infoButton.Click += (_, _) => new InfoView().ShowDialog();
            _serialPortComboBox.DropDown += (_, _) => ShowComPortsInDropDown();
            _serialPortComboBox.SelectedValueChanged += (_, _) => SerialPortSelected?.Invoke(this, EventArgs.Empty);

            _test01Button.Click += (_, _) =>
            {
                EventAggregator.Instance.Publish(new NewStatusMessage("Hey1"));
            };

            _test02Button.Click += async (_, _) =>
            {
                await Task.Run(() => EventAggregator.Instance.Publish(new NewStatusMessage("Hey2")));
                
            };

            //_infoButton.Click += (_, _) => EventAggregator.Instance.Publish(new InfoViewRequestedMessage());

#if RELEASE
            _test01Button.Visible = false;
            _test02Button.Visible = false;
#endif
        }

        private void ShowComPortsInDropDown()
        {
            _serialPortComboBox.Items.Clear();
            _serialPortComboBox.Items.AddRange(SerialPort.GetPortNames());
        }

        public void ConfigShowInfoViewCommand(IToolsCommand _showInfoViewCommand)
        {
            _showInfoViewCommand.PropertyChanged += (_, _) => _infoButton.SetEnablePropertyThreadSafe(_showInfoViewCommand.IsEnabled, false);
            _infoButton.Click += (_, _) => _showInfoViewCommand.Execute();
        }

    }
}
