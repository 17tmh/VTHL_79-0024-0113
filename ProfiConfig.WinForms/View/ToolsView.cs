using System.Diagnostics;
using ProfiConfig.Common.ViewModel;
using ProfiConfig.WinForms.UiUtils;

namespace ProfiConfig.WinForms.View
{
    public partial class ToolsView : UserControl
    {
        private readonly string _serialPortComboBoxDefaultText;

        public ToolsView()
        {
            InitializeComponent();
            _serialPortComboBoxDefaultText = _serialPortComboBox.Text;
        }

        internal void HookUp(ToolsViewModel toolsViewModel)
        {
            _serialPortComboBox.SetEnablePropertyThreadSafe(toolsViewModel.CanOpenSerialPort, false);
            _closeClearButton.SetEnablePropertyThreadSafe(toolsViewModel.CanReset, false);
            _newModuleButton.SetEnablePropertyThreadSafe(toolsViewModel.CanNewModule, false);
            _infoButton.SetEnablePropertyThreadSafe(toolsViewModel.CanShowInfo, false);
            _saveLogsButton.SetEnablePropertyThreadSafe(toolsViewModel.CanSaveLogs, false);

            toolsViewModel.ResetSerialPortDropDown += (_, _) => _serialPortComboBox.Text = _serialPortComboBoxDefaultText;

            _serialPortComboBox.DropDown += (_, _) =>
            {
                _serialPortComboBox.DataSource = toolsViewModel.AvailablePorts;
                _serialPortComboBox.Text = _serialPortComboBoxDefaultText;
            };

            _serialPortComboBox.DropDownClosed += (_, _) =>
            {
                if (_serialPortComboBox.SelectedItem != null)
                    toolsViewModel.OpenSerialPortAsync(_serialPortComboBox.SelectedItem);
            };

            _closeClearButton.Click += (_, _) => toolsViewModel.Reset(null);
            _newModuleButton.Click += (_, _) => toolsViewModel.NewModule(null);
            _infoButton.Click += (_, _) => toolsViewModel.ShowInfo(null);
            _saveLogsButton.Click += (_, _) => toolsViewModel.SaveLogs(null);

            toolsViewModel.PropertyChanged += (_, ea) =>
            {
                switch (ea.PropertyName)
                {
                    case nameof(toolsViewModel.CanOpenSerialPort):
                        _serialPortComboBox.SetEnablePropertyThreadSafe(toolsViewModel.CanOpenSerialPort, false);
                        break;
                    case nameof(toolsViewModel.CanReset):
                        _closeClearButton.SetEnablePropertyThreadSafe(toolsViewModel.CanReset, false);
                        break;
                    case nameof(toolsViewModel.CanNewModule):
                        _newModuleButton.SetEnablePropertyThreadSafe(toolsViewModel.CanNewModule, false);
                        break;
                    case nameof(toolsViewModel.CanShowInfo):
                        _infoButton.SetEnablePropertyThreadSafe(toolsViewModel.CanShowInfo, false);
                        break;
                    case nameof(toolsViewModel.CanSaveLogs):
                        _saveLogsButton.SetEnablePropertyThreadSafe(toolsViewModel.CanSaveLogs, false);
                        break;
                    case nameof(toolsViewModel.ErrorDetected):
                        if (toolsViewModel.ErrorDetected)
                        {
                            lights1.SetCurrentColor(Lights.LightsColor.Red);
                        }
                        else
                        {
                            lights1.SetCurrentColor(Lights.LightsColor.Green);
                        }
                        break;
                    default:
                        Debug.Assert(false);
                        break;
                }
            };
        }
    }
}


