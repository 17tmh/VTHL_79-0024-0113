using ProfiConfig.Utils.ExtensionMethods;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Text.RegularExpressions;

namespace ProfiConfig.Common.Model
{
    public struct ProfinetId : IEquatable<ProfinetId>, IComparable<ProfinetId>
    {
        public static readonly ProfinetId Min = new(UInt16.MinValue);
        public static readonly ProfinetId Max = new(UInt16.MaxValue);

        private static readonly Regex RegexPattern = new(@"^0x([0-9a-fA-F]{4})$");

        private UInt16 Id { get; }

        public ProfinetId(UInt16 id)
        {
            Id = id;
        }

        public static bool TryParse(string? input, out ProfinetId result)
        {
            if (input != null)
            {
                Match match = RegexPattern.Match(input);
                if (match.Success && match.Value == input && match.Groups.Count == 2)
                {
                    UInt16 id = UInt16.Parse(match.Groups[1].ToString(), NumberStyles.AllowHexSpecifier);
                    result = new ProfinetId(id);
                    return true;
                }
            }

            result = default;
            return false;
        }

        public UInt16 ToNumber() => Id;

        public override string ToString() => $"0x{Id.ToFourDigitHex()}";

        public override bool Equals([NotNullWhen(true)] object? obj) => obj is ProfinetId x && Equals(x);
        public override int GetHashCode() => this.ToString().GetHashCode();
        public bool Equals(ProfinetId other) => this.Id == other.Id;
        public int CompareTo(ProfinetId other) => this.Id.CompareTo(other.Id);

        public static bool operator ==(ProfinetId left, ProfinetId right) => left.Equals(right);
        public static bool operator !=(ProfinetId left, ProfinetId right) => !left.Equals(right);
        public static bool operator <(ProfinetId left, ProfinetId right) => left.CompareTo(right) < 0;
        public static bool operator >(ProfinetId left, ProfinetId right) => left.CompareTo(right) > 0;
        public static bool operator <=(ProfinetId left, ProfinetId right) => left.CompareTo(right) <= 0;
        public static bool operator >=(ProfinetId left, ProfinetId right) => left.CompareTo(right) >= 0;
    }
}
