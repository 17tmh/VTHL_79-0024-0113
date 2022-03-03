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
        public ToolsView()
        {
            InitializeComponent();
            _serialPortComboBox.DropDown += (_, _) => ShowComPortsInDropDown();

#if RELEASE
            _test01Button.Visible = false;
            _test02Button.Visible = false;
#endif
            _test01Button.Click += (_, _) => EventAggregator.Instance.Publish(new StatusMessageEvent("Test01 publish sync"));
            _test02Button.Click += async (_, _) => await Task.Run(() => EventAggregator.Instance.Publish(new StatusMessageEvent("Test02 publish async")));
        }

        private void ShowComPortsInDropDown()
        {
            _serialPortComboBox.Items.Clear();
            _serialPortComboBox.Items.AddRange(SerialPort.GetPortNames());
        }

        public void WireCommandsWithView(Dictionary<Type, IToolsCommand> commands)
        {
            IToolsCommand c1 = commands[typeof(InfoCommand)];
            commands[typeof(InfoCommand)].PropertyChanged += (_, _) => _infoButton.SetEnablePropertyThreadSafe(c1.IsEnabled, false);
            _infoButton.Click += (_, _) => c1.Execute(null);

            IToolsCommand c2 = commands[typeof(OpenSerialPortCommand)];
            c2.PropertyChanged += (_, _) => _serialPortComboBox.SetEnablePropertyThreadSafe(c2.IsEnabled, false);
            _serialPortComboBox.SelectedValueChanged += (_, _) => c2.Execute(_serialPortComboBox.Text);

            IToolsCommand c3 = commands[typeof(CloseSerialPortCommand)];
            c3.PropertyChanged += (_, _) => _closeSerialButton.SetEnablePropertyThreadSafe(c3.IsEnabled, false);
            _closeSerialButton.Click += (_, _) => c3.Execute(null);

            IToolsCommand c4 = commands[typeof(EraseFlashCommand)];
            c4.PropertyChanged += (_, _) => _eraseFlashButton.SetEnablePropertyThreadSafe(c4.IsEnabled, false);
            _eraseFlashButton.Click += (_, _) => c4.Execute(null);

            IToolsCommand c5 = commands[typeof(FullInitCommand)];
            c5.PropertyChanged += (_, _) => _fullInitButton.SetEnablePropertyThreadSafe(c5.IsEnabled, false);
            _fullInitButton.Click += (_, _) => c5.Execute(null);

            IToolsCommand c6 = commands[typeof(ForceStartCommand)];
            c6.PropertyChanged += (_, _) => _forceStartButton.SetEnablePropertyThreadSafe(c6.IsEnabled, false);
            _forceStartButton.Click += (_, _) => c6.Execute(null);
        }
    }
}
