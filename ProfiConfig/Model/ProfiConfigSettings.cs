using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.Json.Serialization;
using System.Text.Json;

namespace ProfiConfig.Model
{
    public enum Manufacturer
    {
        Innotech,
        Rossmanith
    }

    public class ProfiConfigSettings
    {
        private static readonly JsonSerializerOptions _jsonOptions;

        public string PathToFsprogExe { get; private set; }
        public MacAddress MacAddressMin { get; private set; }
        public MacAddress MacAddressMax { get; private set; }
        public SerialNumber SerialNumberMin { get; private set; }
        public SerialNumber SerialNumberMax { get; private set; }
        public MacAddress NextFreeMacAddress { get; private set; }
        public SerialNumber NextFreeSerialNumber { get; private set; }
        public DateTimeOffset TimestampLastModified { get; private set; }

        static ProfiConfigSettings()
        {
            _jsonOptions = new JsonSerializerOptions();
            _jsonOptions.WriteIndented = true;
            _jsonOptions.Converters.Add(new MacAddress.MacAddressJsonConverter());
            _jsonOptions.Converters.Add(new SerialNumber.SerialNumberJsonConverter());
        }

        [JsonConstructor]
        public ProfiConfigSettings(string pathToFsprogExe,
                                   MacAddress macAddressMin,
                                   MacAddress macAddressMax,
                                   SerialNumber serialNumberMin,
                                   SerialNumber serialNumberMax,
                                   MacAddress nextFreeMacAddress,
                                   SerialNumber nextFreeSerialNumber,
                                   DateTimeOffset timestampLastModified)
        {
            PathToFsprogExe = pathToFsprogExe;
            MacAddressMin = macAddressMin;
            MacAddressMax = macAddressMax;
            SerialNumberMin = serialNumberMin;
            SerialNumberMax = serialNumberMax;
            NextFreeMacAddress = nextFreeMacAddress;
            NextFreeSerialNumber = nextFreeSerialNumber;
            TimestampLastModified = timestampLastModified;
        }

        public void Update(DateTimeOffset now)
        {
            NextFreeMacAddress = NextFreeMacAddress.GetIncremented(3);
            NextFreeSerialNumber = NextFreeSerialNumber.GetIncremented(1);
            TimestampLastModified = now;
        }

        public string ToJson()
        {
            return JsonSerializer.Serialize(this, typeof(ProfiConfigSettings), _jsonOptions);
        }

        public static ProfiConfigSettings FromJson(string json)
        {
            return JsonSerializer.Deserialize<ProfiConfigSettings>(json, _jsonOptions);
        }

    }
}
