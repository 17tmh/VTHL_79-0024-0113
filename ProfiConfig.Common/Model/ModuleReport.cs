using System.Text.Json;
using ProfiConfig.Common.Model.Json;

namespace ProfiConfig.Common.Model
{
    public class ModuleReport : IEquatable<ModuleReport>
    {
        public string HardwareName { get; }

        public string HardwareVersion { get; }
        public string HardwareSapNumber { get; }
        public Manufacturer Manufacturer { get; }
        public string Tps1ToolkitVersion { get; }
        public DateTimeOffset TimestampInit { get; }
        public SerialNumber SerialNumber { get; }
        public MacAddress MacAddressEthernet { get; }
        public MacAddress MacAddressPort1 { get; }
        public MacAddress MacAddressPort2 { get; }


        public ModuleReport(string hardwareName,
                            string hardwareVersion,
                            string hardwareSapNumber,
                            Manufacturer manufacturer,
                            string tps1ToolkitVersion,
                            DateTimeOffset timestampInit,
                            SerialNumber serialNumber,
                            MacAddress macAddressEthernet,
                            MacAddress macAddressPort1,
                            MacAddress macAddressPort2)
        {
            HardwareName = hardwareName;
            HardwareVersion = hardwareVersion;
            HardwareSapNumber = hardwareSapNumber;
            Manufacturer = manufacturer;
            Tps1ToolkitVersion = tps1ToolkitVersion;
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
                    new ManufacturerJsonConverter()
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

