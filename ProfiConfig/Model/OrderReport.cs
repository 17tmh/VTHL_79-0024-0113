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
        public string ManufacturerId { get; private set; }
        public int OrderId { get; private set; }
        public List<ModuleReport> Modules { get; private set; }

        static OrderReport()
        {
            _jsonOptions = new JsonSerializerOptions();
            _jsonOptions.WriteIndented = true;
        }
          

        [JsonConstructor]
        public OrderReport(DateTimeOffset timestampCreated, DateTimeOffset timestampLastModified, string manufacturerId, int orderId, List<ModuleReport> modules)
        {
            TimestampCreated = timestampCreated;
            TimestampLastModified = timestampLastModified;
            ManufacturerId = manufacturerId;
            OrderId = orderId;
            Modules = modules;
        }

        public void AddReport(ModuleReport newReport)
        {
            TimestampLastModified = newReport.TimestampInit;
            Modules.Add(newReport);
            Debug.Assert(ManufacturerId == newReport.ManufacturerId);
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
