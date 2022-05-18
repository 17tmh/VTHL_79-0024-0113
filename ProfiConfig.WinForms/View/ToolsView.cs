using ProfiConfig.Common.Services;
using ProfiConfig.Common.TempCommand;
using ProfiConfig.Common.ViewModel;
using ProfiConfig.WinForms.View.Utils;
using System.Diagnostics;
using System.IO.Ports;

namespace ProfiConfig.WinForms.View
{
    public partial class ToolsView : UserControl
    {
        private readonly string _serialPortComboBoxDefaultText;
        public ToolsView()
        {
            InitializeComponent();
            _serialPortComboBoxDefaultText = _serialPortComboBox.Text;
            _serialPortComboBox.DropDown += (_, _) => FillWithAvailableSerialPorts();
        }

        private void FillWithAvailableSerialPorts()
        {
            _serialPortComboBox.Items.Clear();
            _serialPortComboBox.Items.AddRange(SerialPort.GetPortNames());
        }

        public void WireLights(CleanupService cleanupService)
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
            WireButtonToCommand(_closeClearButton, commands[typeof(ResetCommand)], null);
            WireButtonToCommand(_newModuleButton, commands[typeof(NewModuleCommand)], null);
            WireButtonToCommand(_saveLogsButton, commands[typeof(SaveLogsCommand)], null);
        }

        private static void WireComboBoxToCommand(ComboBox comboBox, IToolsCommand command)
        {
            command.PropertyChanged += (_, ea) =>
            {
                if (ea.PropertyName == "IsEnabled")
                {
                    comboBox.SetEnablePropertyThreadSafe(command.IsEnabled, false);
                }
            };

            comboBox.SelectedValueChanged += (_, _) => command.Execute(comboBox.SelectedItem);
        }

        private static void WireButtonToCommand(Button button, IToolsCommand command, object arg)
        {
            command.PropertyChanged += (_, ea) =>
            {
                if (ea.PropertyName == "IsEnabled")
                {
                    button.SetEnablePropertyThreadSafe(command.IsEnabled, false);
                }
            };

            button.Click += (_, _) => command.Execute(arg);
        }

        //private static void WireIsEnabledSymmetric(IToolsCommand master, Control slave)
        //{
        //    master.PropertyChanged += (_, ea) =>
        //    {
        //        if (ea.PropertyName == "IsEnabled")
        //        {
        //            slave.SetEnablePropertyThreadSafe(master.IsEnabled, false);
        //        }
        //    };
        //}

        // TODO: Make sure that this function is also called when opening the port fails.
        public void ResetSerialPortComboBoxText()
        {
            _serialPortComboBox.Text = _serialPortComboBoxDefaultText;
        }

        internal void Init(ToolsViewModel toolsViewModel)
        {
            _serialPortComboBox.SetEnablePropertyThreadSafe(toolsViewModel.CanOpenSerialPort, false);
            _closeClearButton.SetEnablePropertyThreadSafe(toolsViewModel.CanReset, false);
            _newModuleButton.SetEnablePropertyThreadSafe(toolsViewModel.CanNewModule, false);
            _infoButton.SetEnablePropertyThreadSafe(toolsViewModel.CanShowInfo, false);
            _saveLogsButton.SetEnablePropertyThreadSafe(toolsViewModel.CanSaveLogs, false);
        }

        internal void HookUp(ToolsViewModel toolsViewModel)
        {
            _serialPortComboBox.SelectedValueChanged += (_, _) => toolsViewModel.OpenSerialPort(_serialPortComboBox.SelectedItem);
            _closeClearButton.Click += (_, _) => toolsViewModel.Reset();
            _newModuleButton.Click += (_, _) => toolsViewModel.NewModule();
            _infoButton.Click += (_, _) => toolsViewModel.ShowInfo();
            _saveLogsButton.Click += (_, _) => toolsViewModel.SaveLogs();

            toolsViewModel.PropertyChanged += (_, ea) =>
            {
                switch (ea.PropertyName)
                {
                    case "CanOpenSerialPort":
                        _serialPortComboBox.SetEnablePropertyThreadSafe(toolsViewModel.CanOpenSerialPort, false);
                        break;
                    case "CanReset":
                        _closeClearButton.SetEnablePropertyThreadSafe(toolsViewModel.CanReset, false);
                        break;
                    case "CanNewModule":
                        _newModuleButton.SetEnablePropertyThreadSafe(toolsViewModel.CanNewModule, false);
                        break;
                    case "CanShowInfo":
                        _infoButton.SetEnablePropertyThreadSafe(toolsViewModel.CanShowInfo, false);
                        break;
                    case "CanSaveLogs":
                        _saveLogsButton.SetEnablePropertyThreadSafe(toolsViewModel.CanSaveLogs, false);
                        break;
                    default:
                        Debug.Assert(false);
                        break;
                }
            };

            Init(toolsViewModel);
        }
    }
}


