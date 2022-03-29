using System;
using System.Text.Json;

namespace ProfiConfig.Model
{
    public class ModuleReport : IEquatable<ModuleReport>
    {
        private static readonly JsonSerializerOptions _jsonOptions;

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

        static ModuleReport()
        {
            _jsonOptions = new JsonSerializerOptions();
            _jsonOptions.WriteIndented = true;
            _jsonOptions.Converters.Add(new MacAddress.MacAddressJsonConverter());
            _jsonOptions.Converters.Add(new SerialNumber.SerialNumberJsonConverter());
            _jsonOptions.Converters.Add(new ProfinetId.ProfinetVendorIdDeviceIdJsonConverter());
            _jsonOptions.Converters.Add(new ManufacturerInfo.ManufacturerInfoJsonConverter());
        }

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

        public string ToJson()
        {
            return JsonSerializer.Serialize(this, typeof(ModuleReport), _jsonOptions);
        }

        public static ModuleReport FromJson(string json)
        {
            return JsonSerializer.Deserialize<ModuleReport>(json, _jsonOptions);
        }

        public override string ToString() => ToJson();
        public override bool Equals(object obj)
        {
            return Equals(obj as ModuleReport);
        }

        public bool Equals(ModuleReport other)
        {
            if (other is null)
                return false;

            return this.ToString() == other.ToString();
        }

        public override int GetHashCode() => ToString().GetHashCode();
    }
}

