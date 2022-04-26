using ProfiConfig.Common.Model;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace ProfiConfig.Common.Json
{
    public class ManufacturerInfoJsonConverter : JsonConverter<Manufacturer>
    {
        public override Manufacturer Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            if (Manufacturer.TryParse(reader.GetString(), out Manufacturer? result))
            {
                return result;
            }
            throw new JsonException($"Invalid {typeToConvert.FullName}.");
        }

        public override void Write(Utf8JsonWriter writer, Manufacturer value, JsonSerializerOptions options)
        {
            writer.WriteStringValue(value.ToString());
        }
    }
}
