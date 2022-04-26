using ProfiConfig.Common.Json;
using System.Text.Json;

namespace ProfiConfig.Common.Model
{
    public class ModuleReport : IEquatable<ModuleReport>
    {
        public string HardwareName { get; }
        public string HardwareSapNumber { get; }
        public ManufacturerInfo Manufacturer { get; }
        public int OrderId { get; }
        public string Tps1ToolkitVersion { get; }
        public ProfinetId ProfinetVendorId { get; }
        public ProfinetId ProfinetDeviceId { get; }
        public string ProfinetGsdmlFile { get; }
        public DateTimeOffset TimestampInit { get; }
        public SerialNumber SerialNumber { get; }
        public MacAddress MacAddressEthernet { get; }
        public MacAddress MacAddressPort1 { get; }
        public MacAddress MacAddressPort2 { get; }


        public ModuleReport(string hardwareName,
                            string hardwareSapNumber,
                            ManufacturerInfo manufacturer,
                            int orderId,
                            string tps1ToolkitVersion,
                            ProfinetId profinetVendorId,
                            ProfinetId profinetDeviceId,
                            string profinetGsdmlFile,
                            DateTimeOffset timestampInit,
                            SerialNumber serialNumber,
                            MacAddress macAddressEthernet,
                            MacAddress macAddressPort1,
                            MacAddress macAddressPort2)
        {
            HardwareName = hardwareName;
            HardwareSapNumber = hardwareSapNumber;
            Manufacturer = manufacturer;
            OrderId = orderId;
            Tps1ToolkitVersion = tps1ToolkitVersion;
            ProfinetVendorId = profinetVendorId;
            ProfinetDeviceId = profinetDeviceId;
            ProfinetGsdmlFile = profinetGsdmlFile;
            TimestampInit = timestampInit;
            SerialNumber = serialNumber;
            MacAddressEthernet = macAddressEthernet;
            MacAddressPort1 = macAddressPort1;
            MacAddressPort2 = macAddressPort2;
        }

        private static readonly JsonSerializerOptions JsonOptions = new()
        {
            WriteIndented = true,
            Converters =
                {
                    new MacAddressJsonConverter(),
                    new SerialNumberJsonConverter(),
                    new ProfinetIdJsonConverter(),
                    new ManufacturerInfoJsonConverter()
                }
        };

        public string ToJson() => JsonSerializer.Serialize(this, typeof(ModuleReport), JsonOptions);
        public static ModuleReport? FromJson(string json) => JsonSerializer.Deserialize<ModuleReport>(json, JsonOptions);

        public override string ToString() => ToJson();
        public override bool Equals(object? obj) => Equals(obj as ModuleReport);
        public bool Equals(ModuleReport? other) => other != null && ToString() == other.ToString();
        public override int GetHashCode() => ToString().GetHashCode();
    }
}

