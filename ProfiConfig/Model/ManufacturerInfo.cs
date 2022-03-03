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
    public class ManufacturerInfo
    {
        public static readonly Regex ManufacturerPattern;

        public static readonly ManufacturerInfo Manufacturer_Rossmanith;
        public static readonly ManufacturerInfo Manufacturer_Innotech;
        public static readonly List<ManufacturerInfo> Manufacturers;

        public string FullName { get; private set; }
        public string VthlShortName { get; private set; }

        static ManufacturerInfo()
        {
            ManufacturerPattern = new Regex(@"^(\w+) \((\w+)\)$");

            Manufacturer_Rossmanith = new ManufacturerInfo("Rossmanith", "1EA");
            Manufacturer_Innotech = new ManufacturerInfo("Innotech", "1UB");
            Manufacturers = new List<ManufacturerInfo>();
            Manufacturers.Add(Manufacturer_Rossmanith);
            Manufacturers.Add(Manufacturer_Innotech);
        }

        public ManufacturerInfo(string fullName, string vthlShortName)
        {
            FullName = fullName;
            VthlShortName = vthlShortName;
        }

        public static bool TryParse(string input, out ManufacturerInfo result)
        {
            Match match = ManufacturerPattern.Match(input);
            if(match.Success && match.Value == input && match.Groups.Count == 3)
            {
                result = new ManufacturerInfo(match.Groups[1].ToString(), match.Groups[2].ToString());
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
            return Equals(obj as ManufacturerInfo);
        }

        public bool Equals(ManufacturerInfo other)
        {
            return this.ToString() == other.ToString();
        }

        public override int GetHashCode()
        {
            return this.ToString().GetHashCode();
        }

        public class ManufacturerInfoJsonConverter : JsonConverter<ManufacturerInfo>
        {
            public override ManufacturerInfo Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
            {
                if (ManufacturerInfo.TryParse(reader.GetString(), out ManufacturerInfo result))
                {
                    return result;
                }
                throw new JsonException("Invalid MacAddress");
            }

            public override void Write(Utf8JsonWriter writer, ManufacturerInfo value, JsonSerializerOptions options)
            {
                writer.WriteStringValue(value.ToString());
            }
        }


    }
}
