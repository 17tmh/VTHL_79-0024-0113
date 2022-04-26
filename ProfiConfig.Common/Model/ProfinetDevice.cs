namespace ProfiConfig.Common.Model
{
    public class ProfinetDevice
    {
        public string HardwareName { get; private set; }
        public string HardwareSapNumber { get; private set; }
        public string Tps1ToolkitVersion { get; private set; }
        public ProfinetId ProfinetVendorId { get; private set; }
        public ProfinetId ProfinetDeviceId { get; private set; }
        public string ProfinetGsdmlFile { get; private set; }
        public string ConfigXmlFile { get; private set; }
        public string Tps1UpdaterControlFile { get; private set; }
        public string UpdaterImageFile { get; private set; }
        public string TargetImageFile { get; private set; }

        public ProfinetDevice(string hardwareName,
                              string hardwareSapNumber,
                              string tps1ToolkitVersion,
                              ProfinetId profinetVendorId,
                              ProfinetId profinetDeviceId,
                              string profinetGsdmlFile,
                              string configXmlFil,
                              string tps1UpdaterControlFile,
                              string updaterImageFile,
                              string targetImageFile)
        {
            HardwareName = hardwareName;
            HardwareSapNumber = hardwareSapNumber;
            Tps1ToolkitVersion = tps1ToolkitVersion;
            ProfinetVendorId = profinetVendorId;
            ProfinetDeviceId = profinetDeviceId;
            ProfinetGsdmlFile = profinetGsdmlFile;
            ConfigXmlFile = configXmlFil;
            Tps1UpdaterControlFile = tps1UpdaterControlFile;
            UpdaterImageFile = updaterImageFile;
            TargetImageFile = targetImageFile;
        }

        public override string ToString() => $"Profinet VendorId={ProfinetVendorId} DeviceId={ProfinetDeviceId}";
    }
}
