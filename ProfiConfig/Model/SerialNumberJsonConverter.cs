using ProfiConfig.Common.Model;
using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace ProfiConfig.Model
{
    public class SerialNumberJsonConverter : JsonConverter<SerialNumber>
    {
        public override SerialNumber Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            if (SerialNumber.TryParse(reader.GetString(), out SerialNumber result))
            {
                return result;
            }
            throw new JsonException($"Invalid {typeToConvert.FullName}.");
        }

        public override void Write(Utf8JsonWriter writer, SerialNumber value, JsonSerializerOptions options)
        {
            writer.WriteStringValue(value.ToString());
        }
    }

}
