using System;
using System.Text.Json;

namespace ProfiConfig.Model
{
    public class ModuleReport
    {
        private static readonly JsonSerializerOptions _jsonOptions;

        public string HardwareName { get; private set; }
        public string HardwareSapNumber { get; private set; }
        public ManufacturerInfo Manufacturer { get; private set; }
        public int OrderId { get; private set; }
        public string Tps1ToolkitVersion { get; private set; }
        public ProfinetVendorIdDeviceId ProfinetVendorId { get; private set; }
        public ProfinetVendorIdDeviceId ProfinetDeviceId { get; private set; }
        public string ProfinetGsdmlFile { get; private set; }
        public DateTimeOffset TimestampInit { get; private set; }
        public SerialNumber SerialNumber { get; private set; }
        public MacAddress MacAddressEthernet { get; private set; }
        public MacAddress MacAddressPort1 { get; private set; }
        public MacAddress MacAddressPort2 { get; private set; }

        static ModuleReport()
        {
            _jsonOptions = new JsonSerializerOptions();
            _jsonOptions.WriteIndented = true;
            _jsonOptions.Converters.Add(new MacAddress.MacAddressJsonConverter());
            _jsonOptions.Converters.Add(new SerialNumber.SerialNumberJsonConverter());
            _jsonOptions.Converters.Add(new ProfinetVendorIdDeviceId.ProfinetVendorIdDeviceIdJsonConverter());
            _jsonOptions.Converters.Add(new ManufacturerInfo.ManufacturerInfoJsonConverter());
        }

        public ModuleReport(string hardwareName,
                            string hardwareSapNumber,
                            ManufacturerInfo manufacturer,
                            int orderId,
                            string tps1ToolkitVersion,
                            ProfinetVendorIdDeviceId profinetVendorId,
                            ProfinetVendorIdDeviceId profinetDeviceId,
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
    }
}

