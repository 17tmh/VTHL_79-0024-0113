using System;
using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;
using ProfiConfig.Utils;

namespace ProfiConfig.Model
{
    public class ProfinetId
    {
        private static readonly Regex _regexPattern;
        private UInt16 _id;

        static ProfinetId()
        {
            _regexPattern = new Regex(@"^0x([0-9a-fA-F]{4})$");
        }

        public ProfinetId(UInt16 id)
        {
            _id = id;
        }

        public static bool TryParse(string input, out ProfinetId result)
        {
            Match match = _regexPattern.Match(input);
            if (match.Success && match.Value == input && match.Groups.Count == 2)
            {
                UInt16 id = UInt16.Parse(match.Groups[1].ToString(), NumberStyles.AllowHexSpecifier);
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
