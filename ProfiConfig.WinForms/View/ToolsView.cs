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

        //// TODO: Make sure that this function is also called when opening the port fails.
        //public void ResetSerialPortComboBoxText()
        //{
        //    _serialPortComboBox.Text = _serialPortComboBoxDefaultText;
        //}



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
                    case "ErrorDetected":
                        if (toolsViewModel.ErrorDetected)
                            lights1.SetCurrentColor(Lights.LightsColor.Red);
                        else
                            lights1.SetCurrentColor(Lights.LightsColor.Green);
                        break;
                    default:
                        Debug.Assert(false);
                        break;
                }
            };

            Init(toolsViewModel);
        }

        internal void Init(ToolsViewModel toolsViewModel)
        {
            _serialPortComboBox.SetEnablePropertyThreadSafe(toolsViewModel.CanOpenSerialPort, false);
            _closeClearButton.SetEnablePropertyThreadSafe(toolsViewModel.CanReset, false);
            _newModuleButton.SetEnablePropertyThreadSafe(toolsViewModel.CanNewModule, false);
            _infoButton.SetEnablePropertyThreadSafe(toolsViewModel.CanShowInfo, false);
            _saveLogsButton.SetEnablePropertyThreadSafe(toolsViewModel.CanSaveLogs, false);
        }
    }
}


