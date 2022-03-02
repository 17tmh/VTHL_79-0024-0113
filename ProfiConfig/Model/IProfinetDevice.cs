namespace ProfiConfig.Model
{
    public interface IProfinetDevice
    {
        string ConfigXmlFile { get; }
        string HardwareName { get; }
        string HardwareSapNumber { get; }
        ProfinetVendorIdDeviceId ProfinetDeviceId { get; }
        string ProfinetGsdmlFile { get; }
        ProfinetVendorIdDeviceId ProfinetVendorId { get; }
        string TargetImageFile { get; }
        string Tps1ToolkitVersion { get; }
        string Tps1UpdaterControlFile { get; }
        string UpdaterImageFile { get; }
    }
}