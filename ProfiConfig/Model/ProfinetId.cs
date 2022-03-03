using ProfiConfig.Utils;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace ProfiConfig.Model
{
    public class ProfinetId
    {
        UInt16 _id;

        public ProfinetId(ushort id)
        {
            _id = id;
        }

        public static bool TryParse(string input, out ProfinetId result)
        {
            if (Regex.IsMatch(input, @"^0x[0-9a-fA-F]{4}$"))
            {
                UInt16 id = UInt16.Parse(input.Substring(2, 4), NumberStyles.AllowHexSpecifier);
                result = new ProfinetId(id);
                return true;
            }

            result = null;
            return false;

        }

        public override string ToString()
        {
            return $"0x{_id.ToFourDigitHex()}";
        }

        public UInt16 ToNumber()
        {
            return _id;
        }

        public class ProfinetVendorIdDeviceIdJsonConverter : JsonConverter<ProfinetId>
        {
            public override ProfinetId Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
            {
                if (ProfinetId.TryParse(reader.GetString(), out ProfinetId result))
                {
                    return result;
                }
                throw new JsonException("Invalid ProfinetVendorIdDeviceId");
            }

            public override void Write(Utf8JsonWriter writer, ProfinetId value, JsonSerializerOptions options)
            {
                writer.WriteStringValue(value.ToString());
            }
        }


    }
}
