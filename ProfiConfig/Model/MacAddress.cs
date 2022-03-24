using ProfiConfig.Utils;
using System;
using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;


namespace ProfiConfig.Model
{
    public class MacAddress : IEquatable<MacAddress>, IComparable<MacAddress>
    {
        public static readonly MacAddress Min = new MacAddress(0x00, 0x00, 0x00, 0x00, 0x00, 0x00);
        public static readonly MacAddress Max = new MacAddress(0xFF, 0xFF, 0xFF, 0xFF, 0xFF, 0xFF);

        public const char Seperator = ':';
        public const int NumberOfBytes = 6;

        // Source:  https://regexlib.com/REDetails.aspx?regexp_id=154
        public static readonly string RegEx = @"^([0-9a-fA-F][0-9a-fA-F]" + Seperator + @"){5}([0-9a-fA-F][0-9a-fA-F])$";
        
        private Int64 AsInt { get; }
        
        public MacAddress(Int64 addressAsInt)
        {
            if (addressAsInt > Max.AsInt)
                throw new ArgumentOutOfRangeException("No valid MAC address.");

            AsInt = addressAsInt;
        }

        public MacAddress(byte byte1, byte byte2, byte byte3, byte byte4, byte byte5, byte byte6)
        {
            AsInt = (((Int64)byte1) << (5 * 8)) +
                    (((Int64)byte2) << (4 * 8)) +
                    (((Int64)byte3) << (3 * 8)) +
                    (((Int64)byte4) << (2 * 8)) +
                    (((Int64)byte5) << (1 * 8)) +
                    (((Int64)byte6) << (0 * 8));
        }

        public MacAddress(byte[] bytes) :
            this(bytes[0], bytes[1], bytes[2], bytes[3], bytes[4], bytes[5])
        {
            if (bytes.Length != NumberOfBytes)
                throw new ArgumentException("Argument bytes must have length six.");
        }

        private byte[] ToByteArray()
        {
            return new byte[6]
                {
                    (byte)((AsInt & 0xFF0000000000) >> (5 * 8)),
                    (byte)((AsInt & 0x00FF00000000) >> (4 * 8)),
                    (byte)((AsInt & 0x0000FF000000) >> (3 * 8)),
                    (byte)((AsInt & 0x000000FF0000) >> (2 * 8)),
                    (byte)((AsInt & 0x00000000FF00) >> (1 * 8)),
                    (byte)((AsInt & 0x0000000000FF) >> (0 * 8))
                };
        }

        public static bool TryParse(string input, out MacAddress result)
        {
            if (Regex.IsMatch(input, RegEx))
            {
                byte[] bytes = new byte[NumberOfBytes];
                for (int i = 0; i < NumberOfBytes; i++)
                {
                    bytes[i] = byte.Parse(input.Substring(i * 3, 2), NumberStyles.AllowHexSpecifier);
                }
                result = new MacAddress(bytes);
                return true;
            }

            result = null;
            return false;
        }

        public MacAddress GetIncremented(int increment)
        {
            MacAddress incremented = new MacAddress(AsInt + increment);
            if (incremented.AsInt > Max.AsInt)
                throw new ArgumentException($"Incremented MacAddress would be greater than MacAddress.Max.");

            return incremented;            
        }

        public override string ToString()
        {
            byte[] array = this.ToByteArray();
            return $"{array[0].ToHex()}{Seperator}" +
                   $"{array[1].ToHex()}{Seperator}" +
                   $"{array[2].ToHex()}{Seperator}" +
                   $"{array[3].ToHex()}{Seperator}" +
                   $"{array[4].ToHex()}{Seperator}" +
                   $"{array[5].ToHex()}";
        }

        public string ToStringNoSeperator()
        {
            byte[] array = this.ToByteArray();
            return $"{array[0].ToHex()}" +
                   $"{array[1].ToHex()}" +
                   $"{array[2].ToHex()}" +
                   $"{array[3].ToHex()}" +
                   $"{array[4].ToHex()}" +
                   $"{array[5].ToHex()}";
        }

        public static Int64 NumberOfFreeMacAddresses(MacAddress min, MacAddress max)
        {
            if(min > max)
                return 0;

            return max.AsInt - min.AsInt + 1;
        }

        public override bool Equals(object obj)
        {
            return Equals(obj as MacAddress);
        }

        public bool Equals(MacAddress other)
        {
            if (other is null)
                return false;

            return this.AsInt == other.AsInt;
        }

        public override int GetHashCode()
        {
            return this.ToString().GetHashCode();
        }

        public int CompareTo(MacAddress other)
        {
            if (other is null)
                return 1;

            return AsInt.CompareTo(other.AsInt);
        }

        public static bool operator ==(MacAddress left, MacAddress right) => left.Equals(right);
        public static bool operator !=(MacAddress left, MacAddress right) => !left.Equals(right);
        public static bool operator <(MacAddress left, MacAddress right) => left.CompareTo(right) < 0;
        public static bool operator >(MacAddress left, MacAddress right) => left.CompareTo(right) > 0;
        public static bool operator <=(MacAddress left, MacAddress right) => left.CompareTo(right) <= 0;
        public static bool operator >=(MacAddress left, MacAddress right) => left.CompareTo(right) >= 0;

        public class MacAddressJsonConverter : JsonConverter<MacAddress>
        {
            public override MacAddress Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
            {
                if(MacAddress.TryParse(reader.GetString(), out MacAddress result))
                {
                    return result;
                }
                throw new JsonException("Invalid MacAddress");
            }

            public override void Write(Utf8JsonWriter writer, MacAddress value, JsonSerializerOptions options)
            {
                writer.WriteStringValue(value.ToString());
            }
        }

    }
}
