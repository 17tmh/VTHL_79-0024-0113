using System.Diagnostics.CodeAnalysis;
using System.Text.RegularExpressions;

namespace ProfiConfig.Common.Model
{
    public struct SerialNumber : IEquatable<SerialNumber>, IComparable<SerialNumber>
    {
        private const Int64 MinSerial = 0;
        private const Int64 MaxSerial = 9999999999999999;

        public static readonly SerialNumber Min = new(MinSerial);
        public static readonly SerialNumber Max = new(MaxSerial);

        private static readonly string RegexPattern = @"^[0-9]{16}$";

        private Int64 Serial { get; }

        public SerialNumber(Int64 serial)
        {
            if (serial < MinSerial || serial > MaxSerial)
                throw new ArgumentOutOfRangeException(nameof(serial));

            Serial = serial;
        }

        public static bool TryParse(string? input, out SerialNumber result)
        {
            if (input != null && Regex.IsMatch(input, RegexPattern))
            {
                // Source: https://www.geeksforgeeks.org/remove-leading-zeros-from-a-number-given-as-a-string/
                input = Regex.Replace(input, "^0*(?!$)", string.Empty);
                result = new SerialNumber(Int64.Parse(input));
                return true;
            }

            result = default;
            return false;
        }

        public SerialNumber GetIncremented(int increment) => new(Serial + increment);

        public Int64 ToInt() => Serial;

        public override string ToString() => Serial.ToString("D16");

        public static Int64 NumberOfFreeSerialNumbers(SerialNumber lower, SerialNumber higher)
        {
            return higher >= lower ? (higher.Serial - lower.Serial + 1) : 0;
        }

        public override bool Equals([NotNullWhen(true)] object? obj) => obj is SerialNumber x && Equals(x);
        public override int GetHashCode() => this.ToString().GetHashCode();
        public bool Equals(SerialNumber other) => this.Serial == other.Serial;
        public int CompareTo(SerialNumber other) => this.Serial.CompareTo(other.Serial);

        public static bool operator ==(SerialNumber left, SerialNumber right) => left.Equals(right);
        public static bool operator !=(SerialNumber left, SerialNumber right) => !left.Equals(right);
        public static bool operator <(SerialNumber left, SerialNumber right) => left.CompareTo(right) < 0;
        public static bool operator >(SerialNumber left, SerialNumber right) => left.CompareTo(right) > 0;
        public static bool operator <=(SerialNumber left, SerialNumber right) => left.CompareTo(right) <= 0;
        public static bool operator >=(SerialNumber left, SerialNumber right) => left.CompareTo(right) >= 0;
    }
}
