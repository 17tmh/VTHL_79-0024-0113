using ProfiConfig.Common.Model;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace ProfiConfig.Common.Json
{
    public class ManufacturerInfoJsonConverter : JsonConverter<ManufacturerInfo>
    {
        public override ManufacturerInfo Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            if (ManufacturerInfo.TryParse(reader.GetString(), out ManufacturerInfo? result))
            {
                return result;
            }
            throw new JsonException($"Invalid {typeToConvert.FullName}.");
        }

        public override void Write(Utf8JsonWriter writer, ManufacturerInfo value, JsonSerializerOptions options)
        {
            writer.WriteStringValue(value.ToString());
        }
    }
}
