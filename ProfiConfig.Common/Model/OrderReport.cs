using ProfiConfig.Common.Json;
using ProfiConfig.Common.Model;
using System.Text.Json;

namespace ProfiConfig.Model
{
    public class OrderReport : IEquatable<OrderReport>
    {
        public DateTimeOffset TimestampCreated { get; }
        public DateTimeOffset TimestampLastModified { get; }
        public ManufacturerInfo Manufacturer { get; }
        public int OrderId { get; }
        public List<ModuleReport> Modules { get; }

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

        private static readonly JsonSerializerOptions _jsonOptions = new()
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

        public OrderReport Update(ModuleReport newModuleReport)
        {
            Modules.Add(newModuleReport);
            return new(TimestampCreated,
                       newModuleReport.TimestampInit,
                       Manufacturer,
                       OrderId,
                       Modules);
        }

        public string ToJson() => JsonSerializer.Serialize(this, typeof(OrderReport), _jsonOptions);
        public static OrderReport? FromJson(string json) => JsonSerializer.Deserialize<OrderReport>(json, _jsonOptions);

        public override string ToString() => ToJson();
        public override bool Equals(object? obj) => Equals(obj as OrderReport);
        public override int GetHashCode() => ToString().GetHashCode();
        public bool Equals(OrderReport? other) => other != null && ToString() == other.ToString();
    }
}
