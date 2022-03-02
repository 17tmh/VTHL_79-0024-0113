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

            ConfigTestButtons();
        }

        private void ShowComPortsInDropDown()
        {
            _serialPortComboBox.Items.Clear();
            _serialPortComboBox.Items.AddRange(SerialPort.GetPortNames());
        }

        public void WireCommands(IToolsCommand[] commands)
        {
            WireInfoCommand(commands[0]);
            WireSelectSerialPortCommand(commands[1]);
            WireCloseSerialPortCommand(commands[2]);
            WireEraseFlashCommand(commands[3]);
            WireFullInitCommand(commands[4]);
            WireForceStartCommand(commands[5]);
        }

        private void WireInfoCommand(IToolsCommand command)
        {
            command.PropertyChanged += (_, _) => _infoButton.SetEnablePropertyThreadSafe(command.IsEnabled, false);
            _infoButton.Click += (_, _) => command.Execute(null);
        }

        private void WireSelectSerialPortCommand(IToolsCommand command)
        {
            command.PropertyChanged += (_, _) => _serialPortComboBox.SetEnablePropertyThreadSafe(command.IsEnabled, false);
            _serialPortComboBox.SelectedValueChanged += (_, _) => command.Execute(_serialPortComboBox.Text);
        }

        private void WireCloseSerialPortCommand(IToolsCommand command)
        {
            command.PropertyChanged += (_, _) => _closeSerialButton.SetEnablePropertyThreadSafe(command.IsEnabled, false);
            _closeSerialButton.Click += (_, _) => command.Execute(null);
        }

        private void WireEraseFlashCommand(IToolsCommand command)
        {
            command.PropertyChanged += (_, _) => _eraseFlashButton.SetEnablePropertyThreadSafe(command.IsEnabled, false);
            _eraseFlashButton.Click += (_, _) => command.Execute(null);
        }

        private void WireFullInitCommand(IToolsCommand command)
        {
            command.PropertyChanged += (_, _) => _fullInitButton.SetEnablePropertyThreadSafe(command.IsEnabled, false);
            _fullInitButton.Click += (_, _) => command.Execute(null);
        }

        private void WireForceStartCommand(IToolsCommand command)
        {
            command.PropertyChanged += (_, _) => _forceStartButton.SetEnablePropertyThreadSafe(command.IsEnabled, false);
            _forceStartButton.Click += (_, _) => command.Execute(null);
        }

        private void ConfigTestButtons()
        {
            _test01Button.Click += (_, _) => EventAggregator.Instance.Publish(new TestMessageEvent("Test01 publish sync"));
            _test02Button.Click += async (_, _) => await Task.Run(() => EventAggregator.Instance.Publish(new TestMessageEvent("Test02 publish async")));

#if RELEASE
            _test01Button.Visible = false;
            _test02Button.Visible = false;
#endif
        }
    }
}
