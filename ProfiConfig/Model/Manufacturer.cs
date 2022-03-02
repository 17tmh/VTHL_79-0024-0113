using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace ProfiConfig.Model
{
    public class Manufacturer : IManufacturer
    {
        public static readonly Regex ManufacturerPattern;

        public static readonly IManufacturer Manufacturer_Rossmanith;
        public static readonly IManufacturer Manufacturer_Innotech;

        public string FullName { get; private set; }
        public string VthlShortName { get; private set; }

        static Manufacturer()
        {
            ManufacturerPattern = new Regex(@"^(\w+) \((\w+)\)$");

            Manufacturer_Rossmanith = new Manufacturer("Rossmanith", "1EA");
            Manufacturer_Innotech = new Manufacturer("Innotech", "1UB");
        }

        public Manufacturer(string fullName, string vthlShortName)
        {
            FullName = fullName;
            VthlShortName = vthlShortName;
        }

        public static bool TryParse(string input, out Manufacturer result)
        {
            Match match = ManufacturerPattern.Match(input);
            if(match.Success && match.Value == input && match.Groups.Count == 3)
            {
                result = new Manufacturer(match.Groups[1].ToString(), match.Groups[2].ToString());
                return true;
            }

            result = null;
            return false;
        }

        public override string ToString()
        {
            return $"{FullName} ({VthlShortName})";
        }

        public override bool Equals(object obj)
        {
            return Equals(obj as MacAddress);
        }

        public bool Equals(MacAddress other)
        {
            return this.ToString() == other.ToString();
        }

        public override int GetHashCode()
        {
            return this.ToString().GetHashCode();
        }

        public class ManufacturerJsonConverter : JsonConverter<Manufacturer>
        {
            public override Manufacturer Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
            {
                if (Manufacturer.TryParse(reader.GetString(), out Manufacturer result))
                {
                    return result;
                }
                throw new JsonException("Invalid MacAddress");
            }

            public override void Write(Utf8JsonWriter writer, Manufacturer value, JsonSerializerOptions options)
            {
                writer.WriteStringValue(value.ToString());
            }
        }


    }
}
