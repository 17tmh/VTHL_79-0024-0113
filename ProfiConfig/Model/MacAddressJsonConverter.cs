using ProfiConfig.Common.Model;
using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace ProfiConfig.Model
{
    public class MacAddressJsonConverter : JsonConverter<MacAddress>
    {
        public override MacAddress Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            if (MacAddress.TryParse(reader.GetString(), out MacAddress result))
            {
                return result;
            }
            throw new JsonException($"Invalid {typeToConvert.FullName}.");
        }

        public override void Write(Utf8JsonWriter writer, MacAddress value, JsonSerializerOptions options)
        {
            writer.WriteStringValue(value.ToString());
        }
    }
}
