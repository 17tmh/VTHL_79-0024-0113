using ProfiConfig.Utils;
using System;
using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;


namespace ProfiConfig.Model
{
    public class MacAddress : IComparable
    {
        public const char Seperator = ':';
        public const int NumberOfBytes = 6;
        public static readonly MacAddress Min = new MacAddress(0x00, 0x00, 0x00, 0x00, 0x00, 0x00);
        public static readonly MacAddress Max = new MacAddress(0xFF, 0xFF, 0xFF, 0xFF, 0xFF, 0xFF);
        // Source:  https://regexlib.com/REDetails.aspx?regexp_id=154
        public const string RegExExpression = @"^([0-9a-fA-F][0-9a-fA-F]:){5}([0-9a-fA-F][0-9a-fA-F])$";
        
        private Int64 _asInt;

        public MacAddress(byte byte1, byte byte2, byte byte3, byte byte4, byte byte5, byte byte6)
        {
            _asInt = (((Int64)byte1) << (5 * 8)) +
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
            {
                throw new ArgumentException("Argument bytes must have length six.");
            }
        }

        private byte[] ToByteArray()
        {
            return new byte[6]
                {
                    (byte)((_asInt & 0xFF0000000000) >> (5 * 8)),
                    (byte)((_asInt & 0x00FF00000000) >> (4 * 8)),
                    (byte)((_asInt & 0x0000FF000000) >> (3 * 8)),
                    (byte)((_asInt & 0x000000FF0000) >> (2 * 8)),
                    (byte)((_asInt & 0x00000000FF00) >> (1 * 8)),
                    (byte)((_asInt & 0x0000000000FF) >> (0 * 8))
                };
        }

        public static bool TryParse(string input, out MacAddress result)
        {
            if (Regex.IsMatch(input, RegExExpression))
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
            MacAddress incremented = new MacAddress(0, 0, 0, 0, 0, 0);
            incremented._asInt = this._asInt + increment;
            if (incremented.IsGreaterThan(Max) == false)
            {
                return incremented;
            }
            throw new ArgumentException($"Incremented MacAddress would be greater than MacAddress.Max.");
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
            if(min.IsGreaterThan(max) == true)
            {
                throw new ArgumentException("min must not be greater than max");
            }
            return max._asInt - min._asInt + 1;
        }

        public bool IsGreaterThan(MacAddress otherMacAddress)
        {
            if(this._asInt > otherMacAddress._asInt)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        /// <summary>
        /// Source:
        /// https://docs.microsoft.com/en-us/dotnet/api/system.icomparable?view=net-6.0
        /// </summary>
        public int CompareTo(object obj)
        {
            if (obj == null) return 1;
            MacAddress otherMacAddress = obj as MacAddress;
            if (otherMacAddress != null)
                return this._asInt.CompareTo(otherMacAddress._asInt);
            else
                throw new ArgumentException("Object is not a MacAddress");
        }

        public override bool Equals(object obj)
        {
            return Equals(obj as MacAddress);
        }

        public bool Equals(MacAddress other)
        {
            return other != null &&
                   this._asInt == other._asInt;
        }

        public override int GetHashCode()
        {
            return this.ToString().GetHashCode();
        }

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
