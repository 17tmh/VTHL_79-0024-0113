using ProfiConfig.Commands;
using ProfiConfig.Services;
using ProfiConfig.Utils;
using System;
using System.Collections.Generic;
using System.IO.Ports;
using System.Windows.Forms;

namespace ProfiConfig.View
{
    public partial class ToolsView : UserControl, IToolsView
    {
        public ToolsView()
        {
            InitializeComponent();
            _serialPortComboBox.DropDown += (_, _) => FillWithAvailableSerialPorts();
        }

        private void FillWithAvailableSerialPorts()
        {
            _serialPortComboBox.Items.Clear();
            _serialPortComboBox.Items.AddRange(SerialPort.GetPortNames());
        }

        public void WireLights(ICleanupService cleanupService)
        {
            cleanupService.ErrorStateChanged += (_, _) =>
            {
                if (cleanupService.ErrorDetected)
                {
                    lights1.SetCurrentColor(Lights.LightsColor.Red);
                }
                else
                {
                    lights1.SetCurrentColor(Lights.LightsColor.Green);
                }
            };
        }

        public void WireControlsWithCommands(Dictionary<Type, IToolsCommand> commands)
        {
            WireComboBoxToCommand(_serialPortComboBox, commands[typeof(OpenSerialPortCommand)]);
            WireButtonToCommand(_infoButton, commands[typeof(ShowInfoCommand)], null);
            WireButtonToCommand(_closeClearButton, commands[typeof(CloseCancelClearCommand)], null);
            WireButtonToCommand(_newModuleButton, commands[typeof(NewModuleCommand)], null);
            WireButtonToCommand(_saveLogsButton, commands[typeof(SaveLogsCommand)], null);
        }

        private void WireComboBoxToCommand(ComboBox comboBox, IToolsCommand command)
        {
            WireIsEnabledSymmetric(command, comboBox);
            comboBox.SelectedValueChanged += (_, _) => command.ExecuteAsync(comboBox.SelectedItem);
        }

        private void WireButtonToCommand(Button button, IToolsCommand command, object arg)
        {
            WireIsEnabledSymmetric(command, button);
            button.Click += (_, _) => command.ExecuteAsync(arg);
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
