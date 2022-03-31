using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace ProfiConfig.Model
{
    public class OrderReport : IEquatable<OrderReport>
    {
        private static readonly JsonSerializerOptions _jsonOptions;

        public DateTimeOffset TimestampCreated { get; private set; }
        public DateTimeOffset TimestampLastModified { get; private set; }
        public ManufacturerInfo Manufacturer { get; private set; }
        public int OrderId { get; private set; }
        public List<ModuleReport> Modules { get; private set; }

        static OrderReport()
        {
            _jsonOptions = new JsonSerializerOptions();
            _jsonOptions.WriteIndented = true;
            _jsonOptions.Converters.Add(new MacAddress.MacAddressJsonConverter());
            _jsonOptions.Converters.Add(new SerialNumber.SerialNumberJsonConverter());
            _jsonOptions.Converters.Add(new ProfinetId.ProfinetVendorIdDeviceIdJsonConverter());
            _jsonOptions.Converters.Add(new ManufacturerInfo.ManufacturerInfoJsonConverter());
        }

        [JsonConstructor]
        public OrderReport(DateTimeOffset timestampCreated,
                           DateTimeOffset timestampLastModified,
                           ManufacturerInfo manufacturer,
                           int orderId,
                           List<ModuleReport> modules)
        {
            TimestampCreated = timestampCreated;
            TimestampLastModified = timestampLastModified;
            Manufacturer = manufacturer;
            OrderId = orderId;
            Modules = modules;
        }

        public OrderReport(DateTimeOffset timestampCreated,
                           DateTimeOffset timestampLastModified,
                           ManufacturerInfo manufacturer,
                           int orderId) : this(timestampCreated,
                                               timestampLastModified,
                                               manufacturer,
                                               orderId,
                                               new List<ModuleReport>()) { }

        public void UpdateTimestampLastModified(ModuleReport newModuleReport)
        {
            TimestampLastModified = newModuleReport.TimestampInit;
        }

        public void AddModuleReport(ModuleReport newModuleReport)
        {
            Modules.Add(newModuleReport);
            Debug.Assert(Manufacturer == newModuleReport.Manufacturer);
        }

        public string ToJson() => JsonSerializer.Serialize(this, typeof(OrderReport), _jsonOptions);
        public static OrderReport FromJson(string json) => JsonSerializer.Deserialize<OrderReport>(json, _jsonOptions);

        public override bool Equals(object obj) => Equals(obj as OrderReport);

        public bool Equals(OrderReport other)
        {
            if (other is null)
                return false;

            return this.ToString() == other.ToString();
        }

        public override string ToString() => ToJson();
        public override int GetHashCode() => ToString().GetHashCode();

    }
}
