using ProfiConfig.Commands;
using ProfiConfig.Utils;
using System;
using System.Collections.Generic;
using System.IO.Ports;
using System.Threading.Tasks;
using System.Windows.Forms;
using ProfiConfig.StateMachine;

#if DEBUG
using ProfiConfig.Events;
#endif

namespace ProfiConfig.View
{
    public partial class ToolsView : UserControl, IToolsView
    {
        public ToolsView()
        {
            InitializeComponent();
            InitTestButtons();
            _serialPortComboBox.DropDown += (_, _) => FillWithAvailableSerialPorts();
        }

        private void InitTestButtons()
        {
#if RELEASE
            _test01Button.Visible = false;
            _test02Button.Visible = false;
#endif
#if DEBUG
            _test01Button.Click += (_, _) => EventAggregator.Instance.Publish(new LogInfoEvent("Test01 publish sync"));
            _test02Button.Click += async (_, _) => await Task.Run(() => EventAggregator.Instance.Publish(new LogInfoEvent("Test02 publish async")));
#endif
        }

        private void FillWithAvailableSerialPorts()
        {
            _serialPortComboBox.Items.Clear();
            _serialPortComboBox.Items.AddRange(SerialPort.GetPortNames());
        }

        public void WireControlsWithCommands(Dictionary<Type, IToolsCommand> commands)
        {
            WireComboBoxToCommand(_serialPortComboBox, commands[typeof(OpenSerialPortCommand)]);
            WireButtonToCommand(_infoButton, commands[typeof(ShowInfoCommand)], null);
            WireButtonToCommand(_closeSerialButton, commands[typeof(CloseSerialPortCommand)], null);
            WireButtonToCommand(_forceStartButton, commands[typeof(ForceStartCommand)], null);
            WireButtonToCommand(_eraseFlashButton, commands[typeof(SelectModeCommand)], ConfigStateMachineMode.EraseFlash);
            WireButtonToCommand(_fullInitButton, commands[typeof(SelectModeCommand)], ConfigStateMachineMode.FullInit);
        }

        private void WireComboBoxToCommand(ComboBox comboBox, IToolsCommand command)
        {
            WireIsEnabledSymmetric(command, comboBox);
            comboBox.SelectedValueChanged += (_, _) => command.Execute(comboBox.SelectedItem);
        }

        private void WireButtonToCommand(Button button, IToolsCommand command, object arg)
        {
            WireIsEnabledSymmetric(command, button);
            button.Click += (_, _) => command.Execute(arg);
        }

        private void WireIsEnabledSymmetric(IToolsCommand master, Control slave)
        {
            master.PropertyChanged += (_, ea) =>
            {
                if (ea.PropertyName == "IsEnabled")
                {
                    slave.SetEnablePropertyThreadSafe(master.IsEnabled, false);
                }
            };
        }
    }
}
