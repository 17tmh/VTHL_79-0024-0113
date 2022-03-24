using System;
using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;
using ProfiConfig.Utils;

namespace ProfiConfig.Model
{
    public class ProfinetId: IEquatable<ProfinetId>, IComparable<ProfinetId>
    {
        private static readonly Regex _regexPattern;

        private UInt16 Id { get; }

        static ProfinetId()
        {
            _regexPattern = new Regex(@"^0x([0-9a-fA-F]{4})$");
        }

        public ProfinetId(UInt16 id)
        {
            Id = id;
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

        public UInt16 ToNumber() => Id;

        public override string ToString() => $"0x{Id.ToFourDigitHex()}";
        public override bool Equals(object obj) => Equals(obj as ProfinetId);
        public override int GetHashCode() => this.ToString().GetHashCode();

        public bool Equals(ProfinetId other)
        {
            if (other is null)
                return false;

            return this.Id == other.Id;
        }

        public int CompareTo(ProfinetId other)
        {
            if (other is null)
                return 1;

            return this.Id.CompareTo(other.Id);
        }

        public static bool operator ==(ProfinetId left, ProfinetId right) => left.Equals(right);
        public static bool operator !=(ProfinetId left, ProfinetId right) => !left.Equals(right);
        public static bool operator <(ProfinetId left, ProfinetId right) => left.CompareTo(right) < 0;
        public static bool operator >(ProfinetId left, ProfinetId right) => left.CompareTo(right) > 0;
        public static bool operator <=(ProfinetId left, ProfinetId right) => left.CompareTo(right) <= 0;
        public static bool operator >=(ProfinetId left, ProfinetId right) => left.CompareTo(right) >= 0;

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
