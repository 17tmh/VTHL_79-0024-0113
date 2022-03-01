namespace ProfiConfig.Model
{
    public interface IProfinetDevice
    {
        string HardwareName { get; }
        string HardwareSapNumber { get; }
        ProfinetVendorIdDeviceId ProfinetDeviceId { get; }
        string ProfinetGsdmlFile { get; }
        ProfinetVendorIdDeviceId ProfinetVendorId { get; }
        string Tps1ToolkitVersion { get; }
    }
}