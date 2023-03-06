namespace ProfiConfig.Common.Model
{
    public class ProfinetHardware
    {
        public string HardwareName { get; private set; }
        public string HardwareVersion { get; private set; }
        public string HardwareSapNumber { get; private set; }
        public string Tps1ToolkitVersion { get; private set; }
        public string ConfigXmlFile { get; private set; }
        public string Tps1UpdaterControlFile { get; private set; }
        public string UpdaterImageFile { get; private set; }
        public string TargetImageFile { get; private set; }

        public ProfinetHardware(string hardwareName,
                                string hardwareVersion,
                                string hardwareSapNumber,
                                string tps1ToolkitVersion,
                                string configXmlFil,
                                string tps1UpdaterControlFile,
                                string updaterImageFile,
                                string targetImageFile)
        {
            HardwareName = hardwareName;
            HardwareVersion = hardwareVersion;
            HardwareSapNumber = hardwareSapNumber;
            Tps1ToolkitVersion = tps1ToolkitVersion;
            ConfigXmlFile = configXmlFil;
            Tps1UpdaterControlFile = tps1UpdaterControlFile;
            UpdaterImageFile = updaterImageFile;
            TargetImageFile = targetImageFile;
        }

        public override string ToString() => $"Name={HardwareName}, Version={HardwareVersion}, SAP-Number={HardwareSapNumber}, Tps1ToolkitVersion={Tps1ToolkitVersion}";
    }
}
