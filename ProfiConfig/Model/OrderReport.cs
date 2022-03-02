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
    public class OrderReport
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

        public void AddReport(ModuleReport newReport)
        {
            TimestampLastModified = newReport.TimestampInit;
            Modules.Add(newReport);
            Debug.Assert(Manufacturer == newReport.Manufacturer);
        }

        public string ToJson()
        {
            return JsonSerializer.Serialize(this, typeof(OrderReport), _jsonOptions);
        }

        public static OrderReport FromJson(string json)
        {
            return JsonSerializer.Deserialize<OrderReport>(json, _jsonOptions);
        }
    }
}
