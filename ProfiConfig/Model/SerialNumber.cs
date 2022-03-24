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
    public class SerialNumber: IEquatable<SerialNumber>, IComparable<SerialNumber>
    {
        private Int64 Serial { get; }

        public SerialNumber(Int64 serial)
        {
            Serial = serial;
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
            return new SerialNumber(Serial + increment);
        }

        public Int64 ToInt()
        {
            return Serial;
        }

        public override string ToString()
        {
            return Serial.ToString("D16");
        }

        public static Int64 NumberOfFreeSerialNumbers(SerialNumber min, SerialNumber max)
        {
            if(min.ToInt() > max.ToInt())
            {
                return 0;
            }
            return max.ToInt() - min.ToInt() + 1;
        }

        public override bool Equals(object obj)
        {
            return Equals(obj as SerialNumber);
        }

        public bool Equals(SerialNumber other)
        {
            if (other is null)
                return false;

            return this.Serial == other.Serial;
        }

        public override int GetHashCode()
        {
            return this.ToString().GetHashCode();
        }

        public int CompareTo(SerialNumber other)
        {
            if (other is null)
                return 1;

            return Serial.CompareTo(other.Serial);
        }

        public static bool operator ==(SerialNumber left, SerialNumber right) => left.Equals(right);
        public static bool operator !=(SerialNumber left, SerialNumber right) => !left.Equals(right);
        public static bool operator <(SerialNumber left, SerialNumber right) => left.CompareTo(right) < 0;
        public static bool operator >(SerialNumber left, SerialNumber right) => left.CompareTo(right) > 0;
        public static bool operator <=(SerialNumber left, SerialNumber right) => left.CompareTo(right) <= 0;
        public static bool operator >=(SerialNumber left, SerialNumber right) => left.CompareTo(right) >= 0;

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
