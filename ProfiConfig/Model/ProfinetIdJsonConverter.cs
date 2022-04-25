using ProfiConfig.Common.Model;
using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace ProfiConfig.Model
{
    public class ProfinetIdJsonConverter : JsonConverter<ProfinetId>
    {
        public override ProfinetId Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            if (ProfinetId.TryParse(reader.GetString(), out ProfinetId result))
            {
                return result;
            }
            throw new JsonException($"Invalid {typeToConvert.FullName}.");
        }

        public override void Write(Utf8JsonWriter writer, ProfinetId value, JsonSerializerOptions options)
        {
            writer.WriteStringValue(value.ToString());
        }
    }
}
