using System.Diagnostics.CodeAnalysis;
using System.Text.RegularExpressions;

namespace ProfiConfig.Common.Model
{
    public class ManufacturerInfo : IEquatable<ManufacturerInfo>
    {
        private static readonly Regex Pattern = new(@"^(\w+) \((\w+)\)$");

        public string FullName { get; }
        public string VthlShortName { get; }

        public ManufacturerInfo(string fullName, string vthlShortName)
        {
            if (fullName.Contains(' '))
                throw new ArgumentException("Must not contain whitespace.", nameof(fullName));

            if (vthlShortName.Contains(' '))
                throw new ArgumentException("Must not contain whitespace.", nameof(vthlShortName));

            FullName = fullName;
            VthlShortName = vthlShortName;
        }

        public static bool TryParse(string? input, [NotNullWhen(true)] out ManufacturerInfo? result)
        {
            if (input != null)
            {
                var match = Pattern.Match(input);
                if (match.Success && match.Value == input && match.Groups.Count == 3)
                {
                    result = new(match.Groups[1].ToString(), match.Groups[2].ToString());
                    return true;
                }
            }

            result = default;
            return false;
        }

        public string ToStringNoSeperator() => ToString().Replace(" ", string.Empty);

        public override string ToString() => $"{FullName} ({VthlShortName})";
        public override bool Equals(object? obj) => Equals(obj as ManufacturerInfo);
        public override int GetHashCode() => this.ToString().GetHashCode();
        public bool Equals(ManufacturerInfo? other) => other != null && this.ToString() == other.ToString();
    }
}
