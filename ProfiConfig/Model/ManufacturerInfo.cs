using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace ProfiConfig.Model
{
    public class ManufacturerInfo
    {
        private static readonly Regex _toStringRegex = new Regex(@"^(\w+) \((\w+)\)$");


        public string FullName { get; }
        public string VthlShortName { get; }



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

    }
}
