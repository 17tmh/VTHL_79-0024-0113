using ProfiConfig.Common.Model;
using ProfiConfig.Provider;
using System;
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace ProfiConfig.Model
{
    public class ProfiConfigSettings : IEquatable<ProfiConfigSettings>
    {
        public static ProfiConfigSettings CurrentSettings { get; private set; }

        private static readonly JsonSerializerOptions _jsonOptions;

        public DateTimeOffset TimestampCreated { get; private set; }
        public DateTimeOffset TimestampLastModified { get; private set; }
        public ManufacturerInfo Manufacturer { get; private set; }
        public MacAddress MacAddressMin { get; private set; }
        public MacAddress MacAddressMax { get; private set; }
        public SerialNumber SerialNumberMin { get; private set; }
        public SerialNumber SerialNumberMax { get; private set; }
        public MacAddress NextFreeMacAddress { get; private set; }
        public SerialNumber NextFreeSerialNumber { get; private set; }
        public string FsprogExePath { get; private set; }

        [JsonIgnore]
        public Int64 MacLeft { get { return MacAddress.NumberOfFreeMacAddresses(NextFreeMacAddress, MacAddressMax); } }
        [JsonIgnore]
        public Int64 SerialLeft { get { return SerialNumber.NumberOfFreeSerialNumbers(NextFreeSerialNumber, SerialNumberMax); } }
        [JsonIgnore]
        public bool HasCorrectMacLeftSerialLeftRatio { get { return 3 * SerialLeft == MacLeft; } }

        static ProfiConfigSettings()
        {
            _jsonOptions = new JsonSerializerOptions
            {
                WriteIndented = true,
                Converters =
                {
                    new MacAddressJsonConverter(),
                    new SerialNumberJsonConverter(),
                    new ManufacturerInfoJsonConverter()
                }
            };
        }

        [JsonConstructor]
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

        public void Update(DateTimeOffset timestamp)
        {
            NextFreeMacAddress = NextFreeMacAddress.GetIncremented(3);
            NextFreeSerialNumber = NextFreeSerialNumber.GetIncremented(1);
            TimestampLastModified = timestamp;
        }

        public string ToJson() => JsonSerializer.Serialize(this, typeof(ProfiConfigSettings), _jsonOptions);
        public static ProfiConfigSettings FromJson(string json) => JsonSerializer.Deserialize<ProfiConfigSettings>(json, _jsonOptions);

        public static void LoadCurrentSettings(string filePath)
        {
            try
            {
                CurrentSettings = ProfiConfigSettings.FromJson(File.ReadAllText(filePath));
            }
            catch (FileNotFoundException)
            {
                throw new FileNotFoundException($"File not found:\r\n\r\n" +
                                                $"{filePath}\r\n\r\n" +
                                                $"Please check your setup!");
            }
            catch (JsonException)
            {
                throw new JsonException($"Invalid JSON in file:\r\n" +
                                        $"{filePath}\r\n" +
                                        $"Please check your setup!");
            }
        }

        public static void WriteCurrentSettings(string filePath)
        {
            File.WriteAllText(filePath, CurrentSettings.ToJson());
        }

        public void ValidateFsprogExePath()
        {
            if (!File.Exists(FsprogExePath))
                throw new FileNotFoundException($"File not found:\r\n\r\n" +
                                                $"{FsprogExePath}\r\n\r\n" +
                                                $"Please check your setup!");
        }

        public void ValidateManufacturer()
        {
            if (ManufacturerInfoProvider.IsValidManufacturer(Manufacturer) == false)
            {
                throw new InvalidStateException($"Invalid manufacturer found!\r\n\r\n" +
                                                $"Please contact VTHL.");
            }
        }

        public void ValidateMacSerialRatio()
        {
            if (!HasCorrectMacLeftSerialLeftRatio)
            {
                throw new InvalidStateException($"Number of free MacAddresses and number of free SerialNumbers do not match!\r\n\r\n" +
                                                $"Please contact VTHL.");
            }
        }

        public override string ToString() => ToJson();
        public override bool Equals(object obj) => Equals(obj as ProfiConfigSettings);

        public bool Equals(ProfiConfigSettings other)
        {
            if (other is null)
                return false;

            return this.ToString() == other.ToString();
        }

        public override int GetHashCode() => ToString().GetHashCode();
    }
}
