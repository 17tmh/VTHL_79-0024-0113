using ProfiConfig.Utils.ExtensionMethods;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Text.RegularExpressions;

namespace ProfiConfig.Common.Model
{
    public struct MacAddress : IEquatable<MacAddress>, IComparable<MacAddress>
    {
        private const Int64 MinAsInt = 0;
        private const Int64 MaxAsInt = 0xFFFFFFFFFFFF;

        public static readonly MacAddress Min = new(MinAsInt);
        public static readonly MacAddress Max = new(MaxAsInt);

        private static readonly string RegexPattern = @"^([0-9a-fA-F][0-9a-fA-F]" + Seperator + @"){5}([0-9a-fA-F][0-9a-fA-F])$";
        private const char Seperator = ':';
        private const int NumberOfBytes = 6;

        private Int64 AsInt { get; }

        public MacAddress(Int64 addressAsInt)
        {
            if (addressAsInt < MinAsInt || addressAsInt > MaxAsInt)
                throw new ArgumentOutOfRangeException(nameof(addressAsInt));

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
                throw new ArgumentException("Must have length six.", nameof(bytes));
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

        public static bool TryParse(string? input, out MacAddress result)
        {
            if (input != null && Regex.IsMatch(input, RegexPattern))
            {
                byte[] bytes = new byte[NumberOfBytes];
                for (int i = 0; i < NumberOfBytes; i++)
                {
                    bytes[i] = byte.Parse(input.Substring(i * 3, 2), NumberStyles.AllowHexSpecifier);
                }
                result = new MacAddress(bytes);
                return true;
            }

            result = default;
            return false;
        }

        public MacAddress GetIncremented(int increment) => new(this.AsInt + increment);

        public override string ToString()
        {
            byte[] array = ToByteArray();
            return $"{array[0].ToHex()}{Seperator}" +
                   $"{array[1].ToHex()}{Seperator}" +
                   $"{array[2].ToHex()}{Seperator}" +
                   $"{array[3].ToHex()}{Seperator}" +
                   $"{array[4].ToHex()}{Seperator}" +
                   $"{array[5].ToHex()}";
        }

        public string ToStringNoSeperator()
        {
            byte[] array = ToByteArray();
            return $"{array[0].ToHex()}" +
                   $"{array[1].ToHex()}" +
                   $"{array[2].ToHex()}" +
                   $"{array[3].ToHex()}" +
                   $"{array[4].ToHex()}" +
                   $"{array[5].ToHex()}";
        }

        public static Int64 NumberOfFreeMacAddresses(MacAddress lower, MacAddress higher)
        {
            return higher >= lower ? (higher.AsInt - lower.AsInt + 1) : 0;
        }

        public override bool Equals([NotNullWhen(true)] object? obj) => obj is MacAddress x && Equals(x);
        public override int GetHashCode() => this.ToString().GetHashCode();
        public bool Equals(MacAddress other) => this.AsInt == other.AsInt;
        public int CompareTo(MacAddress other) => this.AsInt.CompareTo(other.AsInt);

        public static bool operator ==(MacAddress left, MacAddress right) => left.Equals(right);
        public static bool operator !=(MacAddress left, MacAddress right) => !left.Equals(right);
        public static bool operator <(MacAddress left, MacAddress right) => left.CompareTo(right) < 0;
        public static bool operator >(MacAddress left, MacAddress right) => left.CompareTo(right) > 0;
        public static bool operator <=(MacAddress left, MacAddress right) => left.CompareTo(right) <= 0;
        public static bool operator >=(MacAddress left, MacAddress right) => left.CompareTo(right) >= 0;
    }
}
