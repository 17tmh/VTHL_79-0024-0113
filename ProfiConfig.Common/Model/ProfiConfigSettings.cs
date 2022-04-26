using ProfiConfig.Common.Json;
using System.Text.Json;

namespace ProfiConfig.Common.Model
{
    public class ProfiConfigSettings : IEquatable<ProfiConfigSettings>
    {
        public DateTimeOffset TimestampCreated { get; }
        public DateTimeOffset TimestampLastModified { get; }
        public ManufacturerInfo Manufacturer { get; }
        public MacAddress MacAddressMin { get; }
        public MacAddress MacAddressMax { get; }
        public SerialNumber SerialNumberMin { get; }
        public SerialNumber SerialNumberMax { get; }
        public MacAddress NextFreeMacAddress { get; }
        public SerialNumber NextFreeSerialNumber { get; }
        public string FsprogExePath { get; }

        public ProfiConfigSettings(DateTimeOffset timestampCreated,
                                   DateTimeOffset timestampLastModified,
                                   ManufacturerInfo manufacturer,
                                   MacAddress macAddressMin,
                                   MacAddress macAddressMax,
                                   SerialNumber serialNumberMin,
                                   SerialNumber serialNumberMax,
                                   MacAddress nextFreeMacAddress,
                                   SerialNumber nextFreeSerialNumber,
                                   string fsprogExePath)
        {
            TimestampCreated = timestampCreated;
            TimestampLastModified = timestampLastModified;
            Manufacturer = manufacturer;
            MacAddressMin = macAddressMin;
            MacAddressMax = macAddressMax;
            SerialNumberMin = serialNumberMin;
            SerialNumberMax = serialNumberMax;
            NextFreeMacAddress = nextFreeMacAddress;
            NextFreeSerialNumber = nextFreeSerialNumber;
            FsprogExePath = fsprogExePath;
        }

        private static readonly JsonSerializerOptions JsonOptions = new()
        {
            WriteIndented = true,
            Converters =
                {
                    new MacAddressJsonConverter(),
                    new SerialNumberJsonConverter(),
                    new ManufacturerInfoJsonConverter()
                }
        };

        public static ProfiConfigSettings? FromJson(string json) => JsonSerializer.Deserialize<ProfiConfigSettings>(json, JsonOptions);
        public string ToJson() => JsonSerializer.Serialize(this, typeof(ProfiConfigSettings), JsonOptions);

        public Int64 GetMacLeft() => MacAddress.NumberOfFreeMacAddresses(NextFreeMacAddress, MacAddressMax);
        public Int64 GetSerialLeft() => SerialNumber.NumberOfFreeSerialNumbers(NextFreeSerialNumber, SerialNumberMax);
        public bool HasCorrectMacLeftSerialLeftRatio() => GetMacLeft() == 3 * GetSerialLeft();

        public override string ToString() => ToJson();
        public override bool Equals(object? obj) => Equals(obj as ProfiConfigSettings);
        public bool Equals(ProfiConfigSettings? other) => other != null && this.ToString() == other.ToString();
        public override int GetHashCode() => ToString().GetHashCode();
    }
}
