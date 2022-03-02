using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace ProfiConfig.Model
{
    public class Manufacturer : IManufacturer
    {
        public const string RegExExpression = @"^.+\(.+\)$";

        public static readonly IManufacturer Manufacturer_Rossmanith;
        public static readonly IManufacturer Manufacturer_Innotech;

        public string FullName { get; private set; }
        public string VthlShortName { get; private set; }

        static Manufacturer()
        {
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
            result = null;
            return true;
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
