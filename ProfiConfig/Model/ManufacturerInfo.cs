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
        private static readonly Regex _toStringRegex;
        public static readonly ManufacturerInfo Manufacturer_Rossmanith;
        public static readonly ManufacturerInfo Manufacturer_Innotech;
        private static readonly List<ManufacturerInfo> _manufacturers;

        public string FullName { get; }
        public string VthlShortName { get; }

        //public bool IsValidManufacturer => IsValidManufacturer(this);

        static ManufacturerInfo()
        {
            _toStringRegex = new Regex(@"^(\w+) \((\w+)\)$");

            Manufacturer_Rossmanith = new ManufacturerInfo("Rossmanith", "1EA");
            Manufacturer_Innotech = new ManufacturerInfo("Innotech", "1UB");

            _manufacturers = new List<ManufacturerInfo>();
            _manufacturers.Add(Manufacturer_Rossmanith);
            _manufacturers.Add(Manufacturer_Innotech);
        }

        public static bool IsValidManufacturer(ManufacturerInfo manufacturerUnderTest)
        {
            foreach (var item in _manufacturers)
            {
                if (item.Equals(manufacturerUnderTest))
                {
                    manufacturerUnderTest = item;
                    return true;
                }
            }
            return false;
        }

        public ManufacturerInfo(string fullName, string vthlShortName)
        {
            FullName = fullName;
            VthlShortName = vthlShortName;
        }

        public static bool TryParse(string input, out ManufacturerInfo result)
        {
            Match match = _toStringRegex.Match(input);
            if (match.Success && match.Value == input && match.Groups.Count == 3)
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
                throw new JsonException("Invalid ManufacturerInfo.");
            }

            public override void Write(Utf8JsonWriter writer, ManufacturerInfo value, JsonSerializerOptions options)
            {
                writer.WriteStringValue(value.ToString());
            }
        }

    }
}
