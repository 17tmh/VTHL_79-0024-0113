using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;

namespace ProfiConfig.Model
{
    public class SerialNumber
    {
        Int64 _serial;

        public SerialNumber(Int64 serial)
        {
            _serial = serial;
        }

        public static bool TryParse(string s, out SerialNumber result)
        {
            if(Regex.IsMatch(s, @"^[0-9]{16}$"))
            {
                // Source: https://www.geeksforgeeks.org/remove-leading-zeros-from-a-number-given-as-a-string/
                s = Regex.Replace(s, "^0*(?!$)", string.Empty);
                result = new SerialNumber(Int64.Parse(s));
                return true;
            }

            result = null;
            return false;
        }

        public SerialNumber GetIncremented(int increment)
        {
            return new SerialNumber(_serial + increment);
        }

        public Int64 ToNumber()
        {
            return _serial;
        }

        public override string ToString()
        {
            return _serial.ToString("D16");
        }

        public static Int64 NumberOfFreeSerialNumbers(SerialNumber min, SerialNumber max)
        {
            if(min.ToNumber() > max.ToNumber())
            {
                throw new ArgumentException("min must not be greater than max");
            }

            return max.ToNumber() - min.ToNumber() + 1;
        }

        public class SerialNumberJsonConverter : JsonConverter<SerialNumber>
        {
            public override SerialNumber Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
            {
                if (SerialNumber.TryParse(reader.GetString(), out SerialNumber result))
                {
                    return result;
                }
                throw new JsonException("Invalid SerialNumber");
            }

            public override void Write(Utf8JsonWriter writer, SerialNumber value, JsonSerializerOptions options)
            {
                writer.WriteStringValue(value.ToString());
            }
        }

    }
}
