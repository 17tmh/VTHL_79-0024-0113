namespace ProfiConfig.Common.ViewModel
{
    public class ToolsViewModel : ViewModelBase
    {
        private readonly ISerialConnection _serialConnection;

        public ToolsViewModel(ISerialConnection serialConnection)
        {
            _serialConnection = serialConnection;
        }

        public string[] AvailableSerialPorts { get => _serialConnection.AvailablePorts; }

        public bool CanOpenSerialPort { get; set; }
        public void OpenSerialPort()
        {

        }

        public bool CanReset { get; set; }
        public void Reset()
        {

        }

        public bool CanNewModule { get; set; }
        public void NewModule()
        {

        }

        public bool CanInfo { get; set; }
        public void Info()
        {

        }

        public bool CanSaveLogs { get; set; }
        public void SaveLogs()
        {

        }

    }
}
